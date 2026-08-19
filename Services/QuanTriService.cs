using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    // Gộp Quản lý người dùng/nhân viên + Thống kê (Dashboard) — đều là nghiệp vụ quản trị Admin.
    public interface IQuanTriService
    {
        Task<List<NguoiDungAdminResponse>> LayDanhSachNguoiDungAsync(VaiTro? vaiTro, string? tuKhoa);
        Task<NguoiDungAdminResponse> DoiVaiTroAsync(int adminId, int userId, DoiVaiTroRequest req);
        Task<NguoiDungAdminResponse> KhoaTaiKhoanAsync(int adminId, int userId, KhoaTaiKhoanRequest req);
        Task<ThongKeTongQuanResponse> ThongKeTongQuanAsync();
    }

    public class QuanTriService : IQuanTriService
    {
        private readonly AppDbContext _db;
        public QuanTriService(AppDbContext db) { _db = db; }

        // ===== NGƯỜI DÙNG / NHÂN VIÊN =====
        public async Task<List<NguoiDungAdminResponse>> LayDanhSachNguoiDungAsync(VaiTro? vaiTro, string? tuKhoa)
        {
            var query = _db.NguoiDungs.AsQueryable();
            if (vaiTro.HasValue) query = query.Where(x => x.VaiTro == vaiTro.Value);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.SoDienThoai.Contains(tuKhoa) || (x.HoTen != null && x.HoTen.Contains(tuKhoa)));

            var list = await query.OrderByDescending(x => x.NgayTao).Take(500).ToListAsync();
            return list.Select(ChuyenSangResponse).ToList();
        }

        public async Task<NguoiDungAdminResponse> DoiVaiTroAsync(int adminId, int userId, DoiVaiTroRequest req)
        {
            var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (u == null) throw new NghiepVuException("Không tìm thấy người dùng.");

            // ===== SIẾT BẢO MẬT VAI TRÒ =====
            // (1) KHÔNG ai đổi được vai trò của một Admin — kể cả admin khác. Muốn hạ 1 admin
            //     thì làm thủ công qua DB (chủ shop quyết định), tránh admin xấu hạ bệ admin khác.
            if (u.VaiTro == VaiTro.Admin)
                throw new NghiepVuException("Không thể thay đổi vai trò của một tài khoản Admin qua giao diện.");

            // (2) KHÔNG nâng thẳng ai lên Admin qua giao diện — Admin là quyền tối cao, chỉ tạo qua DB.
            if (req.VaiTroMoi == VaiTro.Admin)
                throw new NghiepVuException("Không thể nâng lên Admin qua giao diện. Quyền Admin chỉ được cấp thủ công.");

            var vaiTroCu = u.VaiTro;
            u.VaiTro = req.VaiTroMoi;
            u.RefreshToken = null; // buộc user đó đăng nhập lại để token mang vai trò mới
            NhatKyHelper.Ghi(_db, adminId, "NGUOIDUNG", userId, "DOI_VAI_TRO", vaiTroCu.ToString(), req.VaiTroMoi.ToString());
            await _db.SaveChangesAsync();
            return ChuyenSangResponse(u);
        }

        public async Task<NguoiDungAdminResponse> KhoaTaiKhoanAsync(int adminId, int userId, KhoaTaiKhoanRequest req)
        {
            var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (u == null) throw new NghiepVuException("Không tìm thấy người dùng.");
            if (userId == adminId) throw new NghiepVuException("Bạn không thể tự khóa tài khoản của mình.");

            u.DangHoatDong = req.DangHoatDong;
            if (!req.DangHoatDong) u.RefreshToken = null; // khóa thì hủy luôn phiên đăng nhập hiện tại
            NhatKyHelper.Ghi(_db, adminId, "NGUOIDUNG", userId, req.DangHoatDong ? "MO_KHOA" : "KHOA", null, null);
            await _db.SaveChangesAsync();
            return ChuyenSangResponse(u);
        }

        // ===== THỐNG KÊ / DASHBOARD =====
        public async Task<ThongKeTongQuanResponse> ThongKeTongQuanAsync()
        {
            var now = DateTime.UtcNow;
            var dauThang = new DateTime(now.Year, now.Month, 1);

            var kq = new ThongKeTongQuanResponse();

            // Đơn đã hoàn tất hoặc đã giao — dùng để tính doanh thu (chỉ tiền thực thu).
            var donHoanTat = _db.DonHangs.Where(x =>
                x.TrangThaiDonHang == TrangThaiDonHang.DaGiao ||
                x.TrangThaiDonHang == TrangThaiDonHang.HoanTat);

            kq.DoanhThuTong = await donHoanTat.SumAsync(x => (decimal?)x.TongThanhToan) ?? 0;
            kq.DoanhThuThang = await donHoanTat.Where(x => (x.NgayHoanTat ?? x.NgayGiao ?? x.NgayTaoDon) >= dauThang).SumAsync(x => (decimal?)x.TongThanhToan) ?? 0;

            kq.SoDonThang = await _db.DonHangs.CountAsync(x => x.NgayTaoDon >= dauThang);
            kq.SoDonChoXuLy = await _db.DonHangs.CountAsync(x =>
                x.TrangThaiDonHang == TrangThaiDonHang.DaXacNhan ||
                x.TrangThaiDonHang == TrangThaiDonHang.DangChuanBi ||
                x.TrangThaiDonHang == TrangThaiDonHang.DangGiao);

            kq.SoSanPhamDangBan = await _db.SanPhamItems.CountAsync(x => x.TrangThai == TrangThaiSanPham.DangBan);
            kq.SoSanPhamChoKiemTra = await _db.SanPhamItems.CountAsync(x => x.TrangThai == TrangThaiSanPham.ChoKiemTra);
            kq.SoKhachHang = await _db.NguoiDungs.CountAsync(x => x.VaiTro == VaiTro.Khach);
            kq.SoNhanVien = await _db.NguoiDungs.CountAsync(x => x.VaiTro != VaiTro.Khach);
            kq.SoBaoHanhChoXuLy = await _db.BaoHanhs.CountAsync(x => x.TrangThai < TrangThaiBaoHanh.HoanTat);
            kq.SoTraHangChoXuLy = await _db.TraHangs.CountAsync(x => 
                x.TrangThai == TrangThaiTraHang.Requested || 
                x.TrangThai == TrangThaiTraHang.Returning || 
                x.TrangThai == TrangThaiTraHang.Inspecting);

            // Doanh thu 6 tháng gần nhất (chạy từ i = 0 đến 5 để tháng hiện tại ở index 0)
            for (int i = 0; i < 6; i++)
            {
                var mocDau = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
                var mocCuoi = mocDau.AddMonths(1);
                var donTrongThang = donHoanTat.Where(x => (x.NgayHoanTat ?? x.NgayGiao ?? x.NgayTaoDon) >= mocDau && (x.NgayHoanTat ?? x.NgayGiao ?? x.NgayTaoDon) < mocCuoi);
                kq.DoanhThu6Thang.Add(new DoanhThuThangItem
                {
                    Thang = mocDau.ToString("MM/yyyy"),
                    DoanhThu = await donTrongThang.SumAsync(x => (decimal?)x.TongThanhToan) ?? 0,
                    SoDon = await donTrongThang.CountAsync()
                });
            }

            // Top 5 model bán chạy (theo số máy đã bán trong đơn hoàn tất hoặc đã giao)
            kq.TopBanChay = await _db.ChiTietDonHangs
                .Where(x => x.DonHang.TrangThaiDonHang == TrangThaiDonHang.DaGiao || x.DonHang.TrangThaiDonHang == TrangThaiDonHang.HoanTat)
                .GroupBy(x => x.SanPhamItem.ModelSanPham.TenModel)
                .Select(g => new TopModelItem
                {
                    TenModel = g.Key,
                    SoLuongBan = g.Count(),
                    DoanhThu = g.Sum(x => x.GiaThanhToanThucTe)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToListAsync();

            // Phân bố đơn theo trạng thái
            kq.PhanBoTrangThaiDon = await _db.DonHangs
                .GroupBy(x => x.TrangThaiDonHang)
                .Select(g => new TrangThaiDonItem { TrangThai = g.Key, SoLuong = g.Count() })
                .ToListAsync();

            return kq;
        }

        // ===== private =====
        private static NguoiDungAdminResponse ChuyenSangResponse(Entities.NguoiDung x) => new()
        {
            UserID = x.UserID, HoTen = x.HoTen, SoDienThoai = x.SoDienThoai, Email = x.Email,
            VaiTro = x.VaiTro, HangThanhVien = x.HangThanhVien, TongChiTieu = x.TongChiTieu,
            DiemTichLuy = x.DiemTichLuy, DangHoatDong = x.DangHoatDong, NgayTao = x.NgayTao
        };
    }
}
