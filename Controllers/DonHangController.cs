using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Enums;
using ShopDoCongNgheCu.Api.Services;
using Microsoft.Extensions.Configuration;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/don-hang")]
    public class DonHangController : ApiBaseController
    {
        private readonly IDonHangService _svc;
        private readonly IConfiguration _config;
        
        public DonHangController(IDonHangService svc, IConfiguration config) 
        { 
            _svc = svc; 
            _config = config; 
        }

        // ===== GIỎ HÀNG (cho phép cả khách vãng lai) =====
        [HttpGet("gio-hang")]
        public async Task<IActionResult> LayGio([FromQuery] string? guestSession)
            => Ok(await _svc.LayGioAsync(LayUserIdHoacNull(), guestSession));

        [HttpPost("gio-hang")]
        public async Task<IActionResult> ThemGio([FromBody] ThemGioHangRequest req)
        {
            try { await _svc.ThemVaoGioAsync(LayUserIdHoacNull(), req); return Ok(new { message = "Đã thêm vào giỏ." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpDelete("gio-hang/{gioHangId}")]
        public async Task<IActionResult> XoaGio(int gioHangId, [FromQuery] string? guestSession)
        {
            try { await _svc.XoaKhoiGioAsync(LayUserIdHoacNull(), guestSession, gioHangId); return NoContent(); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Gộp giỏ khách vãng lai vào tài khoản sau khi đăng nhập.</summary>
        [HttpPost("gio-hang/gop")]
        [Authorize]
        public async Task<IActionResult> GopGio([FromQuery] string guestSession)
        {
            await _svc.GopGioAsync(guestSession, LayUserId());
            return Ok(new { message = "Đã gộp giỏ hàng." });
        }

        // ===== ĐƠN ONLINE (khách đăng nhập) =====

        [HttpGet("kiem-tra-chua-thanh-toan")]
        [Authorize]
        public async Task<IActionResult> KiemTraChuaThanhToan()
        {
            return Ok(await _svc.KiemTraDonChuaThanhToanAsync(LayUserId()));
        }

        [HttpPost("kiem-tra-voucher")]
        [Authorize]
        public async Task<IActionResult> KiemTraVoucher([FromBody] KiemTraVoucherRequest req)
        {
            return Ok(await _svc.KiemTraVoucherAsync(LayUserId(), req));
        }

        [HttpPost("tao-don-vnpay")]
        [Authorize]
        public async Task<IActionResult> TaoDon([FromBody] TaoDonHangRequest req)
        {
            try 
            { 
                var (don, cocCODCanDong) = await _svc.TaoDonHangAsync(LayUserId(), req); 
                string? paymentUrl = null;

                // Tích hợp VNPay Sandbox
                // Nếu khách chọn VNPay, ta sẽ tạo URL để frontend chuyển hướng khách sang VNPay
                if (req.PhuongThucThanhToan == PhuongThucThanhToan.VNPay)
                {
                    paymentUrl = TaoVNPayUrl(don.DonHangID.ToString(), don.TongThanhToan, $"Thanh toan don hang {don.DonHangID}");
                }
                // COD > 20M: tạo VNPay URL cho tiền cọc — TxnRef = "COC{donHangId}" để phân biệt
                else if (cocCODCanDong > 0)
                {
                    paymentUrl = TaoVNPayUrl($"COC{don.DonHangID}", cocCODCanDong, $"Dat coc don COD {don.DonHangID}");
                }

                // Trả về kèm PaymentUrl để frontend tự redirect
                return Ok(new { donHang = don, paymentUrl = paymentUrl });
            }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // === Hàm tạo VNPay URL dùng chung cho cả VNPay full và COD deposit ===
        private string TaoVNPayUrl(string txnRef, decimal soTien, string orderInfo)
        {
            string vnp_Returnurl = _config["VnPay:ReturnUrl"] ?? "http://localhost:5173/vnpay-return";
            string vnp_Url = _config["VnPay:Url"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            string vnp_TmnCode = _config["VnPay:TmnCode"] ?? throw new InvalidOperationException("Thiếu cấu hình VnPay:TmnCode");
            string vnp_HashSecret = _config["VnPay:HashSecret"] ?? throw new InvalidOperationException("Thiếu cấu hình VnPay:HashSecret");

            var vnpayData = new SortedList<string, string>(new VnPayCompare());
            vnpayData.Add("vnp_Version", "2.1.0");
            vnpayData.Add("vnp_Command", "pay");
            vnpayData.Add("vnp_TmnCode", vnp_TmnCode);
            vnpayData.Add("vnp_Amount", (soTien * 100).ToString("0")); // số tiền phải nhân 100
            vnpayData.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpayData.Add("vnp_CurrCode", "VND");
            vnpayData.Add("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
            vnpayData.Add("vnp_Locale", "vn");
            vnpayData.Add("vnp_OrderInfo", orderInfo);
            vnpayData.Add("vnp_OrderType", "other");
            vnpayData.Add("vnp_ReturnUrl", vnp_Returnurl);
            vnpayData.Add("vnp_TxnRef", txnRef);

            StringBuilder data = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in vnpayData)
            {
                if (!String.IsNullOrEmpty(kv.Value))
                    data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            }
            string queryString = data.ToString().TrimEnd('&');
            string vnp_SecureHash = HmacSHA512(vnp_HashSecret, queryString);
            queryString += "&vnp_SecureHash=" + vnp_SecureHash;
            return vnp_Url + "?" + queryString;
        }

        // [Giải thích đồ án] Xử lý Callback/Return từ VNPay — có xác minh chữ ký chống giả mạo
        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VnPayReturn()
        {
            // Bước 1: Thu thập toàn bộ query parameters VNPay trả về
            var vnpayData = new SortedList<string, string>(new VnPayCompare());
            foreach (var key in HttpContext.Request.Query.Keys)
            {
                string? value = HttpContext.Request.Query[key];
                if (!string.IsNullOrEmpty(value) && key.StartsWith("vnp_"))
                {
                    vnpayData.Add(key, value);
                }
            }

            // Bước 2: Tách SecureHash ra để tính lại
            string vnp_SecureHash = vnpayData.ContainsKey("vnp_SecureHash") ? vnpayData["vnp_SecureHash"] : "";
            vnpayData.Remove("vnp_SecureHash");
            if (vnpayData.ContainsKey("vnp_SecureHashType")) vnpayData.Remove("vnp_SecureHashType");

            // Bước 3: Ghép chuỗi và băm lại (đọc secret từ cấu hình — BẢO MẬT)
            string vnp_HashSecret = _config["VnPay:HashSecret"] ?? throw new InvalidOperationException("Thiếu cấu hình VnPay:HashSecret");
            StringBuilder data = new StringBuilder();
            foreach (var kv in vnpayData)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                    data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            }
            string queryString = data.ToString().TrimEnd('&');
            string checkHash = HmacSHA512(vnp_HashSecret, queryString);

            // Bước 4: So sánh hash — chặn request giả mạo
            if (!checkHash.Equals(vnp_SecureHash, StringComparison.InvariantCultureIgnoreCase))
            {
                return BadRequest(new { message = "Chữ ký không hợp lệ — request bị từ chối." });
            }

            // Bước 5: Hash hợp lệ → xử lý kết quả
            string vnp_ResponseCode = vnpayData.ContainsKey("vnp_ResponseCode") ? vnpayData["vnp_ResponseCode"] : "";
            string vnp_TxnRef = vnpayData.ContainsKey("vnp_TxnRef") ? vnpayData["vnp_TxnRef"] : "";

            // Phân biệt: TxnRef = "COC123" → cọc COD, TxnRef = "123" → thanh toán full VNPay
            bool laCocCOD = vnp_TxnRef.StartsWith("COC");
            string idStr = laCocCOD ? vnp_TxnRef.Substring(3) : vnp_TxnRef;

            if (vnp_ResponseCode == "00") 
            {
                int donHangId = int.Parse(idStr);
                if (laCocCOD)
                {
                    // Cọc COD thành công → chuyển đơn từ ChoThanhToan → DaXacNhan (COD sẵn sàng giao)
                    await _svc.HoanTatCocCODAsync(donHangId);
                    return Ok(new { message = "Đặt cọc thành công! Đơn hàng COD đã được xác nhận.", donHangId = donHangId, laCocCOD = true });
                }
                else
                {
                    await _svc.HoanTatThanhToanVNPayAsync(donHangId);
                    return Ok(new { message = "Thanh toán thành công", donHangId = donHangId });
                }
            }
            
            // Khách hủy hoặc thanh toán thất bại -> tự động hủy đơn luôn để nhả máy.
            if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int idHuy))
            {
                try 
                {
                    await _svc.HuyDonAsync(idHuy, null, $"VNPay thất bại/hủy (Mã lỗi: {vnp_ResponseCode})");
                } 
                catch { /* Bỏ qua lỗi nếu đơn đã bị hủy từ trước */ }
            }
            return BadRequest(new { message = "Thanh toán VNPay thất bại hoặc bị hủy." });
        }

        // Hàm hỗ trợ VNPay
        private string HmacSHA512(string key, string inputData)
        {
            var hash = new StringBuilder();
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(inputBytes);
                foreach (var theByte in hashValue)
                    hash.Append(theByte.ToString("x2"));
            }
            return hash.ToString();
        }

        private class VnPayCompare : IComparer<string>
        {
            public int Compare(string? x, string? y)
            {
                if (x == y) return 0;
                if (x == null) return -1;
                if (y == null) return 1;
                return string.CompareOrdinal(x, y);
            }
        }

        /// <summary>Mô phỏng thanh toán thành công (thay VNPay sandbox sau).</summary>
        [HttpPost("{id}/thanh-toan-gia-lap")]
        [Authorize]
        public async Task<IActionResult> ThanhToan(int id)
        {
            try { return Ok(await _svc.ThanhToanGiaLapAsync(LayUserId(), id)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("cua-toi")]
        [Authorize]
        public async Task<IActionResult> DonCuaToi() => Ok(await _svc.LayDonCuaToiAsync(LayUserId()));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ChiTiet(int id)
        {
            try { return Ok(await _svc.LayChiTietAsync(id, LayUserId(), LaNhanVien())); }
            catch (NghiepVuException ex) { return NotFound(new { message = ex.Message }); }
        }

        [HttpPost("{id}/huy")]
        [Authorize]
        public async Task<IActionResult> Huy(int id, [FromBody] string? lyDo)
        {
            try { await _svc.HuyDonAsync(id, LaNhanVien() ? null : LayUserId(), lyDo ?? "Khách tự hủy"); return Ok(new { message = "Đã hủy đơn." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== QUẢN LÝ ĐƠN (nhân viên) =====
        [HttpGet]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> LayTatCa([FromQuery] TrangThaiDonHang? trangThai, [FromQuery] int trang = 1, [FromQuery] int kichThuoc = 20)
            => Ok(await _svc.LayTatCaAsync(trangThai, trang, kichThuoc));

        [HttpPut("{id}/trang-thai")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> CapNhatTrangThai(int id, [FromBody] CapNhatTrangThaiDonRequest req)
        {
            try { return Ok(await _svc.CapNhatTrangThaiAsync(id, LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Khách hoặc admin xác nhận đã nhận hàng.</summary>
        [HttpPost("{id}/da-nhan")]
        [Authorize]
        public async Task<IActionResult> XacNhanDaNhan(int id)
        {
            try { return Ok(await _svc.XacNhanDaNhanAsync(id, LayUserId(), LaNhanVien())); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Admin yêu cầu hủy đơn đang giao (chờ khách đồng ý).</summary>
        [HttpPost("{id}/yeu-cau-huy")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> YeuCauHuy(int id, [FromBody] string? lyDo)
        {
            try { return Ok(await _svc.YeuCauHuyAsync(id, LayUserId(), lyDo ?? "Shop yêu cầu hủy")); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Khách phản hồi yêu cầu hủy: body true=đồng ý, false=không hủy.</summary>
        [HttpPost("{id}/xac-nhan-huy")]
        [Authorize]
        public async Task<IActionResult> KhachXacNhanHuy(int id, [FromBody] bool dongY)
        {
            try { return Ok(await _svc.KhachXacNhanHuyAsync(id, LayUserId(), dongY)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Admin xác nhận đã hoàn tiền -> hủy đơn hẳn.</summary>
        [HttpPost("{id}/da-hoan-tien")]
        [Authorize(Roles = "NhanVienBanHang,NhanVienKho,Admin")]
        public async Task<IActionResult> XacNhanHoanTien(int id)
        {
            try { return Ok(await _svc.XacNhanHoanTienAsync(id, LayUserId())); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== POS TẠI QUẦY (nhân viên bán) =====
        [HttpPost("tai-quay")]
        [Authorize(Roles = "NhanVienBanHang,Admin")]
        public async Task<IActionResult> BanTaiQuay([FromBody] TaoDonTaiQuayRequest req)
        {
            try { return Ok(await _svc.TaoDonTaiQuayAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
