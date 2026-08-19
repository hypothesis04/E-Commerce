using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng DONHANG. Nguyên tắc: MỌI số tiền do Backend tự tính từ database, không tin Frontend.
    /// CẬP NHẬT so với bản cũ: thêm CaLamViecID (đơn POS gắn ca nhân viên) và DiaChiID
    /// đổi thành nullable (đơn tại quầy / tự đến lấy không có địa chỉ giao).
    /// </summary>
    public class DonHang
    {
        public int DonHangID { get; set; }
        public string? MaVanDon { get; set; }

        public int UserID { get; set; }
        public int? DiaChiID { get; set; }   // nullable — đơn tại quầy không có địa chỉ giao
        public int? VoucherID { get; set; }
        public int? DatCocID { get; set; }
        public int? CaLamViecID { get; set; } // MỚI — đơn POS thuộc ca nào (đối soát tiền mặt)

        public decimal TongTienHang { get; set; }
        public decimal PhiVanChuyen { get; set; }
        public decimal? GiaTriGiamVoucher { get; set; }
        public int? DiemSuDung { get; set; }
        public decimal TongThanhToan { get; set; } // = MAX(0, ...) — chặn tổng tiền âm

        public PhuongThucThanhToan PhuongThucThanhToan { get; set; }
        public TrangThaiDonHang TrangThaiDonHang { get; set; } = TrangThaiDonHang.ChoThanhToan;
        public TrangThaiThanhToanDonHang TrangThaiThanhToan { get; set; } = TrangThaiThanhToanDonHang.ChoThanhToan;
        public LoaiVanChuyen LoaiVanChuyen { get; set; }

        public string? GhiChuKhach { get; set; }
        public NguonTaoDon? NguonTaoDon { get; set; }
        public int? DiemTichLuyNhan { get; set; }

        public DateTime NgayTaoDon { get; set; } = DateTime.UtcNow;
        public DateTime? NgayGiao { get; set; }     // mốc tính 7 ngày đổi trả
        public DateTime? NgayHoanTat { get; set; }

        public NguoiDung NguoiDung { get; set; } = null!;
        public DiaChi? DiaChi { get; set; }
        public Voucher? Voucher { get; set; }
        public DatCoc? DatCoc { get; set; }
        public CaLamViec? CaLamViec { get; set; }
        public ICollection<ChiTietDonHang> ChiTietList { get; set; } = new List<ChiTietDonHang>();
    }
}
