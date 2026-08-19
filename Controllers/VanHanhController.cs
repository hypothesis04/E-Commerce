using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/van-hanh")]
    public class VanHanhController : ApiBaseController
    {
        private readonly IVanHanhService _svc;
        public VanHanhController(IVanHanhService svc) { _svc = svc; }

        // ===== CA LÀM VIỆC (nhân viên bán tại quầy) =====
        [HttpPost("ca/mo")]
        [Authorize(Roles = "NhanVienBanHang,Admin")]
        public async Task<IActionResult> MoCa([FromBody] MoCaRequest req)
        {
            try { return Ok(await _svc.MoCaAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("ca/dong")]
        [Authorize(Roles = "NhanVienBanHang,Admin")]
        public async Task<IActionResult> DongCa([FromBody] DongCaRequest req)
        {
            try { return Ok(await _svc.DongCaAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Xem ca đang mở của mình (kèm tiền hệ thống tạm tính) — null nếu chưa mở ca.</summary>
        [HttpGet("ca/hien-tai")]
        [Authorize(Roles = "NhanVienBanHang,Admin")]
        public async Task<IActionResult> CaHienTai() => Ok(await _svc.LayCaHienTaiAsync(LayUserId()));

        // ===== VOUCHER (admin) =====
        [HttpGet("voucher")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> LayVoucher() => Ok(await _svc.LayVoucherAsync());

        [HttpPost("voucher")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TaoVoucher([FromBody] TaoVoucherRequest req)
        {
            try { return Ok(await _svc.TaoVoucherAsync(req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("voucher/{id}/trang-thai")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DoiTrangThaiVoucher(int id, [FromQuery] bool kichHoat)
        {
            try { await _svc.DoiTrangThaiVoucherAsync(id, kichHoat); return Ok(new { message = "Đã cập nhật." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Khách xem danh sách voucher khả dụng đối với mình (nếu đã đăng nhập sẽ ẩn mã đã dùng hết lượt).</summary>
        [HttpGet("voucher/cong-khai")]
        public async Task<IActionResult> LayVoucherCongKhai() => Ok(await _svc.LayVoucherCongKhaiAsync(LayUserIdHoacNull()));
    }
}
