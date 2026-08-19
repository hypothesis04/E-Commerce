using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng CHITIETDONHANG — mỗi dòng = 1 sản phẩm trong 1 đơn hàng.
    /// Cột ImeiSnapshot QUAN TRỌNG: chụp lại đúng IMEI của máy TẠI THỜI ĐIỂM bán,
    /// dùng để đối chiếu khi khách gửi trả hàng về — nếu IMEI hàng trả về KHÁC với
    /// ImeiSnapshot đã lưu ở đây, phát hiện được ngay hành vi tráo máy (Chương 3.4, 4.3 báo cáo).
    /// </summary>
    public class ChiTietDonHang
    {
        public int ChiTietID { get; set; }

        public int DonHangID { get; set; }
        public int ItemID { get; set; }

        // Giá TẠI THỜI ĐIỂM đặt hàng — KHÔNG dùng lại SanPhamItem.GiaBan để hiển thị lịch sử đơn cũ,
        // vì giá sản phẩm có thể đã đổi khác sau này (xem bảng LICHSUGIASANPHAM).
        public decimal GiaThanhToanThucTe { get; set; }

        public LoaiChiTietDonHang LoaiChiTiet { get; set; } = LoaiChiTietDonHang.SanPhamChinh;

        public string? ImeiSnapshot { get; set; }

        // ----- Navigation -----
        public DonHang DonHang { get; set; } = null!;
        public SanPhamItem SanPhamItem { get; set; } = null!;
    }
}
