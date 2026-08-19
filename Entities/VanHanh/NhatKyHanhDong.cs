namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng NHATKYHANHDONG — audit log, ghi lại MỌI thao tác quan trọng trong hệ thống.
    /// Mục đích chính: phát hiện gian lận NỘI BỘ (rủi ro "nhân viên nội gián", Chương 3.12 báo cáo)
    /// — VD: nhân viên tự ý sửa giá bán rồi mua giúp người quen giá rẻ, log này giúp truy vết lại được.
    /// </summary>
    public class NhatKyHanhDong
    {
        // "long" (8 byte) thay vì "int" (4 byte) vì bảng log này sẽ phát sinh RẤT NHIỀU dòng
        // theo thời gian (mỗi request quan trọng đều ghi 1 dòng) — int có thể tràn số sau vài năm chạy thật.
        public long LogID { get; set; }

        public int? UserID { get; set; } // NULL nếu hành động do khách vãng lai hoặc chính hệ thống (Batch Job) tự thực hiện

        public string BangThayDoi { get; set; } = string.Empty; // VD: "SANPHAMITEM", "DONHANG"
        public int? RecordID { get; set; } // ID của dòng bị tác động trong bảng đó

        public string HanhDong { get; set; } = string.Empty; // VD: "INSERT", "UPDATE", "DELETE", "LOGIN"

        public string? GiaTriCu { get; set; } // JSON — dữ liệu TRƯỚC khi thay đổi
        public string? GiaTriMoi { get; set; } // JSON — dữ liệu SAU khi thay đổi

        public string? DiaChiIP { get; set; } // Hỗ trợ phát hiện truy cập bất thường

        public DateTime ThoiGian { get; set; } = DateTime.UtcNow;

        // ----- Navigation -----
        public NguoiDung? NguoiDung { get; set; }
    }
}
