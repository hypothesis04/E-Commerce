namespace ShopDoCongNgheCu.Api.Enums
{
    public enum LyDoTraHang : byte { LoiNguon = 1, LoiManHinh = 2, SaiMoTa = 3, Khac = 4 }

    /// <summary>
    /// State Machine của 1 yêu cầu trả hàng (Chương 4.3 Quy trình B báo cáo).
    /// Trạng thái Rejected có kèm bằng chứng (KetQuaKiemTra) khi IMEI đối chiếu không khớp.
    /// </summary>
    public enum TrangThaiTraHang : byte
    {
        Requested = 1,    // Khách vừa gửi yêu cầu, bắt buộc kèm video bóc hàng
        ShopApproved = 2, // Admin duyệt sơ bộ qua video, sinh mã vận đơn hoàn hàng
        Returning = 3,    // Hàng đang trên đường về shop
        Inspecting = 4,   // Nhân viên đang đối chiếu IMEI/tình trạng máy nhận về
        Refunded = 5,     // Hợp lệ — đã hoàn tiền
        Rejected = 6      // Không hợp lệ (IMEI không khớp / máy khác tình trạng lúc bán)
    }

    public enum TrangThaiBaoHanh : byte { ChoNhanMay = 0, DaNhanMay = 1, DangChuanDoan = 2, DangSuaChua = 3, SanSangTra = 4, HoanTat = 5, TuChoi = 6 }

    public enum TrangThaiDanhGia : byte { HienThi = 1, DaAn = 2, ChoDuyet = 3 }

    public enum DonViTraGop : byte { TheTinDung = 1, HomeCredit = 2, HDSaison = 3 }

    public enum TrangThaiTraGop : byte { DangTra = 1, HoanTat = 2, QuaHan = 3 }

    /// Luồng shop THU MUA lại máy từ khách — 1 trong 3 nguồn hàng 
    public enum TrangThaiThuMua : byte
    {
        DangBaoGia = 1,
        DaHenGio = 2,           // Đã hẹn khách mang máy tới kiểm tra trực tiếp
        DaMuaMay = 3,
        DaNhapKho = 4,          // Đã tạo SanPhamItem tương ứng, sẵn sàng lên kệ bán
        KhachCheGiaTuChoi = 5   // Kiểm tra thực tế xong, khách không đồng ý giá thực mua → hủy giao dịch
    }

   

}
