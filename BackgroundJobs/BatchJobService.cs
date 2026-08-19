using ShopDoCongNgheCu.Api.Services;
using ShopDoCongNgheCu.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ShopDoCongNgheCu.Api.BackgroundJobs
{
    /// <summary>
    /// Tác vụ nền tự chạy định kỳ.
    ///
    /// Vì sao phải có: một số nghiệp vụ không được kích hoạt bởi thao tác của người dùng mà phụ
    /// thuộc vào thời gian trôi qua. Điển hình là phiếu đặt cọc hết hạn giữ — nếu khách bỏ dở
    /// không quay lại thì không có yêu cầu nào gửi tới hệ thống, và nếu không có tác vụ nền thì
    /// thiết bị sẽ bị giữ vĩnh viễn, không ai mua được.
    ///
    /// Chu kỳ được tách theo tính chất từng công việc:
    ///   - Nhóm cần độ nhạy cao (dọn đơn quá hạn, giải phóng cọc quá hạn): chạy mỗi 1 phút để
    ///     thiết bị được trả về trạng thái đang bán sớm nhất có thể.
    ///   - Nhóm thống kê (quét thiết bị tồn đọng theo mốc 30 ngày): chạy mỗi 60 vòng, tức 1 giờ,
    ///     vì mốc so sánh tính bằng ngày nên chạy dày hơn chỉ tốn truy vấn mà không thêm giá trị.
    ///
    /// Lưu ý về vòng đời dịch vụ: BackgroundService sống theo vòng đời Singleton, tồn tại suốt
    /// thời gian ứng dụng chạy, trong khi AppDbContext đăng ký theo vòng đời Scoped. Nếu tiêm
    /// thẳng service vào hàm khởi tạo thì một DbContext duy nhất bị giữ trong nhiều tháng, dẫn
    /// tới phình bộ nhớ do tích lũy thực thể được theo dõi và đọc phải dữ liệu cũ. Vì vậy mỗi
    /// vòng lặp tự tạo một scope riêng bằng CreateScope.
    /// </summary>
    public class BatchJobService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BatchJobService> _logger;

        /// <summary>Chu kỳ vòng lặp chính, áp dụng cho nhóm công việc cần độ nhạy cao.</summary>
        private readonly TimeSpan _chuKy = TimeSpan.FromMinutes(1);

        /// <summary>Số vòng giữa hai lần quét thiết bị tồn đọng (60 vòng x 1 phút = 1 giờ).</summary>
        private const int SO_VONG_MOI_LAN_QUET_TON = 60;

        private int _demVong = 0;

        public BatchJobService(IServiceProvider serviceProvider, ILogger<BatchJobService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "[BatchJob] Khởi động. Chu kỳ {ChuKy} phút, quét tồn đọng mỗi {ChuKyTon} phút.",
                _chuKy.TotalMinutes, _chuKy.TotalMinutes * SO_VONG_MOI_LAN_QUET_TON);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Mỗi vòng tạo scope mới để lấy DbContext sạch, dùng xong giải phóng ngay.
                    using var scope = _serviceProvider.CreateScope();
                    var vanHanh = scope.ServiceProvider.GetRequiredService<IVanHanhService>();

                    // ===== Nhóm cần độ nhạy cao: chạy mỗi vòng =====
                    int soDonHuy = await vanHanh.DonDonQuaHanAsync();
                    int soCocHuy = await vanHanh.QuetCocQuaHanAsync();

                    // ===== Nhóm thống kê: chạy thưa hơn =====
                    int soHangTon = 0;
                    int soKyGuiQuaHan = 0;
                    if (_demVong % SO_VONG_MOI_LAN_QUET_TON == 0)
                    {
                        soHangTon = await vanHanh.QuetHangTonAsync();
                        soKyGuiQuaHan = await vanHanh.QuetKyGuiQuaHanAsync();
                    }

                    if (soDonHuy > 0 || soCocHuy > 0 || soHangTon > 0 || soKyGuiQuaHan > 0)
                    {
                        _logger.LogInformation(
                            "[BatchJob] Hủy {DonHuy} đơn, giải phóng {CocHuy} cọc, tag xả kho {HangTon} máy, xử lý {KyGuiQuaHan} hợp đồng ký gửi hết hạn.",
                            soDonHuy, soCocHuy, soHangTon, soKyGuiQuaHan);
                    }
                    else
                    {
                        // Ghi ở mức Debug để khi cần vẫn chứng minh được tác vụ đang chạy,
                        // mà không làm nhiễu nhật ký ở mức Information.
                        _logger.LogDebug("[BatchJob] Vòng {Vong}: không có bản ghi nào cần xử lý.", _demVong);
                    }
                }
                catch (Exception ex)
                {
                    // Bắt lỗi tại đây để một vòng lỗi không làm chết hẳn tác vụ nền. Nếu để ngoại
                    // lệ thoát ra khỏi vòng lặp, tác vụ sẽ dừng vĩnh viễn cho tới khi khởi động
                    // lại máy chủ, và các phiếu cọc quá hạn sẽ không bao giờ được giải phóng.
                    _logger.LogError(ex, "[BatchJob] Lỗi khi chạy tác vụ nền ở vòng {Vong}.", _demVong);
                }

                _demVong++;

                try
                {
                    await Task.Delay(_chuKy, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    // Ứng dụng đang tắt: thoát vòng lặp êm thay vì để ngoại lệ lan ra ngoài.
                    break;
                }
            }

            _logger.LogInformation("[BatchJob] Đã dừng sau {Vong} vòng chạy.", _demVong);
        }
    }
}
