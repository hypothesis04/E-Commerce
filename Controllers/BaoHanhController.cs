using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Enums;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/bao-hanh")]
    public class BaoHanhController : ApiBaseController
    {
        private readonly IBaoHanhService _svc;
        public BaoHanhController(IBaoHanhService svc) { _svc = svc; }

        /// <summary>Tra cứu phiếu bảo hành bằng mã — công khai (khách nhập mã trên phiếu giấy).</summary>
        [HttpGet("tra-cuu/{maBaoHanh}")]
        public async Task<IActionResult> TraCuu(string maBaoHanh)
        {
            try { return Ok(await _svc.TraCuuAsync(maBaoHanh)); }
            catch (NghiepVuException ex) { return NotFound(new { message = ex.Message }); }
        }

        /// <summary>Phiếu bảo hành của tôi — cần đăng nhập.</summary>
        [HttpGet("cua-toi")]
        [Authorize]
        public async Task<IActionResult> CuaToi() => Ok(await _svc.LayCuaToiAsync(LayUserId()));

        /// <summary>Danh sách tất cả phiếu — nhân viên kho/admin, lọc theo trạng thái.</summary>
        [HttpGet]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> LayTatCa([FromQuery] TrangThaiBaoHanh? trangThai)
            => Ok(await _svc.LayTatCaAsync(trangThai));

        /// <summary>Tạo phiếu bảo hành (nhận máy lỗi) — nhân viên kho/admin.</summary>
        [HttpPost]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> Tao([FromBody] TaoBaoHanhRequest req)
        {
            try { return Ok(await _svc.TaoAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Cập nhật tiến trình sửa chữa — nhân viên kho/admin.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatBaoHanhRequest req)
        {
            try { return Ok(await _svc.CapNhatAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    
        /// <summary>Khách tự gửi yêu cầu bảo hành từ máy đã mua.</summary>
        [HttpPost("yeu-cau")]
        [Authorize]
        public async Task<IActionResult> KhachYeuCau([FromBody] YeuCauBaoHanhRequest req)
        {
            try { return Ok(await _svc.KhachYeuCauAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Kiểm tra tình trạng bảo hành 1 máy (đếm ngược, còn hạn, số lần) — cho màn "Bảo hành của bạn".</summary>
        [HttpGet("tinh-trang/{itemId}")]
        [Authorize]
        public async Task<IActionResult> TinhTrang(int itemId)
        {
            try { return Ok(await _svc.KiemTraTinhTrangAsync(LayUserId(), itemId)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Danh sách tất cả máy đã bán ra & tình trạng bảo hành — cho Tab Thiết bị còn bảo hành.</summary>
        [HttpGet("danh-sach-may")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> LayDanhSachMayDaBan()
            => Ok(await _svc.LayDanhSachMayDaBanAsync());

        /// <summary>Ngừng / Hủy bảo hành 1 máy (Do lỗi người dùng: vặn ốc, tháo tem, rơi nước) — Admin.</summary>
        [HttpPost("ngung-bao-hanh")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> NgungBaoHanh([FromBody] NgungBaoHanhRequest req)
        {
            try
            {
                await _svc.NgungBaoHanhAsync(LayUserId(), req);
                return Ok(new { message = "Đã ngừng bảo hành thiết bị này thành công." });
            }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
