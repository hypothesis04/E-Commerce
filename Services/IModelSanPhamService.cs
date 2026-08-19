using ShopDoCongNgheCu.Api.DTOs;

namespace ShopDoCongNgheCu.Api.Services
{
    public interface IModelSanPhamService
    {
        // "danhMucId" để null = lấy TẤT CẢ model, có giá trị = chỉ lấy model thuộc đúng danh mục đó
        // (dùng cho trang "Laptop Dell" chỉ hiện model của Dell, VD).
        Task<List<ModelSanPhamResponse>> LayTatCaAsync(int? danhMucId);

        Task<ModelSanPhamResponse> LayTheoIdAsync(int id);
        Task<ModelSanPhamResponse> TaoAsync(TaoModelRequest request);
        Task<ModelSanPhamResponse> CapNhatAsync(int id, CapNhatModelRequest request);
        Task XoaAsync(int id);
    }
}
