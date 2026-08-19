using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp DTO nhóm Vận hành: Voucher (admin quản lý) + Ca làm việc (nhân viên tại quầy).

    // ===== VOUCHER =====
    public class TaoVoucherRequest
    {
        [Required, StringLength(50)] public string MaCode { get; set; } = string.Empty;
        [Required] public LoaiGiamVoucher LoaiGiam { get; set; }
        [Required, Range(0, 999999999999)] public decimal GiaTriGiam { get; set; }
        public decimal? GiamToiDa { get; set; }
        public decimal? DonToiThieu { get; set; }
        public HangThanhVien? HangApDung { get; set; }
        public int? SoLuongTong { get; set; }
        public byte? SoLanMoiKhach { get; set; }
        [Required] public DateTime NgayBatDau { get; set; }
        [Required] public DateTime NgayKetThuc { get; set; }
        [Required] public LoaiVoucher LoaiVoucher { get; set; }
    }

    public class VoucherResponse
    {
        public int VoucherID { get; set; }
        public string MaCode { get; set; } = string.Empty;
        public LoaiGiamVoucher LoaiGiam { get; set; }
        public decimal GiaTriGiam { get; set; }
        public decimal? GiamToiDa { get; set; }
        public decimal? DonToiThieu { get; set; }
        public int? SoLuongTong { get; set; }
        public int SoLuongDaDung { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool DangKichHoat { get; set; }
    }

    // ===== CA LÀM VIỆC =====
    public class MoCaRequest
    {
        [Required, Range(0, 999999999)] public decimal TienMatDauCa { get; set; } // tiền lẻ trong két đầu ca
    }

    public class DongCaRequest
    {
        [Required, Range(0, 999999999999)] public decimal TienMatCuoiCaKhaiBao { get; set; } // nhân viên tự đếm két
        [StringLength(500)] public string? GhiChu { get; set; }
    }

    public class CaLamViecResponse
    {
        public int CaID { get; set; }
        public int NhanVienID { get; set; }
        public string? TenNhanVien { get; set; }
        public DateTime ThoiGianMoCa { get; set; }
        public DateTime? ThoiGianDongCa { get; set; }
        public decimal TienMatDauCa { get; set; }
        public decimal? TienMatCuoiCaKhaiBao { get; set; }
        public decimal? TienMatHeThong { get; set; }
        public decimal? ChenhLech { get; set; } // âm = thiếu tiền két
        public int SoDonTrongCa { get; set; }
        public TrangThaiCaLamViec TrangThai { get; set; }
    }
}
