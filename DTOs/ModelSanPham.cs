using System.ComponentModel.DataAnnotations;

namespace ShopDoCongNgheCu.Api.DTOs
{
    /// <summary>Dữ liệu trả về cho Client khi xem 1 model máy.</summary>
    public class ModelSanPhamResponse
    {
        public int ModelID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string Hang { get; set; } = string.Empty;
        public int DanhMucID { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public short? NamSanXuat { get; set; }
        public string? ThongSoKyThuat { get; set; }
        public string Slug { get; set; } = string.Empty;
        public decimal? TongSoSao { get; set; }
        public int SoLuongDanhGia { get; set; }

        // Tính TOÁN LÚC TRẢ VỀ (không lưu sẵn trong database) — đếm số SanPhamItem thuộc
        // model này đang thực sự hiển thị bán, để Frontend biết "còn hàng hay hết hàng"
        // mà không cần gọi thêm 1 API riêng.
        public int SoLuongDangBan { get; set; }

        // Thời hạn bảo hành mặc định của dòng máy này (tháng).
        public int ThoiHanBaoHanhThang { get; set; }
    }

    /// <summary>Dữ liệu Client gửi lên khi tạo model máy mới.</summary>
    public class TaoModelRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên model")]
        [StringLength(200)]
        public string TenModel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập hãng sản xuất")]
        [StringLength(100)]
        public string Hang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int DanhMucID { get; set; }

        public short? NamSanXuat { get; set; }

        // Chuỗi JSON, VD: {"cpu":"i5-1135G7","ram":"16GB"} — Service sẽ kiểm tra
        // đúng định dạng JSON trước khi lưu (khớp CHECK constraint đã khai ở AppDbContext).
        public string? ThongSoKyThuat { get; set; }

        public string? Slug { get; set; } // Bỏ trống thì Service tự sinh từ TenModel

        // Thời hạn bảo hành của dòng máy (tháng). Mặc định 6 tháng.
        public int ThoiHanBaoHanhThang { get; set; } = 6;
    }

    /// <summary>Dữ liệu Client gửi lên khi sửa model máy — field null nghĩa là "giữ nguyên".</summary>
    public class CapNhatModelRequest
    {
        [StringLength(200)]
        public string? TenModel { get; set; }

        [StringLength(100)]
        public string? Hang { get; set; }

        public int? DanhMucID { get; set; }
        public short? NamSanXuat { get; set; }
        public string? ThongSoKyThuat { get; set; }
        public string? Slug { get; set; }

        // Thời hạn bảo hành (tháng). null = giữ nguyên.
        public int? ThoiHanBaoHanhThang { get; set; }
    }
}