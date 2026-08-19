using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    // ====================================================================
    // Bảng MỚI phát sinh từ yêu cầu nghiệp vụ: "đăng ký chỉ cần SĐT, gửi mã,
    // xác minh đúng thì mới cho đặt mật khẩu" — bảng gốc trong báo cáo Word
    // CHƯA có bảng này vì lúc đó chưa chốt luồng đăng ký chi tiết.
    //
    // Luồng sử dụng dự kiến (sẽ code ở AuthService, bước sau):
    //   1. Khách nhập SĐT → Backend tạo 1 dòng XacThucOtp, gửi SMS chứa mã 6 số.
    //   2. Khách nhập mã → Backend so khớp MaOtpHash, còn hạn, chưa xác thực,
    //      chưa thử sai quá số lần cho phép.
    //   3. Đúng → đánh dấu DaXacThucThanhCong = true, cho khách qua bước đặt mật khẩu.
    //   4. Lúc đặt mật khẩu xong mới THỰC SỰ tạo dòng NGUOIDUNG mới.
    // ====================================================================

    /// <summary>
    /// Bảng XACTHUCOTP — lưu mã OTP tạm thời dùng để xác minh số điện thoại,
    /// dùng chung cho nhiều luồng (đăng ký, quên mật khẩu, đổi SĐT) qua cột MucDich.
    /// </summary>
    public class XacThucOtp
    {
        public int OtpID { get; set; }

        // Số điện thoại đang được xác minh — CHƯA CHẮC đã có trong bảng NGUOIDUNG
        // (trường hợp đăng ký mới thì đúng là chưa có).
        public string SoDienThoai { get; set; } = string.Empty;

        // KHÔNG lưu mã OTP dạng chữ thường (plain text) trong database — lỡ ai đó xem được
        // dữ liệu database cũng không lấy được mã OTP thật, chỉ lưu bản băm (hash),
        // giống nguyên tắc với MatKhauHash bên bảng NGUOIDUNG.
        public string MaOtpHash { get; set; } = string.Empty;

        public MucDichOtp MucDich { get; set; }

        public DateTime ThoiGianTao { get; set; } = DateTime.UtcNow;

        // Mã OTP thường chỉ có hiệu lực ngắn (gợi ý 5 phút) — Service sẽ tự tính
        // ThoiGianHetHan = ThoiGianTao.AddMinutes(5) lúc tạo, Entity chỉ lưu kết quả.
        public DateTime ThoiGianHetHan { get; set; }

        // Đếm số lần khách nhập SAI mã — Service sẽ chặn (không cho thử tiếp) khi
        // SoLanThuSai vượt quá ngưỡng (gợi ý 5 lần), chống kiểu tấn công dò mã OTP.
        public byte SoLanThuSai { get; set; } = 0;

        // true khi khách đã nhập ĐÚNG mã — 1 mã OTP chỉ dùng xác thực thành công ĐÚNG 1 LẦN,
        // dùng cột này để chặn việc dùng lại (replay) mã đã xác thực trước đó.
        public bool DaXacThucThanhCong { get; set; } = false;
    }
}
