using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/san-pham")]
    public class SanPhamController : ApiBaseController
    {
        private readonly ISanPhamService _svc;
        public SanPhamController(ISanPhamService svc) { _svc = svc; }

        /// <summary>Tìm kiếm/lọc sản phẩm — công khai. Nhân viên thấy thêm hàng trong kho.</summary>
        [HttpGet]
        public async Task<IActionResult> TimKiem([FromQuery] TimKiemSanPhamRequest req)
            => Ok(await _svc.TimKiemAsync(req, LaNhanVien()));

        /// <summary>Chi tiết 1 sản phẩm — công khai (khách xem sẽ tăng lượt xem).</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            try { return Ok(await _svc.LayChiTietAsync(id, LayUserIdHoacNull(), LaNhanVien())); }
            catch (NghiepVuException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpGet("{id}/thong-tin-ban")]
        [Authorize(Roles = "Admin,NhanVienBanHang,NhanVienKho")]
        public async Task<IActionResult> ThongTinBan(int id)
        {
            try { return Ok(await _svc.LayThongTinBanAsync(id)); }
            catch (NghiepVuException ex) { return NotFound(new { message = ex.Message }); }
        }

        /// <summary>Nhập máy mới về kho — nhân viên kho/admin.</summary>
        [HttpPost("nhap-kho")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> NhapKho([FromBody] NhapKhoRequest req)
        {
            try { return Ok(await _svc.NhapKhoAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Xác nhận checklist (iCloud, pin, ngoại hình) → đăng bán — nhân viên kho/admin.</summary>
        [HttpPost("{id}/xac-nhan-kiem-tra")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> XacNhanKiemTra(int id, [FromBody] XacNhanKiemTraRequest req)
        {
            try { return Ok(await _svc.XacNhanKiemTraAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Đổi giá bán (lưu lịch sử giá) — nhân viên bán/kho/admin.</summary>
        [HttpPost("{id}/doi-gia")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> DoiGia(int id, [FromBody] DoiGiaRequest req)
        {
            try { return Ok(await _svc.DoiGiaAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Sửa mô tả/vị trí kho/tag — nhân viên.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatSanPhamRequest req)
        {
            try { return Ok(await _svc.CapNhatAsync(id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Thêm ảnh cho sản phẩm — nhân viên.</summary>
        [HttpPost("{id}/anh")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> ThemAnh(int id, [FromBody] ThemAnhRequest req)
        {
            try { await _svc.ThemAnhAsync(id, req); return Ok(new { message = "Đã thêm ảnh." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Xóa 1 ảnh — nhân viên.</summary>
        [HttpDelete("anh/{hinhAnhId}")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> XoaAnh(int hinhAnhId)
        {
            try { await _svc.XoaAnhAsync(hinhAnhId); return NoContent(); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Đặt 1 ảnh làm ảnh chính — nhân viên.</summary>
        [HttpPut("anh/{hinhAnhId}/chinh")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> DatAnhChinh(int hinhAnhId)
        {
            try { await _svc.DatAnhChinhAsync(hinhAnhId); return Ok(new { message = "Đã đặt làm ảnh chính." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
        /// <summary>Đổi trạng thái thủ công (Đang bán ↔ Lỗi kho).</summary>
        [HttpPut("{id}/trang-thai")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> DoiTrangThai(int id, [FromBody] DoiTrangThaiSanPhamRequest req)
        {
            try { return Ok(await _svc.DoiTrangThaiThuCongAsync(LayUserId(), id, req.TrangThaiMoi)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Ẩn / hiện sản phẩm (ngừng bán chủ động). body: { biAn: true/false }</summary>
        [HttpPut("{id}/an")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> DoiAn(int id, [FromBody] DoiAnRequest req)
        {
            try { return Ok(await _svc.DoiAnAsync(LayUserId(), id, req.BiAn)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Xóa mềm sản phẩm.</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> XoaMem(int id)
        {
            try { await _svc.XoaMemAsync(LayUserId(), id); return Ok(new { message = "Đã xóa (mềm)." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Khôi phục sản phẩm đã xóa mềm.</summary>
        [HttpPost("{id}/khoi-phuc")]
        [Authorize(Roles = "NhanVienKho,Admin")]
        public async Task<IActionResult> KhoiPhuc(int id)
        {
            try { await _svc.KhoiPhucAsync(LayUserId(), id); return Ok(new { message = "Đã khôi phục." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
