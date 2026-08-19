using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ShopDoCongNgheCu.Api.Services
{
    // Lưu ảnh: Ưu tiên đẩy lên Cloudinary (Cloud free), nếu chưa điền ApiSecret thì tự fallback về wwwroot/images.
    public interface IFileUploadService
    {
        Task<string> LuuAnhAsync(IFormFile file, string thuMuc = "chung");
    }

    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly Cloudinary? _cloudinary;

        private static readonly string[] DuoiChoPhep = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long DungLuongToiDa = 5 * 1024 * 1024; // 5MB

        public FileUploadService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;

            string cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME") ?? config["Cloudinary:CloudName"] ?? "";
            string apiKey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY") ?? config["Cloudinary:ApiKey"] ?? "";
            string apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET") ?? config["Cloudinary:ApiSecret"] ?? "";

            if (!string.IsNullOrWhiteSpace(cloudName) && !string.IsNullOrWhiteSpace(apiKey) && !string.IsNullOrWhiteSpace(apiSecret))
            {
                Account account = new Account(cloudName, apiKey, apiSecret);
                _cloudinary = new Cloudinary(account);
            }
        }

        public async Task<string> LuuAnhAsync(IFormFile file, string thuMuc = "chung")
        {
            if (file == null || file.Length == 0)
                throw new NghiepVuException("Chưa chọn file ảnh.");
            if (file.Length > DungLuongToiDa)
                throw new NghiepVuException("Ảnh vượt quá 5MB.");

            string duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!DuoiChoPhep.Contains(duoi))
                throw new NghiepVuException("Chỉ chấp nhận ảnh (jpg, jpeg, png, webp, gif).");

            // 1. NẾU CÓ CẤU HÌNH CLOUDINARY -> ĐẨY LÊN CLOUDINARY
            if (_cloudinary != null)
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = $"shopdocongnghecu/{thuMuc}",
                    PublicId = Guid.NewGuid().ToString("N")  // Sinh mã ID ngẫu nhiên cho ảnh để không trùng
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.Error != null)
                {
                    throw new NghiepVuException($"Lỗi upload Cloudinary: {uploadResult.Error.Message}");
                }
                // Trả về đường dẫn link HTTPS bảo mật trực tiếp từ Cloudinary (https://res.cloudinary.com/...)
                return uploadResult.SecureUrl?.ToString() ?? uploadResult.Url?.ToString() ?? "";
            }

            // 2. FALLBACK: KHÔNG CÓ CLOUDINARY -> LƯU MÁY LOCAL (wwwroot/images)
            string wwwroot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string thuMucAnh = Path.Combine(wwwroot, "images", thuMuc);
            Directory.CreateDirectory(thuMucAnh);

            string tenFile = $"{Guid.NewGuid():N}{duoi}";
            string duongDanVatLy = Path.Combine(thuMucAnh, tenFile);

            using (var stream = new FileStream(duongDanVatLy, FileMode.Create))
                await file.CopyToAsync(stream);

            return $"/images/{thuMuc}/{tenFile}";
        }
    }
}
