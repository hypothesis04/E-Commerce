using System.ComponentModel.DataAnnotations;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Đánh giá đồ cũ: mỗi máy (SanPhamItem) là cá thể độc nhất, nên review gắn theo TỪNG MÁY
    // và bắt buộc phải mua thật (có ChiTietDonHang) — 1 lượt mua review đúng 1 lần.

    public class TaoDanhGiaRequest
    {
        [Required] public int ChiTietDonHangID { get; set; } // bằng chứng "đã mua" — chống review ảo
        [Required, Range(1, 5, ErrorMessage = "Số sao từ 1 đến 5")] public byte SoSao { get; set; }
        [StringLength(2000)] public string? NoiDung { get; set; }
        public string? UrlMedia { get; set; } // ảnh/video kèm (JSON mảng URL, tùy chọn)
        [StringLength(100)] public string? TagPhanLoai { get; set; } // VD "Pin tốt", "Đóng gói cẩn thận"
    }

    public class DanhGiaResponse
    {
        public int DanhGiaID { get; set; }
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string? TenNguoiDanhGia { get; set; } // che bớt: "Nguyễn V.A" cho riêng tư
        public byte SoSao { get; set; }
        public string? NoiDung { get; set; }
        public string? UrlMedia { get; set; }
        public string? TagPhanLoai { get; set; }
        public string? PhanHoiShop { get; set; }
        public DateTime NgayDanhGia { get; set; }
    }

    // Shop trả lời công khai dưới đánh giá của khách.
    public class PhanHoiDanhGiaRequest
    {
        [Required, StringLength(1000)] public string PhanHoi { get; set; } = string.Empty;
    }

    // 1 máy đã bán + đánh giá của người mua (cho trang "Đã bán" công khai).
    public class MayDaBanResponse
    {
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string? Hang { get; set; }
        public string? AnhChinh { get; set; }
        public decimal GiaBan { get; set; }
        public DateTime? NgayBan { get; set; }
        public DanhGiaResponse? DanhGia { get; set; } // null nếu người mua chưa đánh giá
    }

}
