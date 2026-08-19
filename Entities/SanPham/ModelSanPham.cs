namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng MODELSANPHAM — bảng CHA trong thiết kế Parent/Child (xem Chương 5.1 báo cáo).
    /// Đại diện cho 1 DÒNG máy chung (VD: "Dell Latitude 5420") — KHÔNG phải 1 máy vật lý cụ thể.
    /// Nhiều máy vật lý khác nhau (SANPHAMITEM, mỗi cái 1 IMEI riêng) có thể cùng thuộc 1 ModelSanPham.
    /// Tách bảng này ra để gom đánh giá (sao) và thông số kỹ thuật DÙNG CHUNG,
    /// tránh phải nhập lại thông số CPU/RAM cho từng máy một.
    /// </summary>
    public class ModelSanPham
    {
        public int ModelID { get; set; }

        public int DanhMucID { get; set; }

        public string TenModel { get; set; } = string.Empty; // VD: "Dell Latitude 5420"
        public string Hang { get; set; } = string.Empty;      // VD: "Dell", "Apple", "HP"

        public short? NamSanXuat { get; set; }

        // Lưu dạng JSON (VD: {"cpu":"i5-1135G7","ram":"16GB","man_hinh":"14 inch FHD"})
        // thay vì tạo riêng từng cột CPU/RAM/ManHinh — vì mỗi dòng máy có thông số khác nhau,
        // tạo cột cứng sẽ phải sửa cấu trúc bảng liên tục khi thêm dòng máy mới.

        public int ThoiHanBaoHanhThang { get; set; } = 6;
        public string? ThongSoKyThuat { get; set; }

        public string Slug { get; set; } = string.Empty;

        // Rating trung bình — con số này được TÍNH LẠI (không phải nhập tay) mỗi khi có
        // đánh giá mới, dựa trên bảng DANHGIA — sẽ code hàm tính này ở Service sau.
        public decimal? TongSoSao { get; set; }
        public int SoLuongDanhGia { get; set; } = 0;

        // ----- Navigation -----
        public DanhMucSanPham DanhMucSanPham { get; set; } = null!;
        public ICollection<SanPhamItem> SanPhamItemList { get; set; } = new List<SanPhamItem>();
    }
}
