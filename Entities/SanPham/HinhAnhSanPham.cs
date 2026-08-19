using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng HINHANHSANPHAM — ảnh THỰC TẾ của từng máy, theo nguyên tắc "minh bạch tuyệt đối"
    /// (Chương 3.13 báo cáo): TUYỆT ĐỐI không dùng ảnh mạng/ảnh hãng, chỉ ảnh chụp thật.
    /// </summary>
    public class HinhAnhSanPham
    {
        public int HinhAnhID { get; set; }

        public int ItemID { get; set; } // FK -> SanPhamItem — ảnh này thuộc về đúng 1 máy cụ thể

        public string UrlHinhAnh { get; set; } = string.Empty;

        public LoaiAnh LoaiAnh { get; set; }

        // Ảnh nào được đánh dấu true sẽ dùng làm thumbnail hiển thị ở trang danh sách sản phẩm.
        public bool LaChinh { get; set; } = false;

        public byte? ThuTu { get; set; } // Thứ tự hiển thị trong gallery ảnh chi tiết

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // ----- Navigation -----
        public SanPhamItem SanPhamItem { get; set; } = null!;
    }
}
