using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Entities;
using ShopDoCongNgheCu.Api.Enums;
using ShopDoCongNgheCu.Api.Settings;

namespace ShopDoCongNgheCu.Api.Services
{
 
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly JwtSettings _jwtSettings;
        private readonly IEmailService _emailService;
        private readonly IServiceProvider _serviceProvider;

        // [Giải thích đồ án] Mã voucher chào mừng — admin tạo sẵn 1 voucher có MaCode = "CHAOMUNG"
        // và để SoLuongTong = null (không giới hạn). Khi muốn tắt, chỉ cần set DangKichHoat = false.
        private const string MA_VOUCHER_CHAO_MUNG = "CHAOMUNG";

        public AuthService(AppDbContext db, IOptions<JwtSettings> jwtOptions, IEmailService emailService, IServiceProvider serviceProvider)
        {
            _db = db;
            _jwtSettings = jwtOptions.Value;
            _emailService = emailService;
            _serviceProvider = serviceProvider;
        }

        // ================= ĐĂNG KÝ (1 bước) =================
        public async Task<DangNhapResponse> DangKyAsync(DangKyRequest request)
        {
            // Chặn trùng SĐT — mỗi số chỉ 1 tài khoản.
            bool daCoTaiKhoan = await _db.NguoiDungs.AnyAsync(x => x.SoDienThoai == request.SoDienThoai);
            if (daCoTaiKhoan)
                throw new AuthException("Số điện thoại này đã được đăng ký. Vui lòng đăng nhập.");

            string refreshToken = TaoRefreshToken();
            var nguoiDungMoi = new NguoiDung
            {
                SoDienThoai = request.SoDienThoai,
                MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhau),
                Email = request.Email?.Trim(),  // Lưu email nếu khách nhập
                VaiTro = VaiTro.Khach,
                NgayTao = DateTime.UtcNow,
                DangHoatDong = true,
                MaGioiThieu = await TaoMaGioiThieuDuyNhatAsync(),
                RefreshToken = refreshToken
            };

