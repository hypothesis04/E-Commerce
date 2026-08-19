using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng THUMUAMAY — Giai đoạn 2. Luồng shop mua LẠI máy từ khách (1 trong 3 nguồn hàng,
    /// Chương 3.2 báo cáo). Lưu CCCD người bán để có căn cứ pháp lý nếu sau này phát hiện
    /// máy thu mua là hàng trộm cắp — chống rủi ro "mua phải máy đánh cắp" (Chương 3.12).
    /// </summary>
    public class ThuMuaMay
    {
        public int ThuMuaID { get; set; }

        public int? UserID { get; set; } // NULL nếu người bán là khách vãng lai, không có tài khoản

        public string TenNguoiBan { get; set; } = string.Empty;
        public string SdtNguoiBan { get; set; } = string.Empty;
        public string CccdNguoiBan { get; set; } = string.Empty;
        public string UrlAnhCCCD { get; set; } = string.Empty;

        public string TenMay { get; set; } = string.Empty;
        public string? ImeiSerial { get; set; } // Dùng để tra cứu máy có nằm trong danh sách báo mất/trộm cắp không

        public string TinhTrangKhaiTao { get; set; } = string.Empty; // Khách TỰ mô tả tình trạng máy — sẽ khác GiaThucMua nếu kiểm tra thực tế lệch nhiều

        public decimal? GiaBaoGiaDuKien { get; set; } // Báo giá sơ bộ qua điện thoại/chat, CHƯA kiểm tra máy thật
        public decimal? GiaThucMua { get; set; }       // Giá chốt SAU KHI kiểm tra trực tiếp tại quầy
        public string? LyDoChenhLech { get; set; }      // Giải thích vì sao GiaThucMua khác GiaBaoGiaDuKien

        public TrangThaiThuMua TrangThai { get; set; } = TrangThaiThuMua.DangBaoGia;

        public int? ItemIDTao { get; set; } // FK -> SanPhamItem, được gán SAU KHI máy chính thức nhập kho

        public DateTime NgayYeuCau { get; set; } = DateTime.UtcNow;
        public DateTime? NgayGiaoDich { get; set; }

        // ----- Navigation -----
        public NguoiDung? NguoiDung { get; set; }
        public SanPhamItem? SanPhamItemTao { get; set; }
    }
}
