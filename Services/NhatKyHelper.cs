using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.Entities;

namespace ShopDoCongNgheCu.Api.Services
{
    /// <summary>
    /// Helper ghi NHATKYHANHDONG (audit log) — dùng chung mọi Service.
    /// Chỉ Add vào context, KHÔNG tự SaveChanges — để Service gọi quản lý transaction chung,
    /// tránh ghi log thành công nhưng nghiệp vụ chính lại rollback (log sai lệch thực tế).
    /// </summary>
    public static class NhatKyHelper
    {
        public static void Ghi(AppDbContext db, int? userId, string bang, int? recordId, string hanhDong, string? cu, string? moi)
        {
            db.NhatKyHanhDongs.Add(new NhatKyHanhDong
            {
                UserID = userId, BangThayDoi = bang, RecordID = recordId,
                HanhDong = hanhDong, GiaTriCu = cu, GiaTriMoi = moi, ThoiGian = DateTime.UtcNow
            });
        }
    }
}
