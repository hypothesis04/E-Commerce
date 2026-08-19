using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp Địa chỉ + Hồ sơ cá nhân — cùng thuộc "tài khoản của tôi".

    // ===== ĐỊA CHỈ =====
    public class DiaChiResponse
    {
        public int DiaChiID { get; set; }
        public string HoTenNguoiNhan { get; set; } = string.Empty;
        public string SdtNguoiNhan { get; set; } = string.Empty;
        public string DiaChiChiTiet { get; set; } = string.Empty;
        public string Quan { get; set; } = string.Empty;
        public string Tinh { get; set; } = string.Empty;
        public bool LaMacDinh { get; set; }
    }

    public class TaoDiaChiRequest
    {
        [Required, StringLength(100)] public string HoTenNguoiNhan { get; set; } = string.Empty;
        [Required, StringLength(15)] public string SdtNguoiNhan { get; set; } = string.Empty;
        [Required, StringLength(300)] public string DiaChiChiTiet { get; set; } = string.Empty;
        [Required, StringLength(100)] public string Quan { get; set; } = string.Empty;
        [Required, StringLength(100)] public string Tinh { get; set; } = string.Empty;
        public bool LaMacDinh { get; set; } = false; // true = đặt làm địa chỉ mặc định
    }

    // Sửa địa chỉ — field null nghĩa là giữ nguyên.
    public class CapNhatDiaChiRequest
    {
        [StringLength(100)] public string? HoTenNguoiNhan { get; set; }
        [StringLength(15)] public string? SdtNguoiNhan { get; set; }
        [StringLength(300)] public string? DiaChiChiTiet { get; set; }
        [StringLength(100)] public string? Quan { get; set; }
        [StringLength(100)] public string? Tinh { get; set; }
        public bool? LaMacDinh { get; set; }
    }

    // ===== HỒ SƠ CÁ NHÂN =====
    public class HoSoResponse
    {
        public int UserID { get; set; }
        public string? HoTen { get; set; }
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime? NgaySinh { get; set; }
        public VaiTro VaiTro { get; set; }
        public HangThanhVien? HangThanhVien { get; set; }
        public decimal TongChiTieu { get; set; }
        public int DiemTichLuy { get; set; }
        public string? MaGioiThieu { get; set; }
        public DateTime NgayTao { get; set; }
    }

    // Khách tự cập nhật thông tin sau khi đăng ký (đăng ký chỉ có SĐT).
    public class CapNhatHoSoRequest
    {
        [StringLength(100)] public string? HoTen { get; set; }
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(150)] public string? Email { get; set; }
        public DateTime? NgaySinh { get; set; }
    }

    // Đổi mật khẩu khi ĐANG đăng nhập (khác với quên mật khẩu).
    public class DoiMatKhauRequest
    {
        [Required] public string MatKhauCu { get; set; } = string.Empty;
        [Required, MinLength(6, ErrorMessage = "Mật khẩu mới tối thiểu 6 ký tự")]
        public string MatKhauMoi { get; set; } = string.Empty;
    }
}
