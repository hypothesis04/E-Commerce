using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    // Gộp Ca làm việc + Voucher (admin) + tác vụ nền — nhóm vận hành nội bộ.
    public interface IVanHanhService
    {
        Task<CaLamViecResponse> MoCaAsync(int nhanVienId, MoCaRequest req);
        Task<CaLamViecResponse> DongCaAsync(int nhanVienId, DongCaRequest req);
        Task<CaLamViecResponse?> LayCaHienTaiAsync(int nhanVienId);
        Task<VoucherResponse> TaoVoucherAsync(TaoVoucherRequest req);
        Task<List<VoucherResponse>> LayVoucherAsync();
        Task<List<VoucherResponse>> LayVoucherCongKhaiAsync(int? userId = null);
        Task DoiTrangThaiVoucherAsync(int voucherId, bool kichHoat);
        // Batch jobs (BackgroundService gọi)
        Task<int> DonDonQuaHanAsync();
        Task<int> QuetHangTonAsync();
        Task<int> QuetCocQuaHanAsync();
        Task<int> QuetKyGuiQuaHanAsync();
    }

    public class VanHanhService : IVanHanhService
    {
        private readonly AppDbContext _db;
        public VanHanhService(AppDbContext db) { _db = db; }

        // ===== CA LÀM VIỆC =====
        public async Task<CaLamViecResponse> MoCaAsync(int nhanVienId, MoCaRequest req)
        {
            bool dangCoCa = await _db.CaLamViecs.AnyAsync(x => x.NhanVienID == nhanVienId && x.TrangThai == TrangThaiCaLamViec.DangMo);
            if (dangCoCa) throw new NghiepVuException("Bạn đang có ca mở — đóng ca cũ trước khi mở ca mới.");

            var ca = new CaLamViec
            {
                NhanVienID = nhanVienId, ThoiGianMoCa = DateTime.UtcNow,
                TienMatDauCa = req.TienMatDauCa, TrangThai = TrangThaiCaLamViec.DangMo
            };
            _db.CaLamViecs.Add(ca);
            await _db.SaveChangesAsync();
            return await LayCaResponseAsync(ca.CaID);
        }

        public async Task<CaLamViecResponse> DongCaAsync(int nhanVienId, DongCaRequest req)
        {
            var ca = await _db.CaLamViecs.FirstOrDefaultAsync(x => x.NhanVienID == nhanVienId && x.TrangThai == TrangThaiCaLamViec.DangMo);
            if (ca == null) throw new NghiepVuException("Bạn không có ca nào đang mở.");

            // Hệ thống tính tiền mặt PHẢI CÓ trong két = đầu ca + tổng đơn tiền mặt trong ca.
            decimal tongTienMatDon = await _db.DonHangs
                .Where(x => x.CaLamViecID == ca.CaID && x.PhuongThucThanhToan == PhuongThucThanhToan.TienMat)
                .SumAsync(x => (decimal?)x.TongThanhToan) ?? 0;

            ca.TienMatHeThong = ca.TienMatDauCa + tongTienMatDon;
            ca.TienMatCuoiCaKhaiBao = req.TienMatCuoiCaKhaiBao;
            ca.ChenhLech = req.TienMatCuoiCaKhaiBao - ca.TienMatHeThong; // âm = thiếu tiền két
            ca.GhiChu = req.GhiChu;
            ca.ThoiGianDongCa = DateTime.UtcNow;
            ca.TrangThai = TrangThaiCaLamViec.DaDong;

            // Lệch tiền → ghi audit log để quản lý rà soát.
            if (ca.ChenhLech != 0)
                NhatKyHelper.Ghi(_db, nhanVienId, "CALAMVIEC", ca.CaID, "LECH_TIEN_CA", ca.TienMatHeThong.ToString(), req.TienMatCuoiCaKhaiBao.ToString());
            await _db.SaveChangesAsync();
            return await LayCaResponseAsync(ca.CaID);
        }

        public async Task<CaLamViecResponse?> LayCaHienTaiAsync(int nhanVienId)
        {
            var ca = await _db.CaLamViecs.FirstOrDefaultAsync(x => x.NhanVienID == nhanVienId && x.TrangThai == TrangThaiCaLamViec.DangMo);
            return ca == null ? null : await LayCaResponseAsync(ca.CaID);
        }

        // ===== VOUCHER =====
        public async Task<VoucherResponse> TaoVoucherAsync(TaoVoucherRequest req)
        {
            if (await _db.Vouchers.AnyAsync(x => x.MaCode == req.MaCode))
                throw new NghiepVuException($"Mã voucher '{req.MaCode}' đã tồn tại.");
            if (req.NgayKetThuc <= req.NgayBatDau)
                throw new NghiepVuException("Ngày kết thúc phải sau ngày bắt đầu.");

            var v = new Voucher
            {
                MaCode = req.MaCode, LoaiGiam = req.LoaiGiam, GiaTriGiam = req.GiaTriGiam,
                GiamToiDa = req.GiamToiDa, DonToiThieu = req.DonToiThieu, HangApDung = req.HangApDung,
                SoLuongTong = req.SoLuongTong, SoLanMoiKhach = req.SoLanMoiKhach,
                NgayBatDau = req.NgayBatDau, NgayKetThuc = req.NgayKetThuc,
                LoaiVoucher = req.LoaiVoucher, DangKichHoat = true
            };
            _db.Vouchers.Add(v);
            await _db.SaveChangesAsync();
            return ChuyenVoucherSangResponse(v);
        }

        public async Task<List<VoucherResponse>> LayVoucherAsync()
        {
            var list = await _db.Vouchers.OrderByDescending(x => x.VoucherID).ToListAsync();
            return list.Select(ChuyenVoucherSangResponse).ToList();
        }

        public async Task DoiTrangThaiVoucherAsync(int voucherId, bool kichHoat)
        {
            var v = await _db.Vouchers.FirstOrDefaultAsync(x => x.VoucherID == voucherId);
            if (v == null) throw new NghiepVuException("Không tìm thấy voucher.");
            v.DangKichHoat = kichHoat;
            await _db.SaveChangesAsync();
        }

        /// <summary>Trả về danh sách voucher đang kích hoạt + còn hạn + chưa dùng hết lượt đối với userId này.</summary>
        public async Task<List<VoucherResponse>> LayVoucherCongKhaiAsync(int? userId = null)
        {
            var now = DateTime.UtcNow.AddDays(-1);
            var list = await _db.Vouchers
                .Where(v => v.DangKichHoat && v.NgayKetThuc >= now)
                .OrderByDescending(v => v.VoucherID)
                .ToListAsync();

            if (userId.HasValue && userId.Value > 0)
            {
                // Lấy số lần đã sử dụng từng voucherID của tài khoản này (chỉ tính các đơn chưa bị hủy)
                var userUsedCounts = await _db.DonHangs
                    .Where(d => d.UserID == userId.Value && d.VoucherID != null && d.TrangThaiDonHang != TrangThaiDonHang.DaHuy)
                    .GroupBy(d => d.VoucherID!.Value)
                    .Select(g => new { VoucherID = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.VoucherID, x => x.Count);

                list = list.Where(v =>
                {
                    if (v.SoLanMoiKhach.HasValue && userUsedCounts.TryGetValue(v.VoucherID, out int count) && count >= v.SoLanMoiKhach.Value)
                    {
                        return false; // Tài khoản này đã dùng hết số lượt quy định -> ẩn khỏi danh sách
                    }
                    if (v.SoLuongTong.HasValue && v.SoLuongDaDung >= v.SoLuongTong.Value)
                    {
                        return false; // Voucher đã hết tổng số lượt trên hệ thống
                    }
                    return true;
                }).ToList();
            }

            return list.Select(ChuyenVoucherSangResponse).ToList();
        }

        // ===== BATCH JOBS =====
        /// <summary>Hủy đơn VNPay chưa thanh toán quá 15 phút, nhả máy về bán lại. Đơn COD không tự hủy.</summary>
        public async Task<int> DonDonQuaHanAsync()
        {
            var moc = DateTime.UtcNow.AddMinutes(-15);
            var donQuaHan = await _db.DonHangs.Include(x => x.ChiTietList).Include(x => x.DatCoc)
                .Where(x => x.TrangThaiDonHang == TrangThaiDonHang.ChoThanhToan && x.NgayTaoDon < moc
                         && x.PhuongThucThanhToan == PhuongThucThanhToan.VNPay).ToListAsync();

            foreach (var don in donQuaHan)
            {
                don.TrangThaiDonHang = TrangThaiDonHang.DaHuy;
                var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
                var items = await _db.SanPhamItems.Where(x => itemIds.Contains(x.ItemID) && x.TrangThai == TrangThaiSanPham.GiuThanhToan).ToListAsync();
                items.ForEach(x => x.TrangThai = don.DatCocID.HasValue && x.ItemID == don.DatCoc!.ItemID
                    ? TrangThaiSanPham.DatCocGiu : TrangThaiSanPham.DangBan);

                if (don.DiemSuDung is > 0) // hoàn điểm đã dùng
                {
                    var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == don.UserID);
                    user.DiemTichLuy += don.DiemSuDung.Value;
                    _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                    { UserID = don.UserID, SoDiemThayDoi = don.DiemSuDung.Value, LoaiGiaoDich = LoaiGiaoDichDiem.HoanLaiKhiHuyDon, DonHangID = don.DonHangID, GhiChu = "Tự hủy đơn quá hạn thanh toán" });
                }
                if (don.VoucherID.HasValue)
                {
                    var v = await _db.Vouchers.FirstAsync(x => x.VoucherID == don.VoucherID);
                    if (v.SoLuongDaDung > 0) v.SoLuongDaDung--;
                }
            }
            if (donQuaHan.Count > 0) await _db.SaveChangesAsync();
            return donQuaHan.Count;
        }

        /// <summary>Gắn tag "Xả kho" và tự động giảm giá 4% cho máy DangBan tồn quá 30 ngày. Job chạy hàng đêm.</summary>
        public async Task<int> QuetHangTonAsync()
        {
            var moc = DateTime.UtcNow.AddDays(-30);
            var hangTon = await _db.SanPhamItems
                .Where(x => x.TrangThai == TrangThaiSanPham.DangBan && x.NgayBanCuoi != null && x.NgayBanCuoi < moc && x.TagHienThi != "Xả kho")
                .ToListAsync();
            hangTon.ForEach(x =>
            {
                x.TagHienThi = "Xả kho";
                // Tự động áp dụng giá xả kho giảm 4% (làm tròn đến hàng nghìn)
                x.GiaFlashSale = Math.Round(x.GiaBan * 0.96m / 1000m) * 1000m;
            });
            if (hangTon.Count > 0) await _db.SaveChangesAsync();
            return hangTon.Count;
        }

        /// <summary>
        /// Quét và giải phóng phiếu cọc quá hạn:
        /// - Cọc đã quá ThoiHanGiu (48h) mà vẫn DangGiu → hủy, nhả máy.
        /// Ngăn chặn tình huống khách đóng trình duyệt giữa chừng khi thanh toán VNPay,
        /// khiến callback không bao giờ được gọi và máy bị khóa vĩnh viễn.
        /// </summary>
        public async Task<int> QuetCocQuaHanAsync()
        {
            var now = DateTime.UtcNow;

            // Tìm tất cả phiếu cọc DangGiu mà đã quá thời hạn giữ
            var cocQuaHan = await _db.DatCocs
                .Include(x => x.SanPhamItem)
                .Where(x => x.TrangThai == TrangThaiDatCoc.DangGiu && x.ThoiHanGiu < now)
                .ToListAsync();

            foreach (var coc in cocQuaHan)
            {
                coc.TrangThai = TrangThaiDatCoc.HuyMatCoc;
                if (coc.SanPhamItem.TrangThai == TrangThaiSanPham.DatCocGiu)
                    coc.SanPhamItem.TrangThai = TrangThaiSanPham.DangBan; // nhả máy bán lại
            }

            if (cocQuaHan.Count > 0) await _db.SaveChangesAsync();
            return cocQuaHan.Count;
        }

        /// <summary>
        /// Quét hợp đồng ký gửi hết hạn (quá NgayHetHan mà vẫn DangKyGui).
        /// Cập nhật hợp đồng thành HetHanHopDong, và chuyển máy về LoiKho (ẩn khỏi web, chờ trả khách).
        /// </summary>
        public async Task<int> QuetKyGuiQuaHanAsync()
        {
            var now = DateTime.UtcNow;
            
            // Tìm các hợp đồng đang ký gửi mà đã quá hạn
            var kyGuiQuaHan = await _db.HopDongKyGuis
                .Include(x => x.SanPhamItem)
                .Where(x => x.TrangThai == TrangThaiHopDongKyGui.DangKyGui && x.NgayHetHan < now)
                .ToListAsync();

            foreach (var kg in kyGuiQuaHan)
            {
                kg.TrangThai = TrangThaiHopDongKyGui.HetHanHopDong;
                
                // Nếu máy chưa bán (còn đang bán hoặc chờ kiểm tra), thu hồi máy về lỗi kho (chờ trả chủ)
                if (kg.SanPhamItem.TrangThai == TrangThaiSanPham.DangBan || 
                    kg.SanPhamItem.TrangThai == TrangThaiSanPham.ChoKiemTra ||
                    kg.SanPhamItem.TrangThai == TrangThaiSanPham.KyGui)
                {
                    kg.SanPhamItem.TrangThai = TrangThaiSanPham.LoiKho;
                    kg.SanPhamItem.BiAn = true; // Ẩn khỏi web chắc chắn
                }
            }

            if (kyGuiQuaHan.Count > 0) await _db.SaveChangesAsync();
            return kyGuiQuaHan.Count;
        }

        // ===== private =====
        private async Task<CaLamViecResponse> LayCaResponseAsync(int caId)
        {
            var ca = await _db.CaLamViecs.Include(x => x.NhanVien).FirstAsync(x => x.CaID == caId);
            int soDon = await _db.DonHangs.CountAsync(x => x.CaLamViecID == caId);
            return new CaLamViecResponse
            {
                CaID = ca.CaID, NhanVienID = ca.NhanVienID, TenNhanVien = ca.NhanVien?.HoTen,
                ThoiGianMoCa = ca.ThoiGianMoCa, ThoiGianDongCa = ca.ThoiGianDongCa,
                TienMatDauCa = ca.TienMatDauCa, TienMatCuoiCaKhaiBao = ca.TienMatCuoiCaKhaiBao,
                TienMatHeThong = ca.TienMatHeThong, ChenhLech = ca.ChenhLech,
                SoDonTrongCa = soDon, TrangThai = ca.TrangThai
            };
        }

        private static VoucherResponse ChuyenVoucherSangResponse(Voucher v) => new()
        {
            VoucherID = v.VoucherID, MaCode = v.MaCode, LoaiGiam = v.LoaiGiam, GiaTriGiam = v.GiaTriGiam,
            GiamToiDa = v.GiamToiDa, DonToiThieu = v.DonToiThieu, SoLuongTong = v.SoLuongTong,
            SoLuongDaDung = v.SoLuongDaDung, NgayBatDau = v.NgayBatDau, NgayKetThuc = v.NgayKetThuc, DangKichHoat = v.DangKichHoat
        };
    }
}
