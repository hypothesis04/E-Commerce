namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng DIACHI — mỗi khách hàng có thể lưu NHIỀU địa chỉ giao hàng (nhà, công ty...),
    /// nên tách thành bảng riêng thay vì để chung trong NGUOIDUNG.
    /// Xem Chương 5.3 báo cáo, mục "DIACHI".
    /// </summary>
    public class DiaChi
    {
        public int DiaChiID { get; set; }

        // FK trỏ về NGUOIDUNG — địa chỉ này thuộc về ai.
        // Không có dấu ? vì 1 địa chỉ BẮT BUỘC phải thuộc về 1 người dùng (Mandatory).
        public int UserID { get; set; }

        // Tên/SĐT người NHẬN hàng có thể KHÁC với tên/SĐT chủ tài khoản
        // (VD: đặt hàng giao cho người thân) — nên lưu riêng, không lấy lại từ NGUOIDUNG.
        public string HoTenNguoiNhan { get; set; } = string.Empty;
        public string SdtNguoiNhan { get; set; } = string.Empty;

        public string DiaChiChiTiet { get; set; } = string.Empty; // số nhà, đường, phường/xã
        public string Quan { get; set; } = string.Empty;
        public string Tinh { get; set; } = string.Empty;

        // Khi khách đặt hàng mà không chọn địa chỉ cụ thể, hệ thống tự lấy địa chỉ có cờ này = true.
        public bool LaMacDinh { get; set; } = false;

        // ----- Navigation property -----
        // "= null!" nghĩa là: "mình biết property này sẽ luôn được EF Core gán giá trị
        // khi đọc dữ liệu từ database (vì UserID là bắt buộc), nên tạm thời cho phép
        // trình biên dịch không bắt lỗi cảnh báo NULL ở đây" — đây là quy ước chuẩn
        // của EF Core cho navigation property bắt buộc (Required), không phải để trống tùy tiện.
        public NguoiDung NguoiDung { get; set; } = null!;
    }
}
