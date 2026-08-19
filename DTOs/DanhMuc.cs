using System.ComponentModel.DataAnnotations;

namespace ShopDoCongNgheCu.Api.DTOs
{
    /// <summary>Dữ liệu trả về cho Client khi xem danh mục — KHÔNG trả thẳng Entity DanhMucSanPham.</summary>
    public class DanhMucResponse
    {
        public int DanhMucID { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int? DanhMucChaID { get; set; }
        public string? TenDanhMucCha { get; set; } // Tiện cho Frontend hiển thị, khỏi phải tự tra cứu thêm
        public string? HinhAnh { get; set; }
        public short? ThuTuHienThi { get; set; }
    }

    /// <summary>Dữ liệu Client gửi lên khi Admin tạo danh mục mới.</summary>
    public class TaoDanhMucRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string TenDanhMuc { get; set; } = string.Empty;

        // Không [Required] — nếu Client không tự nhập Slug, Service sẽ TỰ SINH từ TenDanhMuc
        // (xem DanhMucService.cs, dùng ChuoiHelper.TaoSlug) — bớt việc cho người dùng.
        public string? Slug { get; set; }

        public int? DanhMucChaID { get; set; }
        public string? HinhAnh { get; set; }
        public short? ThuTuHienThi { get; set; }
    }

    /// <summary>Dữ liệu Client gửi lên khi Admin sửa danh mục — các trường để null nghĩa là "giữ nguyên".</summary>
    public class CapNhatDanhMucRequest
    {
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự")]
        public string? TenDanhMuc { get; set; }

        public string? Slug { get; set; }
        public int? DanhMucChaID { get; set; }
        public string? HinhAnh { get; set; }
        public short? ThuTuHienThi { get; set; }
    }
}
