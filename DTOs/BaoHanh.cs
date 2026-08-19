using System.ComponentModel.DataAnnotations;
using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.DTOs
{
    // Bảo hành theo IMEI: nhân viên nhận máy lỗi từ khách, đối chiếu IMEI đúng máy shop từng bán,
    // lập phiếu, cập nhật tiến trình sửa. Khác TRẢ HÀNG (hoàn tiền) — bảo hành chỉ sửa/đổi máy.

    public class TaoBaoHanhRequest
    {
        [Required] public int ItemID { get; set; }          // máy nào (shop tra theo IMEI ra ItemID)
        [Required] public int KhachUserID { get; set; }     // khách sở hữu máy
        [Required, StringLength(50)] public string ImeiXacNhan { get; set; } = string.Empty; // gõ lại IMEI để double-check
        [Required, StringLength(1000)] public string MoTaLoi { get; set; } = string.Empty;
        public DateTime? NgayHenTra { get; set; }
    }

    // Khách tự gửi yêu cầu bảo hành từ máy đã mua (không cần tới cửa hàng gõ IMEI).
    public class YeuCauBaoHanhRequest
    {
        [Required] public int ItemID { get; set; }          // máy khách muốn bảo hành (từ đơn đã mua)
        [Required, StringLength(1000)] public string MoTaLoi { get; set; } = string.Empty;
        public string? HinhThucGui { get; set; }            // "DenShop" | "GuiShip"
    }

    public class CapNhatBaoHanhRequest
    {
        public TrangThaiBaoHanh? TrangThai { get; set; }
        public decimal? ChiPhiLinhKien { get; set; }        // nội bộ, không lộ cho khách
        public DateTime? NgayHenTra { get; set; }
        public string? GhiChuNoiBo { get; set; }            // ghi chú kỹ thuật nội bộ
        public string? LinhKienThay { get; set; }           // VD: "Màn LCD mới"
        public string? LyDoTuChoi { get; set; }             // bắt buộc khi chuyển sang TuChoi
    }

    public class BaoHanhResponse
    {
        public int BaoHanhID { get; set; }
        public string MaBaoHanh { get; set; } = string.Empty;
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string ImeiXacNhan { get; set; } = string.Empty;
        public string HoTenKhach { get; set; } = string.Empty;
        public string SoDienThoaiKhach { get; set; } = string.Empty;
        public string MoTaLoi { get; set; } = string.Empty;
        public TrangThaiBaoHanh TrangThai { get; set; }
        public string? TenTrangThai { get; set; }           // nhãn tiếng Việt dễ đọc cho khách
        public DateTime NgayNhanMay { get; set; }
        public DateTime? NgayHenTra { get; set; }
        public DateTime? NgayTraMay { get; set; }

        // Thông tin hạn bảo hành + đếm ngược + số lần BH.
        public DateTime? NgayBatDauBaoHanh { get; set; }
        public DateTime? NgayHetHanBaoHanh { get; set; }
        public bool TrongThoiHan { get; set; }
        public int SoNgayConLai { get; set; }               // <=0 nghĩa là hết hạn
        public int SoLanDaBaoHanh { get; set; }

        public string? LinhKienThay { get; set; }
        public string? GhiChuNoiBo { get; set; }
        public string? LyDoTuChoi { get; set; }
        public string? HinhThucGui { get; set; }
    }

    // Kiểm tra 1 máy có bảo hành được không (còn hạn?) + số lần đã BH — cho màn "Bảo hành của bạn".
    public class TinhTrangBaoHanhResponse
    {
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string? AnhChinh { get; set; }
        public DateTime? NgayMua { get; set; }
        public DateTime? NgayHetHanBaoHanh { get; set; }
        public int SoNgayConLai { get; set; }
        public bool ConHanBaoHanh { get; set; }
        public int SoLanDaBaoHanh { get; set; }
        public bool BiTuChoiBaoHanh { get; set; }
        public string? LyDoTuChoi { get; set; }
    }

    // DTO danh sách tất cả các máy đã bán ra & tình trạng bảo hành (Cho Tab Thiết bị còn bảo hành)
    public class NgungBaoHanhRequest
    {
        [Required] public int ItemID { get; set; }
        [Required, StringLength(500)] public string LyDo { get; set; } = string.Empty;
    }

    public class MayDaBanBaoHanhResponse
    {
        public int ItemID { get; set; }
        public string TenModel { get; set; } = string.Empty;
        public string ImeiSerial { get; set; } = string.Empty;
        public string HoTenKhach { get; set; } = string.Empty;
        public string SoDienThoaiKhach { get; set; } = string.Empty;
        public int DonHangID { get; set; }
        public DateTime NgayGiaoMay { get; set; }
        public DateTime NgayHetHanBaoHanh { get; set; }
        public int ThoiHanBaoHanhThang { get; set; }
        public int SoNgayConLai { get; set; }
        public bool ConHanBaoHanh { get; set; }
        public bool BiNgungBaoHanh { get; set; }
        public string? LyDoNgungBaoHanh { get; set; }
    }
}
