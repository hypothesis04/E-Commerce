using ShopDoCongNgheCu.Api.Enums;

namespace ShopDoCongNgheCu.Api.Entities
{
    // ====================================================================
    // ENTITY = một class C# ánh xạ 1-1 với một bảng trong SQL Server.
    // Mỗi thuộc tính (property) bên dưới = một cột trong bảng NGUOIDUNG.
    // File này CHƯA có logic xử lý gì (không validate, không tính toán) —
    // Entity chỉ mô tả "dữ liệu trông như thế nào", logic nghiệp vụ sẽ nằm
    // ở tầng Service (viết ở bước sau, sau khi có database chạy được).
    // ====================================================================

    /// <summary>
    /// Bảng NGUOIDUNG — tài khoản của mọi actor trong hệ thống (khách hàng, nhân viên, admin).
    /// Xem đầy đủ mô tả từng cột ở Chương 5.3, mục "NGUOIDUNG" trong báo cáo.
    /// </summary>
    public class NguoiDung
    {
        // ----- Khóa chính -----
        // int = số nguyên, EF Core sẽ tự cấu hình đây là cột IDENTITY (tự tăng)
        // trong file Data/AppDbContext.cs, không cần viết gì thêm ở đây.
        public int UserID { get; set; }

        // ----- Thông tin cá nhân -----
        // "string?" (có dấu ?) — theo luồng đăng ký MỚI, khách chỉ nhập SĐT lúc đăng ký,
        // HỌ TÊN để trống (NULL) cho tới khi khách tự vào "Sửa thông tin cá nhân" điền sau.
        // Vì vậy KHÔNG được để ".IsRequired()" cho cột này ở AppDbContext.
        public string? HoTen { get; set; }

        // SoDienThoai dùng để đăng nhập (thay vì email) — bắt buộc duy nhất (Unique),
        // cấu hình Unique Index sẽ nằm ở AppDbContext, KHÔNG nằm ở đây.
        public string SoDienThoai { get; set; } = string.Empty;

        // "string?" (có dấu ?) nghĩa là cột này ĐƯỢC PHÉP NULL trong database —
        // khớp với cột "Email" trong báo cáo không đánh dấu Mandatory (M).
        public string? Email { get; set; }

        // Mật khẩu KHÔNG BAO GIỜ lưu dạng chữ thường (plain text) —
        // đây là chuỗi đã băm (hash) bằng thuật toán BCrypt, sẽ code ở AuthService sau.
        public string MatKhauHash { get; set; } = string.Empty;

        // ----- Phân quyền & hạng thành viên -----
        // Kiểu VaiTro là enum vừa định nghĩa ở Enums/NguoiDungEnums.cs.
        // "= VaiTro.Khach" nghĩa là tài khoản mới tạo mặc định là Khách hàng.
        public VaiTro VaiTro { get; set; } = VaiTro.Khach;

        // "HangThanhVien?" có dấu ? vì tài khoản mới (chưa mua gì) chưa có hạng —
        // sẽ được gán giá trị lần đầu sau đơn hàng đầu tiên hoàn tất.
        public HangThanhVien? HangThanhVien { get; set; }

        // Tiền dùng kiểu "decimal", KHÔNG BAO GIỜ dùng float/double —
        // vì float/double có sai số làm tròn, không an toàn cho tính tiền (đã ghi rõ ở Chương 5.4 báo cáo, Ràng buộc 4).
        public decimal TongChiTieu { get; set; } = 0;

        public int DiemTichLuy { get; set; } = 0;

        // ----- Giới thiệu bạn bè -----
        public string? MaGioiThieu { get; set; }

        // FK tự tham chiếu — người này được ai giới thiệu (cũng là 1 NGUOIDUNG khác).
        // "int?" có dấu ? vì không phải ai cũng được giới thiệu (có thể tự đăng ký).
        public int? NguoiGioiThieuID { get; set; }

        // ----- Thời gian & trạng thái -----
        public DateTime? NgaySinh { get; set; }

        // Gán sẵn DateTime.UtcNow làm giá trị mặc định — LUÔN dùng giờ UTC ở Backend,
        // không dùng giờ máy Client, tránh đúng lỗi "Time-Traveling Bypass" (Bug 12 báo cáo).
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // Dùng bool thay vì TINYINT 0/1 như báo cáo Word — ý nghĩa giống hệt nhau
        // (true = đang hoạt động, false = bị khóa) nhưng code C# đọc rõ nghĩa hơn.
        public bool DangHoatDong { get; set; } = true;

        // Token dùng để cấp lại JWT mới khi JWT cũ hết hạn, không bắt đăng nhập lại liên tục.
        public string? RefreshToken { get; set; }

        // ----- Chống ghi đè dữ liệu (Optimistic Concurrency) -----
        // byte[] rỗng ban đầu, SQL Server tự sinh giá trị mới mỗi khi có UPDATE.
        // Cấu hình ".IsRowVersion()" nằm ở AppDbContext — ở đây chỉ khai báo thuộc tính.
        public byte[]? RowVersion { get; set; }

        // ================================================================
        // NAVIGATION PROPERTY — không phải là cột trong database!
        // Đây là cách C#/EF Core biểu diễn quan hệ 1-nhiều để khi code Service
        // có thể viết "nguoiDung.DiaChiList" thay vì phải tự viết câu JOIN.
        // ================================================================

        // Một người dùng có thể tự giới thiệu ra nhiều người khác (quan hệ 1-nhiều tự tham chiếu)
        public NguoiDung? NguoiGioiThieu { get; set; }

        // Một người dùng có nhiều địa chỉ giao hàng (xem Entities/NguoiDung/DiaChi.cs)
        public ICollection<DiaChi> DiaChiList { get; set; } = new List<DiaChi>();
    }
}
