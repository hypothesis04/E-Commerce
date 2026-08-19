using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/model-san-pham")]
    public class ModelSanPhamController : ControllerBase
    {
        private readonly IModelSanPhamService _modelService;

        public ModelSanPhamController(IModelSanPhamService modelService)
        {
            _modelService = modelService;
        }

        /// <summary>
        /// Xem danh sách model — công khai. Có thể lọc theo danh mục qua query string,
        /// VD: GET /api/model-san-pham?danhMucId=3
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ModelSanPhamResponse>>> LayTatCa([FromQuery] int? danhMucId)
        {
            return Ok(await _modelService.LayTatCaAsync(danhMucId));
        }

        /// <summary>Xem chi tiết 1 model — công khai.</summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ModelSanPhamResponse>> LayTheoId(int id)
        {
            try
            {
                return Ok(await _modelService.LayTheoIdAsync(id));
            }
            catch (NghiepVuException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>Tạo model mới — CHỈ Admin.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ModelSanPhamResponse>> Tao([FromBody] TaoModelRequest request)
        {
            try
            {
                var ketQua = await _modelService.TaoAsync(request);
                return CreatedAtAction(nameof(LayTheoId), new { id = ketQua.ModelID }, ketQua);
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Sửa model — CHỈ Admin.</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ModelSanPhamResponse>> CapNhat(int id, [FromBody] CapNhatModelRequest request)
        {
            try
            {
                return Ok(await _modelService.CapNhatAsync(id, request));
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Xóa model — CHỈ Admin.</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(int id)
        {
            try
            {
                await _modelService.XoaAsync(id);
                return NoContent();
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
