using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng TRAHANG — yêu cầu đổi trả. Nút "Yêu cầu trả hàng" ở Frontend chỉ NÊN hiện khi đơn
    /// đang DaGiao và còn trong 7 ngày — nhưng đó chỉ là gợi ý giao diện, KHÔNG được tin tưởng
    /// tuyệt đối. Backend BẮT BUỘC kiểm tra lại đúng điều kiện này ở Controller trước khi tạo
    /// dòng TraHang, trả lỗi 403 nếu sai — vì Frontend hoàn toàn có thể bị bypass (gọi thẳng API
    /// bằng Postman), đây chính là Bug "Bypass API State Machine" đã phân tích ở báo cáo.
    /// </summary>
    public class TraHang
    {
        public int TraTraID { get; set; }

        public int DonHangID { get; set; }
        public int ItemID { get; set; }
        public int UserID { get; set; } // Ai là người gửi yêu cầu

        public LyDoTraHang LyDo { get; set; }
        public string MoTaChiTiet { get; set; } = string.Empty;

        // Tùy chọn — có video giúp Admin xử lý nhanh hơn nhưng không bắt buộc.
        public string? UrlVideoDocKiem { get; set; }
        public string? UrlAnhMinhChung { get; set; } // Lưu dạng JSON mảng nhiều URL ảnh

        public TrangThaiTraHang TrangThai { get; set; } = TrangThaiTraHang.Requested;

        public string? MaVanDonHoanHang { get; set; }

        // So khớp với ChiTietDonHang.ImeiSnapshot đã lưu lúc bán — KHÁC NHAU = phát hiện tráo máy.
        public string? ImeiKiemTraKhiNhan { get; set; }
        public string? KetQuaKiemTra { get; set; }

        public decimal? SoTienHoan { get; set; }

        public DateTime NgayYeuCau { get; set; } = DateTime.UtcNow;
        public DateTime? NgayXuLy { get; set; }
        public int? AdminXuLyID { get; set; } // FK -> NguoiDung, ai là người duyệt/từ chối

        // ----- Navigation -----
        public DonHang DonHang { get; set; } = null!;
        public SanPhamItem SanPhamItem { get; set; } = null!;
        public NguoiDung NguoiDung { get; set; } = null!;
        public NguoiDung? AdminXuLy { get; set; }
    }
}