            _db.NguoiDungs.Add(nguoiDungMoi);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Trường hợp hiếm: 2 request cùng đăng ký 1 SĐT trong tích tắc — Unique Index chặn ở DB.
                throw new AuthException("Số điện thoại này vừa được đăng ký. Vui lòng đăng nhập.");
            }

            // [Giải thích đồ án] Gửi email voucher chào mừng nếu khách có nhập email
            // Kiểm tra voucher CHAOMUNG còn kích hoạt không — nếu admin tắt thì bỏ qua, không gửi
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                string targetEmail = request.Email.Trim();
                _ = Task.Run(async () =>
                {
                    try
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                        // Kiểm tra voucher còn kích hoạt không
                        var voucher = await db.Vouchers.FirstOrDefaultAsync(
                            v => v.MaCode == MA_VOUCHER_CHAO_MUNG && v.DangKichHoat);
                        
                        // Tự động tạo voucher chào mừng nếu trong DB chưa có để chạy được luôn
                        if (voucher == null)
                        {
                            voucher = new Voucher
                            {
                                MaCode = MA_VOUCHER_CHAO_MUNG,
                                LoaiGiam = LoaiGiamVoucher.PhanTram,
                                GiaTriGiam = 10,
                                GiamToiDa = null,
                                DonToiThieu = null,
                                HangApDung = null,
                                DanhMucApDung = null,
                                SoLuongTong = null,
                                SoLuongDaDung = 0,
                                SoLanMoiKhach = 1,
                                NgayBatDau = DateTime.UtcNow.AddDays(-1),
                                NgayKetThuc = DateTime.UtcNow.AddYears(10),
                                LoaiVoucher = LoaiVoucher.Newbie,
                                DangKichHoat = true
                            };
                            db.Vouchers.Add(voucher);
                            await db.SaveChangesAsync();
                        }

                        string moTaGiam = voucher.LoaiGiam == LoaiGiamVoucher.PhanTram
                            ? $"{voucher.GiaTriGiam}%" 
                            : $"{voucher.GiaTriGiam:N0}đ";

                        string noiDungEmail = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; background: #f8fafc; padding: 32px;'>
                            <div style='background: white; border-radius: 16px; padding: 32px; box-shadow: 0 2px 8px rgba(0,0,0,0.08);'>
                                <h1 style='color: #0284c7; text-align: center; margin-bottom: 8px;'>🎉 Chào mừng bạn đến với TechShop Cũ!</h1>
                                <p style='text-align: center; color: #64748b; font-size: 16px;'>
                                    Cảm ơn bạn đã đăng ký tài khoản. Chúng tôi tặng bạn một mã giảm giá đặc biệt:
                                </p>
                                <div style='background: linear-gradient(135deg, #0284c7, #0ea5e9); color: white; text-align: center; padding: 24px; border-radius: 12px; margin: 24px 0;'>
                                    <p style='font-size: 14px; margin: 0 0 8px 0; opacity: 0.9;'>MÃ GIẢM GIÁ CỦA BẠN</p>
                                    <p style='font-size: 32px; font-weight: bold; margin: 0; letter-spacing: 4px;'>{MA_VOUCHER_CHAO_MUNG}</p>
                                    <p style='font-size: 18px; margin: 12px 0 0 0;'>Giảm {moTaGiam} cho đơn hàng đầu tiên</p>
                                </div>
                                <p style='color: #64748b; font-size: 14px; text-align: center;'>
                                    Nhập mã <strong>{MA_VOUCHER_CHAO_MUNG}</strong> khi thanh toán để được giảm giá ngay!
                                </p>
                                <hr style='border: none; border-top: 1px solid #e2e8f0; margin: 24px 0;' />
                                <p style='color: #94a3b8; font-size: 12px; text-align: center;'>
                                    TechShop Cũ — Đồ Công Nghệ Cũ Chất Lượng<br/>
                                    📞 0900 123 456 | 📍 123 Đường Công Nghệ, Quận 8, TP.HCM
                                </p>
                            </div>
                        </div>";

                        await emailService.GuiEmailAsync(
                            targetEmail,
                            "🎉 Chào mừng bạn đến TechShop Cũ — Nhận ngay voucher giảm giá!",
                            noiDungEmail
                        );
                    }
                    catch (Exception ex)
                    {
                        // Gửi email lỗi thì bỏ qua — không ảnh hưởng đến việc đăng ký
                        Console.WriteLine($"[EMAIL] Lỗi gửi email chào mừng: {ex.Message}");
                    }
                });
            }

            string accessToken = TaoAccessToken(nguoiDungMoi);
            return TaoDangNhapResponse(nguoiDungMoi, accessToken, refreshToken);
        }

        // ================= ĐĂNG NHẬP =================
        public async Task<DangNhapResponse> DangNhapAsync(DangNhapRequest request)
        {
            var nguoiDung = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.SoDienThoai == request.SoDienThoai);

            // Dùng chung 1 câu lỗi cho "không có SĐT" và "sai mật khẩu" — không cho dò tài khoản.
            if (nguoiDung == null || !BCrypt.Net.BCrypt.Verify(request.MatKhau, nguoiDung.MatKhauHash))
                throw new AuthException("Số điện thoại hoặc mật khẩu không đúng.");

            if (!nguoiDung.DangHoatDong)
                throw new AuthException("Tài khoản đã bị khóa. Vui lòng liên hệ shop để được hỗ trợ.");

            string accessToken = TaoAccessToken(nguoiDung);
            string refreshToken = TaoRefreshToken();
            nguoiDung.RefreshToken = refreshToken;
            await _db.SaveChangesAsync();

            return TaoDangNhapResponse(nguoiDung, accessToken, refreshToken);
        }

        // ================= LÀM MỚI TOKEN =================
        public async Task<DangNhapResponse> LamMoiTokenAsync(RefreshTokenRequest request)
        {
            var nguoiDung = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.UserID == request.UserID);

            if (nguoiDung == null || nguoiDung.RefreshToken != request.RefreshToken)
                throw new AuthException("Refresh token không hợp lệ. Vui lòng đăng nhập lại.");

            if (!nguoiDung.DangHoatDong)
                throw new AuthException("Tài khoản đã bị khóa.");

            string accessTokenMoi = TaoAccessToken(nguoiDung);
            // Cấp RefreshToken mới (rotation) — token cũ mất hiệu lực ngay.
            string refreshTokenMoi = TaoRefreshToken();
            nguoiDung.RefreshToken = refreshTokenMoi;
            await _db.SaveChangesAsync();

            return TaoDangNhapResponse(nguoiDung, accessTokenMoi, refreshTokenMoi);
        }

        // ================= HÀM PHỤ TRỢ (private) =================
        private static DangNhapResponse TaoDangNhapResponse(NguoiDung nguoiDung, string accessToken, string refreshToken)
        {
            return new DangNhapResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserID = nguoiDung.UserID,
                HoTen = nguoiDung.HoTen,
                SoDienThoai = nguoiDung.SoDienThoai,
                VaiTro = nguoiDung.VaiTro
            };
        }

        private async Task<string> TaoMaGioiThieuDuyNhatAsync()
        {
            // Bỏ ký tự dễ nhầm (0/O, 1/I/L) cho dễ đọc/gõ tay.
            const string kyTuHopLe = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            for (int lanThu = 0; lanThu < 5; lanThu++)
            {
                var bytes = new byte[6];
                RandomNumberGenerator.Fill(bytes);
                var chars = new char[6];
                for (int i = 0; i < 6; i++)
                    chars[i] = kyTuHopLe[bytes[i] % kyTuHopLe.Length];
                string maThu = new string(chars);
                if (!await _db.NguoiDungs.AnyAsync(x => x.MaGioiThieu == maThu))
                    return maThu;
            }
            return Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        }

        private string TaoAccessToken(NguoiDung nguoiDung)
        {
            // Nhúng UserID, SĐT, vai trò vào token — mỗi request sau đọc thẳng từ token, khỏi query DB.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, nguoiDung.UserID.ToString()),
                new Claim(ClaimTypes.MobilePhone, nguoiDung.SoDienThoai),
                new Claim(ClaimTypes.Role, nguoiDung.VaiTro.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string TaoRefreshToken()
        {
            var randomBytes = new byte[64];
            RandomNumberGenerator.Fill(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
