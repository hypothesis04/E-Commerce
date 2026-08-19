using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;

namespace ShopDoCongNgheCu.Api.Services
{
    // Gộp nghiệp vụ Địa chỉ + Hồ sơ — đều thao tác trên dữ liệu cá nhân của 1 user.
    public interface ITaiKhoanService
    {
        // Địa chỉ
        Task<List<DiaChiResponse>> LayDanhSachDiaChiAsync(int userId);
        Task<DiaChiResponse> ThemDiaChiAsync(int userId, TaoDiaChiRequest req);
        Task<DiaChiResponse> SuaDiaChiAsync(int userId, int diaChiId, CapNhatDiaChiRequest req);
        Task XoaDiaChiAsync(int userId, int diaChiId);
        // Hồ sơ
        Task<HoSoResponse> LayHoSoAsync(int userId);
        Task<HoSoResponse> CapNhatHoSoAsync(int userId, CapNhatHoSoRequest req);
        Task DoiMatKhauAsync(int userId, DoiMatKhauRequest req);
    }

    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly AppDbContext _db;
        public TaiKhoanService(AppDbContext db) { _db = db; }

        // ===== ĐỊA CHỈ =====
        public async Task<List<DiaChiResponse>> LayDanhSachDiaChiAsync(int userId)
        {
            var list = await _db.DiaChis.Where(x => x.UserID == userId)
                .OrderByDescending(x => x.LaMacDinh).ToListAsync(); // địa chỉ mặc định lên đầu
            return list.Select(ChuyenDiaChiSangResponse).ToList();
        }

        public async Task<DiaChiResponse> ThemDiaChiAsync(int userId, TaoDiaChiRequest req)
        {
            // Địa chỉ ĐẦU TIÊN của user tự động là mặc định (dù không tick), để luôn có 1 địa chỉ mặc định.
            bool laDiaChiDauTien = !await _db.DiaChis.AnyAsync(x => x.UserID == userId);
            bool laMacDinh = req.LaMacDinh || laDiaChiDauTien;

            if (laMacDinh) await BoMacDinhCacDiaChiKhacAsync(userId); // chỉ 1 địa chỉ được mặc định

            var diaChi = new DiaChi
            {
                UserID = userId, HoTenNguoiNhan = req.HoTenNguoiNhan, SdtNguoiNhan = req.SdtNguoiNhan,
                DiaChiChiTiet = req.DiaChiChiTiet, Quan = req.Quan, Tinh = req.Tinh, LaMacDinh = laMacDinh
            };
            _db.DiaChis.Add(diaChi);
            await _db.SaveChangesAsync();
            return ChuyenDiaChiSangResponse(diaChi);
        }

        public async Task<DiaChiResponse> SuaDiaChiAsync(int userId, int diaChiId, CapNhatDiaChiRequest req)
        {
            // WHERE kèm userId — chống IDOR (không sửa được địa chỉ người khác).
            var diaChi = await _db.DiaChis.FirstOrDefaultAsync(x => x.DiaChiID == diaChiId && x.UserID == userId);
            if (diaChi == null) throw new NghiepVuException("Không tìm thấy địa chỉ của bạn.");

            if (req.HoTenNguoiNhan != null) diaChi.HoTenNguoiNhan = req.HoTenNguoiNhan;
            if (req.SdtNguoiNhan != null) diaChi.SdtNguoiNhan = req.SdtNguoiNhan;
            if (req.DiaChiChiTiet != null) diaChi.DiaChiChiTiet = req.DiaChiChiTiet;
            if (req.Quan != null) diaChi.Quan = req.Quan;
            if (req.Tinh != null) diaChi.Tinh = req.Tinh;

            if (req.LaMacDinh == true)
            {
                await BoMacDinhCacDiaChiKhacAsync(userId);
                diaChi.LaMacDinh = true;
            }
            await _db.SaveChangesAsync();
            return ChuyenDiaChiSangResponse(diaChi);
        }

