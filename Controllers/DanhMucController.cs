using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/danh-muc")]
    public class DanhMucController : ControllerBase
    {
        private readonly IDanhMucService _danhMucService;

        public DanhMucController(IDanhMucService danhMucService)
        {
            _danhMucService = danhMucService;
        }

        /// <summary>Xem tất cả danh mục — công khai, ai cũng gọi được (hiển thị menu Frontend).</summary>
        [HttpGet]
        public async Task<ActionResult<List<DanhMucResponse>>> LayTatCa()
        {
            return Ok(await _danhMucService.LayTatCaAsync());
        }

        /// <summary>Xem chi tiết 1 danh mục — công khai.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DanhMucResponse>> LayTheoId(int id)
        {
            try
            {
                return Ok(await _danhMucService.LayTheoIdAsync(id));
            }
            catch (NghiepVuException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>Tạo danh mục mới — CHỈ Admin. [Authorize(Roles = "Admin")] tự chặn nếu không đúng vai trò.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DanhMucResponse>> Tao([FromBody] TaoDanhMucRequest request)
        {
            try
            {
                var ketQua = await _danhMucService.TaoAsync(request);
                // 201 Created + đường dẫn tới tài nguyên vừa tạo — đúng chuẩn REST hơn 200 OK thường.
                return CreatedAtAction(nameof(LayTheoId), new { id = ketQua.DanhMucID }, ketQua);
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Sửa danh mục — CHỈ Admin.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DanhMucResponse>> CapNhat(int id, [FromBody] CapNhatDanhMucRequest request)
        {
            try
            {
                return Ok(await _danhMucService.CapNhatAsync(id, request));
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Xóa danh mục — CHỈ Admin.</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            try
            {
                await _danhMucService.XoaAsync(id);
                return NoContent(); // 204 — xóa thành công, không có gì để trả về thêm
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
