using ShopDoCongNgheCu.Api.DTOs;

namespace ShopDoCongNgheCu.Api.Services
{
    public interface IDanhMucService
    {
        Task<List<DanhMucResponse>> LayTatCaAsync();
        Task<DanhMucResponse> LayTheoIdAsync(int id);
        Task<DanhMucResponse> TaoAsync(TaoDanhMucRequest request);
        Task<DanhMucResponse> CapNhatAsync(int id, CapNhatDanhMucRequest request);
        Task XoaAsync(int id);
    }
}
