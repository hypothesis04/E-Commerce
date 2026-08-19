namespace ShopDoCongNgheCu.Api.Enums
{
    public enum LoaiThongBao : byte
    {
        DonHang = 1, BackInStock = 2, KhuyenMai = 3, BaoHanh = 4,
        KyGui = 5, DiemThuong = 6, DanhGiaThapMoi = 7
    }

    public enum KenhThongBao : byte { WebPush = 1, ZaloZNS = 2, Email = 3, SMS = 4 }

    public enum TrangThaiGuiThongBao : byte { ChoGui = 1, DaGui = 2, GuiThatBai = 3 }

    public enum LoaiGiaoDichDiem : byte
    {
        CongKhiMua = 1,       // cộng khi đơn HoanTat (qua 7 ngày đổi trả)
        TruKhiHoanTra = 2,    // thu hồi khi hoàn tiền — chặn trục lợi VIP
        SuKien = 3,
        DungThanhToan = 4,    // MỚI: trừ khi khách dùng điểm giảm giá đơn
        HoanLaiKhiHuyDon = 5  // MỚI: hoàn lại điểm đã dùng khi đơn bị hủy/timeout
    }

    public enum TrangThaiHopDongKyGui : byte { DangKyGui = 1, DaBanXong = 2, HetHanHopDong = 3, RutSom = 4 }

    // MỚI — vòng đời 1 ca làm việc tại quầy
    public enum TrangThaiCaLamViec : byte { DangMo = 1, DaDong = 2 }
}
