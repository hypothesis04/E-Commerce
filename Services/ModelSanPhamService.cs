using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Services
{
    public class ModelSanPhamService : IModelSanPhamService
    {
        private readonly AppDbContext _db;

        public ModelSanPhamService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ModelSanPhamResponse>> LayTatCaAsync(int? danhMucId)
        {
            // Xây câu query DẦN DẦN (IQueryable) — CHƯA thực sự chạy xuống database cho tới khi
            // gặp ToListAsync() ở cuối. Nhờ vậy thêm điều kiện .Where() có điều kiện (if) như dưới
            // đây vẫn CHỈ SINH RA 1 CÂU SQL DUY NHẤT, không phải query nhiều lần.
            var query = _db.ModelSanPhams.Include(x => x.DanhMucSanPham).AsQueryable();

            if (danhMucId.HasValue)
                query = query.Where(x => x.DanhMucID == danhMucId.Value);

            var danhSachModel = await query.OrderBy(x => x.TenModel).ToListAsync();

            return await ChuyenSangResponseListAsync(danhSachModel);
        }

        public async Task<ModelSanPhamResponse> LayTheoIdAsync(int id)
        {
            var model = await _db.ModelSanPhams
                .Include(x => x.DanhMucSanPham)
                .FirstOrDefaultAsync(x => x.ModelID == id);

            if (model == null)
                throw new NghiepVuException($"Không tìm thấy model có ID = {id}");

            var danhSach = await ChuyenSangResponseListAsync(new List<ModelSanPham> { model });
            return danhSach[0];
        }

        public async Task<ModelSanPhamResponse> TaoAsync(TaoModelRequest request)
        {
            bool danhMucTonTai = await _db.DanhMucSanPhams.AnyAsync(x => x.DanhMucID == request.DanhMucID);
            if (!danhMucTonTai)
                throw new NghiepVuException($"Không tìm thấy danh mục có ID = {request.DanhMucID}");

            KiemTraJsonHopLe(request.ThongSoKyThuat);

            string slug = ChuoiHelper.TaoSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.TenModel : request.Slug);
            bool trungSlug = await _db.ModelSanPhams.AnyAsync(x => x.Slug == slug);
            if (trungSlug)
                throw new NghiepVuException($"Slug '{slug}' đã được dùng bởi model khác — hãy tự nhập Slug riêng.");

            var modelMoi = new ModelSanPham
            {
                TenModel = request.TenModel,
                Hang = request.Hang,
                DanhMucID = request.DanhMucID,
                NamSanXuat = request.NamSanXuat,
                ThongSoKyThuat = request.ThongSoKyThuat,
                Slug = slug,
                TongSoSao = null,
                SoLuongDanhGia = 0,
                ThoiHanBaoHanhThang = request.ThoiHanBaoHanhThang
            };

            _db.ModelSanPhams.Add(modelMoi);
            await _db.SaveChangesAsync();

            return await LayTheoIdAsync(modelMoi.ModelID);
        }

        public async Task<ModelSanPhamResponse> CapNhatAsync(int id, CapNhatModelRequest request)
        {
            var model = await _db.ModelSanPhams.FirstOrDefaultAsync(x => x.ModelID == id);
            if (model == null)
                throw new NghiepVuException($"Không tìm thấy model có ID = {id}");

            if (!string.IsNullOrWhiteSpace(request.TenModel))
                model.TenModel = request.TenModel;

            if (!string.IsNullOrWhiteSpace(request.Hang))
                model.Hang = request.Hang;

            if (request.DanhMucID.HasValue)
            {
                bool danhMucTonTai = await _db.DanhMucSanPhams.AnyAsync(x => x.DanhMucID == request.DanhMucID.Value);
                if (!danhMucTonTai)
                    throw new NghiepVuException($"Không tìm thấy danh mục có ID = {request.DanhMucID}");
                model.DanhMucID = request.DanhMucID.Value;
            }

            if (request.NamSanXuat.HasValue)
                model.NamSanXuat = request.NamSanXuat;

            if (request.ThoiHanBaoHanhThang.HasValue)
                model.ThoiHanBaoHanhThang = request.ThoiHanBaoHanhThang.Value;

            if (request.ThongSoKyThuat != null)
            {
                KiemTraJsonHopLe(request.ThongSoKyThuat);
                model.ThongSoKyThuat = request.ThongSoKyThuat;
            }

            if (!string.IsNullOrWhiteSpace(request.Slug))
            {
                string slugMoi = ChuoiHelper.TaoSlug(request.Slug);
                bool trungSlug = await _db.ModelSanPhams.AnyAsync(x => x.Slug == slugMoi && x.ModelID != id);
                if (trungSlug)
                    throw new NghiepVuException($"Slug '{slugMoi}' đã được dùng bởi model khác.");
                model.Slug = slugMoi;
            }

            await _db.SaveChangesAsync();
            return await LayTheoIdAsync(id);
        }

        public async Task XoaAsync(int id)
        {
            var model = await _db.ModelSanPhams.FirstOrDefaultAsync(x => x.ModelID == id);
            if (model == null)
                throw new NghiepVuException($"Không tìm thấy model có ID = {id}");

            // Chặn xóa nếu vẫn còn máy vật lý (SanPhamItem) thuộc model này — dù đã bán hay
            // chưa bán cũng đều KHÔNG cho xóa, vì lịch sử đơn hàng cũ vẫn cần tham chiếu ngược
            // lại model này (đúng nguyên tắc "không hard-delete dữ liệu có giá trị lịch sử").
            bool coSanPhamItem = await _db.SanPhamItems.AnyAsync(x => x.ModelID == id);
            if (coSanPhamItem)
                throw new NghiepVuException("Không thể xóa — vẫn còn sản phẩm (máy vật lý) thuộc model này.");

            _db.ModelSanPhams.Remove(model);
            await _db.SaveChangesAsync();
        }

        // ----- Hàm phụ trợ riêng -----

        private static void KiemTraJsonHopLe(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return; // Cho phép để trống — không phải trường bắt buộc
            try
            {
                JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new NghiepVuException("Thông số kỹ thuật phải là chuỗi JSON hợp lệ, VD: {\"cpu\":\"i5\",\"ram\":\"16GB\"}");
            }
        }

        // Nhận vào 1 DANH SÁCH (thay vì từng cái 1) để chỉ cần query đếm SoLuongDangBan
        // MỘT LẦN DUY NHẤT cho toàn bộ danh sách, thay vì query riêng cho từng model
        // (tránh vấn đề N+1 query đã nhắc ở DanhMucService.cs).
        private async Task<List<ModelSanPhamResponse>> ChuyenSangResponseListAsync(List<ModelSanPham> danhSachModel)
        {
            var danhSachModelId = danhSachModel.Select(x => x.ModelID).ToList();

            // GroupBy trực tiếp trên database — trả về Dictionary<ModelID, SoLuongDangBan>
            // chỉ với 1 câu SQL (GROUP BY + COUNT), thay vì 1 câu SQL riêng cho từng model.
            var demTheoModel = await _db.SanPhamItems
                .Where(x => danhSachModelId.Contains(x.ModelID) && x.TrangThai == TrangThaiSanPham.DangBan)
                .GroupBy(x => x.ModelID)
                .Select(g => new { ModelID = g.Key, SoLuong = g.Count() })
                .ToDictionaryAsync(x => x.ModelID, x => x.SoLuong);

            return danhSachModel.Select(x => new ModelSanPhamResponse
            {
                ModelID = x.ModelID,
                TenModel = x.TenModel,
                Hang = x.Hang,
                DanhMucID = x.DanhMucID,
                TenDanhMuc = x.DanhMucSanPham?.TenDanhMuc ?? string.Empty,
                NamSanXuat = x.NamSanXuat,
                ThongSoKyThuat = x.ThongSoKyThuat,
                Slug = x.Slug,
                TongSoSao = x.TongSoSao,
                SoLuongDanhGia = x.SoLuongDanhGia,
                SoLuongDangBan = demTheoModel.GetValueOrDefault(x.ModelID, 0),
                ThoiHanBaoHanhThang = x.ThoiHanBaoHanhThang
            }).ToList();
        }
    }
}
