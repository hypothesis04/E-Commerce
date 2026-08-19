using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ShopDoCongNgheCu.Api.Services
{
    /// <summary>
    /// Service gửi email qua Gmail SMTP.
    /// Dùng MailKit (thư viện chuẩn Microsoft khuyên dùng cho .NET).
    /// 
    /// [Giải thích đồ án] Luồng gửi email:
    /// 1. Tạo đối tượng MimeMessage (tiêu đề, người gửi, người nhận, nội dung HTML).
    /// 2. Kết nối tới smtp.gmail.com cổng 587 qua giao thức TLS (mã hóa).
    /// 3. Đăng nhập bằng Gmail + App Password (KHÔNG PHẢI mật khẩu Gmail thường).
    /// 4. Gửi email rồi ngắt kết nối.
    /// </summary>
    public interface IEmailService
    {
        Task GuiEmailAsync(string emailNguoiNhan, string tieuDe, string noiDungHtml);
    }

    public class EmailService : IEmailService
    {
        // Cấu hình Gmail SMTP — đọc từ appsettings/biến môi trường (BẢO MẬT)
        private readonly string _gmailUser;
        private readonly string _gmailAppPassword;
        private readonly string _tenShop;

        public EmailService(IConfiguration config)
        {
            _gmailUser = config["Email:GmailUser"] ?? throw new InvalidOperationException("Thiếu cấu hình Email:GmailUser");
            _gmailAppPassword = config["Email:GmailAppPassword"] ?? throw new InvalidOperationException("Thiếu cấu hình Email:GmailAppPassword");
            _tenShop = config["Email:TenShop"] ?? "TechShop Cũ - Đồ Công Nghệ Cũ";
        }

        public async Task GuiEmailAsync(string emailNguoiNhan, string tieuDe, string noiDungHtml)
        {
            // Tạo email
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_tenShop, _gmailUser));
            email.To.Add(MailboxAddress.Parse(emailNguoiNhan));
            email.Subject = tieuDe;

            // Nội dung email dạng HTML (có thể chèn hình, bảng, màu sắc...)
            email.Body = new BodyBuilder { HtmlBody = noiDungHtml }.ToMessageBody();

            // Kết nối và gửi qua Gmail SMTP
            using var smtp = new SmtpClient();
            // Bước 1: Kết nối tới máy chủ Gmail, cổng 587, mã hóa TLS
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            // Bước 2: Đăng nhập bằng App Password (KHÔNG PHẢI mật khẩu Gmail thường)
            await smtp.AuthenticateAsync(_gmailUser, _gmailAppPassword);
            // Bước 3: Gửi email
            await smtp.SendAsync(email);
            // Bước 4: Ngắt kết nối
            await smtp.DisconnectAsync(true);
        }
    }
}

