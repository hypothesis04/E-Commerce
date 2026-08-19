namespace ShopDoCongNgheCu.Api.Settings
{
    // ====================================================================
    // Class này KHÔNG đại diện cho bảng database (không phải Entity) — chỉ dùng để
    // đọc mục "Jwt" trong appsettings.json thành 1 object có kiểu rõ ràng, thay vì
    // phải gõ tay chuỗi "Jwt:Key", "Jwt:Issuer"... rải rác khắp nơi trong code
    // (gõ tay dễ bị lỗi chính tả mà không phát hiện ra lúc build).
    // ====================================================================

    /// <summary>Cấu hình JWT — đọc từ mục "Jwt" trong appsettings.json.</summary>
    public class JwtSettings
    {
        // Khóa bí mật dùng để KÝ token — TUYỆT ĐỐI không để lộ, không commit lên Git công khai.
        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;

        // AccessToken sống NGẮN — lỡ bị lộ cũng chỉ dùng được trong thời gian ngắn.
        public int AccessTokenMinutes { get; set; } = 60;

        // RefreshToken sống DÀI hơn nhiều — hiện tại chưa dùng trực tiếp giá trị này để tính hạn
        // (RefreshToken đang lưu ở NguoiDung không có cột ngày hết hạn riêng) — để sẵn đây,
        // sẽ dùng khi nào bạn muốn bổ sung cơ chế hết hạn RefreshToken chặt hơn.
        public int RefreshTokenDays { get; set; } = 30;
    }
}
