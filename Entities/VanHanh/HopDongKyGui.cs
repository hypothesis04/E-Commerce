using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng HOPDONGKYGUI — biên bản ký gửi giữa shop và khách hàng (Chương 3.7 báo cáo).
    /// Quan hệ với SanPhamItem là 1-NHIỀU (không phải 1-1): 1 máy có thể được ký gửi nhiều lần
    /// trong vòng đời (ký gửi lần 1 hết hạn, chủ rút về, đem ký gửi lại lần 2 vẫn hợp lệ và
    /// tạo ra 1 dòng HopDongKyGui MỚI, KHÔNG sửa lại dòng cũ) — xem thêm ghi chú trong SanPhamItem.cs.
    /// </summary>
    public class HopDongKyGui
    {
        public int HopDongID { get; set; }

        public int UserID { get; set; } // Chủ hàng đem máy tới ký gửi
        public int ItemID { get; set; }

        public decimal GiaSan { get; set; } // Mức giá thấp nhất chủ hàng chấp nhận bán — shop KHÔNG được bán thấp hơn mức này khi chưa hỏi ý kiến

        public decimal PhanTramHoaHong { get; set; } = 8.00m; // Mặc định 8%, cần độ chính xác thập phân riêng

        public DateTime NgayBatDau { get; set; } = DateTime.UtcNow;
        public DateTime NgayHetHan { get; set; } // Mặc định NgayBatDau + 60 ngày, tính ở Service lúc tạo

        public TrangThaiHopDongKyGui TrangThai { get; set; } = TrangThaiHopDongKyGui.DangKyGui;

        // ----- Navigation -----
        public NguoiDung NguoiDung { get; set; } = null!;
        public SanPhamItem SanPhamItem { get; set; } = null!;
    }
}
