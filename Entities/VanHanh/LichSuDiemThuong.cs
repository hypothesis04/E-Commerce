using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    /// <summary>
    /// Bảng LICHSUDIEMTHUONG — ghi lại TỪNG lần điểm thưởng của 1 khách bị thay đổi (cộng/trừ).
    /// KHÔNG chỉ đơn giản cộng/trừ trực tiếp vào NguoiDung.DiemTichLuy rồi thôi — bảng này là
    /// bằng chứng đối soát khi có tranh chấp (VD: khách khiếu nại "sao tự nhiên tôi bị trừ điểm"),
    /// nhìn vào đây biết ngay lý do trừ là do đơn nào bị hoàn trả (Bug 1, Bug 10 — Chương 4.4 báo cáo).
    /// </summary>
    public class LichSuDiemThuong
    {
        public int LichSuDiemID { get; set; }

        public int UserID { get; set; }

        // Số dương = cộng điểm, số âm = trừ điểm — dùng CHUNG 1 cột thay vì tách 2 cột riêng
        // (SoDiemCong/SoDiemTru) để dễ SUM() tính tổng điểm hiện tại từ lịch sử này.
        public int SoDiemThayDoi { get; set; }

        public LoaiGiaoDichDiem LoaiGiaoDich { get; set; }

        public int? DonHangID { get; set; } // Gắn với đơn hàng nào (nếu là cộng điểm mua hàng)
        public int? TraTraID { get; set; }  // Gắn với yêu cầu trả hàng nào (nếu là trừ điểm do hoàn trả)

        public DateTime NgayGiaoDich { get; set; } = DateTime.UtcNow;
        public string? GhiChu { get; set; } // VD: "Thu hồi điểm do hoàn trả đơn #123"

        // ----- Navigation -----
        public NguoiDung NguoiDung { get; set; } = null!;
        public DonHang? DonHang { get; set; }
        public TraHang? TraHang { get; set; }
    }
}
