using System.Net;
using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    public interface IDanhGiaService
    {
        Task<DanhGiaResponse> TaoAsync(int userId, TaoDanhGiaRequest req);
        Task<List<DanhGiaResponse>> LayTheoModelAsync(int modelId);   // trang đánh giá theo dòng máy
        Task<List<DanhGiaResponse>> LayCuaToiAsync(int userId);
        Task<DanhGiaResponse> PhanHoiAsync(int danhGiaId, PhanHoiDanhGiaRequest req);
        Task<List<MayDaBanResponse>> LayMayDaBanAsync(int soLuong); // trang "Đã bán"
        Task<List<DanhGiaResponse>> LayTatCaAsync();
        Task XoaAsync(int nhanVienId, int danhGiaId, string lyDo);
    }

    public class DanhGiaService : IDanhGiaService
    {
        private readonly AppDbContext _db;
        public DanhGiaService(AppDbContext db) { _db = db; }

        public async Task<DanhGiaResponse> TaoAsync(int userId, TaoDanhGiaRequest req)
        {
            // 1) Chi tiết đơn phải CÓ THẬT và thuộc về chính user này (chống review hộ/ảo).
            var chiTiet = await _db.ChiTietDonHangs
                .Include(x => x.DonHang)
                .Include(x => x.SanPhamItem)
                .FirstOrDefaultAsync(x => x.ChiTietID == req.ChiTietDonHangID);
            if (chiTiet == null) throw new NghiepVuException("Không tìm thấy sản phẩm đã mua.");
            if (chiTiet.DonHang.UserID != userId) throw new NghiepVuException("Bạn chỉ đánh giá được sản phẩm mình đã mua."); // IDOR

            // 2) Đơn phải đã giao/hoàn tất mới cho đánh giá (mua xong mới đánh giá được).
            if (chiTiet.DonHang.TrangThaiDonHang != TrangThaiDonHang.DaGiao &&
                chiTiet.DonHang.TrangThaiDonHang != TrangThaiDonHang.HoanTat)
                throw new NghiepVuException("Chỉ đánh giá được sau khi đã nhận hàng.");

            // 3) Mỗi lượt mua 1 đánh giá duy nhất. Nếu đã đánh giá rồi -> CHO PHÉP SỬA/CẬP NHẬT
            var danhGiaCu = await _db.DanhGias.FirstOrDefaultAsync(x => x.ChiTietDonHangID == req.ChiTietDonHangID);
            if (danhGiaCu != null)
            {
                danhGiaCu.SoSao = req.SoSao;
                danhGiaCu.NoiDung = req.NoiDung;
                danhGiaCu.UrlMedia = req.UrlMedia;
                danhGiaCu.TagPhanLoai = req.TagPhanLoai;
                danhGiaCu.NgayDanhGia = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                await CapNhatRatingModelAsync(chiTiet.SanPhamItem.ModelID);
                return await LayResponseAsync(danhGiaCu.DanhGiaID);
            }

            var danhGia = new DanhGia
            {
                ChiTietDonHangID = req.ChiTietDonHangID,
                ItemID = chiTiet.ItemID,
                UserID = userId,
                SoSao = req.SoSao,
                NoiDung = req.NoiDung, // lưu text thô — React tự escape khi render nên vẫn an toàn XSS
                UrlMedia = req.UrlMedia,
                TagPhanLoai = req.TagPhanLoai,
                TrangThai = TrangThaiDanhGia.HienThi // hiện luôn
            };
            _db.DanhGias.Add(danhGia);
            await _db.SaveChangesAsync();

            await CapNhatRatingModelAsync(chiTiet.SanPhamItem.ModelID);
            return await LayResponseAsync(danhGia.DanhGiaID);
        }

        public async Task<List<DanhGiaResponse>> LayTheoModelAsync(int modelId)
        {
            // Đánh giá theo DÒNG MÁY: gom mọi máy (item) cùng model — vì đồ cũ mỗi máy bán 1 lần,
            // nếu chỉ xem theo 1 item thì hầu như chỉ có đúng 1 review, gom theo model mới đủ nhiều.
            var list = await _db.DanhGias
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.NguoiDung)
                .Where(x => x.SanPhamItem.ModelID == modelId && x.TrangThai == TrangThaiDanhGia.HienThi)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToListAsync();
            return list.Select(ChuyenSangResponse).ToList();
        }

        public async Task<List<DanhGiaResponse>> LayCuaToiAsync(int userId)
        {
            var list = await _db.DanhGias
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.NguoiDung)
                .Where(x => x.UserID == userId)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToListAsync();
            return list.Select(ChuyenSangResponse).ToList();
        }

        public async Task<DanhGiaResponse> PhanHoiAsync(int danhGiaId, PhanHoiDanhGiaRequest req)
        {
            var dg = await _db.DanhGias.FirstOrDefaultAsync(x => x.DanhGiaID == danhGiaId);
            if (dg == null) throw new NghiepVuException("Không tìm thấy đánh giá.");
            dg.PhanHoiShop = req.PhanHoi;
            dg.NgayPhanHoi = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return await LayResponseAsync(danhGiaId);
        }

        // ----- private -----
        // Tính lại sao trung bình + số lượng đánh giá cho cả DÒNG MÁY, lưu vào ModelSanPham
        // để trang danh sách/chi tiết hiển thị nhanh, khỏi tính lại mỗi lần tải.
        private async Task CapNhatRatingModelAsync(int modelId)
        {
            var itemIds = await _db.SanPhamItems.Where(x => x.ModelID == modelId).Select(x => x.ItemID).ToListAsync();
            var dsSao = await _db.DanhGias
                .Where(x => itemIds.Contains(x.ItemID) && x.TrangThai == TrangThaiDanhGia.HienThi)
                .Select(x => (int)x.SoSao).ToListAsync();

            var model = await _db.ModelSanPhams.FirstAsync(x => x.ModelID == modelId);
            model.SoLuongDanhGia = dsSao.Count;
            model.TongSoSao = dsSao.Count == 0 ? null : Math.Round((decimal)dsSao.Average(), 1);
            await _db.SaveChangesAsync();
        }

        private async Task<DanhGiaResponse> LayResponseAsync(int id)
        {
            var dg = await _db.DanhGias
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.NguoiDung)
                .FirstAsync(x => x.DanhGiaID == id);
            return ChuyenSangResponse(dg);
        }

        // Danh sách máy ĐÃ BÁN mới nhất + đánh giá (nếu có). Công khai, ai cũng xem được.
        public async Task<List<MayDaBanResponse>> LayMayDaBanAsync(int soLuong)
        {
            var mays = await _db.SanPhamItems
                .Include(x => x.ModelSanPham)
                .Include(x => x.HinhAnhList)
                .Where(x => x.TrangThai == TrangThaiSanPham.DaBan && !x.DaXoa)
                .OrderByDescending(x => x.NgayBanCuoi)
                .Take(soLuong)
                .ToListAsync();

            var itemIds = mays.Select(x => x.ItemID).ToList();

            // Đánh giá đã hiển thị của các máy đó (kèm người dùng để che tên).
            var danhGias = await _db.DanhGias
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(s => s.ModelSanPham)
                .Where(x => itemIds.Contains(x.ItemID) && x.TrangThai == TrangThaiDanhGia.HienThi)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToListAsync();

            return mays.Select(m =>
            {
                var dg = danhGias.FirstOrDefault(d => d.ItemID == m.ItemID);
                return new MayDaBanResponse
                {
                    ItemID = m.ItemID,
                    TenModel = m.ModelSanPham.TenModel,
                    Hang = m.ModelSanPham.Hang,
                    AnhChinh = m.HinhAnhList.FirstOrDefault(a => a.LaChinh)?.UrlHinhAnh
                               ?? m.HinhAnhList.FirstOrDefault()?.UrlHinhAnh,
                    GiaBan = m.GiaBan,
                    NgayBan = m.NgayBanCuoi,
                    DanhGia = dg == null ? null : ChuyenSangResponse(dg)
                };
            }).ToList();
        }

        private static DanhGiaResponse ChuyenSangResponse(DanhGia x) => new()
        {
            DanhGiaID = x.DanhGiaID,
            ItemID = x.ItemID,
            TenModel = x.SanPhamItem?.ModelSanPham?.TenModel ?? "",
            TenNguoiDanhGia = CheTenRiengTu(x.NguoiDung?.HoTen),
            SoSao = x.SoSao,
            NoiDung = x.NoiDung,
            UrlMedia = x.UrlMedia,
            TagPhanLoai = x.TagPhanLoai,
            PhanHoiShop = x.PhanHoiShop,
            NgayDanhGia = x.NgayDanhGia
        };

        // Che tên cho riêng tư: "Nguyễn Văn An" -> "Nguyễn Văn A." (giữ họ, che tên cuối).
        private static string? CheTenRiengTu(string? hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "Khách hàng";
            var phan = hoTen.Trim().Split(' ');
            if (phan.Length == 1) return phan[0];
            phan[^1] = phan[^1][..1] + ".";
            return string.Join(' ', phan);
        }
        // Admin xem TẤT CẢ đánh giá (mới nhất trước) — không cần nhập ID model.
        public async Task<List<DanhGiaResponse>> LayTatCaAsync()
        {
            var list = await _db.DanhGias
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(s => s.ModelSanPham)
                .OrderByDescending(x => x.NgayDanhGia)
                .ToListAsync();
            return list.Select(ChuyenSangResponse).ToList();
        }

        // Admin xóa 1 đánh giá — BẮT BUỘC có lý do (ghi vào nhật ký để truy vết).
        public async Task XoaAsync(int nhanVienId, int danhGiaId, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new NghiepVuException("Phải nhập lý do khi xóa đánh giá.");
            var dg = await _db.DanhGias.FirstOrDefaultAsync(x => x.DanhGiaID == danhGiaId);
            if (dg == null) throw new NghiepVuException("Không tìm thấy đánh giá.");
            NhatKyHelper.Ghi(_db, nhanVienId, "DANHGIA", danhGiaId, "XOA", dg.NoiDung, lyDo);
            _db.DanhGias.Remove(dg);
            await _db.SaveChangesAsync();
        }
    }
}
