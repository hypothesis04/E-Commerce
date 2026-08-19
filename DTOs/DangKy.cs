using System.ComponentModel.DataAnnotations;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Đăng ký ĐƠN GIẢN (đã bỏ OTP/SMS): chỉ SĐT + mật khẩu + nhập lại mật khẩu.
    // Tạo tài khoản ngay, họ tên/email... để trống, khách tự bổ sung sau ở trang cá nhân.
    public class DangKyRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "Số điện thoại không đúng định dạng Việt Nam")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string MatKhau { get; set; } = string.Empty;

        // Nhập lại mật khẩu — [Compare] tự kiểm tra phải KHỚP với MatKhau, sai thì trả lỗi 400.
        [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu")]
        [Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại không khớp")]
        public string XacNhanMatKhau { get; set; } = string.Empty;

        // Email KHÔNG bắt buộc — nếu khách nhập thì gửi voucher chào mừng qua email
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string? Email { get; set; }
    }
}
