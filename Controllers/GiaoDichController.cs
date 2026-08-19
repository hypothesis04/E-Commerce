    using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDoCongNgheCu.Api.DTOs;
using ShopDoCongNgheCu.Api.Services;
using System.Text;
using System.Net;
using System.Security.Cryptography;

namespace ShopDoCongNgheCu.Api.Controllers
{
    [ApiController]
    [Route("api/giao-dich")]
    public class GiaoDichController : ApiBaseController
    {
        private readonly IGiaoDichService _svc;
        public GiaoDichController(IGiaoDichService svc) { _svc = svc; }

        // ===== TRẢ HÀNG =====
        [HttpPost("tra-hang")]
        [Authorize]
        public async Task<IActionResult> YeuCauTra([FromBody] YeuCauTraHangRequest req)
        {
            try { return Ok(await _svc.YeuCauTraHangAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpGet("tra-hang/cua-toi")]
        [Authorize]
        public async Task<IActionResult> LayTraHangCuaToi()
        {
            return Ok(await _svc.LayDanhSachTraHangAsync(LayUserId()));
        }

        [HttpGet("tra-hang")]
        [Authorize(Roles = "Admin,NhanVienBanHang,NhanVienKho")]
        public async Task<IActionResult> LayTatCaTraHang()
        {
            return Ok(await _svc.LayDanhSachTraHangAsync(null));
        }

        [HttpPost("tra-hang/{id}/duyet")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> DuyetTra(int id)
        {
            try { return Ok(await _svc.DuyetTraHangAsync(LayUserId(), id)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Kiểm tra hàng trả về, đối chiếu IMEI chống tráo máy — nhân viên kho/admin.</summary>
        [HttpPost("tra-hang/{id}/kiem-tra")]
        [Authorize(Roles = "Admin,NhanVienKho")]
        public async Task<IActionResult> KiemTraVe(int id, [FromBody] KiemTraHangVeRequest req)
        {
            try { return Ok(await _svc.KiemTraHangVeAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== ĐẶT CỌC =====
        /// <summary>Khách tự cọc online, hoặc nhân viên cọc hộ tại quầy (truyền KhachUserID).</summary>
        [HttpPost("dat-coc")]
        [Authorize]
        public async Task<IActionResult> DatCoc([FromBody] TaoDatCocRequest req)
        {
            try 
            { 
                var res = await _svc.TaoDatCocAsync(LayUserId(), LayUserId(), req); 
                string? paymentUrl = null;

                if (req.ThanhToanVNPay)
                {
                    string vnp_Returnurl = "http://localhost:5173/vnpay-return-deposit"; // Nơi VNPay sẽ gọi về sau khi khách thanh toán xong
                    string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html"; // Cổng sandbox
                    string vnp_TmnCode = "03O2FSJ9"; 
                    string vnp_HashSecret = "ATFKHWTZBNPWSSPMTRPTTWVHCDOLLLBQ"; 

                    // Build tham số theo chuẩn VNPay (phải sắp xếp chuỗi alphabet)
                    var vnpayData = new SortedList<string, string>(new VnPayCompare());
                    vnpayData.Add("vnp_Version", "2.1.0");
                    vnpayData.Add("vnp_Command", "pay");
                    vnpayData.Add("vnp_TmnCode", vnp_TmnCode);
                    vnpayData.Add("vnp_Amount", (res.SoTienCoc * 100).ToString("0")); // số tiền phải nhân 100
                    vnpayData.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
                    vnpayData.Add("vnp_CurrCode", "VND");
                    vnpayData.Add("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
                    vnpayData.Add("vnp_Locale", "vn");
                    vnpayData.Add("vnp_OrderInfo", $"Dat coc giu may {res.DatCocID}");
                    vnpayData.Add("vnp_OrderType", "other");
                    vnpayData.Add("vnp_ReturnUrl", vnp_Returnurl);
                    vnpayData.Add("vnp_TxnRef", res.DatCocID.ToString()); // ID cọc tham chiếu

                    StringBuilder data = new StringBuilder();
                    foreach (KeyValuePair<string, string> kv in vnpayData)
                    {
                        if (!String.IsNullOrEmpty(kv.Value))
                            data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                    }
                    string queryString = data.ToString().TrimEnd('&');
                    string vnp_SecureHash = HmacSHA512(vnp_HashSecret, queryString);
                    queryString += "&vnp_SecureHash=" + vnp_SecureHash;
                    
                    paymentUrl = vnp_Url + "?" + queryString;
                }

                res.PaymentUrl = paymentUrl;
                return Ok(res); 
            }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Callback từ VNPay sau khi khách thanh toán đặt cọc — có xác minh chữ ký chống giả mạo.</summary>
        [HttpGet("dat-coc/vnpay-return")]
        public async Task<IActionResult> VnPayReturnDeposit()
        {
            try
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

                // Bước 2: Tách SecureHash ra khỏi data để tính lại hash
                string vnp_SecureHash = vnpayData.ContainsKey("vnp_SecureHash") ? vnpayData["vnp_SecureHash"] : "";
                vnpayData.Remove("vnp_SecureHash");
                if (vnpayData.ContainsKey("vnp_SecureHashType")) vnpayData.Remove("vnp_SecureHashType");

                // Bước 3: Ghép chuỗi và băm lại bằng HashSecret của mình
                string vnp_HashSecret = "ATFKHWTZBNPWSSPMTRPTTWVHCDOLLLBQ";
                StringBuilder sb = new StringBuilder();
                foreach (var kv in vnpayData)
                {
                    if (!string.IsNullOrEmpty(kv.Value))
                        sb.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                }
                string queryString = sb.ToString().TrimEnd('&');
                string checkHash = HmacSHA512(vnp_HashSecret, queryString);

                // Bước 4: So sánh hash — nếu không khớp thì đây là request giả mạo
                if (!checkHash.Equals(vnp_SecureHash, StringComparison.InvariantCultureIgnoreCase))
                {
                    return BadRequest(new { message = "Chữ ký không hợp lệ — request bị từ chối." });
                }

                // Bước 5: Hash hợp lệ → xử lý kết quả (idempotent — gọi lại nhiều lần cho cùng kết quả)
                string vnp_TxnRef = vnpayData.ContainsKey("vnp_TxnRef") ? vnpayData["vnp_TxnRef"] : "";
                string vnp_ResponseCode = vnpayData.ContainsKey("vnp_ResponseCode") ? vnpayData["vnp_ResponseCode"] : "";
                int datCocId = int.Parse(vnp_TxnRef);

                // Kiểm tra phiếu cọc hiện tại để đảm bảo idempotent
                var coc = await _svc.LayDatCocTheoIdAsync(datCocId);

                if (vnp_ResponseCode == "00")
                {
                    if (coc != null)
                    {
                        if (coc.TrangThai == Enums.TrangThaiDatCoc.DangGiu)
                        {
                            // Đóng tiền đúng hạn -> Xác nhận và gia hạn
                            await _svc.XacNhanThanhToanCocVNPayAsync(datCocId);
                            return Ok(new { message = "Thanh toán đặt cọc thành công", datCocID = datCocId });
                        }
                        else if (coc.TrangThai == Enums.TrangThaiDatCoc.HuyMatCoc)
                        {
                            // Trả tiền thành công nhưng hệ thống đã hủy cọc trước đó do quá 15 phút (mất máy)
                            await _svc.ChuyenCocSangChoHoanTienAsync(datCocId);
                            return BadRequest(new { message = "Thanh toán thành công nhưng máy đã được giải phóng do quá hạn. Chúng tôi sẽ hoàn tiền lại cho bạn." });
                        }
                    }
                    // Nếu là DaHoanCoc, DaHuyChoHoanTien, DaChuyenThanhDon -> Idempotent, không làm gì.
                    return Ok(new { message = "Giao dịch đã được ghi nhận.", datCocID = datCocId });
                }
                else
                {
                    // Thất bại — chỉ hủy nếu cọc vẫn đang ở trạng thái DangGiu (chưa bị hủy trước đó)
                    if (coc != null && coc.TrangThai == Enums.TrangThaiDatCoc.DangGiu)
                    {
                        await _svc.HuyDatCocAsync(datCocId);
                    }
                    return BadRequest(new { message = "Thanh toán đặt cọc thất bại hoặc bị hủy." });
                }
            }
            catch (NghiepVuException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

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

        [HttpGet("dat-coc/cua-toi")]
        [Authorize]
        public async Task<IActionResult> LayDatCocCuaToi()
        {
            return Ok(await _svc.LayDanhSachDatCocAsync(LayUserId()));
        }

        [HttpGet("dat-coc")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> LayTatCaDatCoc()
        {
            return Ok(await _svc.LayDanhSachDatCocAsync(null));
        }

        [HttpPost("dat-coc/{id}/huy")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> HuyCoc(int id)
        {
            try { await _svc.HuyDatCocAsync(id); return Ok(new { message = "Đã hủy cọc, máy về trạng thái bán." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("dat-coc/{id}/hoan-tien")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> HoanTienCoc(int id)
        {
            try { await _svc.XacNhanHoanCocAsync(id, LayUserId()); return Ok(new { message = "Xác nhận hoàn tiền cọc thành công." }); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== KÝ GỬI =====
        /// <summary>Lập hợp đồng ký gửi tại quầy — nhân viên bán/admin.</summary>
        [HttpPost("ky-gui")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> TaoKyGui([FromBody] TaoKyGuiRequest req)
        {
            try { return Ok(await _svc.TaoKyGuiAsync(LayUserId(), req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Lấy toàn bộ hợp đồng ký gửi — admin/nhân viên.</summary>
        [HttpGet("ky-gui")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> LayTatCaKyGui()
        {
            return Ok(await _svc.LayDanhSachKyGuiAsync());
        }

        /// <summary>Cho chủ hàng rút máy sớm — hủy hợp đồng, ẩn máy khỏi kệ.</summary>
        [HttpPost("ky-gui/{id}/rut-som")]
        [Authorize(Roles = "Admin,NhanVienBanHang")]
        public async Task<IActionResult> RutKyGuiSom(int id)
        {
            try { return Ok(await _svc.RutKyGuiSomAsync(LayUserId(), id)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        // ===== THU MUA =====
        /// <summary>Khách gửi yêu cầu bán máy (báo giá sơ bộ) — cho phép cả khách vãng lai.</summary>
        [HttpPost("thu-mua")]
        public async Task<IActionResult> TaoThuMua([FromBody] TaoThuMuaRequest req)
        {
            try { return Ok(await _svc.TaoThuMuaAsync(req, LayUserIdHoacNull())); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Nhân viên cập nhật tiến trình thu mua (báo giá, chốt mua, nhập kho).</summary>
        [HttpPut("thu-mua/{id}")]
        [Authorize(Roles = "Admin,NhanVienBanHang,NhanVienKho")]
        public async Task<IActionResult> CapNhatThuMua(int id, [FromBody] CapNhatThuMuaRequest req)
        {
            try { return Ok(await _svc.CapNhatThuMuaAsync(LayUserId(), id, req)); }
            catch (NghiepVuException ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
