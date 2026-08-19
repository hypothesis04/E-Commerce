using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng THONGBAO — Giai đoạn 2. Bản đầu chỉ cần kênh WebPush (in-app), CHƯA cần tích hợp
    /// thật Zalo ZNS/SMS (Chương 6.3 báo cáo) — cột Kenh vẫn để sẵn cho việc mở rộng sau này.
    /// </summary>
    public class ThongBao
    {
        public int ThongBaoID { get; set; }

        public int UserID { get; set; }

        public LoaiThongBao LoaiThongBao { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;

        public KenhThongBao Kenh { get; set; } = KenhThongBao.WebPush;

        public bool DaDoc { get; set; } = false;
        public TrangThaiGuiThongBao TrangThaiGui { get; set; } = TrangThaiGuiThongBao.ChoGui;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;
        public DateTime? NgayGui { get; set; } // Thời điểm GỬI THỰC TẾ, có thể trễ hơn NgayTao nếu xử lý qua hàng đợi

        // ----- Navigation -----
        public NguoiDung NguoiDung { get; set; } = null!;
    }
}
