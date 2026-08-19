namespace ShopDoCongNgheCu.Api.Enums
{
    public enum TinhTrangNgoaiHinh : byte
    {
        LikeNew99 = 1, Dep97 = 2, Tot95 = 3, DungTot90 = 4, CanSuaNho = 5
    }

    // State Machine sản phẩm — quy tắc chuyển trạng thái enforce ở Service, không tin Frontend.
    public enum TrangThaiSanPham : byte
    {
        ChoKiemTra = 1,   // vừa nhập kho, chưa qua checklist — chưa hiển thị web
        DangBan = 2,
        DatCocGiu = 3,    // có khách đặt cọc (bảng DATCOC)
        DaBan = 4,
        DangBaoHanh = 5,
        LoiKho = 6,       // hàng trả về / lỗi — tạm ẩn
        KyGui = 7,        // hàng ký gửi chờ xử lý ban đầu
        GiuThanhToan = 8  // MỚI: giữ chỗ khi khách vào bước thanh toán online (30 phút) — batch job tự nhả nếu quá hạn
    }

    public enum LoaiHangSanPham : byte { HangShop = 1, KyGui = 2, ThuMua = 3 }

    public enum LoaiAnh : byte { TongThe = 1, ChiTietLoi = 2, DongGoi = 3, Video = 4 }
}
