using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng MỚI CALAMVIEC — ca làm việc của nhân viên tại quầy.
    /// Mục đích chính: ĐỐI SOÁT TIỀN MẶT — mỗi đơn POS tiền mặt gắn vào ca; đóng ca hệ thống
    /// tự tính "tiền phải có trong két" so với số nhân viên khai báo → phát hiện thất thoát ngay
    /// trong ngày, không đợi kiểm kê cuối tháng (chống rủi ro nội gián, Chương 3.12 báo cáo).
    /// </summary>
    public class CaLamViec
    {
        public int CaID { get; set; }
        public int NhanVienID { get; set; }

        public DateTime ThoiGianMoCa { get; set; } = DateTime.UtcNow;
        public DateTime? ThoiGianDongCa { get; set; }

        public decimal TienMatDauCa { get; set; }           // tiền lẻ đầu ca nhân viên khai khi mở
        public decimal? TienMatCuoiCaKhaiBao { get; set; }  // nhân viên tự đếm két khai khi đóng
        public decimal? TienMatHeThong { get; set; }        // hệ thống tính: đầu ca + tổng đơn tiền mặt trong ca
        public decimal? ChenhLech { get; set; }             // khai báo - hệ thống (âm = thiếu tiền)

        public string? GhiChu { get; set; }
        public TrangThaiCaLamViec TrangThai { get; set; } = TrangThaiCaLamViec.DangMo;

        public NguoiDung NhanVien { get; set; } = null!;
        public ICollection<DonHang> DonHangList { get; set; } = new List<DonHang>();
    }
}
