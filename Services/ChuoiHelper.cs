using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ShopDoCongNgheCu.Api.Services
{
    // ====================================================================
    // Class "static" (không cần tạo object mới, gọi thẳng ChuoiHelper.TaoSlug(...))
    // vì hàm này không giữ trạng thái gì cả — cùng 1 input luôn ra cùng 1 output.
    // Dùng CHUNG cho cả DanhMucSanPham lẫn ModelSanPham (và các domain sau này nếu cần)
    // nên để riêng 1 file dùng chung, không viết trùng lặp trong từng Service.
    // ====================================================================

    /// <summary>Các hàm xử lý chuỗi dùng chung.</summary>
    public static class ChuoiHelper
    {
        /// <summary>
        /// Chuyển tên tiếng Việt có dấu thành "slug" — chuỗi thường dùng trên URL,
        /// VD: "Laptop Dell Cũ" -> "laptop-dell-cu".
        /// </summary>
        public static string TaoSlug(string input)
        {
            string text = input.Trim().ToLowerInvariant();

            // Bước 1: tách các ký tự có dấu thành "chữ cái gốc" + "dấu" riêng (Unicode NFD),
            // rồi loại bỏ hết phần "dấu" — chữ "á" sẽ tách thành "a" + dấu sắc, giữ lại "a".
            string normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark) // NonSpacingMark = các dấu (sắc, huyền, hỏi...)
                    sb.Append(c);
            }
            text = sb.ToString().Normalize(NormalizationForm.FormC);

            // Bước 2: chữ "đ" không tách được bằng cách trên (không phải chữ có dấu phụ,
            // mà là 1 chữ cái riêng trong bảng chữ cái tiếng Việt) — phải thay tay.
            text = text.Replace("đ", "d");

            // Bước 3: xóa mọi ký tự KHÔNG PHẢI chữ thường a-z, số, hoặc khoảng trắng/gạch ngang.
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // Bước 4: đổi khoảng trắng thành dấu gạch ngang, gộp nhiều dấu gạch ngang liền nhau
            // thành 1, và xóa dấu gạch ngang thừa ở đầu/cuối chuỗi.
            text = Regex.Replace(text, @"\s+", "-");
            text = Regex.Replace(text, @"-+", "-");
            return text.Trim('-');
        }
    }
}
