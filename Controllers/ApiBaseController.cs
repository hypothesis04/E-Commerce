using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ShopDoCongNgheCu.Api.Controllers
{
    /// <summary>
    /// Controller cơ sở — chứa helper đọc thông tin từ JWT, để các controller con khỏi lặp code.
    /// Kế thừa class này thay vì ControllerBase để có sẵn LayUserId()/LaNhanVien().
    /// </summary>
    public abstract class ApiBaseController : ControllerBase
    {
        /// <summary>Lấy UserID từ token đã đăng nhập. Ném lỗi nếu chưa đăng nhập (dùng cho endpoint [Authorize]).</summary>
        protected int LayUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(raw, out int id)) return id;
            throw new UnauthorizedAccessException("Không đọc được thông tin đăng nhập.");
        }

        /// <summary>UserID nếu đã đăng nhập, null nếu là khách vãng lai — dùng cho endpoint cho phép cả 2.</summary>
        protected int? LayUserIdHoacNull()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out int id) ? id : null;
        }

        /// <summary>true nếu người gọi là nhân viên bán/kho hoặc admin (không phải khách).</summary>
        protected bool LaNhanVien()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            return role is "NhanVienBanHang" or "NhanVienKho" or "Admin";
        }
    }
}
