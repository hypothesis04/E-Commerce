using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    public interface IDonHangService
    {
        Task<List<GioHangItemResponse>> LayGioAsync(int? userId, string? guestSession);
        Task ThemVaoGioAsync(int? userId, ThemGioHangRequest req);
        Task XoaKhoiGioAsync(int? userId, string? guestSession, int gioHangId);
        Task GopGioAsync(string guestSession, int userId);
        Task<KiemTraVoucherResponse> KiemTraVoucherAsync(int userId, KiemTraVoucherRequest req);
        Task<(DonHangResponse donHang, decimal cocCODCanDong)> TaoDonHangAsync(int userId, TaoDonHangRequest req);
        Task<DonHangResponse> ThanhToanGiaLapAsync(int userId, int donHangId);
        // [Thêm cho VNPay] Hàm xử lý khi VNPay gọi callback về thành công
        Task HoanTatThanhToanVNPayAsync(int donHangId);
        // [Cọc COD] Khi cọc COD qua VNPay thành công → chuyển đơn sang DaXacNhan
        Task HoanTatCocCODAsync(int donHangId);
        Task<DonHangResponse?> KiemTraDonChuaThanhToanAsync(int userId);
        Task<DonHangResponse> LayChiTietAsync(int donHangId, int userId, bool laNhanVien);
        Task<List<DonHangResponse>> LayDonCuaToiAsync(int userId);
        Task<PhanTrangResponse<DonHangResponse>> LayTatCaAsync(TrangThaiDonHang? trangThai, int trang, int kichThuoc);
        Task<DonHangResponse> CapNhatTrangThaiAsync(int donHangId, int nhanVienId, CapNhatTrangThaiDonRequest req);
        Task HuyDonAsync(int donHangId, int? userId, string lyDo);
        Task<DonHangResponse> XacNhanDaNhanAsync(int donHangId, int? userId, bool laNhanVien);
        Task<DonHangResponse> YeuCauHuyAsync(int donHangId, int nhanVienId, string lyDo);
        Task<DonHangResponse> KhachXacNhanHuyAsync(int donHangId, int userId, bool dongY);
        Task<DonHangResponse> XacNhanHoanTienAsync(int donHangId, int nhanVienId);
        Task HoanTatDonAsync(int donHangId);
        Task<DonHangResponse> TaoDonTaiQuayAsync(int nhanVienId, TaoDonTaiQuayRequest req);
    }

    public class DonHangService : IDonHangService
    {
        private readonly AppDbContext _db;
        public DonHangService(AppDbContext db) { _db = db; }

        // ===== THAM SỐ NGHIỆP VỤ ĐẶT CỌC BẮT BUỘC =====
        // Đặt ở cấp lớp để chỉ khai báo một chỗ, sau này đổi chính sách chỉ sửa tại đây.
        private const decimal NGUONG_BAT_COC_COD = 20_000_000m; // COD trên 20 triệu thì bắt buộc có cọc
        private const decimal NGUONG_TOI_DA_COD = 100_000_000m;  // COD tối đa 100 triệu (trên 100 triệu bắt buộc VNPay full)
        private const decimal TY_LE_COC_TOI_THIEU = 0.05m;      // Cọc tối thiểu 5% tiền hàng

        // ===== GIỎ HÀNG =====
        public async Task<List<GioHangItemResponse>> LayGioAsync(int? userId, string? guestSession)
        {
            var query = _db.GioHangs.Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.SanPhamItem).ThenInclude(x => x.HinhAnhList).AsQueryable();
            query = userId.HasValue ? query.Where(x => x.UserID == userId) : query.Where(x => x.GuestSessionID == guestSession);
            var list = await query.OrderByDescending(x => x.NgayThem).ToListAsync();

            List<int> itemIdsCoCoc = new();
            if (userId.HasValue)
            {
                var now = DateTime.UtcNow;
                itemIdsCoCoc = await _db.DatCocs
                    .Where(x => x.UserID == userId.Value && x.TrangThai == TrangThaiDatCoc.DangGiu && x.ThoiHanGiu > now)
                    .Select(x => x.ItemID)
                    .ToListAsync();
            }

            return list.Select(g => new GioHangItemResponse
            {
                GioHangID = g.GioHangID, ItemID = g.ItemID,
                TenModel = g.SanPhamItem.ModelSanPham?.TenModel ?? "",
                GiaHienTai = g.SanPhamItem.GiaFlashSale ?? g.SanPhamItem.GiaBan,
                AnhChinh = g.SanPhamItem.HinhAnhList.FirstOrDefault(a => a.LaChinh)?.UrlHinhAnh,
                TrangThaiSanPham = g.SanPhamItem.TrangThai, NgayThem = g.NgayThem,
                DaDatCocCuaToi = itemIdsCoCoc.Contains(g.ItemID)
            }).ToList();
        }

        public async Task ThemVaoGioAsync(int? userId, ThemGioHangRequest req)
        {
            if (userId == null && string.IsNullOrWhiteSpace(req.GuestSessionID))
                throw new NghiepVuException("Thiếu GuestSessionID cho khách chưa đăng nhập.");
            var item = await _db.SanPhamItems.FirstOrDefaultAsync(x => x.ItemID == req.ItemID);
            
            // Kiểm tra nếu sản phẩm đang được Đặt cọc giữ máy (DatCocGiu) -> Cho phép CHÍNH người đã cọc được thêm vào giỏ
            bool laKhachDaCoc = false;
            if (item != null && item.TrangThai == TrangThaiSanPham.DatCocGiu && userId.HasValue)
            {
                var now = DateTime.UtcNow;
                laKhachDaCoc = await _db.DatCocs.AnyAsync(x => x.ItemID == req.ItemID && x.UserID == userId.Value && x.TrangThai == TrangThaiDatCoc.DangGiu && x.ThoiHanGiu > now);
            }

            // Kiểm cả DaXoa/BiAn: máy đã xóa mềm hoặc tạm ẩn vẫn có thể giữ TrangThai = DangBan,
            // nếu chỉ xét TrangThai thì người biết ItemID vẫn thêm được vào giỏ.
            if (item == null || item.DaXoa || item.BiAn || (item.TrangThai != TrangThaiSanPham.DangBan && !laKhachDaCoc))
                throw new NghiepVuException("Sản phẩm không tồn tại hoặc không còn bán.");
            bool daCo = await _db.GioHangs.AnyAsync(x => x.ItemID == req.ItemID &&
                (userId.HasValue ? x.UserID == userId : x.GuestSessionID == req.GuestSessionID));
            if (daCo) throw new NghiepVuException("Sản phẩm đã có trong giỏ hàng."); // đồ cũ mỗi máy là duy nhất
            // Add to Cart KHÔNG trừ kho — chống giam hàng (Denial of Inventory).
            _db.GioHangs.Add(new GioHang { UserID = userId, GuestSessionID = userId == null ? req.GuestSessionID : null, ItemID = req.ItemID });
            await _db.SaveChangesAsync();
        }

        public async Task XoaKhoiGioAsync(int? userId, string? guestSession, int gioHangId)
        {
            var dong = await _db.GioHangs.FirstOrDefaultAsync(x => x.GioHangID == gioHangId &&
                (userId.HasValue ? x.UserID == userId : x.GuestSessionID == guestSession)); // WHERE kèm chủ sở hữu — chống IDOR
            if (dong == null) throw new NghiepVuException("Không tìm thấy sản phẩm trong giỏ của bạn.");
            _db.GioHangs.Remove(dong);
            await _db.SaveChangesAsync();
        }

        public async Task GopGioAsync(string guestSession, int userId)
        {
            // MergeCart sau đăng nhập — fix lỗi UX "bay màu giỏ hàng".
            var gioGuest = await _db.GioHangs.Where(x => x.GuestSessionID == guestSession).ToListAsync();
            var itemDaCo = await _db.GioHangs.Where(x => x.UserID == userId).Select(x => x.ItemID).ToListAsync();
            foreach (var dong in gioGuest)
            {
                if (itemDaCo.Contains(dong.ItemID)) { _db.GioHangs.Remove(dong); continue; }
                dong.UserID = userId; dong.GuestSessionID = null;
            }
            await _db.SaveChangesAsync();
        }

        // ===== KIỂM TRA VOUCHER =====
        public async Task<KiemTraVoucherResponse> KiemTraVoucherAsync(int userId, KiemTraVoucherRequest req)
        {
            var user = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == userId);
            if (user == null) throw new NghiepVuException("Tài khoản không tồn tại.");

            var items = await _db.SanPhamItems.Include(x => x.ModelSanPham)
                .Where(x => req.ItemIDs.Contains(x.ItemID)).ToListAsync();
            
            decimal tongTienHang = items.Sum(x => x.GiaFlashSale ?? x.GiaBan);
            
            var diaChi = await _db.DiaChis.FirstOrDefaultAsync(x => x.DiaChiID == req.DiaChiID && x.UserID == userId);
            decimal phiShip = 0;
            if (diaChi != null)
            {
                bool coLaptop = items.Any(it => LaLaptop(it.ModelSanPham));
                phiShip = TinhPhiShip(req.LoaiVanChuyen, diaChi.Tinh, coLaptop);
            }

            try
            {
                // Gọi ApDungVoucherAsync để tính toán, nó sẽ tăng SoLuongDaDung++ trong object memory,
                // nhưng do ta KHÔNG gọi SaveChangesAsync(), DB sẽ không bị trừ lượt sử dụng!
                (Voucher? voucher, decimal giamVoucher) = await ApDungVoucherAsync(req.MaVoucher, userId, user, tongTienHang, phiShip);
                
                return new KiemTraVoucherResponse
                {
                    GiaTriGiam = giamVoucher,
                    ThongBao = giamVoucher > 0 ? $"Áp dụng thành công! Giảm {giamVoucher:N0}đ." : "Mã không có hiệu lực với đơn này."
                };
            }
            catch (NghiepVuException ex)
            {
                return new KiemTraVoucherResponse { GiaTriGiam = 0, ThongBao = ex.Message };
            }
        }

        // ===== ĐƠN ONLINE =====
        public async Task<(DonHangResponse donHang, decimal cocCODCanDong)> TaoDonHangAsync(int userId, TaoDonHangRequest req)
        {
            var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == userId);
            var diaChi = await _db.DiaChis.FirstOrDefaultAsync(x => x.DiaChiID == req.DiaChiID && x.UserID == userId);
            if (diaChi == null) throw new NghiepVuException("Địa chỉ giao hàng không hợp lệ."); // chống IDOR địa chỉ

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var items = await _db.SanPhamItems
                    .Include(x => x.ModelSanPham).ThenInclude(m => m.DanhMucSanPham)
                    .Where(x => req.ItemIDs.Contains(x.ItemID)).ToListAsync();
                if (items.Count != req.ItemIDs.Distinct().Count()) throw new NghiepVuException("Có sản phẩm không tồn tại.");

                DatCoc? datCoc = null;
                if (req.DatCocID.HasValue)
                {
                    datCoc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == req.DatCocID && x.UserID == userId && x.TrangThai == TrangThaiDatCoc.DangGiu);
                    if (datCoc == null) throw new NghiepVuException("Đặt cọc không hợp lệ hoặc đã hết hạn.");
                    if (!req.ItemIDs.Contains(datCoc.ItemID)) throw new NghiepVuException("Đơn phải chứa đúng máy đã đặt cọc.");
                }

                decimal tongTienHang = 0;
                foreach (var item in items)
                {
                    // Máy đã xóa mềm hoặc đang tạm ẩn thì không được bán, kể cả khi TrangThai vẫn còn là DangBan.
                    if (item.DaXoa || item.BiAn)
                        throw new NghiepVuException($"Máy {item.ImeiSerial} hiện không còn được bán.");

                    bool hopLe = item.TrangThai == TrangThaiSanPham.DangBan
                              || (datCoc != null && item.ItemID == datCoc.ItemID && item.TrangThai == TrangThaiSanPham.DatCocGiu);
                    if (!hopLe) throw new NghiepVuException($"Máy {item.ImeiSerial} vừa được khách khác mua hoặc giữ.");
                    item.TrangThai = TrangThaiSanPham.GiuThanhToan; // Soft Reserve — chỉ giữ ở bước thanh toán
                    tongTienHang += item.GiaFlashSale ?? item.GiaBan; // Backend tự tính giá
                }

                bool coLaptop = items.Any(it => LaLaptop(it.ModelSanPham));
                decimal phiShip = TinhPhiShip(req.LoaiVanChuyen, diaChi.Tinh, coLaptop);
                (Voucher? voucher, decimal giamVoucher) = await ApDungVoucherAsync(req.MaVoucher, userId, user, tongTienHang, phiShip);

                int diemDung = Math.Clamp(req.DiemSuDung, 0, user.DiemTichLuy);
                if (diemDung > 0)
                {
                    user.DiemTichLuy -= diemDung; // giữ chỗ điểm — hủy đơn sẽ hoàn
                    _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                    { UserID = userId, SoDiemThayDoi = -diemDung, LoaiGiaoDich = LoaiGiaoDichDiem.DungThanhToan, GhiChu = "Dùng điểm thanh toán" });
                }

                decimal tienCoc = datCoc?.SoTienCoc ?? 0;
                decimal tongThanhToan = Math.Max(0, tongTienHang + phiShip - giamVoucher - diemDung * 1000 - tienCoc);

                // ===== NGHIỆP VỤ CHỐNG RỦI RO COD =====
                // CẶN TRÊN: Đơn hàng > 100 triệu tuyệt đối KHÔNG cho giao COD
                if (req.PhuongThucThanhToan == PhuongThucThanhToan.COD && tongTienHang > NGUONG_TOI_DA_COD)
                {
                    throw new NghiepVuException($"Đơn hàng có giá trị cực lớn ({tongTienHang:N0}đ > {NGUONG_TOI_DA_COD:N0}đ) không hỗ trợ giao hàng COD. Vui lòng thanh toán trực tuyến 100% qua VNPay hoặc liên hệ Hotline Shop: 0937 611 667 để được hỗ trợ.");
                }

                // Đơn COD lớn hơn ngưỡng (> 20 triệu) bắt buộc tiền cọc phải đạt mức tối thiểu.
                // Nếu khách cọc lẻ quá ít (VD cọc máy 500k nhưng mua đơn 50 triệu) -> Bắt buộc đóng bù phần thiếu qua VNPay.
                decimal cocMinThieu = Math.Max(300_000, Math.Min(1_500_000, Math.Ceiling(tongTienHang * TY_LE_COC_TOI_THIEU)));
                decimal cocCODCanDong = 0;
                if (req.PhuongThucThanhToan == PhuongThucThanhToan.COD && tongTienHang > NGUONG_BAT_COC_COD && tienCoc < cocMinThieu)
                {
                    cocCODCanDong = cocMinThieu - tienCoc;
                    var mayDatNhat = items.OrderByDescending(x => x.GiaFlashSale ?? x.GiaBan).First();
                    if (datCoc != null)
                    {
                        datCoc.SoTienCoc += cocCODCanDong;
                        datCoc.GhiChuChinhSach += $" | Bổ sung cọc COD cho đơn lớn: {cocCODCanDong:N0}đ";
                    }
                    else
                    {
                        var cocMoi = new DatCoc
                        {
                            UserID = userId,
                            ItemID = mayDatNhat.ItemID,
                            SoTienCoc = cocCODCanDong,
                            ThoiHanGiu = DateTime.UtcNow.AddHours(48),
                            GhiChuChinhSach = $"Cọc tự động cho đơn COD > {NGUONG_BAT_COC_COD:N0}đ"
                        };
                        _db.DatCocs.Add(cocMoi);
                        datCoc = cocMoi;
                    }
                    mayDatNhat.TrangThai = TrangThaiSanPham.DatCocGiu;
                    await _db.SaveChangesAsync();

                    tienCoc += cocCODCanDong;
                    tongThanhToan = Math.Max(0, tongTienHang + phiShip - giamVoucher - diemDung * 1000 - tienCoc);
                }

                var don = new DonHang
                {
                    UserID = userId, DiaChiID = req.DiaChiID, VoucherID = voucher?.VoucherID, DatCocID = datCoc?.DatCocID,
                    TongTienHang = tongTienHang, PhiVanChuyen = phiShip,
                    GiaTriGiamVoucher = giamVoucher > 0 ? giamVoucher : null,
                    DiemSuDung = diemDung > 0 ? diemDung : null, TongThanhToan = tongThanhToan,
                    PhuongThucThanhToan = req.PhuongThucThanhToan, LoaiVanChuyen = req.LoaiVanChuyen,
                    GhiChuKhach = req.GhiChu, NguonTaoDon = NguonTaoDon.Web
                };
                foreach (var item in items)
                    don.ChiTietList.Add(new ChiTietDonHang
                    { ItemID = item.ItemID, GiaThanhToanThucTe = item.GiaFlashSale ?? item.GiaBan, ImeiSnapshot = item.ImeiSerial });

                _db.DonHangs.Add(don);
                await _db.SaveChangesAsync();
                var dongGio = await _db.GioHangs.Where(x => x.UserID == userId && req.ItemIDs.Contains(x.ItemID)).ToListAsync();
                _db.GioHangs.RemoveRange(dongGio);
                NhatKyHelper.Ghi(_db, userId, "DONHANG", don.DonHangID, "TAO_DON", null, $"Tong={tongThanhToan}");
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                var response = await LayChiTietAsync(don.DonHangID, userId, false);
                // Trả thêm flag cọc COD để Controller biết cần tạo VNPay URL cho tiền cọc
                return (response, cocCODCanDong);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new NghiepVuException("Sản phẩm vừa được khách khác thao tác. Tải lại và thử lại."); // rowversion chống bán trùng
            }
        }

        /// <summary>Mô phỏng webhook cổng thanh toán — thay bằng VNPay sandbox khi tích hợp thật.</summary>
        public async Task<DonHangResponse> ThanhToanGiaLapAsync(int userId, int donHangId)
        {
            var don = await TimDonAsync(donHangId);
            if (don.UserID != userId) throw new NghiepVuException("Không tìm thấy đơn hàng của bạn.");
            if (don.TrangThaiDonHang != TrangThaiDonHang.ChoThanhToan)
                throw new NghiepVuException("Đơn không ở trạng thái chờ xử lý.");

            don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan; // VNPay giả lập: đã thu tiền
            don.TrangThaiDonHang = TrangThaiDonHang.DangGiao;               // trả tiền xong -> giao luôn
            don.MaVanDon = "VNP" + DateTime.UtcNow.ToString("yyMMddHHmmss");

            var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
            var items = await _db.SanPhamItems.Where(x => itemIds.Contains(x.ItemID)).ToListAsync();
            items.ForEach(x => { x.TrangThai = TrangThaiSanPham.DaBan; x.NgayBanCuoi = DateTime.UtcNow; });
            if (don.DatCocID.HasValue)
            {
                var coc = await _db.DatCocs.FirstAsync(x => x.DatCocID == don.DatCocID);
                coc.TrangThai = TrangThaiDatCoc.DaChuyenThanhDon;
            }
            NhatKyHelper.Ghi(_db, userId, "DONHANG", donHangId, "THANH_TOAN_VNPAY", "DangXuLy", "DangGiao");
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, userId, false);
        }

        // [Thêm cho VNPay] Xử lý khi VNPay trả về kết quả thanh toán THÀNH CÔNG (Webhook)
        // Giải thích: Hệ thống VNPay gọi về không mang theo token đăng nhập của khách,
        // nên ta không check userId, chỉ tìm theo donHangId do VNPay trả về (TxnRef).
        public async Task HoanTatThanhToanVNPayAsync(int donHangId)
        {
            var don = await TimDonAsync(donHangId);
            // Nếu đơn đã thanh toán rồi thì bỏ qua (tránh trùng lặp khi VNPay gọi nhiều lần)
            if (don.TrangThaiThanhToan == TrangThaiThanhToanDonHang.DaThanhToan) return;
            
            // Khách thanh toán muộn, đơn đã bị Batch Job hủy -> chuyển sang Chờ hoàn tiền
            if (don.TrangThaiDonHang == TrangThaiDonHang.DaHuy)
            {
                don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan;
                don.TrangThaiDonHang = TrangThaiDonHang.DaHuyChoHoanTien;
                NhatKyHelper.Ghi(_db, null, "DONHANG", donHangId, "VNPay_IPN_THU_TIEN_MUON", "DaHuy", "DaHuyChoHoanTien");
                await _db.SaveChangesAsync();
                return;
            }

            // 1. Cập nhật trạng thái đơn hàng (Đã thu tiền & Đang giao)
            don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan;
            don.TrangThaiDonHang = TrangThaiDonHang.DangGiao;
            don.MaVanDon = "VNP" + DateTime.UtcNow.ToString("yyMMddHHmmss");

            // 2. Đổi trạng thái máy thành Đã bán (đã chốt thu tiền)
            var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
            var items = await _db.SanPhamItems.Where(x => itemIds.Contains(x.ItemID)).ToListAsync();
            items.ForEach(x => { x.TrangThai = TrangThaiSanPham.DaBan; x.NgayBanCuoi = DateTime.UtcNow; });

            // 3. Nếu đơn có cọc trước thì chuyển trạng thái cọc thành Đã chuyển thành đơn
            if (don.DatCocID.HasValue)
            {
                var coc = await _db.DatCocs.FirstAsync(x => x.DatCocID == don.DatCocID);
                coc.TrangThai = TrangThaiDatCoc.DaChuyenThanhDon;
            }
            
            // 4. Lưu lịch sử hệ thống
            NhatKyHelper.Ghi(_db, don.UserID, "DONHANG", donHangId, "VNPay_IPN_THU_TIEN", "ChoThanhToan", "DangGiao");
            await _db.SaveChangesAsync();
        }

        /// <summary>Cọc COD thanh toán VNPay thành công → Đơn COD sẵn sàng giao (DaXacNhan).</summary>
        public async Task HoanTatCocCODAsync(int donHangId)
        {
            var don = await TimDonAsync(donHangId);
            if (don.TrangThaiDonHang == TrangThaiDonHang.DaHuy) return; // đơn đã bị hủy trước đó

            // 1. Chuyển đơn từ ChoThanhToan → DaXacNhan (COD sẵn sàng xử lý & giao)
            don.TrangThaiDonHang = TrangThaiDonHang.DaXacNhan;
            // Thanh toán vẫn là ChoThanhToan vì COD chưa thu tiền hàng — chỉ thu cọc

            // 2. Cọc đã thanh toán → chuyển trạng thái cọc
            if (don.DatCocID.HasValue)
            {
                var coc = await _db.DatCocs.FirstAsync(x => x.DatCocID == don.DatCocID);
                coc.TrangThai = TrangThaiDatCoc.DaChuyenThanhDon;
            }

            // 3. Ghi nhật ký
            NhatKyHelper.Ghi(_db, don.UserID, "DONHANG", donHangId, "COC_COD_VNPAY_OK", "ChoThanhToan", "DaXacNhan");
            await _db.SaveChangesAsync();
        }

        public async Task<DonHangResponse?> KiemTraDonChuaThanhToanAsync(int userId)
        {
            var don = await _db.DonHangs
                .OrderByDescending(x => x.NgayTaoDon)
                .FirstOrDefaultAsync(x => x.UserID == userId && x.TrangThaiDonHang == TrangThaiDonHang.ChoThanhToan);
            if (don == null) return null;
            return await LayChiTietAsync(don.DonHangID, userId, false);
        }

        public async Task<DonHangResponse> LayChiTietAsync(int donHangId, int userId, bool laNhanVien)
        {
            var don = await TimDonAsync(donHangId);
            if (!laNhanVien && don.UserID != userId) throw new NghiepVuException("Không tìm thấy đơn hàng của bạn."); // IDOR
            return ChuyenSangResponse(don);
        }

        public async Task<List<DonHangResponse>> LayDonCuaToiAsync(int userId)
        {
            var list = await _db.DonHangs.Include(x => x.DiaChi).Include(x => x.DatCoc).Include(x => x.ChiTietList).ThenInclude(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Where(x => x.UserID == userId).OrderByDescending(x => x.NgayTaoDon).ToListAsync();

            // Nạp thông tin đánh giá cũ của user
            var dsDanhGia = await _db.DanhGias.Where(x => x.UserID == userId).ToListAsync();
            var dictDG = dsDanhGia.ToDictionary(x => x.ChiTietDonHangID, x => x);

            // Nạp lý do hủy từ NhatKyHeThongs cho các đơn đã bị hủy
            var donHuyIds = list.Where(x => x.TrangThaiDonHang == TrangThaiDonHang.DaHuy || x.TrangThaiDonHang == TrangThaiDonHang.DaHuyChoHoanTien)
                .Select(x => x.DonHangID).ToList();

            var dictLyDoHuy = new Dictionary<int, string>();
            if (donHuyIds.Count > 0)
            {
                var nhatKys = await _db.NhatKyHanhDongs
                    .Where(n => n.BangThayDoi == "DONHANG" && n.RecordID.HasValue && donHuyIds.Contains(n.RecordID.Value) && (n.HanhDong.Contains("HUY") || n.HanhDong.Contains("CANCEL")))
                    .OrderByDescending(n => n.ThoiGian)
                    .ToListAsync();

                foreach (var id in donHuyIds)
                {
                    var nk = nhatKys.FirstOrDefault(n => n.RecordID == id);
                    if (nk != null && !string.IsNullOrWhiteSpace(nk.GiaTriMoi))
                    {
                        dictLyDoHuy[id] = nk.GiaTriMoi;
                    }
                }
            }

            return list.Select(x => {
                var res = ChuyenSangResponse(x);
                if (dictLyDoHuy.TryGetValue(x.DonHangID, out var lyDo))
                {
                    res.LyDoHuy = lyDo;
                }

                foreach (var ct in res.ChiTiet)
                {
                    if (dictDG.TryGetValue(ct.ChiTietDonHangID, out var dg))
                    {
                        ct.DaDanhGia = true;
                        ct.SoSaoDaDanhGia = dg.SoSao;
                        ct.NoiDungDaDanhGia = dg.NoiDung;
                        ct.UrlMediaDaDanhGia = dg.UrlMedia;
                    }
                }
                return res;
            }).ToList();
        }

        public async Task<PhanTrangResponse<DonHangResponse>> LayTatCaAsync(TrangThaiDonHang? trangThai, int trang, int kichThuoc)
        {
            var query = _db.DonHangs.Include(x => x.DiaChi).Include(x => x.DatCoc).Include(x => x.ChiTietList).ThenInclude(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham).AsQueryable();
            if (trangThai.HasValue) query = query.Where(x => x.TrangThaiDonHang == trangThai.Value);
            kichThuoc = Math.Clamp(kichThuoc, 1, 100); trang = Math.Max(1, trang);
            int tong = await query.CountAsync();
            var list = await query.OrderByDescending(x => x.NgayTaoDon).Skip((trang - 1) * kichThuoc).Take(kichThuoc).ToListAsync();
            return new PhanTrangResponse<DonHangResponse>
            { DanhSach = list.Select(ChuyenSangResponse).ToList(), TongSo = tong, Trang = trang, KichThuocTrang = kichThuoc };
        }

        public async Task<DonHangResponse> CapNhatTrangThaiAsync(int donHangId, int nhanVienId, CapNhatTrangThaiDonRequest req)
        {
            var don = await TimDonAsync(donHangId);

            var chuyenHopLe = new Dictionary<TrangThaiDonHang, TrangThaiDonHang[]>
            {
                // Admin duyệt đơn: chuyển Đang giao hoặc Hủy trực tiếp
                [TrangThaiDonHang.ChoThanhToan] = new[] { TrangThaiDonHang.DangGiao, TrangThaiDonHang.DaHuy },
                [TrangThaiDonHang.DaXacNhan] = new[] { TrangThaiDonHang.DangGiao, TrangThaiDonHang.DaHuy },
                [TrangThaiDonHang.DangChuanBi] = new[] { TrangThaiDonHang.DangGiao, TrangThaiDonHang.DaHuy },
                // Đang giao -> Đã giao (khách nhận), hoặc Admin Hủy trực tiếp (nhả máy, thông báo hotline)
                [TrangThaiDonHang.DangGiao] = new[] { TrangThaiDonHang.DaGiao, TrangThaiDonHang.DaHuy },
            };
            if (!chuyenHopLe.TryGetValue(don.TrangThaiDonHang, out var dichHopLe) || !dichHopLe.Contains(req.TrangThaiMoi))
                throw new NghiepVuException($"Không thể chuyển từ {don.TrangThaiDonHang} sang {req.TrangThaiMoi}.");

            string cu = don.TrangThaiDonHang.ToString();

            if (req.TrangThaiMoi == TrangThaiDonHang.DangGiao)
            {
                // Admin duyệt đơn COD -> chốt bán máy, gán mã vận đơn.
                don.MaVanDon = string.IsNullOrWhiteSpace(req.MaVanDon) ? "GH" + DateTime.UtcNow.ToString("yyMMddHHmmss") : req.MaVanDon;
                var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
                var items = await _db.SanPhamItems.Where(x => itemIds.Contains(x.ItemID)).ToListAsync();
                items.ForEach(x => { x.TrangThai = TrangThaiSanPham.DaBan; x.NgayBanCuoi = DateTime.UtcNow; });
                if (don.DatCocID.HasValue)
                {
                    var coc = await _db.DatCocs.FirstAsync(x => x.DatCocID == don.DatCocID);
                    coc.TrangThai = TrangThaiDatCoc.DaChuyenThanhDon;
                }
            }
            else if (req.TrangThaiMoi == TrangThaiDonHang.DaHuy)
            {
                // Admin hủy đơn trực tiếp -> nhả máy về DangBan ngay lập tức, đính kèm Hotline liên hệ
                string thongTinHotline = "[Shop hủy đơn]: " + (string.IsNullOrWhiteSpace(req.LyDo) ? "Có sự cố đơn hàng." : req.LyDo) + " | Liên hệ Hotline: 0909 123 456 để được hỗ trợ.";
                don.GhiChuKhach = string.IsNullOrWhiteSpace(don.GhiChuKhach) ? thongTinHotline : $"{don.GhiChuKhach} | {thongTinHotline}";

                await NhaMayVaHoanAsync(don, req.LyDo ?? "Admin hủy đơn");

                if (don.TrangThaiThanhToan == TrangThaiThanhToanDonHang.DaThanhToan)
                    req.TrangThaiMoi = TrangThaiDonHang.DaHuyChoHoanTien; // nếu đã trả tiền -> chờ admin hoàn tiền
            }
            else if (req.TrangThaiMoi == TrangThaiDonHang.DaGiao)
            {
                // Nhận hàng: COD coi như đã thu tiền.
                don.NgayGiao = DateTime.UtcNow;
                don.NgayHoanTat = DateTime.UtcNow; // Đã giao = Hoàn tất đối với doanh thu
                if (don.TrangThaiThanhToan != TrangThaiThanhToanDonHang.DaThanhToan)
                    don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan; // thu tiền COD khi giao

                // Khôi phục logic: Cập nhật chi tiêu, hạng, điểm và đóng ký gửi
                var khach = await _db.NguoiDungs.FirstAsync(x => x.UserID == don.UserID);
                khach.TongChiTieu += don.TongThanhToan;
                khach.HangThanhVien = TinhHang(khach.TongChiTieu);
                int diemCong = (int)(don.TongThanhToan * TiLeDiem(khach.HangThanhVien.Value) / 1000);
                if (diemCong > 0)
                {
                    khach.DiemTichLuy += diemCong;
                    don.DiemTichLuyNhan = diemCong;
                    _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                    { UserID = don.UserID, SoDiemThayDoi = diemCong, LoaiGiaoDich = LoaiGiaoDichDiem.CongKhiMua, DonHangID = donHangId, GhiChu = "Cộng điểm khi hoàn tất đơn" });
                }
                var itemIdsDon = don.ChiTietList.Select(x => x.ItemID).ToList();
                var hopDongKG = await _db.HopDongKyGuis.Where(x => itemIdsDon.Contains(x.ItemID) && x.TrangThai == TrangThaiHopDongKyGui.DangKyGui).ToListAsync();
                hopDongKG.ForEach(x => x.TrangThai = TrangThaiHopDongKyGui.DaBanXong);
            }

            don.TrangThaiDonHang = req.TrangThaiMoi;
            NhatKyHelper.Ghi(_db, nhanVienId, "DONHANG", donHangId, "DOI_TRANG_THAI", cu, req.TrangThaiMoi.ToString());
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, 0, true);
        }

        public async Task<DonHangResponse> XacNhanDaNhanAsync(int donHangId, int? userId, bool laNhanVien)
        {
            var don = await TimDonAsync(donHangId);
            if (!laNhanVien && don.UserID != userId)
                throw new NghiepVuException("Không tìm thấy đơn hàng của bạn.");
            if (don.TrangThaiDonHang != TrangThaiDonHang.DangGiao)
                throw new NghiepVuException("Chỉ xác nhận nhận hàng khi đơn đang giao.");

            don.TrangThaiDonHang = TrangThaiDonHang.DaGiao;
            don.NgayGiao = DateTime.UtcNow;
            don.NgayHoanTat = DateTime.UtcNow; // nhận hàng = hoàn tất (tính doanh thu theo mốc này)
            if (don.TrangThaiThanhToan != TrangThaiThanhToanDonHang.DaThanhToan)
                don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan; // COD: nhận hàng = đã thu tiền

            // Nhận hàng = hoàn tất luôn: cộng chi tiêu + hạng + điểm cho khách (giữ trạng thái Đã giao).
            var khach = await _db.NguoiDungs.FirstAsync(x => x.UserID == don.UserID);
            khach.TongChiTieu += don.TongThanhToan;
            khach.HangThanhVien = TinhHang(khach.TongChiTieu);
            int diemCong = (int)(don.TongThanhToan * TiLeDiem(khach.HangThanhVien.Value) / 1000);
            if (diemCong > 0)
            {
                khach.DiemTichLuy += diemCong;
                don.DiemTichLuyNhan = diemCong;
                _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                { UserID = don.UserID, SoDiemThayDoi = diemCong, LoaiGiaoDich = LoaiGiaoDichDiem.CongKhiMua, DonHangID = donHangId, GhiChu = "Cộng điểm khi nhận hàng" });
            }
            var itemIdsDon = don.ChiTietList.Select(x => x.ItemID).ToList();
            var hopDongKG = await _db.HopDongKyGuis.Where(x => itemIdsDon.Contains(x.ItemID) && x.TrangThai == TrangThaiHopDongKyGui.DangKyGui).ToListAsync();
            hopDongKG.ForEach(x => x.TrangThai = TrangThaiHopDongKyGui.DaBanXong);

            NhatKyHelper.Ghi(_db, userId, "DONHANG", donHangId, "XAC_NHAN_NHAN", "DangGiao", "DaGiao");
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, userId ?? 0, laNhanVien);
        }

        /// <summary>Admin yêu cầu hủy đơn ĐANG GIAO -> "Chờ khách xác nhận hủy". Chưa nhả máy vội.</summary>
        public async Task<DonHangResponse> YeuCauHuyAsync(int donHangId, int nhanVienId, string lyDo)
        {
            var don = await TimDonAsync(donHangId);
            if (don.TrangThaiDonHang != TrangThaiDonHang.DangGiao)
                throw new NghiepVuException("Chỉ yêu cầu hủy được đơn đang giao.");
            don.TrangThaiDonHang = TrangThaiDonHang.ChoXacNhanHuy;
            don.GhiChuKhach = string.IsNullOrWhiteSpace(don.GhiChuKhach)
                ? $"[Shop yêu cầu hủy] {lyDo}"
                : don.GhiChuKhach + $" | [Shop yêu cầu hủy] {lyDo}";
            NhatKyHelper.Ghi(_db, nhanVienId, "DONHANG", donHangId, "YEU_CAU_HUY", "DangGiao", "ChoXacNhanHuy");
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, 0, true);
        }

        /// <summary>Khách phản hồi yêu cầu hủy. dongY=true -> hủy; false -> quay lại đang giao.</summary>
        public async Task<DonHangResponse> KhachXacNhanHuyAsync(int donHangId, int userId, bool dongY)
        {
            var don = await TimDonAsync(donHangId);
            if (don.UserID != userId) throw new NghiepVuException("Không tìm thấy đơn hàng của bạn.");
            if (don.TrangThaiDonHang != TrangThaiDonHang.ChoXacNhanHuy)
                throw new NghiepVuException("Đơn không ở trạng thái chờ xác nhận hủy.");

            if (!dongY)
            {
                don.TrangThaiDonHang = TrangThaiDonHang.DangGiao;
                NhatKyHelper.Ghi(_db, userId, "DONHANG", donHangId, "TU_CHOI_HUY", "ChoXacNhanHuy", "DangGiao");
                await _db.SaveChangesAsync();
                return await LayChiTietAsync(donHangId, userId, false);
            }

            await NhaMayVaHoanAsync(don, "Khách đồng ý hủy theo yêu cầu shop");
            if (don.TrangThaiThanhToan == TrangThaiThanhToanDonHang.DaThanhToan)
                don.TrangThaiDonHang = TrangThaiDonHang.DaHuyChoHoanTien;
            else
                don.TrangThaiDonHang = TrangThaiDonHang.DaHuy;
            NhatKyHelper.Ghi(_db, userId, "DONHANG", donHangId, "DONG_Y_HUY", "ChoXacNhanHuy", don.TrangThaiDonHang.ToString());
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, userId, false);
        }

        /// <summary>Admin bấm "Đã hoàn tiền" cho đơn DaHuyChoHoanTien -> chuyển Đã hủy hẳn.</summary>
        public async Task<DonHangResponse> XacNhanHoanTienAsync(int donHangId, int nhanVienId)
        {
            var don = await TimDonAsync(donHangId);
            if (don.TrangThaiDonHang != TrangThaiDonHang.DaHuyChoHoanTien)
                throw new NghiepVuException("Đơn không ở trạng thái chờ hoàn tiền.");
            don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaHoanTien;
            don.TrangThaiDonHang = TrangThaiDonHang.DaHuy;
            NhatKyHelper.Ghi(_db, nhanVienId, "DONHANG", donHangId, "DA_HOAN_TIEN", "DaHuyChoHoanTien", "DaHuy");
            await _db.SaveChangesAsync();
            return await LayChiTietAsync(donHangId, 0, true);
        }

        public async Task HuyDonAsync(int donHangId, int? userId, string lyDo)
        {
            var don = await TimDonAsync(donHangId);
            if (userId.HasValue && don.UserID != userId) throw new NghiepVuException("Không tìm thấy đơn hàng của bạn.");
            // Chỉ hủy khi đơn còn "Đang xử lý" (chưa được duyệt đi giao).
            if (don.TrangThaiDonHang != TrangThaiDonHang.ChoThanhToan)
                throw new NghiepVuException("Đơn đã được duyệt giao, không thể hủy. Vui lòng liên hệ shop.");
            don.TrangThaiDonHang = TrangThaiDonHang.DaHuy;
            don.GhiChuKhach = string.IsNullOrWhiteSpace(don.GhiChuKhach)
                ? $"[Shop hủy đơn]: {lyDo}"
                : don.GhiChuKhach + $" | [Shop hủy đơn]: {lyDo}";
            await NhaMayVaHoanAsync(don, lyDo);
            NhatKyHelper.Ghi(_db, userId, "DONHANG", donHangId, "HUY_DON", null, lyDo);
            await _db.SaveChangesAsync();
        }

        private async Task NhaMayVaHoanAsync(DonHang don, string lyDo)
        {
            var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
            var items = await _db.SanPhamItems.Where(x => itemIds.Contains(x.ItemID)).ToListAsync();

            // Nếu đơn hàng có cọc chưa được hoàn tất (vẫn đang DangGiu - tức cọc COD chưa trả tiền qua VNPay)
            if (don.DatCocID.HasValue)
            {
                var coc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == don.DatCocID);
                if (coc != null && coc.TrangThai == TrangThaiDatCoc.DangGiu)
                {
                    coc.TrangThai = TrangThaiDatCoc.HuyMatCoc; // hủy cọc chưa trả tiền
                }
            }

            // Trả lại trạng thái máy về DangBan (Bán bình thường)
            items.ForEach(x => x.TrangThai = TrangThaiSanPham.DangBan);

            if (don.DiemSuDung is > 0)
            {
                var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == don.UserID);
                user.DiemTichLuy += don.DiemSuDung.Value;
                _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                { UserID = don.UserID, SoDiemThayDoi = don.DiemSuDung.Value, LoaiGiaoDich = LoaiGiaoDichDiem.HoanLaiKhiHuyDon, DonHangID = don.DonHangID, GhiChu = lyDo });
            }
            if (don.VoucherID.HasValue)
            {
                var voucher = await _db.Vouchers.FirstAsync(x => x.VoucherID == don.VoucherID);
                if (voucher.SoLuongDaDung > 0) voucher.SoLuongDaDung--;
            }
        }


        /// <summary>Hoàn tất đơn: cộng điểm theo hạng, cập nhật chi tiêu + hạng, đóng ký gửi. Điểm CHỈ cộng ở đây — chống trục lợi VIP.</summary>
        public async Task HoanTatDonAsync(int donHangId)
        {
            var don = await TimDonAsync(donHangId);
            if (don.TrangThaiDonHang != TrangThaiDonHang.DaGiao) throw new NghiepVuException("Chỉ hoàn tất được đơn Đã giao.");
            don.TrangThaiDonHang = TrangThaiDonHang.HoanTat;
            don.NgayHoanTat = DateTime.UtcNow;

            var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == don.UserID);
            user.TongChiTieu += don.TongThanhToan;
            user.HangThanhVien = TinhHang(user.TongChiTieu);
            int diem = (int)(don.TongThanhToan * TiLeDiem(user.HangThanhVien.Value) / 1000);
            if (diem > 0)
            {
                user.DiemTichLuy += diem;
                don.DiemTichLuyNhan = diem;
                _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                { UserID = don.UserID, SoDiemThayDoi = diem, LoaiGiaoDich = LoaiGiaoDichDiem.CongKhiMua, DonHangID = donHangId, GhiChu = "Cộng điểm đơn hoàn tất" });
            }
            var itemIds = don.ChiTietList.Select(x => x.ItemID).ToList();
            var hopDong = await _db.HopDongKyGuis.Where(x => itemIds.Contains(x.ItemID) && x.TrangThai == TrangThaiHopDongKyGui.DangKyGui).ToListAsync();
            hopDong.ForEach(x => x.TrangThai = TrangThaiHopDongKyGui.DaBanXong); // chủ hàng ký gửi chờ nhận tiền
            await _db.SaveChangesAsync();
        }

        // ===== POS TẠI QUẦY =====
        public async Task<DonHangResponse> TaoDonTaiQuayAsync(int nhanVienId, TaoDonTaiQuayRequest req)
        {
            // var ca = await _db.CaLamViecs.FirstOrDefaultAsync(x => x.NhanVienID == nhanVienId && x.TrangThai == TrangThaiCaLamViec.DangMo);
            // if (ca == null) throw new NghiepVuException("Bạn chưa mở ca làm việc — mở ca trước khi bán tại quầy.");
            if (req.PhuongThucThanhToan != PhuongThucThanhToan.TienMat && req.PhuongThucThanhToan != PhuongThucThanhToan.ChuyenKhoan)
                throw new NghiepVuException("Đơn tại quầy chỉ nhận Tiền mặt hoặc Chuyển khoản.");
            int khachId = req.KhachUserID ?? 0;
            if (khachId == 0)
            {
                if (!string.IsNullOrWhiteSpace(req.SdtKhach))
                {
                    var u = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.SoDienThoai == req.SdtKhach);
                    if (u == null)
                    {
                        u = new NguoiDung { 
                            HoTen = req.TenKhach ?? "Khách vãng lai", 
                            SoDienThoai = req.SdtKhach, 
                            // Dùng SĐT làm mật khẩu để bảo mật hơn
                            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.SdtKhach) 
                        };
                        _db.NguoiDungs.Add(u);
                        await _db.SaveChangesAsync();
                    }
                    khachId = u.UserID;
                }
                else
                {
                    khachId = await LayHoacTaoKhachLeAsync();
                }
            }

            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var items = await _db.SanPhamItems.Where(x => req.ImeiSerials.Contains(x.ImeiSerial)).ToListAsync();
                if (items.Count != req.ImeiSerials.Distinct().Count()) throw new NghiepVuException("Có IMEI không tồn tại — kiểm tra lại máy quét.");

                DatCoc? datCoc = null;
                if (req.DatCocID.HasValue)
                {
                    datCoc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == req.DatCocID && x.TrangThai == TrangThaiDatCoc.DangGiu);
                    if (datCoc == null) throw new NghiepVuException("Đặt cọc không hợp lệ hoặc đã hết hạn.");
                }

                decimal tongTienHang = 0;
                foreach (var item in items)
                {
                    bool hopLe = item.TrangThai == TrangThaiSanPham.DangBan
                              || (datCoc != null && item.ItemID == datCoc.ItemID && item.TrangThai == TrangThaiSanPham.DatCocGiu);
                    if (!hopLe) throw new NghiepVuException($"Máy {item.ImeiSerial} không bán được (trạng thái {item.TrangThai}).");
                    item.TrangThai = TrangThaiSanPham.DaBan; // tại quầy thu tiền xong giao máy luôn
                    item.NgayBanCuoi = DateTime.UtcNow;
                    tongTienHang += item.GiaFlashSale ?? item.GiaBan;
                }

                var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == khachId);
                (Voucher? voucher, decimal giamVoucher) = await ApDungVoucherAsync(req.MaVoucher, khachId, user, tongTienHang, 0);
                decimal tienCoc = datCoc?.SoTienCoc ?? 0;
                if (datCoc != null) datCoc.TrangThai = TrangThaiDatCoc.DaChuyenThanhDon;

                var don = new DonHang
                {
                    UserID = khachId, DiaChiID = null, VoucherID = voucher?.VoucherID, DatCocID = req.DatCocID, CaLamViecID = null,
                    TongTienHang = tongTienHang, PhiVanChuyen = 0,
                    GiaTriGiamVoucher = giamVoucher > 0 ? giamVoucher : null,
                    TongThanhToan = Math.Max(0, tongTienHang - giamVoucher - tienCoc),
                    PhuongThucThanhToan = req.PhuongThucThanhToan,
                    TrangThaiDonHang = TrangThaiDonHang.DaGiao, // khách cầm máy về ngay
                    TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaThanhToan,
                    LoaiVanChuyen = LoaiVanChuyen.TuDenLay, NguonTaoDon = NguonTaoDon.TaiQuay,
                    GhiChuKhach = req.GhiChu, NgayGiao = DateTime.UtcNow, NgayHoanTat = DateTime.UtcNow
                };

                // Cộng chi tiêu, hạng, điểm cho khách tại quầy
                user.TongChiTieu += don.TongThanhToan;
                user.HangThanhVien = TinhHang(user.TongChiTieu);
                int diemCong = (int)(don.TongThanhToan * TiLeDiem(user.HangThanhVien.Value) / 1000);
                if (diemCong > 0)
                {
                    user.DiemTichLuy += diemCong;
                    don.DiemTichLuyNhan = diemCong;
                    _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                    { UserID = khachId, SoDiemThayDoi = diemCong, LoaiGiaoDich = LoaiGiaoDichDiem.CongKhiMua, DonHang = don, GhiChu = "Cộng điểm mua tại quầy" });
                }

                var itemIds = items.Select(x => x.ItemID).ToList();
                var hopDongKG = await _db.HopDongKyGuis.Where(x => itemIds.Contains(x.ItemID) && x.TrangThai == TrangThaiHopDongKyGui.DangKyGui).ToListAsync();
                hopDongKG.ForEach(x => x.TrangThai = TrangThaiHopDongKyGui.DaBanXong);
                foreach (var item in items)
                    don.ChiTietList.Add(new ChiTietDonHang
                    { ItemID = item.ItemID, GiaThanhToanThucTe = item.GiaFlashSale ?? item.GiaBan, ImeiSnapshot = item.ImeiSerial });

                _db.DonHangs.Add(don);
                await _db.SaveChangesAsync();
                NhatKyHelper.Ghi(_db, nhanVienId, "DONHANG", don.DonHangID, "BAN_TAI_QUAY", null, $"Tong={don.TongThanhToan}");
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                return await LayChiTietAsync(don.DonHangID, 0, true);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new NghiepVuException("Máy vừa được thao tác ở nơi khác (web/quầy khác). Tải lại và thử lại.");
            }
        }

        // ===== private =====
        private async Task<DonHang> TimDonAsync(int donHangId)
        {
            var don = await _db.DonHangs.Include(x => x.DiaChi).Include(x => x.ChiTietList).ThenInclude(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.DatCoc).FirstOrDefaultAsync(x => x.DonHangID == donHangId);
            if (don == null) throw new NghiepVuException($"Không tìm thấy đơn hàng ID = {donHangId}");
            return don;
        }

        // ===== THIẾT KẾ MẠNG VẬN CHUYỂN: Local Distance Matrix Caching (Chương 3.10) =====
        // Vì sao dùng Bảng ma trận khoảng cách nội bộ thay vì gọi API Google Distance Matrix mỗi lần?
        // 1. Tối ưu tốc độ (Latency = 0.001ms): Khách đổi tỉnh là tính phí ngay, không phải chờ gọi mạng 1-2 giây.
        // 2. Chống tốn chi phí API: Google Maps API thu phí $0.005/lượt tra cứu.
        // 3. Chuẩn bị Tích hợp GHN/GHTK: Khi lên production thật, hệ thống sẽ kết nối với API Giao Hàng Nhanh 
        //    (https://online-gateway.ghn.vn/shiip/public-api/v2/shipping-order/fee) thông qua Token và DistrictID.
        // Khoảng cách đường bộ ước lượng (km) từ TP.HCM (Quận 8) tới 63 Tỉnh/Thành Việt Nam.
        private static readonly Dictionary<string, int> _kmTinh = new()
        {
            { "TP. Hồ Chí Minh", 8 },
            { "Bình Dương", 30 },
            { "Đồng Nai", 55 },
            { "Long An", 45 },
            { "Tây Ninh", 100 },
            { "Bà Rịa - Vũng Tàu", 95 },
            { "Bình Phước", 120 },
            { "Tiền Giang", 70 },
            { "Bến Tre", 85 },
            { "Vĩnh Long", 135 },
            { "Trà Vinh", 130 },
            { "Cần Thơ", 170 },
            { "Hậu Giang", 210 },
            { "Sóc Trăng", 230 },
            { "Đồng Tháp", 165 },
            { "An Giang", 245 },
            { "Kiên Giang", 250 },
            { "Bạc Liêu", 280 },
            { "Cà Mau", 350 },
            { "Lâm Đồng", 300 },
            { "Ninh Thuận", 340 },
            { "Bình Thuận", 200 },
            { "Đắk Nông", 250 },
            { "Đắk Lắk", 350 },
            { "Gia Lai", 540 },
            { "Kon Tum", 590 },
            { "Khánh Hòa", 450 },
            { "Phú Yên", 560 },
            { "Bình Định", 650 },
            { "Quảng Ngãi", 830 },
            { "Quảng Nam", 870 },
            { "Đà Nẵng", 950 },
            { "Thừa Thiên Huế", 1050 },
            { "Quảng Trị", 1120 },
            { "Quảng Bình", 1200 },
            { "Hà Tĩnh", 1350 },
            { "Nghệ An", 1400 },
            { "Thanh Hóa", 1560 },
            { "Ninh Bình", 1620 },
            { "Nam Định", 1650 },
            { "Hà Nam", 1650 },
            { "Thái Bình", 1680 },
            { "Hà Nội", 1700 },
            { "Hưng Yên", 1690 },
            { "Hải Dương", 1720 },
            { "Hải Phòng", 1750 },
            { "Quảng Ninh", 1800 },
            { "Bắc Ninh", 1720 },
            { "Bắc Giang", 1750 },
            { "Vĩnh Phúc", 1740 },
            { "Phú Thọ", 1780 },
            { "Thái Nguyên", 1780 },
            { "Hòa Bình", 1680 },
            { "Sơn La", 1850 },
            { "Điện Biên", 2000 },
            { "Lai Châu", 2050 },
            { "Lào Cai", 1990 },
            { "Yên Bái", 1850 },
            { "Tuyên Quang", 1830 },
            { "Hà Giang", 2000 },
            { "Cao Bằng", 2000 },
            { "Bắc Kạn", 1880 },
            { "Lạng Sơn", 1850 },
        };

        private static int KmCuaTinh(string? tinh)
        {
            if (string.IsNullOrWhiteSpace(tinh)) return 350;
            return _kmTinh.TryGetValue(tinh.Trim(), out int km) ? km : 350;
        }

        // Nhận diện laptop/máy tính (nặng) qua danh mục hoặc tên model. Còn lại tính như điện thoại.
        private static bool LaLaptop(ModelSanPham? model)
        {
            if (model == null) return false;
            string ten = ((model.DanhMucSanPham?.TenDanhMuc ?? "") + " " + (model.TenModel ?? "")).ToLower();
            string[] tuKhoa = { "laptop", "máy tính", "may tinh", "macbook", "thinkpad", "notebook", "ultrabook", "latitude", "elitebook", "probook", "vivobook", "zenbook" };
            return tuKhoa.Any(k => ten.Contains(k));
        }

        // Phí ship = phí cơ bản (đơn vị) + km(theo tỉnh) × đơn giá/km + phụ phí laptop.
        private static decimal TinhPhiShip(LoaiVanChuyen loai, string? tinh, bool coLaptop)
        {
            if (loai == LoaiVanChuyen.TuDenLay) return 0;
            int km = KmCuaTinh(tinh);
            (decimal coBan, decimal moiKm, decimal phuLaptop) = loai switch
            {
                LoaiVanChuyen.GHTK => (12000m, 22m, 15000m),
                LoaiVanChuyen.JT   => (14000m, 25m, 18000m),
                LoaiVanChuyen.GHN  => (15000m, 28m, 20000m),
                _                  => (15000m, 28m, 20000m),
            };
            return coBan + km * moiKm + (coLaptop ? phuLaptop : 0);
        }
        private async Task<(Voucher?, decimal)> ApDungVoucherAsync(string? maCode, int userId, NguoiDung user, decimal tienHang, decimal phiShip)
        {
            if (string.IsNullOrWhiteSpace(maCode)) return (null, 0);
            string codeClean = maCode.Trim().ToLower();
            var v = await _db.Vouchers.FirstOrDefaultAsync(x => x.MaCode.ToLower() == codeClean);
            var now = DateTime.UtcNow;
            if (v == null || !v.DangKichHoat || (v.NgayKetThuc != default && v.NgayKetThuc < now.AddDays(-1)))
                throw new NghiepVuException("Mã giảm giá không hợp lệ hoặc đã hết hạn.");
            if (v.DonToiThieu.HasValue && tienHang < v.DonToiThieu) throw new NghiepVuException($"Đơn tối thiểu {v.DonToiThieu:N0}đ mới dùng được mã.");
            if (v.HangApDung.HasValue && user.HangThanhVien != v.HangApDung) throw new NghiepVuException("Mã chỉ dành cho hạng thành viên khác.");
            if (v.SoLuongTong.HasValue && v.SoLuongDaDung >= v.SoLuongTong) throw new NghiepVuException("Mã đã hết lượt sử dụng.");
            if (v.SoLanMoiKhach.HasValue)
            {
                int daDung = await _db.DonHangs.CountAsync(x => x.UserID == userId && x.VoucherID == v.VoucherID && x.TrangThaiDonHang != TrangThaiDonHang.DaHuy);
                if (daDung >= v.SoLanMoiKhach) throw new NghiepVuException("Bạn đã dùng hết lượt cho mã này.");
            }
            v.SoLuongDaDung++; // giữ lượt ngay — rowversion chống 2 khách tranh lượt cuối; hủy đơn trả lượt
            decimal giam = v.LoaiGiam switch
            {
                LoaiGiamVoucher.SoTienCoDinh => v.GiaTriGiam,
                LoaiGiamVoucher.PhanTram => Math.Min(tienHang * v.GiaTriGiam / 100, v.GiamToiDa ?? decimal.MaxValue),
                LoaiGiamVoucher.Freeship => phiShip,
                _ => 0
            };
            return (v, giam);
        }

        private async Task<int> LayHoacTaoKhachLeAsync()
        {
            // Tài khoản hệ thống "Khách lẻ" cho khách vãng lai tại quầy — mật khẩu ngẫu nhiên, không ai đăng nhập được.
            const string sdtKhachLe = "0000000000";
            var khachLe = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.SoDienThoai == sdtKhachLe);
            if (khachLe != null) return khachLe.UserID;
            khachLe = new NguoiDung
            {
                SoDienThoai = sdtKhachLe, HoTen = "Khách lẻ tại quầy",
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                VaiTro = VaiTro.Khach, DangHoatDong = true
            };
            _db.NguoiDungs.Add(khachLe);
            await _db.SaveChangesAsync();
            return khachLe.UserID;
        }

        internal static HangThanhVien TinhHang(decimal tongChiTieu) => tongChiTieu switch
        {
            < 5_000_000 => HangThanhVien.Dong,
            < 15_000_000 => HangThanhVien.Bac,
            < 30_000_000 => HangThanhVien.Vang,
            _ => HangThanhVien.Vip
        };

        private static decimal TiLeDiem(HangThanhVien hang) => hang switch
        {
            HangThanhVien.Bac => 0.015m, HangThanhVien.Vang => 0.02m, HangThanhVien.Vip => 0.03m, _ => 0.01m
        };

        private static DonHangResponse ChuyenSangResponse(DonHang x) => new()
        {
            DonHangID = x.DonHangID, MaVanDon = x.MaVanDon, TongTienHang = x.TongTienHang,
            PhiVanChuyen = x.PhiVanChuyen, GiaTriGiamVoucher = x.GiaTriGiamVoucher,
            DiemSuDung = x.DiemSuDung, TienCocDaTra = x.DatCoc?.SoTienCoc ?? 0, TongThanhToan = x.TongThanhToan,
            PhuongThucThanhToan = x.PhuongThucThanhToan, TrangThaiDonHang = x.TrangThaiDonHang,
            TrangThaiThanhToan = x.TrangThaiThanhToan, LoaiVanChuyen = x.LoaiVanChuyen,
            NguonTaoDon = x.NguonTaoDon, NgayTaoDon = x.NgayTaoDon, NgayGiao = x.NgayGiao,
            TenNguoiNhan = x.DiaChi?.HoTenNguoiNhan,
            SoDienThoaiNhan = x.DiaChi?.SdtNguoiNhan,
            DiaChiChiTiet = x.DiaChi != null ? $"{x.DiaChi.DiaChiChiTiet}, {x.DiaChi.Quan}, {x.DiaChi.Tinh}" : null,
            GhiChuKhach = x.GhiChuKhach,
            ChiTiet = x.ChiTietList.Select(c => new ChiTietDonResponse
            {
                ChiTietDonHangID = c.ChiTietID,
                ItemID = c.ItemID, TenModel = c.SanPhamItem?.ModelSanPham?.TenModel ?? "",
                ImeiSnapshot = c.ImeiSnapshot, GiaThanhToanThucTe = c.GiaThanhToanThucTe
            }).ToList()
        };
    }
}
