using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    // ĐÃ BỎ OTP/SMS — đăng ký 1 bước. Controller chỉ gọi Service, không viết logic.
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>Đăng ký — POST /api/auth/dang-ky (SĐT + mật khẩu + nhập lại mật khẩu).</summary>
        [HttpPost("dang-ky")]
        public async Task<ActionResult<DangNhapResponse>> DangKy([FromBody] DangKyRequest request)
        {
            try
            {
                var ketQua = await _authService.DangKyAsync(request);
                return Ok(ketQua);
            }
            catch (AuthException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Đăng nhập — POST /api/auth/dang-nhap</summary>
        [HttpPost("dang-nhap")]
        public async Task<ActionResult<DangNhapResponse>> DangNhap([FromBody] DangNhapRequest request)
        {
            try
            {
                var ketQua = await _authService.DangNhapAsync(request);
                return Ok(ketQua);
            }
            catch (AuthException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        /// <summary>Làm mới token — POST /api/auth/refresh-token</summary>
        [HttpPost("refresh-token")]
        public async Task<ActionResult<DangNhapResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var ketQua = await _authService.LamMoiTokenAsync(request);
                return Ok(ketQua);
            }
            catch (AuthException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
