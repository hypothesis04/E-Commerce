using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Gộp toàn bộ DTO domain Sản phẩm (item vật lý) — cùng 1 nghiệp vụ, đọc/sửa cùng nhau.

    /// <summary>Khung phân trang dùng chung cho mọi API trả danh sách dài.</summary>
    public class PhanTrangResponse<T>
    {
        public List<T> DanhSach { get; set; } = new();
        public int TongSo { get; set; }
        public int Trang { get; set; }
        public int KichThuocTrang { get; set; }
        public int TongSoTrang => KichThuocTrang == 0 ? 0 : (int)Math.Ceiling((double)TongSo / KichThuocTrang);
    }

    /// <summary>Bộ lọc tìm kiếm sản phẩm — mọi field đều tùy chọn.</summary>
    public class TimKiemSanPhamRequest
    {
        public string? TuKhoa { get; set; }          // tìm trong tên model + mô tả
        public int? DanhMucID { get; set; }
        public string? Hang { get; set; }
        public TinhTrangNgoaiHinh? TinhTrang { get; set; }
        public byte? PinToiThieu { get; set; }
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }
        public string? SapXep { get; set; }          // "gia_asc" | "gia_desc" | "moi_nhat" (mặc định)
        public int Trang { get; set; } = 1;
        public int KichThuocTrang { get; set; } = 20;
        public TrangThaiSanPham? TrangThai { get; set; } // chỉ nhân viên được lọc trạng thái khác DangBan
        public bool XemDaXoa { get; set; } = false; // admin bật để xem cả hàng đã xóa mềm (thùng rác)
    }

    /// <summary>Thông tin sản phẩm cho KHÁCH — không bao giờ chứa GiaVon.</summary>
    public class SanPhamItemResponse
    {
        public int ItemID { get; set; }
        public int ModelID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string Hang { get; set; } = string.Empty;
        public string? ThongSoKyThuat { get; set; }
        public int ThoiHanBaoHanhThang { get; set; } // Thêm trường bảo hành
        public TinhTrangNgoaiHinh TinhTrangNgoaiHinh { get; set; }
        public byte? PhanTramPin { get; set; }
        public string MoTaChiTiet { get; set; } = string.Empty;
        public decimal GiaBan { get; set; }
        public decimal? GiaFlashSale { get; set; }
        public TrangThaiSanPham TrangThai { get; set; }
        public string? TagHienThi { get; set; }
        public int LuotXem { get; set; }
        public string? AnhChinh { get; set; }
        public List<AnhSanPhamResponse> DanhSachAnh { get; set; } = new();
        public bool DaDatCocCuaToi { get; set; }
    }

    /// <summary>Bản mở rộng cho NHÂN VIÊN/ADMIN — kèm giá vốn, IMEI, vị trí kho.</summary>
    public class SanPhamItemAdminResponse : SanPhamItemResponse
    {
        public string ImeiSerial { get; set; } = string.Empty;
        public string? MaSKU { get; set; }
        public decimal GiaVon { get; set; }
        public LoaiHangSanPham LoaiHang { get; set; }
        public string? ViTriKho { get; set; }
        public bool DaKiemTraiCloud { get; set; }
        public DateTime NgayNhapKho { get; set; }
        public bool BiAn { get; set; }
        public bool DaXoa { get; set; }
        
        // Thêm cho tính năng Bán tại quầy & theo dõi bảo hành
        public DateTime? NgayBanCuoi { get; set; }
        public string? ThongTinKhachMua { get; set; }
    }

    public class AnhSanPhamResponse
    {
        public int HinhAnhID { get; set; }
        public string UrlHinhAnh { get; set; } = string.Empty;
        public LoaiAnh LoaiAnh { get; set; }
        public bool LaChinh { get; set; }
    }

    /// <summary>Nhân viên kho nhập máy mới về — trạng thái ban đầu luôn là ChoKiemTra.</summary>
    public class NhapKhoRequest
    {
        [Required] public int ModelID { get; set; }
        [Required, StringLength(50)] public string ImeiSerial { get; set; } = string.Empty;
        [StringLength(30)] public string? MaSKU { get; set; }
        [Required] public string MoTaChiTiet { get; set; } = string.Empty;
        [Required, Range(0, 999999999999)] public decimal GiaVon { get; set; }
        [Required, Range(0, 999999999999)] public decimal GiaBan { get; set; }
        public LoaiHangSanPham LoaiHang { get; set; } = LoaiHangSanPham.HangShop;
        [StringLength(50)] public string? ViTriKho { get; set; }
        [StringLength(100)] public string? NguonIMEI { get; set; }
        public int? ThoiHanBaoHanhThang { get; set; } // Thời hạn bảo hành riêng cho chiếc máy này (nếu có)
    }

    /// <summary>Xác nhận checklist kỹ thuật — bắt buộc trước khi máy được đăng bán (Chương 3.8).</summary>
    public class XacNhanKiemTraRequest
    {
        [Required] public bool DaKiemTraiCloud { get; set; }
        [Required] public TinhTrangNgoaiHinh TinhTrangNgoaiHinh { get; set; }
        [Range(0, 100)] public byte? PhanTramPin { get; set; }
    }

    public class DoiGiaRequest
    {
        [Required, Range(0, 999999999999)] public decimal GiaMoi { get; set; }
        [StringLength(300)] public string? LyDo { get; set; }
        public decimal? GiaFlashSale { get; set; }
    }

    public class CapNhatSanPhamRequest
    {
        public string? MoTaChiTiet { get; set; }
        [StringLength(50)] public string? ViTriKho { get; set; }
        [StringLength(100)] public string? TagHienThi { get; set; }
        public decimal? GiaFlashSale { get; set; }
    }

    public class ThemAnhRequest
    {
        [Required, StringLength(500)] public string UrlHinhAnh { get; set; } = string.Empty;
        [Required] public LoaiAnh LoaiAnh { get; set; }
        public bool LaChinh { get; set; }
    }
    public class DoiTrangThaiSanPhamRequest { public byte TrangThaiMoi { get; set; } }
    public class DoiAnRequest { public bool BiAn { get; set; } }

}
