using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Enums;
using ShopDoCongNgheCu.Api.Services;

namespace ShopDoCongNgheCu.Api.Controllers
{
    // Toàn bộ API quản trị — CHỈ Admin. Quản lý người dùng/nhân viên + thống kê Dashboard.
    [ApiController]
    [Route("api/quan-tri")]
    [Authorize(Roles = "Admin")]
    public class QuanTriController : ApiBaseController
    {
        private readonly IQuanTriService _svc;
        public QuanTriController(IQuanTriService svc) { _svc = svc; }

        // ===== NGƯỜI DÙNG / NHÂN VIÊN =====
        /// <summary>Danh sách người dùng — lọc theo vai trò + tìm theo SĐT/tên.</summary>
        [HttpGet("nguoi-dung")]
        public async Task<IActionResult> LayDanhSach([FromQuery] VaiTro? vaiTro, [FromQuery] string? tuKhoa)
            => Ok(await _svc.LayDanhSachNguoiDungAsync(vaiTro, tuKhoa));

        /// <summary>Đổi vai trò 1 user (nâng khách thành nhân viên, hoặc ngược lại).</summary>
        [HttpPut("nguoi-dung/{userId}/vai-tro")]
        public async Task<IActionResult> DoiVaiTro(int userId, [FromBody] DoiVaiTroRequest req)
        {
            try { return Ok(await _svc.DoiVaiTroAsync(LayUserId(), userId, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Khóa / mở tài khoản.</summary>
        [HttpPut("nguoi-dung/{userId}/khoa")]
        public async Task<IActionResult> KhoaTaiKhoan(int userId, [FromBody] KhoaTaiKhoanRequest req)
        {
            try { return Ok(await _svc.KhoaTaiKhoanAsync(LayUserId(), userId, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== THỐNG KÊ / DASHBOARD =====
        /// <summary>Số liệu tổng quan cho Dashboard (doanh thu, đơn, sản phẩm, top bán chạy...).</summary>
        [HttpGet("thong-ke")]
        public async Task<IActionResult> ThongKe() => Ok(await _svc.ThongKeTongQuanAsync());
    }
}
