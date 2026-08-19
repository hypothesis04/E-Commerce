using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp 3 class vào đây vì đều thuộc nhóm "đăng nhập / duy trì phiên" — tách biệt
    // hẳn với nhóm "đăng ký" ở file DangKy.cs (2 luồng nghiệp vụ độc lập nhau).

    /// <summary>Dữ liệu Client gửi lên khi đăng nhập.</summary>
    public class DangNhapRequest
    {
        [Required]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required]
        public string MatKhau { get; set; } = string.Empty;
    }

    /// <summary>
    /// Trả về sau khi ĐĂNG NHẬP hoặc sau khi ĐĂNG KÝ thành công (bước 3 của DangKy.cs
    /// cũng trả về đúng DTO này) — vì kết quả 2 luồng giống hệt nhau: cấp 1 cặp token.
    /// </summary>
    public class DangNhapResponse
    {
        // Gắn vào header "Authorization: Bearer ..." của mọi request cần đăng nhập — sống NGẮN.
        public string AccessToken { get; set; } = string.Empty;

        // Dùng xin AccessToken mới khi hết hạn, khỏi đăng nhập lại — sống DÀI hơn nhiều.
        public string RefreshToken { get; set; } = string.Empty;

        public int UserID { get; set; }
        public string? HoTen { get; set; }
        public string SoDienThoai { get; set; } = string.Empty;
        public VaiTro VaiTro { get; set; }
    }

    /// <summary>Dữ liệu Client gửi lên khi AccessToken hết hạn, cần xin cấp cặp token mới.</summary>
    public class RefreshTokenRequest
    {
        [Required]
        public int UserID { get; set; }

        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
