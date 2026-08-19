using System.ComponentModel.DataAnnotations;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Luồng quên mật khẩu — 3 bước, tái sử dụng đúng cơ chế OTP của luồng đăng ký:
    // gửi OTP về SĐT -> xác minh OTP (nhận vé tạm) -> đặt lại mật khẩu bằng vé tạm.

    public class QuenMatKhauRequest
    {
        [Required]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại không đúng định dạng")]
        public string SoDienThoai { get; set; } = string.Empty;
    }

    public class XacThucOtpQuenMkRequest
    {
        [Required] public string SoDienThoai { get; set; } = string.Empty;
        [Required, StringLength(6, MinimumLength = 6)] public string MaOtp { get; set; } = string.Empty;
    }

    public class DatLaiMatKhauRequest
    {
        [Required] public string SoDienThoai { get; set; } = string.Empty;
        [Required, MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        public string MatKhauMoi { get; set; } = string.Empty;
        [Required] public string TokenXacThuc { get; set; } = string.Empty; // vé tạm nhận ở bước 2
    }
}
