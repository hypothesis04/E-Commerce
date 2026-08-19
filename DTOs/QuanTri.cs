using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // ===== QUẢN LÝ NGƯỜI DÙNG / NHÂN VIÊN =====
    public class NguoiDungAdminResponse
    {
        public int UserID { get; set; }
        public string? HoTen { get; set; }
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public VaiTro VaiTro { get; set; }
        public HangThanhVien? HangThanhVien { get; set; }
        public decimal TongChiTieu { get; set; }
        public int DiemTichLuy { get; set; }
        public bool DangHoatDong { get; set; }
        public DateTime NgayTao { get; set; }
    }

    // Đổi vai trò 1 user (VD nâng khách thành nhân viên, hoặc hạ nhân viên về khách).
    public class DoiVaiTroRequest
    {
        [Required] public VaiTro VaiTroMoi { get; set; }
    }

    // Khóa / mở tài khoản.
    public class KhoaTaiKhoanRequest
    {
        [Required] public bool DangHoatDong { get; set; }
    }

    // ===== THỐNG KÊ / BÁO CÁO (Dashboard) =====
    public class ThongKeTongQuanResponse
    {
        // Thẻ số liệu tổng quan
        public decimal DoanhThuThang { get; set; }       // tổng tiền đơn HoanTat trong tháng hiện tại
        public decimal DoanhThuTong { get; set; }         // tổng tiền mọi đơn HoanTat
        public int SoDonThang { get; set; }               // số đơn tạo trong tháng
        public int SoDonChoXuLy { get; set; }             // đơn đang DaXacNhan/DangChuanBi/DangGiao
        public int SoSanPhamDangBan { get; set; }
        public int SoSanPhamChoKiemTra { get; set; }      // hàng nhập kho chưa qua checklist
        public int SoKhachHang { get; set; }
        public int SoNhanVien { get; set; }
        public int SoBaoHanhChoXuLy { get; set; }         // phiếu bảo hành chưa hoàn tất/từ chối
        public int SoTraHangChoXuLy { get; set; }         // yêu cầu trả hàng đang chờ duyệt hoặc chờ kiểm tra

        // Biểu đồ doanh thu 6 tháng gần nhất
        public List<DoanhThuThangItem> DoanhThu6Thang { get; set; } = new();
        // Top sản phẩm (model) bán chạy
        public List<TopModelItem> TopBanChay { get; set; } = new();
        // Phân bố đơn theo trạng thái
        public List<TrangThaiDonItem> PhanBoTrangThaiDon { get; set; } = new();
    }

    public class DoanhThuThangItem
    {
        public string Thang { get; set; } = string.Empty; // "01/2026"
        public decimal DoanhThu { get; set; }
        public int SoDon { get; set; }
    }

    public class TopModelItem
    {
        public string TenModel { get; set; } = string.Empty;
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TrangThaiDonItem
    {
        public TrangThaiDonHang TrangThai { get; set; }
        public int SoLuong { get; set; }
    }
}
