using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;

namespace ShopDoCongNgheCu.Api.Services
{
    public class DanhMucService : IDanhMucService
    {
        private readonly AppDbContext _db;

        public DanhMucService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DanhMucResponse>> LayTatCaAsync()
        {
            // QUAN TRỌNG: gọi .ToListAsync() TRƯỚC để lấy dữ liệu về bộ nhớ (List<DanhMucSanPham>)
            // rồi mới .Select(ChuyenSangResponse) ở dòng dưới. Nếu gọi .Select(ChuyenSangResponse)
            // NGAY TRONG câu query (trước ToListAsync) sẽ bị lỗi lúc chạy — EF Core cố dịch
            // ChuyenSangResponse() thành câu lệnh SQL nhưng không dịch được (đây là hàm C# thường,
            // không phải biểu thức LINQ hỗ trợ dịch sang SQL).
            var danhSach = await _db.DanhMucSanPhams
                .Include(x => x.DanhMucCha)
                .OrderBy(x => x.ThuTuHienThi)
                .ToListAsync();

            return danhSach.Select(ChuyenSangResponse).ToList();
        }

        public async Task<DanhMucResponse> LayTheoIdAsync(int id)
        {
            var danhMuc = await _db.DanhMucSanPhams
                .Include(x => x.DanhMucCha)
                .FirstOrDefaultAsync(x => x.DanhMucID == id);

            if (danhMuc == null)
                throw new NghiepVuException($"Không tìm thấy danh mục có ID = {id}");

            return ChuyenSangResponse(danhMuc);
        }

        public async Task<DanhMucResponse> TaoAsync(TaoDanhMucRequest request)
        {
            // Chặn trùng tên TRƯỚC khi insert — báo lỗi rõ ràng thay vì để rớt xuống tận
            // Unique Index ở database mới báo (thông báo lỗi SQL thô, khó hiểu với người dùng cuối).
            bool trungTen = await _db.DanhMucSanPhams.AnyAsync(x => x.TenDanhMuc == request.TenDanhMuc);
            if (trungTen)
                throw new NghiepVuException($"Danh mục '{request.TenDanhMuc}' đã tồn tại.");

            // Nếu Client không tự nhập Slug, tự sinh từ tên — nếu Client CÓ nhập thì vẫn chuẩn hóa
            // lại qua TaoSlug() để đảm bảo đúng định dạng (không có dấu, không có khoảng trắng).
            string slug = ChuoiHelper.TaoSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.TenDanhMuc : request.Slug);
            bool trungSlug = await _db.DanhMucSanPhams.AnyAsync(x => x.Slug == slug);
            if (trungSlug)
                throw new NghiepVuException($"Slug '{slug}' đã được dùng bởi danh mục khác — hãy đổi tên hoặc tự nhập Slug riêng.");

            // Nếu có chọn danh mục cha, phải chắc chắn danh mục cha đó THẬT SỰ tồn tại.
            if (request.DanhMucChaID.HasValue)
            {
                bool chaTonTai = await _db.DanhMucSanPhams.AnyAsync(x => x.DanhMucID == request.DanhMucChaID.Value);
                if (!chaTonTai)
                    throw new NghiepVuException($"Không tìm thấy danh mục cha có ID = {request.DanhMucChaID}");
            }

            var danhMucMoi = new DanhMucSanPham
            {
                TenDanhMuc = request.TenDanhMuc,
                Slug = slug,
                DanhMucChaID = request.DanhMucChaID,
                HinhAnh = request.HinhAnh,
                ThuTuHienThi = request.ThuTuHienThi
            };

            _db.DanhMucSanPhams.Add(danhMucMoi);
            await _db.SaveChangesAsync();

            // Load lại kèm DanhMucCha để trả về đủ TenDanhMucCha (nếu có) trong response.
            return await LayTheoIdAsync(danhMucMoi.DanhMucID);
        }

