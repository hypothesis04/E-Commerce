namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng LICHSUGIASANPHAM — Giai đoạn 2 (làm nếu còn thời gian, xem Chương 6.3 báo cáo).
    /// Ghi lại MỖI LẦN đổi giá của 1 sản phẩm — biết được máy này từng giảm giá bao nhiêu lần,
    /// vì sao giảm, ai là người đổi giá — phục vụ báo cáo/kiểm soát, không phục vụ tính toán trực tiếp.
    /// </summary>
    public class LichSuGiaSanPham
    {
        public int LichSuGiaID { get; set; }

        public int ItemID { get; set; } // FK -> SanPhamItem

        public decimal GiaCu { get; set; }
        public decimal GiaMoi { get; set; }
        public string? LyDo { get; set; } // VD: "Hàng tồn 30 ngày, giảm giá xả kho"

        public int NhanVienID { get; set; } // FK -> NguoiDung, ai là người đổi giá

        public DateTime NgayThayDoi { get; set; } = DateTime.UtcNow;

        // ----- Navigation -----
        public SanPhamItem SanPhamItem { get; set; } = null!;
        public NguoiDung NhanVien { get; set; } = null!;
    }
}
