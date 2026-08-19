using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp DTO Giỏ hàng + Đơn hàng online + Đơn tại quầy (POS) — chung 1 luồng bán hàng.

    // ===== GIỎ HÀNG =====
    public class ThemGioHangRequest
    {
        [Required] public int ItemID { get; set; }
        public string? GuestSessionID { get; set; } // khách chưa đăng nhập gửi session tạm
    }

    public class GioHangItemResponse
    {
        public int GioHangID { get; set; }
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public decimal GiaHienTai { get; set; } // GiaFlashSale ?? GiaBan — tính lúc xem, không lưu
        public string? AnhChinh { get; set; }
        public TrangThaiSanPham TrangThaiSanPham { get; set; } // Frontend cảnh báo nếu máy vừa bị mua mất
        public DateTime NgayThem { get; set; }
        public bool DaDatCocCuaToi { get; set; }
    }

    // ===== KIỂM TRA VOUCHER =====
    public class KiemTraVoucherRequest
    {
        [Required] public string MaVoucher { get; set; } = string.Empty;
        [Required, MinLength(1)] public List<int> ItemIDs { get; set; } = new();
        [Required] public LoaiVanChuyen LoaiVanChuyen { get; set; }
        public int DiaChiID { get; set; } // Để tính phí ship (freeship)
    }

    public class KiemTraVoucherResponse
    {
        public decimal GiaTriGiam { get; set; }
        public string ThongBao { get; set; } = string.Empty;
    }

    // ===== ĐƠN HÀNG ONLINE =====
    public class TaoDonHangRequest
    {
        [Required, MinLength(1)] public List<int> ItemIDs { get; set; } = new();
        [Required] public int DiaChiID { get; set; }
        public string? MaVoucher { get; set; }
        [Range(0, int.MaxValue)] public int DiemSuDung { get; set; } = 0;
        public int? DatCocID { get; set; } // đơn phát sinh từ cọc — trừ tiền cọc vào tổng
        [Required] public PhuongThucThanhToan PhuongThucThanhToan { get; set; }
        [Required] public LoaiVanChuyen LoaiVanChuyen { get; set; }
        [StringLength(500)] public string? GhiChu { get; set; }
    }

    public class CapNhatTrangThaiDonRequest
    {
        [Required] public TrangThaiDonHang TrangThaiMoi { get; set; }
        [StringLength(50)] public string? MaVanDon { get; set; }
        [StringLength(300)] public string? LyDo { get; set; } // lý do khi admin hủy đơn
    }
    public class ChiTietDonResponse
    {
        public int ChiTietDonHangID { get; set; } // để khách đánh giá (bằng chứng đã mua)
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string? ImeiSnapshot { get; set; }
        public decimal GiaThanhToanThucTe { get; set; }
        public bool DaDanhGia { get; set; }
        public byte? SoSaoDaDanhGia { get; set; }
        public string? NoiDungDaDanhGia { get; set; }
        public string? UrlMediaDaDanhGia { get; set; }
    }

    public class DonHangResponse
    {
        public int DonHangID { get; set; }
        public string? MaVanDon { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal PhiVanChuyen { get; set; }
        public decimal? GiaTriGiamVoucher { get; set; }
        public int? DiemSuDung { get; set; }
        public decimal TienCocDaTra { get; set; }
        public decimal TongThanhToan { get; set; }
        public PhuongThucThanhToan PhuongThucThanhToan { get; set; }
        public TrangThaiDonHang TrangThaiDonHang { get; set; }
        public TrangThaiThanhToanDonHang TrangThaiThanhToan { get; set; }
        public LoaiVanChuyen LoaiVanChuyen { get; set; }
        public NguonTaoDon? NguonTaoDon { get; set; }
        public DateTime NgayTaoDon { get; set; }
        public DateTime? NgayGiao { get; set; }
        
        // Thông tin địa chỉ người đặt
        public string? TenNguoiNhan { get; set; }
        public string? SoDienThoaiNhan { get; set; }
        public string? DiaChiChiTiet { get; set; }
        public string? GhiChuKhach { get; set; }
        public string? LyDoHuy { get; set; }
        
        public List<ChiTietDonResponse> ChiTiet { get; set; } = new();
    }

    // ===== ĐƠN TẠI QUẦY (POS) =====
    /// <summary>Nhân viên bán trực tiếp: quét IMEI, thu tiền, giao máy ngay — phải có ca đang mở.</summary>
    public class TaoDonTaiQuayRequest
    {
        [Required, MinLength(1)] public List<string> ImeiSerials { get; set; } = new();
        public int? KhachUserID { get; set; } // null = khách lẻ
        public string? TenKhach { get; set; } // Tên khách lẻ (nếu không có UserID)
        public string? SdtKhach { get; set; } // SĐT khách lẻ
        [Required] public PhuongThucThanhToan PhuongThucThanhToan { get; set; } // TienMat / ChuyenKhoan
        public string? MaVoucher { get; set; }
        public int? DatCocID { get; set; } // khách đã cọc trước, đến lấy máy
        [StringLength(500)] public string? GhiChu { get; set; }
    }
}
