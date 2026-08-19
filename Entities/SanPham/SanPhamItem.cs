using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng SANPHAMITEM — bảng TRUNG TÂM của toàn hệ thống (Chương 5.1, 5.3 báo cáo).
    /// Mỗi dòng = MỘT thiết bị vật lý DUY NHẤT gắn với 1 IMEI/Serial — khác hẳn thương mại điện tử
    /// bán hàng mới (bán theo SKU số lượng, 100 cái giống hệt nhau). Ở đây bán xong 1 dòng là HẾT,
    /// không có khái niệm "còn 5 sản phẩm trong kho" như hàng mới.
    /// </summary>
    public class SanPhamItem
    {
        public int ItemID { get; set; }

        public int ModelID { get; set; } // FK -> ModelSanPham (dòng máy chung)

        public string ImeiSerial { get; set; } = string.Empty; // Định danh duy nhất của CHÍNH máy này
        public string? MaSKU { get; set; } // Mã nội bộ, in tem dán lên máy để nhân viên kho dễ tra

        public TinhTrangNgoaiHinh TinhTrangNgoaiHinh { get; set; }

        // "byte?" vì không phải máy nào cũng đo được pin ngay (VD: máy bàn không có pin) — 0-100.
        public byte? PhanTramPin { get; set; }

        public string MoTaChiTiet { get; set; } = string.Empty; // Mô tả trung thực: vết xước, lỗi nhỏ...

        // ----- Giá -----
        // GiaVon: giá nhập — TUYỆT ĐỐI không trả field này về cho Frontend/khách hàng xem,
        // sẽ nhớ lọc field này ra khi viết DTO ở tầng API (chỉ Admin mới được xem qua API riêng).
        public decimal GiaVon { get; set; }
        public decimal GiaBan { get; set; } // Giá niêm yết hiện tại — Backend LUÔN tự đọc giá này khi tính đơn hàng, không tin số Frontend gửi lên
        public decimal? GiaFlashSale { get; set; } // NULL = không đang flash sale

        public TrangThaiSanPham TrangThai { get; set; } = TrangThaiSanPham.ChoKiemTra;
        public LoaiHangSanPham LoaiHang { get; set; } = LoaiHangSanPham.HangShop;

        public DateTime NgayNhapKho { get; set; } = DateTime.UtcNow;
        public DateTime? NgayDangBan { get; set; }

        // Mốc thời gian dùng cho Batch Job quét hàng tồn > 30 ngày (Chương 4.3, Quy trình C)
        // — mỗi lần có người xem/hỏi mua thì cập nhật lại ngày này, KHÔNG phải ngày đăng ban đầu.
        public DateTime? NgayBanCuoi { get; set; }

        public string? ViTriKho { get; set; } // Kệ/ngăn vật lý trong kho — hỗ trợ nhân viên tìm máy nhanh

        // Thời hạn bảo hành riêng cho CHÍNH chiếc máy này (nếu null thì mặc định lấy theo Dòng máy ModelSanPham)
        public int? ThoiHanBaoHanhThang { get; set; }

        // ----- Chống bán máy dính tài khoản cũ (rủi ro nghiêm trọng, Chương 3.13) -----
        public bool DaKiemTraiCloud { get; set; } = false;
        public DateTime? NgayKiemTraiCloud { get; set; }
        public int? NhanVienKiemTraID { get; set; } // FK -> NguoiDung, ai là người kiểm tra

        public string? TagHienThi { get; set; } // VD: "Trending", "Hot", "Xả kho" — hiển thị badge ở Frontend

        // Ẩn khỏi web khách (= "ngừng bán" chủ động). Khách KHÔNG thấy, Admin VẪN thấy trong khu quản trị.
        public bool BiAn { get; set; } = false;

        // Xóa mềm — coi như đã bỏ, không hiện ở mọi danh sách bán. Chỉ còn trong khu Admin để khôi phục.
        // Dùng xóa mềm thay xóa cứng vì máy có thể đã gắn với đơn hàng cũ (giữ toàn vẹn dữ liệu lịch sử).
        public bool DaXoa { get; set; } = false;

        public int LuotXem { get; set; } = 0;

        public string? NguonIMEI { get; set; } // Ghi chú nguồn đã tra cứu IMEI — chống hàng gian/trộm cắp

        // ----- Chống bán trùng 1 máy cho 2 khách cùng lúc (Optimistic Concurrency) -----
        // Đây CHÍNH LÀ cơ chế chống lại Bug "Race Condition" đã phân tích trong báo cáo:
        // khi 2 request cùng cố gắng UPDATE 1 dòng SANPHAMITEM cùng lúc, EF Core sẽ kiểm tra
        // RowVersion trước — request nào tới trước thắng, request tới sau sẽ bị từ chối
        // (ném ra DbUpdateConcurrencyException) thay vì âm thầm ghi đè lẫn nhau.
        public byte[]? RowVersion { get; set; }

        // ----- Navigation -----
        public ModelSanPham ModelSanPham { get; set; } = null!;
        public NguoiDung? NhanVienKiemTra { get; set; }
        public ICollection<HinhAnhSanPham> HinhAnhList { get; set; } = new List<HinhAnhSanPham>();
        public ICollection<LichSuGiaSanPham> LichSuGiaList { get; set; } = new List<LichSuGiaSanPham>();

        // 1 máy vật lý có thể được ký gửi NHIỀU LẦN trong vòng đời của nó
        // (ký gửi lần 1 hết hạn, chủ lấy về, đem ký gửi lại lần 2 vẫn hợp lệ)
        // — vì vậy đây là quan hệ 1-NHIỀU, không phải 1-1.
        public ICollection<HopDongKyGui> HopDongKyGuiList { get; set; } = new List<HopDongKyGui>();
    }
}
