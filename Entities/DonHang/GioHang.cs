namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng GIOHANG — giỏ hàng. QUAN TRỌNG: thêm vào giỏ hàng KHÔNG được trừ tồn kho
    /// (tức KHÔNG được đổi TrangThai của SanPhamItem) — nếu trừ ngay lúc Add to Cart,
    /// 1 người chỉ cần thêm vào giỏ rồi bỏ đó là "giam" mất máy khỏi người khác vô thời hạn
    /// (Bug "Denial of Inventory", Chương 4.4 báo cáo). Tồn kho CHỈ trừ khi bước sang thanh toán
    /// (cơ chế Soft Reserve, dùng 2 cột IsReserved + ThoiGianHetHan bên dưới).
    /// </summary>
    public class GioHang
    {
        public int GioHangID { get; set; }

        // "int?" vì khách VÃNG LAI (guest, chưa đăng nhập) cũng được thêm vào giỏ hàng —
        // trường hợp đó UserID để NULL, dùng GuestSessionID bên dưới để định danh tạm.
        public int? UserID { get; set; }

        public int ItemID { get; set; } // FK -> SanPhamItem

        public DateTime NgayThem { get; set; } = DateTime.UtcNow;

        // true khi khách đã bước sang màn hình Thanh toán — lúc này mới thực sự "giữ chỗ" máy.
        public bool IsReserved { get; set; } = false;

        // Hạn giữ chỗ (Soft Reserve), gợi ý 15 phút kể từ lúc IsReserved chuyển true —
        // Batch Job định kỳ sẽ quét và nhả giữ chỗ những dòng đã quá hạn này.
        public DateTime? ThoiGianHetHan { get; set; }

        // Định danh tạm cho khách CHƯA đăng nhập — khi khách đăng nhập, Service sẽ gộp
        // (MergeCart) các dòng GuestSessionID này vào UserID thật, tránh mất giỏ hàng
        // (đúng lỗi UX "Bay màu giỏ hàng" đã ghi trong báo cáo, Chương 4.4).
        public string? GuestSessionID { get; set; }

        // FK tự tham chiếu — dùng cho trường hợp 1 sản phẩm chính kéo theo quà tặng 0 đồng
        // tự động thêm vào giỏ, để biết dòng quà tặng này "đi kèm" dòng sản phẩm chính nào.
        public int? ParentGioHangID { get; set; }

        // ----- Navigation -----
        public NguoiDung? NguoiDung { get; set; }
        public SanPhamItem SanPhamItem { get; set; } = null!;
        public GioHang? ParentGioHang { get; set; }
    }
}
