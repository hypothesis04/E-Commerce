namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng DANHMUCSANPHAM — danh mục sản phẩm (Laptop, Điện thoại, Phụ kiện...).
    /// Thiết kế TỔNG QUÁT có chủ đích: đề tài luận văn là "kinh doanh đồ công nghệ cũ"
    /// (không chỉ riêng laptop), nên danh mục phải hỗ trợ mở rộng — xem Chương 1.3 báo cáo.
    /// Dữ liệu demo/triển khai thực tế vẫn có thể tập trung chủ yếu vào Laptop.
    /// </summary>
    public class DanhMucSanPham
    {
        public int DanhMucID { get; set; }

        public string TenDanhMuc { get; set; } = string.Empty; // VD: "Laptop", "Điện thoại", "Phụ kiện"

        // Slug = phiên bản tên danh mục viết liền không dấu, dùng cho URL đẹp,
        // VD: "Laptop Dell" → "laptop-dell" thay vì "/danh-muc?id=3".
        public string Slug { get; set; } = string.Empty;

        // FK tự tham chiếu — cho phép danh mục cha/con (VD: "Laptop" là cha của "Laptop Gaming").
        public int? DanhMucChaID { get; set; }

        public string? HinhAnh { get; set; } // URL ảnh đại diện hiển thị ở menu

        // Số càng nhỏ hiển thị càng trước trong menu — dùng short (2 byte) vì không cần số quá lớn.
        public short? ThuTuHienThi { get; set; }

        // ----- Navigation -----
        public DanhMucSanPham? DanhMucCha { get; set; }
        public ICollection<ModelSanPham> ModelSanPhamList { get; set; } = new List<ModelSanPham>();
    }
}
