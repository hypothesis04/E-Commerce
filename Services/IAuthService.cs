using ShopDoCongNgheCu.Api.DTOs;

namespace ShopDoCongNgheCu.Api.Services
{
    /// <summary>Nghiệp vụ xác thực: đăng ký (1 bước, không OTP), đăng nhập, làm mới token.</summary>
    public interface IAuthService
    {
        Task<DangNhapResponse> DangKyAsync(DangKyRequest request);
        Task<DangNhapResponse> DangNhapAsync(DangNhapRequest request);
        Task<DangNhapResponse> LamMoiTokenAsync(RefreshTokenRequest request);
    }
}
