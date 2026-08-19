using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng DANHGIA — Giai đoạn 2. Chỉ cho phép đánh giá gắn với 1 ChiTietDonHang CÓ THẬT
    /// (Verified Purchase) — 1 lượt mua chỉ được review đúng 1 lần (ràng buộc Unique ở AppDbContext),
    /// chặn được tình trạng 1 người spam nhiều review ảo cho cùng 1 sản phẩm.
    /// </summary>
    public class DanhGia
    {
        public int DanhGiaID { get; set; }

        public int ChiTietDonHangID { get; set; } // FK -> ChiTietDonHang — bằng chứng "đã mua thật"
        public int ItemID { get; set; }
        public int UserID { get; set; }

        public byte SoSao { get; set; } // 1-5 sao, ràng buộc CHECK ở AppDbContext

        // Nội dung phải được HTML-encode trước khi LƯU (hoặc lúc HIỂN THỊ) — chặn Bug
        // "XSS tấn công ngược Admin" khi Admin mở trang duyệt review chứa mã độc (Chương 4.4).
        public string? NoiDung { get; set; }

        public string? UrlMedia { get; set; } // JSON mảng URL ảnh/video kèm theo review
        public string? TagPhanLoai { get; set; } // VD: "Pin tốt", "Đóng gói cẩn thận"

        public TrangThaiDanhGia TrangThai { get; set; } = TrangThaiDanhGia.ChoDuyet;

        public string? PhanHoiShop { get; set; } // Shop có thể phản hồi công khai dưới review

        public DateTime NgayDanhGia { get; set; } = DateTime.UtcNow;
        public DateTime? NgayPhanHoi { get; set; }

        // ----- Navigation -----
        public ChiTietDonHang ChiTietDonHang { get; set; } = null!;
        public SanPhamItem SanPhamItem { get; set; } = null!;
        public NguoiDung NguoiDung { get; set; } = null!;
    }
}
