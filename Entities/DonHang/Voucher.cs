using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng VOUCHER — mã giảm giá. Có RowVersion vì đây là 1 trong những bảng DỄ XẢY RA
    /// Race Condition nhất: 2 khách cùng bấm "Áp dụng" 1 mã chỉ còn đúng 1 lượt dùng cuối cùng
    /// TRONG CÙNG 1 KHOẢNH KHẮC — nếu không chống, cả 2 đều được duyệt thành công (Bug 4 báo cáo).
    /// </summary>
    public class Voucher
    {
        public int VoucherID { get; set; }

        public string MaCode { get; set; } = string.Empty; // Mã khách tự nhập lúc checkout, VD: "NEWBIE50"

        public LoaiGiamVoucher LoaiGiam { get; set; }
        public decimal GiaTriGiam { get; set; } // Số tiền HOẶC %, ý nghĩa phụ thuộc LoaiGiam
        public decimal? GiamToiDa { get; set; } // Chỉ áp dụng khi LoaiGiam = PhanTram, chặn giảm quá nhiều
        public decimal? DonToiThieu { get; set; } // Đơn hàng phải đạt giá trị tối thiểu này mới dùng được mã

        public HangThanhVien? HangApDung { get; set; } // NULL = áp dụng cho MỌI hạng thành viên
        public string? DanhMucApDung { get; set; } // Chuỗi các DanhMucID cách nhau dấu phẩy, NULL = mọi danh mục

        public int? SoLuongTong { get; set; } // NULL = không giới hạn số lượt dùng
        public int SoLuongDaDung { get; set; } = 0; // Cột này CHÍNH LÀ nơi dễ Race Condition nói ở trên

        public byte? SoLanMoiKhach { get; set; } // Giới hạn 1 khách được dùng mã này tối đa mấy lần

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public LoaiVoucher LoaiVoucher { get; set; }
        public bool DangKichHoat { get; set; } = true; // Admin có thể tắt mã giữa chừng mà không cần xóa

        // Optimistic Concurrency — xem giải thích chi tiết ở SanPhamItem.RowVersion,
        // áp dụng nguyên lý y hệt cho cột SoLuongDaDung ở trên.
        public byte[]? RowVersion { get; set; }
    }
}
