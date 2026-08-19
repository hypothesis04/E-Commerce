using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopDoCongNgheCu.Api.BackgroundJobs;
using ShopDoCongNgheCu.Api.Data;
using ShopDoCongNgheCu.Api.Services;
using ShopDoCongNgheCu.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// === LOAD .ENV FILE ===
try
{
    DotNetEnv.Env.TraversePath().Load();
}
catch { }

void OverrideIfPresent(string configKey, string envVarName)
{
    var val = Environment.GetEnvironmentVariable(envVarName);
    if (!string.IsNullOrWhiteSpace(val) && !val.StartsWith("THAY_BANG_GIA_TRI"))
    {
        builder.Configuration[configKey] = val;
    }
}

OverrideIfPresent("ConnectionStrings:DefaultConnection", "DB_CONNECTION_STRING");
OverrideIfPresent("Jwt:Key", "JWT_KEY");
OverrideIfPresent("Jwt:Issuer", "JWT_ISSUER");
OverrideIfPresent("Jwt:Audience", "JWT_AUDIENCE");
OverrideIfPresent("Jwt:AccessTokenMinutes", "JWT_ACCESS_TOKEN_MINUTES");
OverrideIfPresent("Jwt:RefreshTokenDays", "JWT_REFRESH_TOKEN_DAYS");
OverrideIfPresent("VnPay:TmnCode", "VNPAY_TMN_CODE");
OverrideIfPresent("VnPay:HashSecret", "VNPAY_HASH_SECRET");
OverrideIfPresent("VnPay:Url", "VNPAY_URL");
OverrideIfPresent("VnPay:ReturnUrl", "VNPAY_RETURN_URL");
OverrideIfPresent("Email:GmailUser", "GMAIL_USER");
OverrideIfPresent("Email:GmailAppPassword", "GMAIL_APP_PASSWORD");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("Thiếu cấu hình Jwt trong appsettings.json");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ===== Đăng ký Service theo domain =====
// Người dùng / Auth
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IQuanTriService, QuanTriService>();
// Sản phẩm
builder.Services.AddScoped<IDanhMucService, DanhMucService>();
builder.Services.AddScoped<IModelSanPhamService, ModelSanPhamService>();
builder.Services.AddScoped<ISanPhamService, SanPhamService>();
// Đơn hàng + POS
builder.Services.AddScoped<IDonHangService, DonHangService>();
// Giao dịch đặc thù (trả hàng, đặt cọc, ký gửi, thu mua)
builder.Services.AddScoped<IGiaoDichService, GiaoDichService>();
// Vận hành (ca làm việc, voucher, batch job)
builder.Services.AddScoped<IVanHanhService, VanHanhService>();

// Tác vụ nền — tự chạy định kỳ (thay message queue ở quy mô đồ án)
builder.Services.AddHostedService<BatchJobService>();

builder.Services.AddScoped<ITaiKhoanService, TaiKhoanService>();   // Địa chỉ + Hồ sơ
builder.Services.AddScoped<IFileUploadService, FileUploadService>(); // Upload ảnh
builder.Services.AddScoped<IDanhGiaService, DanhGiaService>();     // Đánh giá
builder.Services.AddScoped<IBaoHanhService, BaoHanhService>();     // Bảo hành
builder.Services.AddScoped<IEmailService, EmailService>();          // Gửi email

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Dán AccessToken vào đây (không cần gõ chữ 'Bearer ' phía trước)"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Seed voucher mẫu nếu database chưa có voucher nào
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Vouchers.Any())
    {
        var now = DateTime.UtcNow;
        db.Vouchers.AddRange(
            new ShopDoCongNgheCu.Api.Entities.Voucher
            {
                MaCode = "CHAOMUNG",
                LoaiGiam = ShopDoCongNgheCu.Api.Enums.LoaiGiamVoucher.SoTienCoDinh,
                GiaTriGiam = 50000,
                DonToiThieu = 100000,
                SoLuongTong = 500,
                SoLuongDaDung = 0,
                SoLanMoiKhach = 1,
                NgayBatDau = now.AddDays(-30),
                NgayKetThuc = now.AddYears(2),
                LoaiVoucher = ShopDoCongNgheCu.Api.Enums.LoaiVoucher.Newbie,
                DangKichHoat = true
            },
            new ShopDoCongNgheCu.Api.Entities.Voucher
            {
                MaCode = "DISCOUNT10",
                LoaiGiam = ShopDoCongNgheCu.Api.Enums.LoaiGiamVoucher.PhanTram,
                GiaTriGiam = 10,
                GiamToiDa = 500000,
                DonToiThieu = 200000,
                SoLuongTong = 300,
                SoLuongDaDung = 0,
                SoLanMoiKhach = 3,
                NgayBatDau = now.AddDays(-30),
                NgayKetThuc = now.AddYears(2),
                LoaiVoucher = ShopDoCongNgheCu.Api.Enums.LoaiVoucher.FlashSale,
                DangKichHoat = true
            },
            new ShopDoCongNgheCu.Api.Entities.Voucher
            {
                MaCode = "FREESHIP",
                LoaiGiam = ShopDoCongNgheCu.Api.Enums.LoaiGiamVoucher.Freeship,
                GiaTriGiam = 30000,
                DonToiThieu = 300000,
                SoLuongTong = 1000,
                SoLuongDaDung = 0,
                SoLanMoiKhach = 5,
                NgayBatDau = now.AddDays(-30),
                NgayKetThuc = now.AddYears(2),
                LoaiVoucher = ShopDoCongNgheCu.Api.Enums.LoaiVoucher.Loyalty,
                DangKichHoat = true
            }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        context.Response.Headers["Pragma"] = "no-cache";
        context.Response.Headers["Expires"] = "0";
    }
    await next();
});
app.MapControllers();

app.Run();
