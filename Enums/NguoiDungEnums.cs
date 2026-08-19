namespace ShopDoCongNgheCu.Api.Enums
{
    // ====================================================================
    // ENUM cho bảng NGUOIDUNG.
    // Dùng "enum" thay vì số nguyên (1, 2, 3...) viết trực tiếp trong code,
    // để khi đọc code biết ngay ý nghĩa, không phải nhớ số nào là gì.
    // Kiểu byte (thay vì int mặc định) để khớp đúng cột TINYINT trong thiết kế CSDL
    // — tiết kiệm dung lượng lưu trữ (1 byte thay vì 4 byte).
    // ====================================================================

    /// <summary>
    /// Vai trò của một tài khoản trong hệ thống — quyết định API nào được phép gọi.
    /// Việc phân quyền thật sự (chặn API) sẽ làm ở tầng Controller sau này bằng [Authorize(Roles = "...")].
    /// </summary>
    public enum VaiTro : byte
    {
        Khach = 1,           // Khách hàng thông thường — chỉ thao tác trên dữ liệu của chính mình
        NhanVienBanHang = 2, // Xử lý đơn hàng, chat khách — KHÔNG được xem báo cáo tài chính
        NhanVienKho = 3,     // Nhập/xuất kho theo IMEI — KHÔNG được sửa giá bán
        Admin = 4            // Toàn quyền — chỉ chủ shop / quản lý cấp cao mới có vai trò này
    }

    /// <summary>
    /// Hạng thành viên — tính theo tổng chi tiêu (NguoiDung.TongChiTieu), dùng để áp voucher/ưu đãi riêng.
    /// Xem chi tiết mốc chi tiêu ở Chương 3.11 báo cáo.
    /// </summary>
    public enum HangThanhVien : byte
    {
        Dong = 1, // Dưới 5 triệu — mặc định khi mới đăng ký, chưa có đơn hàng nào hoàn tất
        Bac = 2,  // 5 - 15 triệu
        Vang = 3, // 15 - 30 triệu
        Vip = 4   // Trên 30 triệu — được đặt cọc qua điện thoại, ưu tiên bảo hành
    }

    /// <summary>
    /// Mục đích của 1 mã OTP gửi về số điện thoại — 1 bảng OTP dùng chung cho nhiều luồng,
    /// nên cần cột này để phân biệt "verify để đăng ký" khác với "verify để lấy lại mật khẩu".
    /// </summary>
    public enum MucDichOtp : byte
    {
        DangKyTaiKhoan = 1,   // Luồng đăng ký mới — theo yêu cầu: chỉ cần SĐT, gửi mã, xác minh xong mới cho đặt mật khẩu
        QuenMatKhau = 2,      // Luồng khôi phục mật khẩu
        DoiSoDienThoai = 3    // Khách đổi SĐT trong phần thông tin cá nhân — cần xác minh số MỚI trước khi đổi
    }
}