        public async Task<DanhMucResponse> CapNhatAsync(int id, CapNhatDanhMucRequest request)
        {
            var danhMuc = await _db.DanhMucSanPhams.FirstOrDefaultAsync(x => x.DanhMucID == id);
            if (danhMuc == null)
                throw new NghiepVuException($"Không tìm thấy danh mục có ID = {id}");

            // Chỉ cập nhật field nào Client THỰC SỰ gửi lên (khác null) — field nào để trống
            // (null) nghĩa là "giữ nguyên giá trị cũ", không phải "xóa trắng giá trị đó".
            if (!string.IsNullOrWhiteSpace(request.TenDanhMuc) && request.TenDanhMuc != danhMuc.TenDanhMuc)
            {
                bool trungTen = await _db.DanhMucSanPhams.AnyAsync(x => x.TenDanhMuc == request.TenDanhMuc && x.DanhMucID != id);
                if (trungTen)
                    throw new NghiepVuException($"Danh mục '{request.TenDanhMuc}' đã tồn tại.");
                danhMuc.TenDanhMuc = request.TenDanhMuc;
            }

            if (!string.IsNullOrWhiteSpace(request.Slug))
            {
                string slugMoi = ChuoiHelper.TaoSlug(request.Slug);
                bool trungSlug = await _db.DanhMucSanPhams.AnyAsync(x => x.Slug == slugMoi && x.DanhMucID != id);
                if (trungSlug)
                    throw new NghiepVuException($"Slug '{slugMoi}' đã được dùng bởi danh mục khác.");
                danhMuc.Slug = slugMoi;
            }

            if (request.DanhMucChaID.HasValue)
            {
                // Chặn tự chọn CHÍNH MÌNH làm danh mục cha — nếu không chặn, sẽ tạo ra vòng lặp
                // vô hạn bất cứ chỗ nào duyệt "danh mục cha của danh mục cha của..." trong code sau này.
                if (request.DanhMucChaID.Value == id)
                    throw new NghiepVuException("Danh mục không thể là cha của chính nó.");

                bool chaTonTai = await _db.DanhMucSanPhams.AnyAsync(x => x.DanhMucID == request.DanhMucChaID.Value);
                if (!chaTonTai)
                    throw new NghiepVuException($"Không tìm thấy danh mục cha có ID = {request.DanhMucChaID}");

                danhMuc.DanhMucChaID = request.DanhMucChaID;
            }

            if (request.HinhAnh != null) danhMuc.HinhAnh = request.HinhAnh;
            if (request.ThuTuHienThi.HasValue) danhMuc.ThuTuHienThi = request.ThuTuHienThi;

            await _db.SaveChangesAsync();
            return await LayTheoIdAsync(id);
        }

        public async Task XoaAsync(int id)
        {
            var danhMuc = await _db.DanhMucSanPhams.FirstOrDefaultAsync(x => x.DanhMucID == id);
            if (danhMuc == null)
                throw new NghiepVuException($"Không tìm thấy danh mục có ID = {id}");

            // Kiểm tra TRƯỚC 2 điều kiện ràng buộc, báo lỗi thân thiện — thay vì để rớt xuống
            // database rồi bị chặn bởi DeleteBehavior.Restrict (khai ở AppDbContext), ném ra
            // lỗi SQL khó hiểu ("The DELETE statement conflicted with the REFERENCE constraint...").
            bool coModelSanPham = await _db.ModelSanPhams.AnyAsync(x => x.DanhMucID == id);
            if (coModelSanPham)
                throw new NghiepVuException("Không thể xóa — vẫn còn model sản phẩm thuộc danh mục này.");

            bool coDanhMucCon = await _db.DanhMucSanPhams.AnyAsync(x => x.DanhMucChaID == id);
            if (coDanhMucCon)
                throw new NghiepVuException("Không thể xóa — vẫn còn danh mục con thuộc danh mục này.");

            _db.DanhMucSanPhams.Remove(danhMuc);
            await _db.SaveChangesAsync();
        }

        // Hàm phụ trợ dùng chung — chuyển 1 Entity DanhMucSanPham thành DanhMucResponse.
        private static DanhMucResponse ChuyenSangResponse(DanhMucSanPham x)
        {
            return new DanhMucResponse
            {
                DanhMucID = x.DanhMucID,
                TenDanhMuc = x.TenDanhMuc,
                Slug = x.Slug,
                DanhMucChaID = x.DanhMucChaID,
                TenDanhMucCha = x.DanhMucCha?.TenDanhMuc,
                HinhAnh = x.HinhAnh,
                ThuTuHienThi = x.ThuTuHienThi
            };
        }
    }
}
