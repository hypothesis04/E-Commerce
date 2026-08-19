using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    // Gộp 4 nghiệp vụ đặc thù đồ cũ vào 1 service — đều xoay quanh vòng đời SanPhamItem.
    public interface IGiaoDichService
    {
        // Trả hàng
        Task<TraHangResponse> YeuCauTraHangAsync(int userId, YeuCauTraHangRequest req);
        Task<TraHangResponse> DuyetTraHangAsync(int adminId, int traTraId);
        Task<TraHangResponse> KiemTraHangVeAsync(int adminId, int traTraId, KiemTraHangVeRequest req);
        Task<List<TraHangResponse>> LayDanhSachTraHangAsync(int? userId = null);
        // Đặt cọc
        Task<DatCocResponse> TaoDatCocAsync(int? khachUserId, int nhanVienIdHoacKhach, TaoDatCocRequest req);
        Task XacNhanThanhToanCocVNPayAsync(int datCocId);
        Task ChuyenCocSangChoHoanTienAsync(int datCocId);
        Task HuyDatCocAsync(int datCocId);
        Task XacNhanHoanCocAsync(int datCocId, int adminId);
        Task<List<DatCocResponse>> LayDanhSachDatCocAsync(int? userId = null);
        Task<DatCocResponse?> LayDatCocTheoIdAsync(int datCocId);
        // Ký gửi
        Task<KyGuiResponse> TaoKyGuiAsync(int nhanVienId, TaoKyGuiRequest req);
        Task<List<KyGuiResponse>> LayDanhSachKyGuiAsync();
        Task<KyGuiResponse> RutKyGuiSomAsync(int nhanVienId, int hopDongId);
        // Thu mua
        Task<ThuMuaResponse> TaoThuMuaAsync(TaoThuMuaRequest req, int? khachUserId);
        Task<ThuMuaResponse> CapNhatThuMuaAsync(int nhanVienId, int thuMuaId, CapNhatThuMuaRequest req);
    }

    public class GiaoDichService : IGiaoDichService
    {
        private readonly AppDbContext _db;
        public GiaoDichService(AppDbContext db) { _db = db; }

        // ===== TRẢ HÀNG =====
        public async Task<TraHangResponse> YeuCauTraHangAsync(int userId, YeuCauTraHangRequest req)
        {
            var don = await _db.DonHangs.Include(x => x.ChiTietList).FirstOrDefaultAsync(x => x.DonHangID == req.DonHangID);
            if (don == null || don.UserID != userId) throw new NghiepVuException("Không tìm thấy đơn hàng của bạn."); // IDOR

            // Backend validate lại điều kiện dù Frontend đã ẩn nút — bảo mật chống Bypass.
            // 1. Chỉ được trả hàng nếu đơn đó thực sự "Đã giao" thành công.
            if (don.TrangThaiDonHang != TrangThaiDonHang.DaGiao)
                throw new NghiepVuException("Chỉ yêu cầu trả hàng khi đơn đã giao.");
            
            // 2. Kiểm tra hạn mức 7 ngày (Chính sách đổi trả 7 ngày của shop).
            if (don.NgayGiao == null || (DateTime.UtcNow - don.NgayGiao.Value).TotalDays > 7)
                throw new NghiepVuException("Đã quá 7 ngày kể từ ngày nhận — không thể đổi trả.");
            
            // 3. Đảm bảo món hàng khách đòi trả thực sự nằm trong đơn hàng này.
            if (!don.ChiTietList.Any(x => x.ItemID == req.ItemID))
                throw new NghiepVuException("Sản phẩm không thuộc đơn hàng này.");
                
            // 4. Ngăn chặn spam: Không cho gửi 2 yêu cầu trả hàng cho cùng 1 sản phẩm nếu yêu cầu trước chưa xử lý xong.
            if (await _db.TraHangs.AnyAsync(x => x.DonHangID == req.DonHangID && x.ItemID == req.ItemID && x.TrangThai != TrangThaiTraHang.Rejected))
                throw new NghiepVuException("Sản phẩm này đã có yêu cầu trả hàng đang xử lý.");

            var traHang = new TraHang
            {
                DonHangID = req.DonHangID, ItemID = req.ItemID, UserID = userId,
                LyDo = req.LyDo, MoTaChiTiet = req.MoTaChiTiet,
                UrlVideoDocKiem = req.UrlVideoDocKiem, UrlAnhMinhChung = req.UrlAnhMinhChung,
                TrangThai = TrangThaiTraHang.Requested
            };
            _db.TraHangs.Add(traHang);
            don.TrangThaiDonHang = TrangThaiDonHang.DangXuLyTraHang;
            NhatKyHelper.Ghi(_db, userId, "TRAHANG", null, "YEU_CAU_TRA", null, $"Don={req.DonHangID}");
            await _db.SaveChangesAsync();
            return await LayTraHangResponseAsync(traHang.TraTraID);
        }

        public async Task<TraHangResponse> DuyetTraHangAsync(int adminId, int traTraId)
        {
            var th = await TimTraHangAsync(traTraId);
            if (th.TrangThai != TrangThaiTraHang.Requested) throw new NghiepVuException("Chỉ duyệt được yêu cầu đang chờ.");
            th.TrangThai = TrangThaiTraHang.ShopApproved;
            th.AdminXuLyID = adminId;
            th.NgayXuLy = DateTime.UtcNow;
            NhatKyHelper.Ghi(_db, adminId, "TRAHANG", traTraId, "DUYET_TRA", "Requested", "ShopApproved");
            await _db.SaveChangesAsync();
            return await LayTraHangResponseAsync(traTraId);
        }

        public async Task<TraHangResponse> KiemTraHangVeAsync(int adminId, int traTraId, KiemTraHangVeRequest req)
        {
            var th = await TimTraHangAsync(traTraId);
            if (th.TrangThai != TrangThaiTraHang.ShopApproved && th.TrangThai != TrangThaiTraHang.Returning)
                throw new NghiepVuException("Yêu cầu chưa ở bước nhận hàng về.");

            var item = await _db.SanPhamItems.FirstAsync(x => x.ItemID == th.ItemID);
            var chiTiet = await _db.ChiTietDonHangs.FirstOrDefaultAsync(x => x.DonHangID == th.DonHangID && x.ItemID == th.ItemID);

            th.ImeiKiemTraKhiNhan = req.ImeiKiemTra;
            th.KetQuaKiemTra = req.KetQuaKiemTra;
            th.AdminXuLyID = adminId;
            th.NgayXuLy = DateTime.UtcNow;

            // ĐỐI CHIẾU IMEI — chống tráo máy (Chương 3.4). Khác nhau = từ chối hoàn tiền.
            if (chiTiet?.ImeiSnapshot != null && !string.Equals(chiTiet.ImeiSnapshot, req.ImeiKiemTra, StringComparison.OrdinalIgnoreCase))
            {
                th.TrangThai = TrangThaiTraHang.Rejected;
                th.KetQuaKiemTra = $"TỪ CHỐI: IMEI nhận về ({req.ImeiKiemTra}) khác IMEI lúc bán ({chiTiet.ImeiSnapshot}). Nghi tráo máy. {req.KetQuaKiemTra}";
                var donTuChoi = await _db.DonHangs.FirstAsync(x => x.DonHangID == th.DonHangID);
                donTuChoi.TrangThaiDonHang = TrangThaiDonHang.HoanTat; // trả đơn về trạng thái đã bán
                NhatKyHelper.Ghi(_db, adminId, "TRAHANG", traTraId, "TU_CHOI_TRAO_MAY", chiTiet.ImeiSnapshot, req.ImeiKiemTra);
                await _db.SaveChangesAsync();
                return await LayTraHangResponseAsync(traTraId);
            }

            // 1. Hoàn tiền: Ghi nhận trạng thái hoàn tất và số tiền hoàn vào yêu cầu đổi trả
            th.TrangThai = TrangThaiTraHang.Refunded;
            th.SoTienHoan = chiTiet?.GiaThanhToanThucTe ?? 0;
            
            // 2. Chuyển trạng thái máy: Từ "Đã bán" sang "Đang bán" để có thể tiếp tục lên kệ bán cho khách khác
            item.TrangThai = TrangThaiSanPham.DangBan;

            var don = await _db.DonHangs.FirstAsync(x => x.DonHangID == th.DonHangID);
            
            // 3. Cập nhật lại Doanh thu của Đơn hàng: 
            // - Phải trừ đi số tiền thực tế khách đã trả cho chiếc máy này.
            // - Nhờ trừ ở đây, hàm Thống kê doanh thu (cộng tổng TongThanhToan) sẽ tự động giảm xuống, phản ánh đúng doanh thu thực.
            if (chiTiet != null)
            {
                don.TongTienHang = Math.Max(0, don.TongTienHang - chiTiet.GiaThanhToanThucTe);
                don.TongThanhToan = Math.Max(0, don.TongThanhToan - chiTiet.GiaThanhToanThucTe);
            }
            don.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaHoanTien;
            don.TrangThaiDonHang = TrangThaiDonHang.DaHuy; // Cập nhật đơn hàng về trạng thái Đã Hủy / Hoàn Tiền

            // 4. Thu hồi điểm tích lũy: Tránh việc khách mua đồ để lấy điểm (lên VIP) rồi trả hàng.
            var user = await _db.NguoiDungs.FirstAsync(x => x.UserID == th.UserID);
            if (don.DiemTichLuyNhan is > 0)
            {
                user.DiemTichLuy = Math.Max(0, user.DiemTichLuy - don.DiemTichLuyNhan.Value);
                _db.LichSuDiemThuongs.Add(new LichSuDiemThuong
                {
                    UserID = th.UserID, SoDiemThayDoi = -don.DiemTichLuyNhan.Value,
                    LoaiGiaoDich = LoaiGiaoDichDiem.TruKhiHoanTra, TraTraID = traTraId,
                    GhiChu = $"Thu hồi điểm do hoàn trả đơn #{th.DonHangID}"
                });
            }
            
            // 5. Trừ lại Tổng Chi Tiêu của khách hàng:
            // - Khách hàng không mua món này nữa, nên tổng tiền chi tiêu của họ phải giảm đi tương ứng.
            // - Sau khi trừ, tiến hành tính toán lại Hạng Thành Viên xem họ có bị rớt hạng hay không.
            user.TongChiTieu = Math.Max(0, user.TongChiTieu - (chiTiet?.GiaThanhToanThucTe ?? 0));
            user.HangThanhVien = DonHangService.TinhHang(user.TongChiTieu);

            NhatKyHelper.Ghi(_db, adminId, "TRAHANG", traTraId, "HOAN_TIEN", null, $"Hoan={th.SoTienHoan}");
            await _db.SaveChangesAsync();
            return await LayTraHangResponseAsync(traTraId);
        }

        public async Task<List<TraHangResponse>> LayDanhSachTraHangAsync(int? userId = null)
        {
            // Tự động đồng bộ các đơn hàng có phiếu trả ở trạng thái Refunded về TrangThaiDonHang = DaHuy
            var donDeSync = await _db.DonHangs
                .Where(d => d.TrangThaiDonHang == TrangThaiDonHang.DangXuLyTraHang &&
                            _db.TraHangs.Any(t => t.DonHangID == d.DonHangID && t.TrangThai == TrangThaiTraHang.Refunded))
                .ToListAsync();
            if (donDeSync.Count > 0)
            {
                foreach (var d in donDeSync)
                {
                    d.TrangThaiDonHang = TrangThaiDonHang.DaHuy;
                    d.TrangThaiThanhToan = TrangThaiThanhToanDonHang.DaHoanTien;
                }
                await _db.SaveChangesAsync();
            }

            var q = _db.TraHangs.AsQueryable();
            if (userId.HasValue) q = q.Where(x => x.UserID == userId.Value);

            var list = await q.OrderByDescending(x => x.NgayYeuCau).ToListAsync();
            var res = new List<TraHangResponse>();
            foreach (var item in list) res.Add(await LayTraHangResponseAsync(item.TraTraID));
            return res;
        }

        // ===== ĐẶT CỌC =====
        public async Task<DatCocResponse> TaoDatCocAsync(int? khachUserId, int nguoiTao, TaoDatCocRequest req)
        {
            int userId = req.KhachUserID ?? khachUserId ?? throw new NghiepVuException("Thiếu thông tin khách đặt cọc.");
            var item = await _db.SanPhamItems.FirstOrDefaultAsync(x => x.ItemID == req.ItemID);
            if (item == null) throw new NghiepVuException("Sản phẩm không tồn tại.");

            if (item.TrangThai == TrangThaiSanPham.DatCocGiu)
            {
                var datCocCu = await _db.DatCocs.FirstOrDefaultAsync(x => x.ItemID == req.ItemID && x.TrangThai == TrangThaiDatCoc.DangGiu);
                if (datCocCu != null && datCocCu.UserID == userId)
                {
                    // Người dùng bấm quay lại từ VNPay -> cho phép lấy lại phiếu cọc cũ để tiếp tục thanh toán
                    var thoiHanMoi = req.ThanhToanVNPay ? DateTime.UtcNow.AddMinutes(15) : DateTime.UtcNow.AddHours(48);
                    datCocCu.ThoiHanGiu = thoiHanMoi;
                    await _db.SaveChangesAsync();
                    return new DatCocResponse
                    {
                        DatCocID = datCocCu.DatCocID, ItemID = item.ItemID,
                        TenModel = (await _db.ModelSanPhams.FirstAsync(m => m.ModelID == item.ModelID)).TenModel,
                        SoTienCoc = datCocCu.SoTienCoc, ThoiHanGiu = datCocCu.ThoiHanGiu, TrangThai = datCocCu.TrangThai
                    };
                }
                throw new NghiepVuException("Sản phẩm đang được khách khác giữ hoặc không thể đặt cọc.");
            }

            if (item.TrangThai != TrangThaiSanPham.DangBan)
                throw new NghiepVuException("Sản phẩm không tồn tại hoặc không thể đặt cọc.");

            // Logic chống giam hàng: Mỗi khách hàng chỉ được giữ tối đa 2 chiếc điện thoại dưới dạng "Đang giữ cọc" cùng lúc.
            // Ngăn chặn đối thủ cạnh tranh hoặc khách hàng tạo cọc hàng loạt để khóa kho, không cho người khác mua.
            int cocDangGiu = await _db.DatCocs.CountAsync(x => x.UserID == userId && x.TrangThai == TrangThaiDatCoc.DangGiu);
            if (cocDangGiu >= 2) throw new NghiepVuException("Bạn đang giữ tối đa 2 máy đặt cọc — thanh toán bớt trước khi cọc thêm.");

            // Tính số tiền cọc: Tự động tính 5% giá trị máy, chặn trên chặn dưới (min 300k, max 1.5 triệu) để phù hợp với đồ cũ.
            decimal soTienCoc = Math.Clamp(item.GiaBan * 0.05m, 300_000, 1_500_000); // 5%, min 300k, max 1.5tr
            
            // Hạn giữ: nếu chọn VNPay, chỉ khóa 15 phút chờ thanh toán. Nếu QR giả lập (hoặc sau khi VNPay thành công), giữ 48h.
            var thoiHan = req.ThanhToanVNPay ? DateTime.UtcNow.AddMinutes(15) : DateTime.UtcNow.AddHours(48);

            var datCoc = new DatCoc
            {
                UserID = userId, ItemID = req.ItemID, SoTienCoc = soTienCoc,
                ThoiHanGiu = thoiHan, TrangThai = TrangThaiDatCoc.DangGiu,
                GhiChuChinhSach = $"Cọc {soTienCoc:N0}đ, giữ 48h, mất cọc nếu đổi ý. Giá chốt {item.GiaBan:N0}đ."
            };
            _db.DatCocs.Add(datCoc);
            item.TrangThai = TrangThaiSanPham.DatCocGiu; // UX_DatCoc_ItemID_Active đảm bảo 1 máy 1 cọc active
            NhatKyHelper.Ghi(_db, nguoiTao, "DATCOC", null, "TAO_COC", null, $"Item={req.ItemID}");
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                // Race condition: 2+ request đồng thời cùng cọc 1 máy → Unique Index UX_DatCoc_ItemID_Active chặn.
                // Chỉ 1 request INSERT thành công, các request còn lại bị SQL Server từ chối ở đây.
                throw new NghiepVuException("Rất tiếc, máy này vừa được khách khác đặt cọc trước bạn vài giây!");
            }

            return new DatCocResponse
            {
                DatCocID = datCoc.DatCocID, ItemID = item.ItemID,
                TenModel = (await _db.ModelSanPhams.FirstAsync(m => m.ModelID == item.ModelID)).TenModel,
                SoTienCoc = soTienCoc, ThoiHanGiu = datCoc.ThoiHanGiu, TrangThai = datCoc.TrangThai
            };
        }

        public async Task XacNhanThanhToanCocVNPayAsync(int datCocId)
        {
            var coc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == datCocId);
            if (coc == null) return;
            if (coc.TrangThai == TrangThaiDatCoc.DangGiu)
            {
                // Tiền đã vào, gia hạn đủ 48 giờ kể từ lúc cọc
                coc.ThoiHanGiu = coc.NgayTao.AddHours(48);
                await _db.SaveChangesAsync();
            }
        }

        public async Task ChuyenCocSangChoHoanTienAsync(int datCocId)
        {
            var coc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == datCocId);
            if (coc == null) return;
            if (coc.TrangThai == TrangThaiDatCoc.HuyMatCoc)
            {
                // Cọc đã bị hủy do quá hạn 15 phút, nhưng giờ tiền lại đổ về -> chuyển trạng thái chờ admin hoàn tiền
                coc.TrangThai = TrangThaiDatCoc.DaHuyChoHoanTien;
                await _db.SaveChangesAsync();
            }
        }

        public async Task HuyDatCocAsync(int datCocId)
        {
            var coc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == datCocId);
            if (coc == null || coc.TrangThai != TrangThaiDatCoc.DangGiu) throw new NghiepVuException("Đặt cọc không hợp lệ.");
            coc.TrangThai = TrangThaiDatCoc.HuyMatCoc;
            var item = await _db.SanPhamItems.FirstAsync(x => x.ItemID == coc.ItemID);
            if (item.TrangThai == TrangThaiSanPham.DatCocGiu) item.TrangThai = TrangThaiSanPham.DangBan; // nhả máy bán lại
            await _db.SaveChangesAsync();
        }

        public async Task XacNhanHoanCocAsync(int datCocId, int adminId)
        {
            var coc = await _db.DatCocs.FirstOrDefaultAsync(x => x.DatCocID == datCocId);
            if (coc == null) throw new NghiepVuException("Không tìm thấy đặt cọc.");
            if (coc.TrangThai != TrangThaiDatCoc.DaHuyChoHoanTien) throw new NghiepVuException("Phiếu này không ở trạng thái chờ hoàn tiền.");
            
            coc.TrangThai = TrangThaiDatCoc.DaHoanCoc;
            NhatKyHelper.Ghi(_db, adminId, "DATCOC", datCocId, "HOAN_TIEN_COC", null, $"SoTien={coc.SoTienCoc}");
            await _db.SaveChangesAsync();
        }

        public async Task<List<DatCocResponse>> LayDanhSachDatCocAsync(int? userId = null)
        {
            var q = _db.DatCocs
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .AsQueryable();

            if (userId.HasValue) q = q.Where(x => x.UserID == userId.Value);

            var list = await q.OrderByDescending(x => x.ThoiHanGiu).ToListAsync();
            var res = new List<DatCocResponse>();
            foreach (var item in list)
            {
                res.Add(new DatCocResponse
                {
                    DatCocID = item.DatCocID,
                    ItemID = item.ItemID,
                    TenModel = item.SanPhamItem.ModelSanPham.TenModel,
                    SoTienCoc = item.SoTienCoc,
                    ThoiHanGiu = item.ThoiHanGiu,
                    TrangThai = item.TrangThai
                });
            }
            return res;
        }

        public async Task<DatCocResponse?> LayDatCocTheoIdAsync(int datCocId)
        {
            var coc = await _db.DatCocs
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .FirstOrDefaultAsync(x => x.DatCocID == datCocId);
            if (coc == null) return null;
            return new DatCocResponse
            {
                DatCocID = coc.DatCocID,
                ItemID = coc.ItemID,
                TenModel = coc.SanPhamItem.ModelSanPham.TenModel,
                SoTienCoc = coc.SoTienCoc,
                ThoiHanGiu = coc.ThoiHanGiu,
                TrangThai = coc.TrangThai
            };
        }

        // ===== KÝ GỬI =====
        public async Task<KyGuiResponse> TaoKyGuiAsync(int nhanVienId, TaoKyGuiRequest req)
        {
            // Xác định chủ hàng: ưu tiên UserID, nếu không có thì tìm/tạo từ SĐT
            int chuHangId;
            if (req.ChuHangUserID.HasValue && req.ChuHangUserID.Value > 0)
            {
                bool chuHangTonTai = await _db.NguoiDungs.AnyAsync(x => x.UserID == req.ChuHangUserID.Value);
                if (!chuHangTonTai) throw new NghiepVuException("Không tìm thấy tài khoản chủ hàng.");
                chuHangId = req.ChuHangUserID.Value;
            }
            else if (!string.IsNullOrWhiteSpace(req.SdtChuHang))
            {
                // Tìm theo SĐT, nếu chưa có thì tạo tài khoản tạm (chỉ cần tên + SĐT)
                var nguoiDung = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.SoDienThoai == req.SdtChuHang);
                if (nguoiDung == null)
                {
                    nguoiDung = new NguoiDung
                    {
                        HoTen = req.TenChuHang ?? "Khách ký gửi",
                        SoDienThoai = req.SdtChuHang,
                        // Dùng SĐT làm mật khẩu
                        MatKhauHash = BCrypt.Net.BCrypt.HashPassword(req.SdtChuHang),
                    };
                    _db.NguoiDungs.Add(nguoiDung);
                    await _db.SaveChangesAsync();
                }
                chuHangId = nguoiDung.UserID;
            }
            else
            {
                throw new NghiepVuException("Cần có tài khoản (UserID) hoặc ít nhất số điện thoại chủ hàng.");
            }

            bool modelTonTai = await _db.ModelSanPhams.AnyAsync(x => x.ModelID == req.ModelID);
            if (!modelTonTai) throw new NghiepVuException($"Không tìm thấy model ID = {req.ModelID}");
            if (await _db.SanPhamItems.AnyAsync(x => x.ImeiSerial == req.ImeiSerial))
                throw new NghiepVuException($"IMEI {req.ImeiSerial} đã tồn tại trong kho.");
            if (req.GiaSan > req.GiaBanNiemYet) throw new NghiepVuException("Giá sàn không được cao hơn giá bán trên web.");

            using var tx = await _db.Database.BeginTransactionAsync();
            // 1. Tạo đối tượng Máy (SanPhamItem) mới. 
            // Lưu ý: Giá vốn = 0 (vì hàng ký gửi shop không bỏ tiền ra nhập).
            // Trạng thái = ChoKiemTra để kỹ thuật viên phải test máy trước khi chính thức cho lên kệ.
            var item = new SanPhamItem
            {
                ModelID = req.ModelID, ImeiSerial = req.ImeiSerial, MoTaChiTiet = req.MoTaChiTiet,
                GiaVon = 0, GiaBan = req.GiaBanNiemYet, LoaiHang = LoaiHangSanPham.KyGui,
                TrangThai = TrangThaiSanPham.KyGui, NgayNhapKho = DateTime.UtcNow
            };
            _db.SanPhamItems.Add(item);
            await _db.SaveChangesAsync();

            // 2. Lập Hợp đồng Ký gửi ràng buộc với Máy vừa tạo.
            // Chứa thông tin phần trăm hoa hồng và giá thu về tối thiểu (Giá Sàn).
            var hopDong = new HopDongKyGui
            {
                UserID = chuHangId, ItemID = item.ItemID, GiaSan = req.GiaSan,
                PhanTramHoaHong = req.PhanTramHoaHong, NgayBatDau = DateTime.UtcNow,
                NgayHetHan = DateTime.UtcNow.AddDays(req.SoNgayKyGui), TrangThai = TrangThaiHopDongKyGui.DangKyGui
            };
            _db.HopDongKyGuis.Add(hopDong);
            NhatKyHelper.Ghi(_db, nhanVienId, "HOPDONGKYGUI", null, "TAO_KY_GUI", null, $"Item={item.ItemID}");
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return new KyGuiResponse
            {
                HopDongID = hopDong.HopDongID, ItemID = item.ItemID,
                TenModel = (await _db.ModelSanPhams.FirstAsync(m => m.ModelID == req.ModelID)).TenModel,
                ImeiSerial = item.ImeiSerial, GiaSan = hopDong.GiaSan, PhanTramHoaHong = hopDong.PhanTramHoaHong,
                NgayBatDau = hopDong.NgayBatDau, NgayHetHan = hopDong.NgayHetHan,
                TrangThai = hopDong.TrangThai, TrangThaiMay = item.TrangThai
            };
        }

        public async Task<List<KyGuiResponse>> LayDanhSachKyGuiAsync()
        {
            var list = await _db.HopDongKyGuis
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.NguoiDung)
                .OrderByDescending(x => x.NgayBatDau)
                .ToListAsync();

            return list.Select(hd => new KyGuiResponse
            {
                HopDongID = hd.HopDongID,
                ItemID = hd.ItemID,
                TenModel = hd.SanPhamItem?.ModelSanPham?.TenModel ?? "",
                ImeiSerial = hd.SanPhamItem?.ImeiSerial ?? "",
                GiaSan = hd.GiaSan,
                PhanTramHoaHong = hd.PhanTramHoaHong,
                NgayBatDau = hd.NgayBatDau,
                NgayHetHan = hd.NgayHetHan,
                TrangThai = hd.TrangThai,
                TrangThaiMay = hd.SanPhamItem?.TrangThai ?? TrangThaiSanPham.ChoKiemTra,
                ChuHangUserID = hd.UserID,
                TenChuHang = hd.NguoiDung?.HoTen ?? hd.NguoiDung?.SoDienThoai ?? "",
                GiaBanNiemYet = hd.SanPhamItem?.GiaBan ?? 0
            }).ToList();
        }

        /// <summary>Chủ hàng hoặc admin rút máy sớm — trả lại máy, hủy hợp đồng.</summary>
        public async Task<KyGuiResponse> RutKyGuiSomAsync(int nhanVienId, int hopDongId)
        {
            var hd = await _db.HopDongKyGuis
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .FirstOrDefaultAsync(x => x.HopDongID == hopDongId);
            if (hd == null) throw new NghiepVuException("Không tìm thấy hợp đồng ký gửi.");
            if (hd.TrangThai != TrangThaiHopDongKyGui.DangKyGui)
                throw new NghiepVuException("Chỉ rút sớm được hợp đồng đang ký gửi.");

            hd.TrangThai = TrangThaiHopDongKyGui.RutSom;
            // Nếu máy vẫn ở trạng thái ký gửi hoặc đang bán thì chuyển về LoiKho (đã rút)
            var item = hd.SanPhamItem;
            if (item.TrangThai == TrangThaiSanPham.KyGui || item.TrangThai == TrangThaiSanPham.DangBan || item.TrangThai == TrangThaiSanPham.ChoKiemTra)
                item.TrangThai = TrangThaiSanPham.LoiKho; // ẩn khỏi kệ, chờ trả chủ

            NhatKyHelper.Ghi(_db, nhanVienId, "HOPDONGKYGUI", hopDongId, "RUT_SOM", "DangKyGui", "RutSom");
            await _db.SaveChangesAsync();

            return new KyGuiResponse
            {
                HopDongID = hd.HopDongID, ItemID = hd.ItemID,
                TenModel = hd.SanPhamItem?.ModelSanPham?.TenModel ?? "",
                ImeiSerial = hd.SanPhamItem?.ImeiSerial ?? "",
                GiaSan = hd.GiaSan, PhanTramHoaHong = hd.PhanTramHoaHong,
                NgayBatDau = hd.NgayBatDau, NgayHetHan = hd.NgayHetHan,
                TrangThai = hd.TrangThai, TrangThaiMay = hd.SanPhamItem?.TrangThai ?? TrangThaiSanPham.LoiKho
            };
        }

        // ===== THU MUA =====
        public async Task<ThuMuaResponse> TaoThuMuaAsync(TaoThuMuaRequest req, int? khachUserId)
        {
            var tm = new ThuMuaMay
            {
                UserID = khachUserId, TenNguoiBan = req.TenNguoiBan, SdtNguoiBan = req.SdtNguoiBan,
                TenMay = req.TenMay, TinhTrangKhaiTao = req.TinhTrangKhaiTao, ImeiSerial = req.ImeiSerial,
                CccdNguoiBan = "", UrlAnhCCCD = "", TrangThai = TrangThaiThuMua.DangBaoGia // CCCD điền khi chốt mua
            };
            _db.ThuMuaMays.Add(tm);
            await _db.SaveChangesAsync();
            return ChuyenThuMuaSangResponse(tm);
        }

        public async Task<ThuMuaResponse> CapNhatThuMuaAsync(int nhanVienId, int thuMuaId, CapNhatThuMuaRequest req)
        {
            var tm = await _db.ThuMuaMays.FirstOrDefaultAsync(x => x.ThuMuaID == thuMuaId);
            if (tm == null) throw new NghiepVuException($"Không tìm thấy phiếu thu mua ID = {thuMuaId}");

            if (req.GiaBaoGiaDuKien.HasValue) tm.GiaBaoGiaDuKien = req.GiaBaoGiaDuKien;
            if (req.GiaThucMua.HasValue) tm.GiaThucMua = req.GiaThucMua;
            if (req.LyDoChenhLech != null) tm.LyDoChenhLech = req.LyDoChenhLech;
            if (req.CccdNguoiBan != null) tm.CccdNguoiBan = req.CccdNguoiBan;
            if (req.UrlAnhCCCD != null) tm.UrlAnhCCCD = req.UrlAnhCCCD;
            if (req.TrangThai.HasValue) tm.TrangThai = req.TrangThai.Value;

            // Chốt nhập kho: bắt buộc có căn cước công dân (CCCD) để truy vết, chống mua phải hàng trộm cắp.
            if (req.TrangThai == TrangThaiThuMua.DaNhapKho)
            {
                if (string.IsNullOrWhiteSpace(tm.CccdNguoiBan) || string.IsNullOrWhiteSpace(tm.UrlAnhCCCD))
                    throw new NghiepVuException("Phải có CCCD và ảnh CCCD người bán trước khi nhập kho (chống hàng gian).");
                if (!req.ModelID.HasValue || !req.GiaBanDuKien.HasValue)
                    throw new NghiepVuException("Cần chọn model và giá bán dự kiến khi nhập kho.");
                if (tm.ItemIDTao.HasValue) throw new NghiepVuException("Phiếu này đã nhập kho rồi.");

                // Sinh IMEI dự phòng nếu máy bị mất số IMEI/Serial mờ (rất hay gặp ở điện thoại siêu cũ).
                // Dùng Guid cắt ngắn để đảm bảo duy nhất mà không bị lỗi vượt quá độ dài chuỗi VARCHAR trong DB.
                string imeiDuPhong = $"TM{tm.ThuMuaID}-{Guid.NewGuid():N}";
                if (imeiDuPhong.Length > 30) imeiDuPhong = imeiDuPhong[..30];
                
                // Tạo Sản phẩm chính thức vào kho từ thông tin Phiếu thu mua.
                var item = new SanPhamItem
                {
                    ModelID = req.ModelID.Value, ImeiSerial = tm.ImeiSerial ?? imeiDuPhong,
                    MoTaChiTiet = tm.TinhTrangKhaiTao, GiaVon = tm.GiaThucMua ?? 0, GiaBan = req.GiaBanDuKien.Value,
                    LoaiHang = LoaiHangSanPham.ThuMua, TrangThai = TrangThaiSanPham.ChoKiemTra,
                    NguonIMEI = $"Thu mua từ {tm.TenNguoiBan} - CCCD {tm.CccdNguoiBan}", NgayNhapKho = DateTime.UtcNow
                };
                _db.SanPhamItems.Add(item);
                await _db.SaveChangesAsync();
                tm.ItemIDTao = item.ItemID;
                tm.NgayGiaoDich = DateTime.UtcNow;
            }
            NhatKyHelper.Ghi(_db, nhanVienId, "THUMUAMAY", thuMuaId, "CAP_NHAT_THU_MUA", null, tm.TrangThai.ToString());
            await _db.SaveChangesAsync();
            return ChuyenThuMuaSangResponse(tm);
        }

        // ===== private =====
        private async Task<TraHang> TimTraHangAsync(int id)
        {
            var th = await _db.TraHangs.FirstOrDefaultAsync(x => x.TraTraID == id);
            if (th == null) throw new NghiepVuException($"Không tìm thấy yêu cầu trả hàng ID = {id}");
            return th;
        }

        private async Task<TraHangResponse> LayTraHangResponseAsync(int id)
        {
            var th = await _db.TraHangs
                .Include(x => x.NguoiDung)
                .Include(x => x.SanPhamItem).ThenInclude(x => x.ModelSanPham)
                .Include(x => x.DonHang).ThenInclude(x => x.ChiTietList)
                .Include(x => x.DonHang).ThenInclude(x => x.Voucher)
                .Include(x => x.DonHang).ThenInclude(x => x.NguoiDung)
                .FirstAsync(x => x.TraTraID == id);

            var chiTiet = th.DonHang?.ChiTietList?.FirstOrDefault(x => x.ItemID == th.ItemID)
                       ?? th.DonHang?.ChiTietList?.FirstOrDefault();

            var khach = th.NguoiDung ?? th.DonHang?.NguoiDung;

            string pttText = th.DonHang?.PhuongThucThanhToan switch
            {
                PhuongThucThanhToan.VNPay => "Chuyển khoản VNPay",
                PhuongThucThanhToan.COD => "Thanh toán COD khi nhận hàng",
                PhuongThucThanhToan.TienMat => "Thanh toán Tiền mặt tại quầy",
                PhuongThucThanhToan.ChuyenKhoan => "Chuyển khoản ngân hàng",
                _ => "Chuyển khoản / COD"
            };

            string lvcText = th.DonHang?.LoaiVanChuyen switch
            {
                LoaiVanChuyen.TuDenLay => "Tự mang tới cửa hàng (180 Cao Lỗ, Q.8, TP.HCM)",
                LoaiVanChuyen.HoaToc => "Giao hàng hỏa tốc",
                LoaiVanChuyen.GHN => "Giao hàng nhanh (GHN)",
                LoaiVanChuyen.GHTK => "Giao hàng tiết kiệm (GHTK)",
                LoaiVanChuyen.JT => "Chuyển phát J&T Express",
                _ => "Gửi bưu điện / Chuyển phát"
            };

            return new TraHangResponse
            {
                TraTraID = th.TraTraID, 
                DonHangID = th.DonHangID, 
                ItemID = th.ItemID,
                TenModel = th.SanPhamItem?.ModelSanPham?.TenModel ?? "Thiết bị", 
                LyDo = th.LyDo,
                MoTaChiTiet = th.MoTaChiTiet, 
                TrangThai = th.TrangThai,
                KetQuaKiemTra = th.KetQuaKiemTra, 
                ImeiKiemTraKhiNhan = th.ImeiKiemTraKhiNhan,
                SoTienHoan = th.SoTienHoan, 
                NgayYeuCau = th.NgayYeuCau,

                HoTenKhach = khach?.HoTen ?? "Khách hàng",
                SoDienThoaiKhach = khach?.SoDienThoai ?? "N/A",
                ImeiGoc = chiTiet?.ImeiSnapshot ?? th.SanPhamItem?.ImeiSerial ?? "N/A",
                GiaThanhToanThucTe = chiTiet?.GiaThanhToanThucTe ?? th.SanPhamItem?.GiaBan ?? 0,
                UrlVideoDocKiem = th.UrlVideoDocKiem,
                PhuongThucThanhToanText = pttText,
                LoaiVanChuyenText = lvcText,
                MaVoucherSuDung = th.DonHang?.Voucher?.MaCode,
                GiaTriGiamVoucher = th.DonHang?.GiaTriGiamVoucher,
                MaVanDonHoanHang = th.MaVanDonHoanHang
            };
        }

        private static ThuMuaResponse ChuyenThuMuaSangResponse(ThuMuaMay tm) => new()
        {
            ThuMuaID = tm.ThuMuaID, TenNguoiBan = tm.TenNguoiBan, SdtNguoiBan = tm.SdtNguoiBan,
            TenMay = tm.TenMay, GiaBaoGiaDuKien = tm.GiaBaoGiaDuKien, GiaThucMua = tm.GiaThucMua,
            TrangThai = tm.TrangThai, ItemIDTao = tm.ItemIDTao, NgayYeuCau = tm.NgayYeuCau
        };
    }
}
