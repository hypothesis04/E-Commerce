using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng THANHTOANTRAGOP — Giai đoạn 2. Chỉ LƯU và TÍNH TOÁN nội bộ, KHÔNG gọi API thật
    /// tới công ty tài chính (Home Credit/HD Saison) trong phạm vi đồ án (Chương 6.3 báo cáo).
    /// </summary>
    public class ThanhToanTraGop
    {
        public int TraGopID { get; set; }

        public int DonHangID { get; set; } // 1 đơn chỉ có 1 kế hoạch trả góp — Unique ở AppDbContext

        public DonViTraGop DonViTraGop { get; set; }

        public byte SoKyHan { get; set; } // Chỉ nhận 3/6/12/24 tháng — CHECK constraint ở AppDbContext

        public decimal LaiSuat { get; set; } // %/tháng, cần độ chính xác thập phân riêng (không theo mặc định 18,0)

        // Số tiền mỗi kỳ — TÍNH BẰNG decimal của C#, KHÔNG dùng float/double, tránh
        // Bug "Lỗi làm tròn số trả góp" (Chương 4.4). Kỳ CUỐI CÙNG sẽ tự cộng thêm phần dư
        // còn sót lại do làm tròn — logic này code ở Service, Entity chỉ lưu kết quả.
        public decimal SoTienMoiKy { get; set; }

        public byte KyDaThanhToan { get; set; } = 0;

        public TrangThaiTraGop TrangThai { get; set; } = TrangThaiTraGop.DangTra;

        public DateTime NgayBatDau { get; set; }

        // ----- Navigation -----
        public DonHang DonHang { get; set; } = null!;
    }
}
