namespace ShopDoCongNgheCu.Api.Services
{
    // ====================================================================
    // Exception NGHIỆP VỤ dùng CHUNG cho các domain MỚI từ đây trở đi (Sản phẩm, Đơn hàng...).
    // Domain Auth đã làm trước đó vẫn giữ nguyên "AuthException" riêng — KHÔNG đổi lại,
    // vì bạn đã test kỹ và đang chạy đúng, không có lý do phải sửa code đang chạy tốt.
    // Coi đây là "phiên bản tổng quát hóa" áp dụng từ module Sản phẩm trở về sau.
    // ====================================================================

    /// <summary>Lỗi nghiệp vụ đã lường trước (VD: trùng tên, không tìm thấy, còn ràng buộc...).</summary>
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
    }
}
