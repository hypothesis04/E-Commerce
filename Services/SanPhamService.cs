using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    // Interface + implementation gộp 1 file / domain — giảm số file lẻ theo cấu trúc mới.
    public interface ISanPhamService
    {
        Task<PhanTrangResponse<object>> TimKiemAsync(TimKiemSanPhamRequest req, bool laNhanVien);
        Task<object> LayChiTietAsync(int itemId, int? userId, bool laNhanVien);
        Task<object> LayThongTinBanAsync(int itemId);
        Task<SanPhamItemAdminResponse> NhapKhoAsync(int nhanVienId, NhapKhoRequest req);
        Task<SanPhamItemAdminResponse> XacNhanKiemTraAsync(int nhanVienId, int itemId, XacNhanKiemTraRequest req);
        Task<SanPhamItemAdminResponse> DoiGiaAsync(int nhanVienId, int itemId, DoiGiaRequest req);
        Task<SanPhamItemAdminResponse> CapNhatAsync(int itemId, CapNhatSanPhamRequest req);
        Task<SanPhamItemAdminResponse> DoiTrangThaiThuCongAsync(int nhanVienId, int itemId, byte trangThaiMoi);
        Task<SanPhamItemAdminResponse> DoiAnAsync(int nhanVienId, int itemId, bool biAn);
        Task XoaMemAsync(int nhanVienId, int itemId);
        Task KhoiPhucAsync(int nhanVienId, int itemId);

        Task ThemAnhAsync(int itemId, ThemAnhRequest req);
        Task XoaAnhAsync(int hinhAnhId);
        Task DatAnhChinhAsync(int hinhAnhId);
    }

    public class SanPhamService : ISanPhamService
    {
        private readonly AppDbContext _db;
        public SanPhamService(AppDbContext db) { _db = db; }

        public async Task<PhanTrangResponse<object>> TimKiemAsync(TimKiemSanPhamRequest req, bool laNhanVien)
        {
            var query = _db.SanPhamItems.Include(x => x.ModelSanPham).Include(x => x.HinhAnhList).AsQueryable();

            // Khách chỉ thấy hàng đang bán; nhân viên được lọc mọi trạng thái (quản kho).
            if (!laNhanVien)
                // Khách: chỉ hàng đang bán, chưa bị ẩn, chưa xóa mềm.
                query = query.Where(x => x.TrangThai == TrangThaiSanPham.DangBan && !x.BiAn && !x.DaXoa);
            else
            {
                // Admin: mặc định chỉ hàng CHƯA xóa; bật XemDaXoa để xem "thùng rác" (CHỈ hàng đã xóa).
                if (req.XemDaXoa) query = query.Where(x => x.DaXoa);
                else query = query.Where(x => !x.DaXoa);
                if (req.TrangThai.HasValue)
                    query = query.Where(x => x.TrangThai == req.TrangThai.Value);
            }

            if (!string.IsNullOrWhiteSpace(req.TuKhoa))
                query = query.Where(x => x.ModelSanPham.TenModel.Contains(req.TuKhoa) || x.MoTaChiTiet.Contains(req.TuKhoa) || x.ImeiSerial.Contains(req.TuKhoa));
            if (req.DanhMucID.HasValue)
                query = query.Where(x => x.ModelSanPham.DanhMucID == req.DanhMucID.Value);
            if (!string.IsNullOrWhiteSpace(req.Hang))
                query = query.Where(x => x.ModelSanPham.Hang == req.Hang);
            if (req.TinhTrang.HasValue)
                query = query.Where(x => x.TinhTrangNgoaiHinh == req.TinhTrang.Value);
            if (req.PinToiThieu.HasValue)
                query = query.Where(x => x.PhanTramPin >= req.PinToiThieu.Value);
            if (req.GiaTu.HasValue)
                query = query.Where(x => (x.GiaFlashSale ?? x.GiaBan) >= req.GiaTu.Value);
            if (req.GiaDen.HasValue)
                query = query.Where(x => (x.GiaFlashSale ?? x.GiaBan) <= req.GiaDen.Value);

            query = req.SapXep switch
            {
                "gia_asc" => query.OrderBy(x => x.GiaFlashSale ?? x.GiaBan),
                "gia_desc" => query.OrderByDescending(x => x.GiaFlashSale ?? x.GiaBan),
                _ => query.OrderByDescending(x => x.NgayDangBan)
            };

            int gioiHan = laNhanVien ? 500 : 100; // Admin cần xem nhiều máy hơn, khách giữ max 100
            int kichThuoc = Math.Clamp(req.KichThuocTrang, 1, gioiHan);
            int trang = Math.Max(1, req.Trang);
            int tongSo = await query.CountAsync();
            var items = await query.Skip((trang - 1) * kichThuoc).Take(kichThuoc).ToListAsync();

            return new PhanTrangResponse<object>
            {
                DanhSach = items.Select(x => (object)ChuyenSangResponse(x, laNhanVien)).ToList(),
                TongSo = tongSo, Trang = trang, KichThuocTrang = kichThuoc
            };
        }
        public async Task<object> LayChiTietAsync(int itemId, int? userId, bool laNhanVien)
        {
            var item = await TimItemAsync(itemId);
            if (!laNhanVien && (item.BiAn || item.DaXoa ||
               (item.TrangThai != TrangThaiSanPham.DangBan && item.TrangThai != TrangThaiSanPham.DatCocGiu)))
                throw new NghiepVuException("Sản phẩm không tồn tại hoặc đã ngừng bán."); // không lộ hàng trong kho cho khách

            if (!laNhanVien)
            {
                // Tăng lượt xem bằng câu lệnh UPDATE trực tiếp, KHÔNG đi qua change tracker.
                // Lý do: SANPHAMITEM có cột RowVersion phục vụ khóa lạc quan chống bán trùng. Nếu tăng lượt xem
                // bằng cách sửa entity rồi gọi SaveChanges thì mỗi lượt khách xem đều làm RowVersion đổi giá trị,
                // khiến khách đang đặt hàng cùng lúc bị ném DbUpdateConcurrencyException oan, và hai khách cùng
                // mở một máy cũng có thể xung đột với nhau. Cách này cộng dồn ngay tại CSDL nên không mất lượt.
                DateTime? thoiDiemXem = DateTime.UtcNow; // khớp kiểu DateTime? của cột NgayBanCuoi
                await _db.SanPhamItems
                    .Where(x => x.ItemID == itemId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.LuotXem, x => x.LuotXem + 1)
                        .SetProperty(x => x.NgayBanCuoi, thoiDiemXem)); // "lần cuối có người quan tâm" — batch job tồn kho dùng mốc này

                // Đồng bộ lại đối tượng đang giữ để phản hồi trả về đúng số vừa tăng, rồi tách khỏi change tracker
                // để không có nơi nào lỡ SaveChanges ghi đè kèm điều kiện RowVersion.
                item.LuotXem++;
                item.NgayBanCuoi = thoiDiemXem;
                _db.Entry(item).State = EntityState.Detached;
            }
            var resp = ChuyenSangResponse(item, laNhanVien);
            if (resp is SanPhamItemResponse clientResp && userId.HasValue)
            {
                clientResp.DaDatCocCuaToi = await _db.DatCocs.AnyAsync(x => x.ItemID == itemId && x.UserID == userId.Value && x.TrangThai == TrangThaiDatCoc.DangGiu);
            }
            return resp;
        }

        public async Task<object> LayThongTinBanAsync(int itemId)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham).FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException("Không tìm thấy sản phẩm.");

            // Tìm đơn hàng thành công gần nhất chứa sản phẩm này
            var chiTiet = await _db.ChiTietDonHangs
                .Include(x => x.DonHang).ThenInclude(x => x.NguoiDung)
                .Where(x => x.ItemID == itemId && (x.DonHang.TrangThaiDonHang == TrangThaiDonHang.DaGiao || x.DonHang.TrangThaiDonHang == TrangThaiDonHang.HoanTat))
                .OrderByDescending(x => x.DonHang.NgayGiao)
                .FirstOrDefaultAsync();

            DateTime? ngayBan = chiTiet?.DonHang.NgayGiao ?? item.NgayBanCuoi;
            int soThangBaoHanh = (item.ThoiHanBaoHanhThang.HasValue && item.ThoiHanBaoHanhThang.Value > 0)
                ? item.ThoiHanBaoHanhThang.Value
                : (item.ModelSanPham?.ThoiHanBaoHanhThang > 0 ? item.ModelSanPham.ThoiHanBaoHanhThang : 6);
            DateTime? hanBaoHanh = ngayBan?.AddMonths(soThangBaoHanh);

            return new {
                NgayBan = ngayBan,
                HanBaoHanh = hanBaoHanh,
                ConHanBaoHanh = hanBaoHanh.HasValue && hanBaoHanh.Value.Date >= DateTime.UtcNow.Date,
                SoThangBaoHanh = soThangBaoHanh,
                KhachHang = chiTiet?.DonHang?.NguoiDung?.HoTen ?? chiTiet?.DonHang?.NguoiDung?.SoDienThoai ?? "Khách vãng lai (Offline)",
                GiaBanThucTe = chiTiet?.GiaThanhToanThucTe ?? item.GiaBan,
                MaDonHang = chiTiet?.DonHangID
            };
        }

        public async Task<SanPhamItemAdminResponse> NhapKhoAsync(int nhanVienId, NhapKhoRequest req)
        {
            bool modelTonTai = await _db.ModelSanPhams.AnyAsync(x => x.ModelID == req.ModelID);
            if (!modelTonTai) throw new NghiepVuException($"Không tìm thấy model ID = {req.ModelID}");

            bool trungImei = await _db.SanPhamItems.AnyAsync(x => x.ImeiSerial == req.ImeiSerial);
            if (trungImei) throw new NghiepVuException($"IMEI {req.ImeiSerial} đã tồn tại trong kho — kiểm tra lại, có thể nhập trùng.");

            var item = new SanPhamItem
            {
                ModelID = req.ModelID, ImeiSerial = req.ImeiSerial, MaSKU = req.MaSKU,
                MoTaChiTiet = req.MoTaChiTiet, GiaVon = req.GiaVon, GiaBan = req.GiaBan,
                LoaiHang = req.LoaiHang, ViTriKho = req.ViTriKho, NguonIMEI = req.NguonIMEI,
                ThoiHanBaoHanhThang = req.ThoiHanBaoHanhThang,
                TrangThai = TrangThaiSanPham.ChoKiemTra, // chưa qua checklist — chưa lên web
                NgayNhapKho = DateTime.UtcNow
            };
            _db.SanPhamItems.Add(item);
            await _db.SaveChangesAsync();
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", item.ItemID, "NHAP_KHO", null, $"IMEI={req.ImeiSerial}");
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(await TimItemAsync(item.ItemID), true);
        }

        public async Task<SanPhamItemAdminResponse> XacNhanKiemTraAsync(int nhanVienId, int itemId, XacNhanKiemTraRequest req)
        {
            var item = await TimItemAsync(itemId);
            if (item.TrangThai != TrangThaiSanPham.ChoKiemTra && item.TrangThai != TrangThaiSanPham.LoiKho && item.TrangThai != TrangThaiSanPham.KyGui)
                throw new NghiepVuException("Chỉ xác nhận kiểm tra được máy đang Chờ kiểm tra / Lỗi kho / Ký gửi mới nhận.");

            // Quy tắc cứng Chương 3.13: chưa xóa iCloud/tài khoản = KHÔNG được đăng bán, không ngoại lệ.
            if (!req.DaKiemTraiCloud)
                throw new NghiepVuException("Máy chưa được xác nhận sạch iCloud/Google Account — không thể đăng bán.");

            item.DaKiemTraiCloud = true;
            item.NgayKiemTraiCloud = DateTime.UtcNow;
            item.NhanVienKiemTraID = nhanVienId;
            item.TinhTrangNgoaiHinh = req.TinhTrangNgoaiHinh;
            item.PhanTramPin = req.PhanTramPin;
            item.TrangThai = TrangThaiSanPham.DangBan;
            item.NgayDangBan = DateTime.UtcNow;
            item.NgayBanCuoi = DateTime.UtcNow;

            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, "XAC_NHAN_KIEM_TRA", null, "DangBan");
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(item, true);
        }

        public async Task<SanPhamItemAdminResponse> DoiGiaAsync(int nhanVienId, int itemId, DoiGiaRequest req)
        {
            var item = await TimItemAsync(itemId);

            // Hàng ký gửi: chặn hạ giá dưới GiaSan trong hợp đồng còn hiệu lực (Chương 3.7).
            if (item.LoaiHang == LoaiHangSanPham.KyGui)
            {
                var hopDong = await _db.HopDongKyGuis
                    .Where(x => x.ItemID == itemId && x.TrangThai == TrangThaiHopDongKyGui.DangKyGui)
                    .FirstOrDefaultAsync();
                if (hopDong != null && req.GiaMoi < hopDong.GiaSan)
                    throw new NghiepVuException($"Giá mới thấp hơn giá sàn ký gửi ({hopDong.GiaSan:N0}đ) — phải hỏi ý kiến chủ hàng trước.");
            }

            _db.LichSuGiaSanPhams.Add(new LichSuGiaSanPham
            {
                ItemID = itemId, GiaCu = item.GiaBan, GiaMoi = req.GiaMoi,
                LyDo = req.LyDo, NhanVienID = nhanVienId
            });
            item.GiaBan = req.GiaMoi;
            item.GiaFlashSale = req.GiaFlashSale;
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, "DOI_GIA", item.GiaBan.ToString(), req.GiaMoi.ToString());
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(item, true);
        }

        public async Task<SanPhamItemAdminResponse> CapNhatAsync(int itemId, CapNhatSanPhamRequest req)
        {
            var item = await TimItemAsync(itemId);
            if (req.MoTaChiTiet != null) item.MoTaChiTiet = req.MoTaChiTiet;
            if (req.ViTriKho != null) item.ViTriKho = req.ViTriKho;
            if (req.TagHienThi != null) item.TagHienThi = req.TagHienThi;
            item.GiaFlashSale = req.GiaFlashSale;
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(item, true);
        }

        public async Task ThemAnhAsync(int itemId, ThemAnhRequest req)
        {
            _ = await TimItemAsync(itemId);
            if (req.LaChinh) // chỉ 1 ảnh chính — bỏ cờ ảnh chính cũ trước
            {
                var anhChinhCu = await _db.HinhAnhSanPhams.Where(x => x.ItemID == itemId && x.LaChinh).ToListAsync();
                anhChinhCu.ForEach(x => x.LaChinh = false);
            }
            _db.HinhAnhSanPhams.Add(new HinhAnhSanPham
            {
                ItemID = itemId, UrlHinhAnh = req.UrlHinhAnh, LoaiAnh = req.LoaiAnh, LaChinh = req.LaChinh
            });
            await _db.SaveChangesAsync();
        }

        public async Task XoaAnhAsync(int hinhAnhId)
        {
            var anh = await _db.HinhAnhSanPhams.FirstOrDefaultAsync(x => x.HinhAnhID == hinhAnhId);
            if (anh == null) throw new NghiepVuException("Không tìm thấy ảnh.");
            _db.HinhAnhSanPhams.Remove(anh);
            await _db.SaveChangesAsync();
        }

        public async Task DatAnhChinhAsync(int hinhAnhId)
        {
            var anhTarget = await _db.HinhAnhSanPhams.FirstOrDefaultAsync(x => x.HinhAnhID == hinhAnhId);
            if (anhTarget == null) throw new NghiepVuException("Không tìm thấy ảnh.");

            var listAnh = await _db.HinhAnhSanPhams.Where(x => x.ItemID == anhTarget.ItemID).ToListAsync();
            foreach (var a in listAnh)
            {
                a.LaChinh = (a.HinhAnhID == hinhAnhId);
            }
            await _db.SaveChangesAsync();
        }

        // ----- private -----
        private async Task<SanPhamItem> TimItemAsync(int itemId)
        {
            var item = await _db.SanPhamItems
                .Include(x => x.ModelSanPham).Include(x => x.HinhAnhList)
                .FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException($"Không tìm thấy sản phẩm ID = {itemId}");
            return item;
        }


        /// <summary>Đổi trạng thái thủ công — chỉ luân chuyển giữa Đang bán ↔ Lỗi kho.
        /// Chặn đổi bừa sang Đã bán/Đặt cọc... (các trạng thái phải sinh từ giao dịch).</summary>
        public async Task<SanPhamItemAdminResponse> DoiTrangThaiThuCongAsync(int nhanVienId, int itemId, byte trangThaiMoi)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham).Include(x => x.HinhAnhList)
                .FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException($"Không tìm thấy sản phẩm ID = {itemId}");

            var choPhep = new[] { (byte)TrangThaiSanPham.DangBan, (byte)TrangThaiSanPham.LoiKho };
            if (!choPhep.Contains((byte)item.TrangThai) || !choPhep.Contains(trangThaiMoi))
                throw new NghiepVuException("Chỉ đổi thủ công giữa 'Đang bán' và 'Lỗi kho'. Trạng thái khác do hệ thống quản lý.");

            var cu = item.TrangThai.ToString();
            item.TrangThai = (TrangThaiSanPham)trangThaiMoi;
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, "DOI_TRANG_THAI_TAY", cu, item.TrangThai.ToString());
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(item, true);
        }

        /// <summary>Ẩn / hiện (ngừng bán chủ động). Ẩn thì khách không thấy, admin vẫn thấy.</summary>
        public async Task<SanPhamItemAdminResponse> DoiAnAsync(int nhanVienId, int itemId, bool biAn)
        {
            var item = await _db.SanPhamItems.Include(x => x.ModelSanPham).Include(x => x.HinhAnhList)
                .FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException($"Không tìm thấy sản phẩm ID = {itemId}");
            if (biAn)
            {
                bool dangTrongDon = await _db.ChiTietDonHangs.AnyAsync(c => c.ItemID == itemId &&
                    (c.DonHang.TrangThaiDonHang == TrangThaiDonHang.ChoThanhToan ||
                     c.DonHang.TrangThaiDonHang == TrangThaiDonHang.DangGiao));
                if (dangTrongDon) throw new NghiepVuException("Máy đang nằm trong đơn hàng chưa hoàn tất, không thể ẩn.");
            }
            item.BiAn = biAn;
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, biAn ? "AN" : "HIEN", null, null);
            await _db.SaveChangesAsync();
            return (SanPhamItemAdminResponse)ChuyenSangResponse(item, true);
        }

        /// <summary>Xóa mềm — đánh dấu đã xóa + ẩn luôn. Vẫn giữ trong DB để khôi phục.</summary>
        public async Task XoaMemAsync(int nhanVienId, int itemId)
        {
            var item = await _db.SanPhamItems.FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException($"Không tìm thấy sản phẩm ID = {itemId}");
            if (item.TrangThai == TrangThaiSanPham.DatCocGiu || item.TrangThai == TrangThaiSanPham.GiuThanhToan)
                throw new NghiepVuException("Máy đang có khách đặt cọc/thanh toán, không thể xóa lúc này.");
            // Chặn xóa máy đang nằm trong đơn "Đang xử lý" hoặc "Đang giao" (đơn chưa xong).
            bool dangTrongDon = await _db.ChiTietDonHangs.AnyAsync(c => c.ItemID == itemId &&
                (c.DonHang.TrangThaiDonHang == TrangThaiDonHang.ChoThanhToan ||
                 c.DonHang.TrangThaiDonHang == TrangThaiDonHang.DangGiao));
            if (dangTrongDon) throw new NghiepVuException("Máy đang nằm trong đơn hàng chưa hoàn tất, không thể xóa.");
            item.DaXoa = true;
            item.BiAn = true;
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, "XOA_MEM", null, null);
            await _db.SaveChangesAsync();
        }

        /// <summary>Khôi phục máy đã xóa mềm (vẫn để ẩn, admin tự bấm hiện lại nếu muốn bán).</summary>
        public async Task KhoiPhucAsync(int nhanVienId, int itemId)
        {
            var item = await _db.SanPhamItems.FirstOrDefaultAsync(x => x.ItemID == itemId);
            if (item == null) throw new NghiepVuException($"Không tìm thấy sản phẩm ID = {itemId}");
            item.DaXoa = false;
            NhatKyHelper.Ghi(_db, nhanVienId, "SANPHAMITEM", itemId, "KHOI_PHUC", null, null);
            await _db.SaveChangesAsync();
        }

        // laNhanVien = true trả bản Admin (kèm GiaVon/IMEI); false trả bản khách (ẩn tuyệt đối GiaVon).
        private static SanPhamItemResponse ChuyenSangResponse(SanPhamItem x, bool laNhanVien)
        {
            var resp = laNhanVien ? new SanPhamItemAdminResponse() : new SanPhamItemResponse();
            resp.ItemID = x.ItemID; resp.ModelID = x.ModelID;
            resp.TenModel = x.ModelSanPham?.TenModel ?? ""; resp.Hang = x.ModelSanPham?.Hang ?? "";
            resp.ThongSoKyThuat = x.ModelSanPham?.ThongSoKyThuat;
            int soThangBaoHanh = (x.ThoiHanBaoHanhThang.HasValue && x.ThoiHanBaoHanhThang.Value > 0)
                ? x.ThoiHanBaoHanhThang.Value
                : (x.ModelSanPham?.ThoiHanBaoHanhThang > 0 ? x.ModelSanPham.ThoiHanBaoHanhThang : 6);
            resp.ThoiHanBaoHanhThang = soThangBaoHanh;

            resp.TinhTrangNgoaiHinh = x.TinhTrangNgoaiHinh; resp.PhanTramPin = x.PhanTramPin;
            resp.MoTaChiTiet = x.MoTaChiTiet; resp.GiaBan = x.GiaBan; resp.GiaFlashSale = x.GiaFlashSale;
            resp.TrangThai = x.TrangThai; resp.TagHienThi = x.TagHienThi; resp.LuotXem = x.LuotXem;
            resp.AnhChinh = x.HinhAnhList.FirstOrDefault(a => a.LaChinh)?.UrlHinhAnh
                            ?? x.HinhAnhList.FirstOrDefault()?.UrlHinhAnh;
            resp.DanhSachAnh = x.HinhAnhList.OrderBy(a => a.ThuTu).Select(a => new AnhSanPhamResponse
            {
                HinhAnhID = a.HinhAnhID, UrlHinhAnh = a.UrlHinhAnh, LoaiAnh = a.LoaiAnh, LaChinh = a.LaChinh
            }).ToList();

            if (resp is SanPhamItemAdminResponse admin)
            {
                admin.ImeiSerial = x.ImeiSerial; admin.MaSKU = x.MaSKU; admin.GiaVon = x.GiaVon;
                admin.LoaiHang = x.LoaiHang; admin.ViTriKho = x.ViTriKho;
                admin.DaKiemTraiCloud = x.DaKiemTraiCloud; admin.NgayNhapKho = x.NgayNhapKho;
                admin.BiAn = x.BiAn; admin.DaXoa = x.DaXoa;
                admin.ThoiHanBaoHanhThang = soThangBaoHanh;
            }
            return resp;
        }
    }
}
