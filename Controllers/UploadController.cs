using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    // Controller upload ảnh RIÊNG — tách khỏi SanPhamController để không phải sửa file đang chạy tốt.
    // Luồng dùng: (1) nhân viên upload file ở đây, nhận về url; (2) gọi API thêm ảnh sản phẩm cũ
    // (POST /api/san-pham/{id}/anh) với url vừa nhận. Tách 2 bước giúp upload dùng lại được cho
    // mọi chỗ cần ảnh (avatar, ảnh CCCD thu mua...) sau này, không chỉ riêng sản phẩm.
    [ApiController]
    [Route("api/upload")]
    [Authorize]
    public class UploadController : ApiBaseController
    {
        private readonly IFileUploadService _svc;
        public UploadController(IFileUploadService svc) { _svc = svc; }

        /// <summary>Upload 1 ảnh, trả về { url }. Dùng multipart/form-data, field tên "file".</summary>
        [HttpPost("anh")]
        public async Task<IActionResult> UploadAnh(IFormFile file, [FromQuery] string thuMuc = "chung")
        {
            try
            {
                // Chỉ định thư mục phân loại: san-pham, avatar, bao-hanh, tra-hang
                string url = await _svc.LuuAnhAsync(file, thuMuc);
                return Ok(new { url });
            }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
