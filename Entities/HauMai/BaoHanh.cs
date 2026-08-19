using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng BAOHANH — Giai đoạn 2. Khác với TRAHANG (đổi trả/hoàn tiền do LỖI TỪ SHOP),
    /// bảng này xử lý sửa chữa do hỏng hóc PHÁT SINH TRONG QUÁ TRÌNH SỬ DỤNG — không sinh ra
    /// nghiệp vụ hoàn tiền (Refund), chỉ có sửa hoặc đổi máy tương đương.
    /// </summary>
    public class BaoHanh
    {
        public int BaoHanhID { get; set; }

        public string MaBaoHanh { get; set; } = string.Empty; // In ra phiếu giấy đưa cho khách giữ

        public int ItemID { get; set; }
        public int UserID { get; set; }

        public string ImeiXacNhan { get; set; } = string.Empty; // Nhân viên gõ lại IMEI lúc nhận máy — double-check đúng máy đã bán
        public string MoTaLoi { get; set; } = string.Empty;

        public TrangThaiBaoHanh TrangThai { get; set; } = TrangThaiBaoHanh.ChoNhanMay;

        public decimal? ChiPhiLinhKien { get; set; } // Chi phí nội bộ, không hiển thị cho khách

        public int? NhanVienKyThuatID { get; set; }

        public DateTime NgayNhanMay { get; set; }
        public DateTime? NgayHenTra { get; set; }
        public DateTime? NgayTraMay { get; set; }

        // ===== BỔ SUNG: NGHIỆP VỤ BẢO HÀNH CHUẨN =====

        // Mốc bảo hành của MÁY — snapshot lúc lập phiếu (tính từ ngày giao đơn + thời hạn model).
        public DateTime? NgayBatDauBaoHanh { get; set; }  // = ngày giao máy cho khách
        public DateTime? NgayHetHanBaoHanh { get; set; }  // = ngày bắt đầu + ThoiHanBaoHanhThang của model

        // Phiếu này lập khi máy CÒN hạn hay HẾT hạn (quyết định miễn phí hay tính phí sửa).
        public bool TrongThoiHan { get; set; } = true;

        // Ghi chú nội bộ của kỹ thuật (không lộ cho khách) + linh kiện đã thay.
        public string? GhiChuNoiBo { get; set; }
        public string? LinhKienThay { get; set; }   // VD: "Màn LCD mới", "Pin"

        // Lý do từ chối bảo hành — HIỆN cho khách khi trạng thái = TuChoi (VD lỗi người dùng, hết hạn).
        public string? LyDoTuChoi { get; set; }

        // Hình thức khách gửi máy: "DenShop" (đến cửa hàng) hoặc "GuiShip" (gửi chuyển phát).
        public string? HinhThucGui { get; set; }

        // ----- Navigation -----
        public SanPhamItem SanPhamItem { get; set; } = null!;
        public NguoiDung NguoiDung { get; set; } = null!;
        public NguoiDung? NhanVienKyThuat { get; set; }
    }
}
