namespace ShopDoCongNgheCu.Api.Enums
{
    public enum LoaiGiamVoucher : byte { SoTienCoDinh = 1, PhanTram = 2, Freeship = 3 }

    public enum LoaiVoucher : byte { Newbie = 1, FlashSale = 2, Loyalty = 3, SinhNhat = 4, GioiThieu = 5 }

    public enum TrangThaiDatCoc : byte
    {
        DangGiu = 1, DaChuyenThanhDon = 2, HuyMatCoc = 3, DaHoanCoc = 4,
        DaHuyChoHoanTien = 5  // Tiền đã vào nhưng máy không giữ được → chờ admin hoàn tiền
    }

    public enum PhuongThucThanhToan : byte
    {
        COD = 1, VNPay = 2, MoMo = 3, ZaloPay = 4, TraGop = 5,
        TienMat = 6,     // MỚI: thanh toán tiền mặt tại quầy — tính vào đối soát ca làm việc
        ChuyenKhoan = 7  // MỚI: chuyển khoản tại quầy
    }

    public enum TrangThaiDonHang : byte
    {
        ChoThanhToan = 1, DaXacNhan = 2, DangChuanBi = 3, DangGiao = 4,
        DaGiao = 5, HoanTat = 6, DaHuy = 7, DangXuLyTraHang = 8,
        // MỚI: hủy đơn có 2 bên đồng ý (không cần migration — enum lưu byte)
        ChoXacNhanHuy = 9,        // admin yêu cầu hủy, chờ khách đồng ý
        DaHuyChoHoanTien = 10     // khách đồng ý hủy, đơn VNPay đã trả tiền -> chờ admin hoàn tiền
    }

    public enum TrangThaiThanhToanDonHang : byte { ChoThanhToan = 1, DaThanhToan = 2, DaHoanTien = 3, ThatBai = 4 }

    public enum LoaiVanChuyen : byte { HoaToc = 1, GHN = 2, GHTK = 3, JT = 4, TuDenLay = 5 }

    public enum NguonTaoDon : byte
    {
        Web = 1, Mobile = 2, AdminTao = 3,
        TaiQuay = 4 // MỚI: đơn nhân viên tạo tại quầy (POS) — bắt buộc gắn CaLamViecID
    }

    public enum LoaiChiTietDonHang : byte { SanPhamChinh = 1, QuaTang0Dong = 2, PhuKienCombo = 3 }
}