        public async Task XoaDiaChiAsync(int userId, int diaChiId)
        {
            var diaChi = await _db.DiaChis.FirstOrDefaultAsync(x => x.DiaChiID == diaChiId && x.UserID == userId);
            if (diaChi == null) throw new NghiepVuException("Không tìm thấy địa chỉ của bạn.");

            // Chặn xóa địa chỉ đang gắn với đơn hàng — dữ liệu đơn cũ vẫn cần tham chiếu (DeleteBehavior.Restrict).
            bool dangDungTrongDon = await _db.DonHangs.AnyAsync(x => x.DiaChiID == diaChiId);
            if (dangDungTrongDon) throw new NghiepVuException("Địa chỉ này đã gắn với đơn hàng, không thể xóa.");

            bool laMacDinh = diaChi.LaMacDinh;
            _db.DiaChis.Remove(diaChi);
            await _db.SaveChangesAsync();

            // Nếu vừa xóa địa chỉ mặc định mà vẫn còn địa chỉ khác — tự đặt cái mới nhất làm mặc định.
            if (laMacDinh)
            {
                var conLai = await _db.DiaChis.Where(x => x.UserID == userId).OrderByDescending(x => x.DiaChiID).FirstOrDefaultAsync();
                if (conLai != null) { conLai.LaMacDinh = true; await _db.SaveChangesAsync(); }
            }
        }

        // ===== HỒ SƠ =====
        public async Task<HoSoResponse> LayHoSoAsync(int userId)
        {
            var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (u == null) throw new NghiepVuException("Không tìm thấy tài khoản.");
            return new HoSoResponse
            {
                UserID = u.UserID, HoTen = u.HoTen, SoDienThoai = u.SoDienThoai, Email = u.Email,
                NgaySinh = u.NgaySinh, VaiTro = u.VaiTro, HangThanhVien = u.HangThanhVien,
                TongChiTieu = u.TongChiTieu, DiemTichLuy = u.DiemTichLuy,
                MaGioiThieu = u.MaGioiThieu, NgayTao = u.NgayTao
            };
        }

        public async Task<HoSoResponse> CapNhatHoSoAsync(int userId, CapNhatHoSoRequest req)
        {
            var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (u == null) throw new NghiepVuException("Không tìm thấy tài khoản.");

            // Email nếu có nhập phải là duy nhất (cột có Unique Index).
            if (!string.IsNullOrWhiteSpace(req.Email) && req.Email != u.Email)
            {
                bool trungEmail = await _db.NguoiDungs.AnyAsync(x => x.Email == req.Email && x.UserID != userId);
                if (trungEmail) throw new NghiepVuException("Email này đã được tài khoản khác sử dụng.");
                u.Email = req.Email;
            }
            if (req.HoTen != null) u.HoTen = req.HoTen;
            if (req.NgaySinh.HasValue) u.NgaySinh = req.NgaySinh;
            await _db.SaveChangesAsync();
            return await LayHoSoAsync(userId);
        }

        public async Task DoiMatKhauAsync(int userId, DoiMatKhauRequest req)
        {
            var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (u == null) throw new NghiepVuException("Không tìm thấy tài khoản.");
            if (!BCrypt.Net.BCrypt.Verify(req.MatKhauCu, u.MatKhauHash))
                throw new NghiepVuException("Mật khẩu cũ không đúng.");
            u.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.MatKhauMoi);
            u.RefreshToken = null; // buộc đăng nhập lại trên các thiết bị khác sau khi đổi mật khẩu
            await _db.SaveChangesAsync();
        }

        // ===== private =====
        private async Task BoMacDinhCacDiaChiKhacAsync(int userId)
        {
            var cacMacDinh = await _db.DiaChis.Where(x => x.UserID == userId && x.LaMacDinh).ToListAsync();
            cacMacDinh.ForEach(x => x.LaMacDinh = false);
        }

        private static DiaChiResponse ChuyenDiaChiSangResponse(DiaChi x) => new()
        {
            DiaChiID = x.DiaChiID, HoTenNguoiNhan = x.HoTenNguoiNhan, SdtNguoiNhan = x.SdtNguoiNhan,
            DiaChiChiTiet = x.DiaChiChiTiet, Quan = x.Quan, Tinh = x.Tinh, LaMacDinh = x.LaMacDinh
        };
    }
}
