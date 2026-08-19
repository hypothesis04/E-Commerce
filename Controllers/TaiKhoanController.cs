using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/tai-khoan")]
    [Authorize] // toàn bộ API trong đây bắt buộc đăng nhập
    public class TaiKhoanController : ApiBaseController
    {
        private readonly ITaiKhoanService _svc;
        public TaiKhoanController(ITaiKhoanService svc) { _svc = svc; }

        // ===== ĐỊA CHỈ =====
        [HttpGet("dia-chi")]
        public async Task<IActionResult> LayDiaChi() => Ok(await _svc.LayDanhSachDiaChiAsync(LayUserId()));

        [HttpPost("dia-chi")]
        public async Task<IActionResult> ThemDiaChi([FromBody] TaoDiaChiRequest req)
        {
            try { return Ok(await _svc.ThemDiaChiAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("dia-chi/{id}")]
        public async Task<IActionResult> SuaDiaChi(int id, [FromBody] CapNhatDiaChiRequest req)
        {
            try { return Ok(await _svc.SuaDiaChiAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("dia-chi/{id}")]
        public async Task<IActionResult> XoaDiaChi(int id)
        {
            try { await _svc.XoaDiaChiAsync(LayUserId(), id); return NoContent(); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== HỒ SƠ =====
        [HttpGet("ho-so")]
        public async Task<IActionResult> LayHoSo()
        {
            try { return Ok(await _svc.LayHoSoAsync(LayUserId())); }
            catch (NghiepVuException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPut("ho-so")]
        public async Task<IActionResult> CapNhatHoSo([FromBody] CapNhatHoSoRequest req)
        {
            try { return Ok(await _svc.CapNhatHoSoAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("doi-mat-khau")]
        public async Task<IActionResult> DoiMatKhau([FromBody] DoiMatKhauRequest req)
        {
            try { await _svc.DoiMatKhauAsync(LayUserId(), req); return Ok(new { message = "Đã đổi mật khẩu." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
