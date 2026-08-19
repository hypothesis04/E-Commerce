using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    public interface IBaoHanhService
    {
        Task<BaoHanhResponse> TaoAsync(int nhanVienId, TaoBaoHanhRequest req);
        Task<BaoHanhResponse> CapNhatAsync(int nhanVienId, int baoHanhId, CapNhatBaoHanhRequest req);
        Task<BaoHanhResponse> TraCuuAsync(string maBaoHanh);           // khách tra bằng mã phiếu
        Task<List<BaoHanhResponse>> LayCuaToiAsync(int userId);
        Task<List<BaoHanhResponse>> LayTatCaAsync(TrangThaiBaoHanh? trangThai);
        Task<BaoHanhResponse> KhachYeuCauAsync(int userId, YeuCauBaoHanhRequest req);          // khách tự gửi yêu cầu
        Task<TinhTrangBaoHanhResponse> KiemTraTinhTrangAsync(int userId, int itemId);          // đếm ngược + còn hạn
        Task<List<MayDaBanBaoHanhResponse>> LayDanhSachMayDaBanAsync();
        Task NgungBaoHanhAsync(int adminId, NgungBaoHanhRequest req);
    }

    public class BaoHanhService : IBaoHanhService
    {
        private readonly AppDbContext _db;
        public BaoHanhService(AppDbContext db) { _db = db; }

        // Bảng chuyển trạng thái hợp lệ (state machine bảo hành) — chặn nhảy bậc.
        private static readonly Dictionary<TrangThaiBaoHanh, TrangThaiBaoHanh[]> _chuyenHopLe = new()
        {
            [TrangThaiBaoHanh.ChoNhanMay]    = new[] { TrangThaiBaoHanh.DaNhanMay, TrangThaiBaoHanh.TuChoi },
            [TrangThaiBaoHanh.DaNhanMay]     = new[] { TrangThaiBaoHanh.DangChuanDoan, TrangThaiBaoHanh.DangSuaChua, TrangThaiBaoHanh.TuChoi },
            [TrangThaiBaoHanh.DangChuanDoan] = new[] { TrangThaiBaoHanh.DangSuaChua, TrangThaiBaoHanh.SanSangTra, TrangThaiBaoHanh.TuChoi },
            [TrangThaiBaoHanh.DangSuaChua]   = new[] { TrangThaiBaoHanh.SanSangTra, TrangThaiBaoHanh.TuChoi },
            [TrangThaiBaoHanh.SanSangTra]    = new[] { TrangThaiBaoHanh.HoanTat },
            // HoanTat, TuChoi là trạng thái cuối — không chuyển đi đâu nữa.
        };

        // Tính mốc bảo hành của 1 máy: (ngày bắt đầu, ngày hết hạn) dựa ngày giao đơn + thời hạn model.
        private async Task<(DateTime? batDau, DateTime? hetHan)> TinhMocBaoHanhAsync(SanPhamItem item, int? userId = null)
        {
            var q = _db.ChiTietDonHangs.Include(c => c.DonHang)
                .Where(c => c.ItemID == item.ItemID && c.DonHang.NgayGiao != null);
            if (userId.HasValue) q = q.Where(c => c.DonHang.UserID == userId.Value);
            var chiTiet = await q.OrderByDescending(c => c.DonHang.NgayGiao).FirstOrDefaultAsync();

            DateTime? batDau = chiTiet?.DonHang.NgayGiao ?? item.NgayBanCuoi;
            int thang = (item.ThoiHanBaoHanhThang.HasValue && item.ThoiHanBaoHanhThang.Value > 0)
                ? item.ThoiHanBaoHanhThang.Value
                : (item.ModelSanPham?.ThoiHanBaoHanhThang > 0 ? item.ModelSanPham.ThoiHanBaoHanhThang : 6);
            DateTime? hetHan = batDau?.AddMonths(thang);
            return (batDau, hetHan);
        }

        public async Task<BaoHanhResponse> TaoAsync(int nhanVienId, TaoBaoHanhRequest req)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham)
                .FirstOrDefaultAsync(x => x.ItemID == req.ItemID);
            if (item == null) throw new NghiepVuException("Không tìm thấy sản phẩm.");

            // Đối chiếu IMEI — đảm bảo đúng máy shop từng bán (tránh bảo hành nhầm máy nơi khác).
            if (!string.Equals(item.ImeiSerial, req.ImeiXacNhan, StringComparison.OrdinalIgnoreCase))
                throw new NghiepVuException($"IMEI không khớp: máy trong hệ thống là {item.ImeiSerial}.");

            bool khachTonTai = await _db.NguoiDungs.AnyAsync(x => x.UserID == req.KhachUserID);
            if (!khachTonTai) throw new NghiepVuException("Không tìm thấy khách hàng.");

            var (batDau, hetHan) = await TinhMocBaoHanhAsync(item);
            bool trongHan = hetHan.HasValue && hetHan.Value.Date >= DateTime.UtcNow.Date;

            var bh = new BaoHanh
            {
                MaBaoHanh = TaoMaBaoHanh(),
                ItemID = req.ItemID,
                UserID = req.KhachUserID,
                ImeiXacNhan = req.ImeiXacNhan,
                MoTaLoi = req.MoTaLoi,
                TrangThai = TrangThaiBaoHanh.DaNhanMay,
                NhanVienKyThuatID = nhanVienId,
                NgayNhanMay = DateTime.UtcNow,
                NgayHenTra = req.NgayHenTra,
                NgayBatDauBaoHanh = batDau,
                NgayHetHanBaoHanh = hetHan,
                TrongThoiHan = trongHan
            };
            _db.BaoHanhs.Add(bh);
            if (item.TrangThai == TrangThaiSanPham.DaBan) item.TrangThai = TrangThaiSanPham.DangBaoHanh;
            NhatKyHelper.Ghi(_db, nhanVienId, "BAOHANH", null, "TAO_PHIEU", null,
                $"Item={req.ItemID}, {(trongHan ? "TrongHan" : "HetHan")}");
            await _db.SaveChangesAsync();
            return await LayResponseAsync(bh.BaoHanhID);
        }

        public async Task<BaoHanhResponse> KhachYeuCauAsync(int userId, YeuCauBaoHanhRequest req)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham)
                .FirstOrDefaultAsync(x => x.ItemID == req.ItemID);
            if (item == null) throw new NghiepVuException("Không tìm thấy sản phẩm.");

            // Máy phải THUỘC đơn đã mua/nhận của chính khách này (chống gửi bảo hành máy không mua).
            var chiTiet = await _db.ChiTietDonHangs.Include(c => c.DonHang)
                .Where(c => c.ItemID == req.ItemID && c.DonHang.UserID == userId && c.DonHang.NgayGiao != null)
                .OrderByDescending(c => c.DonHang.NgayGiao).FirstOrDefaultAsync();
            if (chiTiet == null) throw new NghiepVuException("Bạn chưa mua/nhận máy này nên không thể yêu cầu bảo hành.");

            var (batDau, hetHan) = await TinhMocBaoHanhAsync(item, userId);
            bool trongHan = hetHan.HasValue && hetHan.Value.Date >= DateTime.UtcNow.Date;

            var bh = new BaoHanh
            {
                MaBaoHanh = TaoMaBaoHanh(),
                ItemID = req.ItemID,
                UserID = userId,
                ImeiXacNhan = item.ImeiSerial,   // lấy IMEI thật của máy
                MoTaLoi = req.MoTaLoi,
                TrangThai = TrangThaiBaoHanh.ChoNhanMay,  // tiếp nhận yêu cầu, nhân viên xử lý tiếp
                NgayNhanMay = DateTime.UtcNow,
                NgayBatDauBaoHanh = batDau,
                NgayHetHanBaoHanh = hetHan,
                TrongThoiHan = trongHan,
                HinhThucGui = req.HinhThucGui
            };
            _db.BaoHanhs.Add(bh);
            NhatKyHelper.Ghi(_db, userId, "BAOHANH", null, "KHACH_YEU_CAU", null,
                $"Item={req.ItemID}, {(trongHan ? "TrongHan" : "HetHan")}");
            await _db.SaveChangesAsync();
            return await LayResponseAsync(bh.BaoHanhID);
        }

        public async Task<BaoHanhResponse> CapNhatAsync(int nhanVienId, int baoHanhId, CapNhatBaoHanhRequest req)
        {
            var bh = await _db.BaoHanhs.FirstOrDefaultAsync(x => x.BaoHanhID == baoHanhId);
            if (bh == null) throw new NghiepVuException("Không tìm thấy phiếu bảo hành.");

            if (req.ChiPhiLinhKien.HasValue) bh.ChiPhiLinhKien = req.ChiPhiLinhKien;
            if (req.NgayHenTra.HasValue) bh.NgayHenTra = req.NgayHenTra;
            if (req.GhiChuNoiBo != null) bh.GhiChuNoiBo = req.GhiChuNoiBo;
            if (req.LinhKienThay != null) bh.LinhKienThay = req.LinhKienThay;

            if (req.TrangThai.HasValue && req.TrangThai.Value != bh.TrangThai)
            {
                // Chặn nhảy trạng thái không hợp lệ (VD: DaNhanMay -> HoanTat).
                if (!_chuyenHopLe.TryGetValue(bh.TrangThai, out var dichHopLe) || !dichHopLe.Contains(req.TrangThai.Value))
                    throw new NghiepVuException($"Không thể chuyển bảo hành từ {bh.TrangThai} sang {req.TrangThai.Value}.");

                // Từ chối bảo hành BẮT BUỘC có lý do (hiển thị cho khách).
                if (req.TrangThai.Value == TrangThaiBaoHanh.TuChoi)
                {
                    if (string.IsNullOrWhiteSpace(req.LyDoTuChoi))
                        throw new NghiepVuException("Từ chối bảo hành phải nhập lý do.");
                    bh.LyDoTuChoi = req.LyDoTuChoi;
                }

                var cu = bh.TrangThai;
                bh.TrangThai = req.TrangThai.Value;

                // Hoàn tất hoặc Từ chối -> trả máy về lại "Đã bán" (không cho bán lại).
                if (req.TrangThai == TrangThaiBaoHanh.HoanTat || req.TrangThai == TrangThaiBaoHanh.TuChoi)
                {
                    bh.NgayTraMay = DateTime.UtcNow;
                    var item = await _db.SanPhamItems.FirstAsync(x => x.ItemID == bh.ItemID);
                    if (item.TrangThai == TrangThaiSanPham.DangBaoHanh) item.TrangThai = TrangThaiSanPham.DaBan;
                }
                NhatKyHelper.Ghi(_db, nhanVienId, "BAOHANH", baoHanhId, "DOI_TRANG_THAI", cu.ToString(), bh.TrangThai.ToString());
            }
            await _db.SaveChangesAsync();
            return await LayResponseAsync(baoHanhId);
        }

        public async Task<TinhTrangBaoHanhResponse> KiemTraTinhTrangAsync(int userId, int itemId)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham)
                .Include(x => x.HinhAnhList).FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException("Không tìm thấy sản phẩm.");

            var chiTiet = await _db.ChiTietDonHangs.Include(c => c.DonHang)
                .Where(c => c.ItemID == itemId && c.DonHang.UserID == userId && c.DonHang.NgayGiao != null)
                .OrderByDescending(c => c.DonHang.NgayGiao).FirstOrDefaultAsync();
            if (chiTiet == null) throw new NghiepVuException("Bạn chưa mua/nhận máy này.");

            var (batDau, hetHan) = await TinhMocBaoHanhAsync(item, userId);
            int conLai = hetHan.HasValue ? (int)(hetHan.Value.Date - DateTime.UtcNow.Date).TotalDays : 0;
            int soLan = await _db.BaoHanhs.CountAsync(x => x.ItemID == itemId);

            var phieuTuChoi = await _db.BaoHanhs.FirstOrDefaultAsync(x => x.ItemID == itemId && x.TrangThai == TrangThaiBaoHanh.TuChoi);

            return new TinhTrangBaoHanhResponse
            {
                ItemID = itemId,
                TenModel = item.ModelSanPham?.TenModel ?? "",
                AnhChinh = item.HinhAnhList.FirstOrDefault(a => a.LaChinh)?.UrlHinhAnh
                           ?? item.HinhAnhList.FirstOrDefault()?.UrlHinhAnh,
                NgayMua = batDau,
                NgayHetHanBaoHanh = hetHan,
                SoNgayConLai = conLai,
                ConHanBaoHanh = conLai > 0 && phieuTuChoi == null,
                SoLanDaBaoHanh = soLan,
                BiTuChoiBaoHanh = phieuTuChoi != null,
                LyDoTuChoi = phieuTuChoi?.LyDoTuChoi
            };
        }

        public async Task<BaoHanhResponse> TraCuuAsync(string maBaoHanh)
        {
            var bh = await _db.BaoHanhs
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .FirstOrDefaultAsync(x => x.MaBaoHanh == maBaoHanh);
            if (bh == null) throw new NghiepVuException("Không tìm thấy phiếu bảo hành với mã này.");
            int soLan = await _db.BaoHanhs.CountAsync(x => x.ItemID == bh.ItemID);
            return await LayResponseWithKhachAsync(bh, soLan);
        }

        public async Task<List<BaoHanhResponse>> LayCuaToiAsync(int userId)
        {
            var list = await _db.BaoHanhs
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Where(x => x.UserID == userId)
                .OrderByDescending(x => x.NgayNhanMay).ToListAsync();
            var res = new List<BaoHanhResponse>();
            foreach (var item in list) res.Add(await LayResponseWithKhachAsync(item));
            return res;
        }

        public async Task<List<BaoHanhResponse>> LayTatCaAsync(TrangThaiBaoHanh? trangThai)
        {
            var query = _db.BaoHanhs.Include(x => x.NguoiDung).Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham).AsQueryable();
            if (trangThai.HasValue) query = query.Where(x => x.TrangThai == trangThai.Value);
            var list = await query.OrderByDescending(x => x.NgayNhanMay).ToListAsync();
            var res = new List<BaoHanhResponse>();
            foreach (var item in list) res.Add(await LayResponseWithKhachAsync(item));
            return res;
        }

        public async Task<List<MayDaBanBaoHanhResponse>> LayDanhSachMayDaBanAsync()
        {
            var chiTiets = await _db.ChiTietDonHangs
                .Include(c => c.DonHang).ThenInclude(d => d.NguoiDung)
                .Include(c => c.SanPhamItem).ThenInclude(i => i.ModelSanPham)
                .Where(c => c.DonHang.TrangThaiDonHang != TrangThaiDonHang.DaHuy)
                .OrderByDescending(c => c.DonHang.NgayGiao ?? c.DonHang.NgayTaoDon)
                .ToListAsync();

            var itemIds = chiTiets.Select(c => c.ItemID).Distinct().ToList();
            var danhSachTuChoi = await _db.BaoHanhs
                .Where(b => itemIds.Contains(b.ItemID) && b.TrangThai == TrangThaiBaoHanh.TuChoi)
                .ToListAsync();

            var res = new List<MayDaBanBaoHanhResponse>();
            var now = DateTime.UtcNow;

            foreach (var ct in chiTiets)
            {
                var ngayGiao = ct.DonHang.NgayGiao ?? ct.DonHang.NgayTaoDon;
                var item = ct.SanPhamItem;
                var thang = (item != null && item.ThoiHanBaoHanhThang.HasValue && item.ThoiHanBaoHanhThang.Value > 0)
                    ? item.ThoiHanBaoHanhThang.Value
                    : (item?.ModelSanPham?.ThoiHanBaoHanhThang > 0 ? item.ModelSanPham.ThoiHanBaoHanhThang : 6);
                var ngayHetHan = ngayGiao.AddMonths(thang);
                var soNgayConLai = (int)(ngayHetHan.Date - now.Date).TotalDays;

                var phieuTuChoi = danhSachTuChoi.FirstOrDefault(b => b.ItemID == ct.ItemID);

                res.Add(new MayDaBanBaoHanhResponse
                {
                    ItemID = ct.ItemID,
                    TenModel = ct.SanPhamItem?.ModelSanPham?.TenModel ?? "Thiết bị",
                    ImeiSerial = ct.ImeiSnapshot ?? ct.SanPhamItem?.ImeiSerial ?? "N/A",
                    HoTenKhach = ct.DonHang.NguoiDung?.HoTen ?? "Khách lẻ",
                    SoDienThoaiKhach = ct.DonHang.NguoiDung?.SoDienThoai ?? "N/A",
                    DonHangID = ct.DonHangID,
                    NgayGiaoMay = ngayGiao,
                    NgayHetHanBaoHanh = ngayHetHan,
                    ThoiHanBaoHanhThang = thang,
                    SoNgayConLai = soNgayConLai,
                    ConHanBaoHanh = soNgayConLai > 0,
                    BiNgungBaoHanh = phieuTuChoi != null,
                    LyDoNgungBaoHanh = phieuTuChoi?.LyDoTuChoi
                });
            }

            return res;
        }

        public async Task NgungBaoHanhAsync(int adminId, NgungBaoHanhRequest req)
        {
            var item = await _db.SanPhamItems.Include(i => i.ModelSanPham).FirstOrDefaultAsync(i => i.ItemID == req.ItemID);
            if (item == null) throw new NghiepVuException("Không tìm thấy sản phẩm này.");

            var chiTiet = await _db.ChiTietDonHangs.Include(c => c.DonHang).FirstOrDefaultAsync(c => c.ItemID == req.ItemID);
            if (chiTiet == null) throw new NghiepVuException("Sản phẩm chưa từng được bán ra.");

            var phieuCu = await _db.BaoHanhs.FirstOrDefaultAsync(b => b.ItemID == req.ItemID && b.TrangThai == TrangThaiBaoHanh.TuChoi);
            if (phieuCu != null)
            {
                phieuCu.LyDoTuChoi = req.LyDo;
            }
            else
            {
                var (batDau, hetHan) = await TinhMocBaoHanhAsync(item, chiTiet.DonHang.UserID);
                var bhMoi = new BaoHanh
                {
                    MaBaoHanh = TaoMaBaoHanh(),
                    ItemID = req.ItemID,
                    UserID = chiTiet.DonHang.UserID,
                    ImeiXacNhan = chiTiet.ImeiSnapshot ?? item.ImeiSerial,
                    MoTaLoi = "Phát hiện vi phạm quy định bảo hành cửa hàng (VD: Tự vặn ốc/rách tem/rơi nước)",
                    TrangThai = TrangThaiBaoHanh.TuChoi,
                    NgayNhanMay = DateTime.UtcNow,
                    NgayBatDauBaoHanh = batDau,
                    NgayHetHanBaoHanh = hetHan,
                    TrongThoiHan = false,
                    GhiChuNoiBo = $"Ngừng bảo hành bởi Admin ID #{adminId}. Lý do: {req.LyDo}",
                    LyDoTuChoi = req.LyDo
                };
                _db.BaoHanhs.Add(bhMoi);
            }
            await _db.SaveChangesAsync();
        }

        // ----- private -----
        private async Task<BaoHanhResponse> LayResponseAsync(int id)
        {
            var bh = await _db.BaoHanhs
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .FirstAsync(x => x.BaoHanhID == id);
            int soLan = await _db.BaoHanhs.CountAsync(x => x.ItemID == bh.ItemID);
            return await LayResponseWithKhachAsync(bh, soLan);
        }

        // Mã phiếu dạng BH + ngày + 4 số ngẫu nhiên, VD BH20260703-4821 — dễ đọc, khó trùng.
        private static string TaoMaBaoHanh()
            => $"BH{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        private static string NhanTrangThai(TrangThaiBaoHanh t) => t switch
        {
            TrangThaiBaoHanh.ChoNhanMay => "Chờ nhận máy",
            TrangThaiBaoHanh.DaNhanMay => "Đã nhận máy",
            TrangThaiBaoHanh.DangChuanDoan => "Đang chẩn đoán",
            TrangThaiBaoHanh.DangSuaChua => "Đang sửa chữa",
            TrangThaiBaoHanh.SanSangTra => "Sẵn sàng trả máy",
            TrangThaiBaoHanh.HoanTat => "Hoàn tất",
            TrangThaiBaoHanh.TuChoi => "Từ chối bảo hành",
            _ => t.ToString()
        };

        private async Task<BaoHanhResponse> LayResponseWithKhachAsync(BaoHanh x, int soLan = 0)
        {
            int realSoLan = soLan > 0 ? soLan : await _db.BaoHanhs.CountAsync(b => b.ItemID == x.ItemID);
            int soNgayConLai = x.NgayHetHanBaoHanh.HasValue
                ? (int)(x.NgayHetHanBaoHanh.Value.Date - DateTime.UtcNow.Date).TotalDays
                : 0;

            string hoTen = x.NguoiDung?.HoTen ?? "";
            string sdt = x.NguoiDung?.SoDienThoai ?? "";

            if (string.IsNullOrWhiteSpace(hoTen) || hoTen == "Khách lẻ" || hoTen == "Khách hàng")
            {
                var ct = await _db.ChiTietDonHangs
                    .Include(c => c.DonHang).ThenInclude(d => d.NguoiDung)
                    .FirstOrDefaultAsync(c => c.ItemID == x.ItemID);
                if (ct?.DonHang?.NguoiDung != null)
                {
                    hoTen = ct.DonHang.NguoiDung.HoTen ?? "";
                    sdt = ct.DonHang.NguoiDung.SoDienThoai ?? "";
                }
            }

            if (string.IsNullOrWhiteSpace(hoTen)) hoTen = "Khách mua máy";
            if (string.IsNullOrWhiteSpace(sdt)) sdt = "N/A";

            return new BaoHanhResponse
            {
                BaoHanhID = x.BaoHanhID, MaBaoHanh = x.MaBaoHanh, ItemID = x.ItemID,
                TenModel = x.SanPhamItem?.ModelSanPham?.TenModel ?? "",
                ImeiXacNhan = x.ImeiXacNhan, 
                HoTenKhach = hoTen,
                SoDienThoaiKhach = sdt,
                MoTaLoi = x.MoTaLoi, TrangThai = x.TrangThai,
                TenTrangThai = NhanTrangThai(x.TrangThai),
                NgayNhanMay = x.NgayNhanMay, NgayHenTra = x.NgayHenTra, NgayTraMay = x.NgayTraMay,
                NgayBatDauBaoHanh = x.NgayBatDauBaoHanh, NgayHetHanBaoHanh = x.NgayHetHanBaoHanh,
                TrongThoiHan = x.TrongThoiHan, SoNgayConLai = soNgayConLai, SoLanDaBaoHanh = realSoLan,
                LinhKienThay = x.LinhKienThay, GhiChuNoiBo = x.GhiChuNoiBo, LyDoTuChoi = x.LyDoTuChoi, HinhThucGui = x.HinhThucGui
            };
        }
    }
}
