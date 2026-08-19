namespace ShopDoCongNgheCu.Api.Services
{
    /// <summary>
    /// Exception riêng cho lỗi NGHIỆP VỤ (VD: sai mật khẩu, OTP hết hạn, SĐT đã tồn tại...) —
    /// KHÁC với lỗi hệ thống thật sự (crash, mất kết nối database...). AuthController sẽ bắt
    /// riêng loại lỗi này để trả về mã 400/401 kèm thông báo tiếng Việt thân thiện cho Client,
    /// thay vì lỗi 500 chung chung không rõ nguyên nhân.
    /// </summary>
    public class AuthException : Exception
    {
        public AuthException(string message) : base(message) { }
    }
}
