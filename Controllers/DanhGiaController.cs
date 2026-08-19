using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/danh-gia")]
    public class DanhGiaController : ApiBaseController
    {
        private readonly IDanhGiaService _svc;
        public DanhGiaController(IDanhGiaService svc) { _svc = svc; }

        /// <summary>Xem đánh giá theo dòng máy — công khai (trang đánh giá riêng của model).</summary>
        [HttpGet("model/{modelId}")]
        public async Task<IActionResult> LayTheoModel(int modelId)
            => Ok(await _svc.LayTheoModelAsync(modelId));

        /// <summary>Đánh giá của tôi — cần đăng nhập.</summary>
        [HttpGet("cua-toi")]
        [Authorize]
        public async Task<IActionResult> LayCuaToi() => Ok(await _svc.LayCuaToiAsync(LayUserId()));

        /// <summary>Viết đánh giá — chỉ người đã mua thật.</summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Tao([FromBody] TaoDanhGiaRequest req)
        {
            try { return Ok(await _svc.TaoAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Shop phản hồi đánh giá — nhân viên/admin.</summary>
        [HttpPost("{id}/phan-hoi")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> PhanHoi(int id, [FromBody] PhanHoiDanhGiaRequest req)
        {
            try { return Ok(await _svc.PhanHoiAsync(id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
        /// <summary>Công khai — danh sách máy đã bán kèm đánh giá (trang "Đã bán").</summary>
        [HttpGet("da-ban")]
        [AllowAnonymous]
        public async Task<IActionResult> MayDaBan([FromQuery] int soLuong = 30)
            => Ok(await _svc.LayMayDaBanAsync(soLuong));
        /// <summary>Admin xem tất cả đánh giá.</summary>
        [HttpGet("tat-ca")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> TatCa() => Ok(await _svc.LayTatCaAsync());

        /// <summary>Admin xóa 1 đánh giá — body là lý do (chuỗi).</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> Xoa(int id, [FromBody] string lyDo)
        {
            try { await _svc.XoaAsync(LayUserId(), id, lyDo); return Ok(new { message = "Đã xóa đánh giá." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
