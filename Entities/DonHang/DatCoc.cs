using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng DATCOC — đặt cọc giữ máy, nghiệp vụ ĐẶC THÙ của đồ cũ (shop bán đồ mới không cần,
    /// vì hàng mới luôn đặt thêm được — Chương 3.6 báo cáo). Ràng buộc quan trọng nhất của bảng này
    /// KHÔNG nằm trong Entity mà nằm ở AppDbContext: mỗi SanPhamItem chỉ được phép có
    /// TỐI ĐA 1 dòng DatCoc đang ở trạng thái DangGiu tại một thời điểm (Unique Index có điều kiện).
    /// </summary>
    public class DatCoc
    {
        public int DatCocID { get; set; }

        public int UserID { get; set; }
        public int ItemID { get; set; }

        public decimal SoTienCoc { get; set; } // Gợi ý 5% giá máy, tối thiểu/tối đa xem Chương 3.6

        public DateTime ThoiHanGiu { get; set; } // Hết hạn này mà chưa thanh toán → nhả cọc, mất cọc

        public TrangThaiDatCoc TrangThai { get; set; } = TrangThaiDatCoc.DangGiu;

        public string? GhiChuChinhSach { get; set; } // Lưu lại nội dung chính sách LÚC đặt cọc (giá có thể đổi theo thời gian, cần lưu bản chụp)

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // ----- Navigation -----
        public NguoiDung NguoiDung { get; set; } = null!;
        public SanPhamItem SanPhamItem { get; set; } = null!;
    }
}
