using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp DTO 4 giao dịch đặc thù đồ cũ: Trả hàng, Đặt cọc, Ký gửi, Thu mua.

    // ===== TRẢ HÀNG =====
    public class YeuCauTraHangRequest
    {
        [Required] public int DonHangID { get; set; }
        [Required] public int ItemID { get; set; }
        [Required] public LyDoTraHang LyDo { get; set; }
        [Required, StringLength(1000)] public string MoTaChiTiet { get; set; } = string.Empty;
        [StringLength(500)]
        public string? UrlVideoDocKiem { get; set; }
        public string? UrlAnhMinhChung { get; set; }
    }

    public class KiemTraHangVeRequest
    {
        [Required, StringLength(50)] public string ImeiKiemTra { get; set; } = string.Empty; // so với ImeiSnapshot lúc bán
        [StringLength(500)] public string? KetQuaKiemTra { get; set; }
    }

    public class TraHangResponse
    {
        public int TraTraID { get; set; }
        public int DonHangID { get; set; }
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public LyDoTraHang LyDo { get; set; }
        public string MoTaChiTiet { get; set; } = string.Empty;
        public TrangThaiTraHang TrangThai { get; set; }
        public string? KetQuaKiemTra { get; set; }
        public string? ImeiKiemTraKhiNhan { get; set; }
        public decimal? SoTienHoan { get; set; }
        public DateTime NgayYeuCau { get; set; }

        // --- Bổ sung chi tiết thông tin đơn hàng & khách hàng ---
        public string HoTenKhach { get; set; } = string.Empty;
        public string SoDienThoaiKhach { get; set; } = string.Empty;
        public string ImeiGoc { get; set; } = string.Empty;
        public decimal GiaThanhToanThucTe { get; set; }
        public string? UrlVideoDocKiem { get; set; }
        public string PhuongThucThanhToanText { get; set; } = string.Empty;
        public string LoaiVanChuyenText { get; set; } = string.Empty;
        public string? MaVoucherSuDung { get; set; }
        public decimal? GiaTriGiamVoucher { get; set; }
        public string? MaVanDonHoanHang { get; set; }
    }

    // ===== ĐẶT CỌC =====
    public class TaoDatCocRequest
    {
        [Required] public int ItemID { get; set; }
        public int? KhachUserID { get; set; } // nhân viên tạo hộ tại quầy thì truyền; khách tự tạo thì bỏ trống
        public bool ThanhToanVNPay { get; set; }
    }

    public class DatCocResponse
    {
        public int DatCocID { get; set; }
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public decimal SoTienCoc { get; set; }
        public DateTime ThoiHanGiu { get; set; }
        public TrangThaiDatCoc TrangThai { get; set; }
        public string? PaymentUrl { get; set; }
    }

    // ===== KÝ GỬI =====
    /// <summary>Nhân viên lập hợp đồng ký gửi tại quầy — đồng thời tạo luôn máy vào kho (ChoKiemTra).</summary>
    public class TaoKyGuiRequest
    {
        public int? ChuHangUserID { get; set; } // nếu chủ hàng có tài khoản thì truyền, không thì để null
        [StringLength(100)] public string? TenChuHang { get; set; } // tên chủ hàng (khi không có tài khoản)
        [StringLength(15)] public string? SdtChuHang { get; set; } // SĐT chủ hàng (khi không có tài khoản)
        [Required] public int ModelID { get; set; }
        [Required, StringLength(50)] public string ImeiSerial { get; set; } = string.Empty;
        [Required] public string MoTaChiTiet { get; set; } = string.Empty;
        [Required, Range(0, 999999999999)] public decimal GiaBanNiemYet { get; set; }
        [Required, Range(0, 999999999999)] public decimal GiaSan { get; set; } // shop không được bán thấp hơn
        [Range(0, 100)] public decimal PhanTramHoaHong { get; set; } = 8.00m;
        public int SoNgayKyGui { get; set; } = 60;
    }

    public class KyGuiResponse
    {
        public int HopDongID { get; set; }
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string ImeiSerial { get; set; } = string.Empty;
        public decimal GiaSan { get; set; }
        public decimal PhanTramHoaHong { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayHetHan { get; set; }
        public TrangThaiHopDongKyGui TrangThai { get; set; }
        public TrangThaiSanPham TrangThaiMay { get; set; } // chủ hàng theo dõi máy đang ở bước nào
        public int ChuHangUserID { get; set; }
        public string TenChuHang { get; set; } = string.Empty;
        public decimal GiaBanNiemYet { get; set; }
    }

    // ===== THU MUA =====
    public class TaoThuMuaRequest
    {
        [Required, StringLength(100)] public string TenNguoiBan { get; set; } = string.Empty;
        [Required, StringLength(15)] public string SdtNguoiBan { get; set; } = string.Empty;
        [Required, StringLength(200)] public string TenMay { get; set; } = string.Empty;
        [Required, StringLength(500)] public string TinhTrangKhaiTao { get; set; } = string.Empty;
        [StringLength(50)] public string? ImeiSerial { get; set; }
    }

    /// <summary>Nhân viên cập nhật tiến trình thu mua — chốt mua bắt buộc có CCCD (chống hàng gian).</summary>
    public class CapNhatThuMuaRequest
    {
        public decimal? GiaBaoGiaDuKien { get; set; }
        public decimal? GiaThucMua { get; set; }
        [StringLength(300)] public string? LyDoChenhLech { get; set; }
        [StringLength(20)] public string? CccdNguoiBan { get; set; }
        [StringLength(500)] public string? UrlAnhCCCD { get; set; }
        public TrangThaiThuMua? TrangThai { get; set; }
        public int? ModelID { get; set; } // cần khi chốt nhập kho — tạo SanPhamItem
        public decimal? GiaBanDuKien { get; set; }
    }

    public class ThuMuaResponse
    {
        public int ThuMuaID { get; set; }
        public string TenNguoiBan { get; set; } = string.Empty;
        public string SdtNguoiBan { get; set; } = string.Empty;
        public string TenMay { get; set; } = string.Empty;
        public decimal? GiaBaoGiaDuKien { get; set; }
        public decimal? GiaThucMua { get; set; }
        public TrangThaiThuMua TrangThai { get; set; }
        public int? ItemIDTao { get; set; }
        public DateTime NgayYeuCau { get; set; }
    }
}
