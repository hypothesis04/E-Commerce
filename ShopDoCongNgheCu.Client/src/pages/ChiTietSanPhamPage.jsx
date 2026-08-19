import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import { formatGia } from '../components/ProductCard';

// =====================================================================
// Map tình trạng ngoại hình: số → text tiếng Việt
// =====================================================================
const TINH_TRANG_MAP = {
  1: 'Like New 99%',
  2: 'Đẹp 97%',
  3: 'Tốt 95%',
  4: 'Dùng tốt 90%',
  5: 'Cần sửa nhỏ',
};

// =====================================================================
// TRANG CHI TIẾT SẢN PHẨM
// =====================================================================
// Hiển thị:
// - Ảnh chính + gallery ảnh nhỏ
// - Thông tin: tên, hãng, giá, tình trạng, mô tả, thông số kỹ thuật
// - Nút "Thêm vào giỏ hàng"

export default function ChiTietSanPhamPage() {
  // Lấy ID sản phẩm từ URL (VD: /san-pham/123 → id = "123")
  const { id } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();

  const [sanPham, setSanPham] = useState(null);
  const [dangTai, setDangTai] = useState(true);
  const [anhChon, setAnhChon] = useState(0);       // Index ảnh đang xem
  const [dangThemGio, setDangThemGio] = useState(false);

  // ===== STATE ĐẶT CỌC =====
  const [popupCoc, setPopupCoc] = useState(false);
  const [dangXuLyCoc, setDangXuLyCoc] = useState(false);

  const xacNhanDatCoc = async (thanhToanVNPay = false) => {
    if (!user) { navigate('/dang-nhap'); return; }
    setDangXuLyCoc(true);
    try {
      const res = await api.post('/api/giao-dich/dat-coc', { 
        itemID: sanPham.itemID,
        thanhToanVNPay: thanhToanVNPay
      });

      if (thanhToanVNPay && res.data.paymentUrl) {
        window.location.href = res.data.paymentUrl;
        return;
      }

      toast.success(`Đặt cọc thành công ${formatGia(res.data.soTienCoc)}!`);
      setPopupCoc(false);
      // reload
      const resSp = await api.get(`/api/san-pham/${id}`);
      setSanPham(resSp.data);
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể đặt cọc, vui lòng thử lại.');
    } finally {
      setDangXuLyCoc(false);
    }
  };

  // Gọi API lấy chi tiết sản phẩm khi mở trang
  useEffect(() => {
    const layData = async () => {
      setDangTai(true);
      try {
        const res = await api.get(`/api/san-pham/${id}`);
        setSanPham(res.data);
      } catch (err) {
        toast.error(err.response?.data?.message || 'Không tìm thấy sản phẩm.');
        navigate('/san-pham');
      } finally {
        setDangTai(false);
      }
    };
    layData();
  }, [id, navigate]);

  // Hàm thêm sản phẩm vào giỏ hàng
  const themVaoGio = async () => {
    setDangThemGio(true);
    try {
      // Nếu chưa đăng nhập → tạo guestSession để nhận diện giỏ hàng
      let guestSession = null;
      if (!user) {
        guestSession = localStorage.getItem('guestSession');
        if (!guestSession) {
          guestSession = 'guest_' + Date.now() + '_' + Math.random().toString(36).slice(2);
          localStorage.setItem('guestSession', guestSession);
        }
      }
      await api.post('/api/don-hang/gio-hang', {
        itemID: parseInt(id),
        guestSessionID: guestSession,
      });
      toast.success('Đã thêm vào giỏ hàng!');
      // Phát sự kiện để Header cập nhật lại số giỏ hàng
      window.dispatchEvent(new Event('cartUpdated'));
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể thêm vào giỏ.');
    } finally {
      setDangThemGio(false);
    }
  };

  // === Hiệu ứng chờ tải ===
  if (dangTai) {
    return (
      <div className="page-content">
        <div className="container">
          <div style={{ display: 'flex', gap: '24px' }}>
            <div className="skeleton" style={{ width: '50%', aspectRatio: '4/3', borderRadius: '8px' }} />
            <div style={{ flex: 1 }}>
              <div className="skeleton" style={{ height: 20, width: '40%', marginBottom: 12 }} />
              <div className="skeleton" style={{ height: 28, width: '80%', marginBottom: 16 }} />
              <div className="skeleton" style={{ height: 36, width: '50%', marginBottom: 24 }} />
              <div className="skeleton" style={{ height: 44, width: '60%' }} />
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (!sanPham) return null;

  // Chuẩn bị dữ liệu hiển thị
  const danhSachAnh = sanPham.danhSachAnh || [];
  const anhHienTai = danhSachAnh[anhChon]?.urlHinhAnh || sanPham.anhChinh || '/placeholder-product.svg';
  const giaHienTai = sanPham.giaFlashSale || sanPham.giaBan;
  const coFlashSale = sanPham.giaFlashSale && sanPham.giaFlashSale < sanPham.giaBan;
  const phanTramGiam = coFlashSale ? Math.round((1 - sanPham.giaFlashSale / sanPham.giaBan) * 100) : 0;

  // Parse thông số kỹ thuật (JSON hoặc chuỗi thường)
  let thongSo = null;
  let thongSoText = null;
  if (sanPham.thongSoKyThuat) {
    try {
      thongSo = JSON.parse(sanPham.thongSoKyThuat);
    } catch {
      thongSoText = sanPham.thongSoKyThuat;
    }
  }

  return (
    <div className="page-content">
      <div className="container">
        {/* Nút quay lại */}
        <button className="btn btn-ghost" onClick={() => navigate(-1)}
          style={{ marginBottom: '12px' }}>
          ← Quay lại
        </button>

        <div style={{ display: 'flex', gap: '32px', alignItems: 'flex-start' }}>

          {/* ===== CỘT TRÁI: ẢNH ===== */}
          <div style={{ width: '50%', flexShrink: 0 }}>
            {/* Ảnh chính */}
            <div style={{
              borderRadius: '12px', overflow: 'hidden',
              border: '1px solid #e2e8f0', background: '#f1f5f9',
              marginBottom: '12px',
            }}>
              <img
                src={anhHienTai}
                alt={sanPham.tenModel}
                style={{ width: '100%', aspectRatio: '4/3', objectFit: 'cover' }}
                onError={(e) => { e.target.src = '/placeholder-product.svg'; }}
              />
            </div>

            {/* Gallery ảnh nhỏ (nếu có nhiều hơn 1 ảnh) */}
            {danhSachAnh.length > 1 && (
              <div style={{ display: 'flex', gap: '6px', overflowX: 'auto' }}>
                {danhSachAnh.map((anh, i) => (
                  <button
                    key={anh.hinhAnhID}
                    onClick={() => setAnhChon(i)}
                    style={{
                      width: 64, height: 64, borderRadius: '6px',
                      overflow: 'hidden',
                      border: i === anhChon ? '2px solid #2563eb' : '1px solid #e2e8f0',
                      cursor: 'pointer', flexShrink: 0, padding: 0, background: 'white',
                    }}
                  >
                    <img src={anh.urlHinhAnh} alt="" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                  </button>
                ))}
              </div>
            )}
          </div>

          {/* ===== CỘT PHẢI: THÔNG TIN ===== */}
          <div style={{ flex: 1 }}>
            {/* Hãng */}
            <p style={{ fontSize: '13px', color: '#94a3b8', marginBottom: '4px' }}>
              {sanPham.hang}
            </p>

            {/* Tên sản phẩm */}
            <h1 style={{ fontSize: '26px', fontWeight: 700, marginBottom: '12px', lineHeight: 1.2 }}>
              {sanPham.tenModel}
            </h1>

            {/* Badges (tình trạng, pin, tag, lượt xem) */}
            <div style={{ display: 'flex', gap: '6px', flexWrap: 'wrap', marginBottom: '16px' }}>
              {sanPham.tinhTrangNgoaiHinh && (
                <span className="badge badge-primary">{TINH_TRANG_MAP[sanPham.tinhTrangNgoaiHinh]}</span>
              )}
              {sanPham.phanTramPin != null && (
                <span className="badge badge-success">🔋 Pin {sanPham.phanTramPin}%</span>
              )}
              {sanPham.tagHienThi && (
                <span className="badge badge-danger">🔥 {sanPham.tagHienThi}</span>
              )}
              <span className="badge badge-info">👁 {sanPham.luotXem || 0} lượt xem</span>
            </div>

            {/* Khung giá */}
            <div style={{
              background: coFlashSale ? '#fef2f2' : '#eff6ff',
              padding: '16px', borderRadius: '8px', marginBottom: '16px',
            }}>
              <div style={{ display: 'flex', alignItems: 'baseline', gap: '10px' }}>
                <span style={{ fontSize: '30px', fontWeight: 800, color: '#ef4444' }}>
                  {formatGia(giaHienTai)}
                </span>
                {coFlashSale && (
                  <>
                    <span style={{ fontSize: '16px', color: '#94a3b8', textDecoration: 'line-through' }}>
                      {formatGia(sanPham.giaBan)}
                    </span>
                    <span className="badge badge-danger">-{phanTramGiam}%</span>
                  </>
                )}
              </div>
            </div>

            {/* Mô tả */}
            <div style={{ marginBottom: '16px' }}>
              <h3 style={{ fontSize: '15px', fontWeight: 600, marginBottom: '6px' }}>Mô tả chi tiết</h3>
              <p style={{ color: '#64748b', lineHeight: 1.7, whiteSpace: 'pre-line' }}>
                {sanPham.moTaChiTiet}
              </p>
            </div>

            {/* Thông số kỹ thuật (bảng dạng lưới hoặc khung văn bản) */}
            {(thongSo || thongSoText) && (
              <div style={{ marginBottom: '16px' }}>
                <h3 style={{ fontSize: '15px', fontWeight: 600, marginBottom: '6px' }}>⚙️ Thông số kỹ thuật</h3>
                {thongSo && typeof thongSo === 'object' ? (
                  <div style={{
                    border: '1px solid #e2e8f0', borderRadius: '8px', overflow: 'hidden',
                  }}>
                    {Object.entries(thongSo).map(([key, val], i) => (
                      <div key={key} style={{
                        display: 'flex', justifyContent: 'space-between',
                        padding: '10px 14px', fontSize: '13px',
                        background: i % 2 === 0 ? '#f8fafc' : 'white',
                        borderBottom: i === Object.keys(thongSo).length - 1 ? 'none' : '1px solid #e2e8f0',
                      }}>
                        <span style={{ color: '#64748b', textTransform: 'capitalize', fontWeight: 500 }}>{key}</span>
                        <span style={{ fontWeight: 600, color: '#1e293b' }}>{val}</span>
                      </div>
                    ))}
                  </div>
                ) : (
                  <div style={{
                    padding: '12px 16px', background: '#f8fafc',
                    border: '1px solid #e2e8f0', borderRadius: '8px', fontSize: '13px',
                    color: '#334155', lineHeight: 1.6, whiteSpace: 'pre-line', fontWeight: 500
                  }}>
                    {thongSoText}
                  </div>
                )}
              </div>
            )}

            {/* Nút hành động */}
            <div style={{ display: 'flex', flexDirection: 'column', gap: '10px', marginTop: '16px' }}>
              {(sanPham.trangThai === 2) && (
                <>
                  <button
                    className="btn btn-primary btn-lg"
                    onClick={themVaoGio}
                    disabled={dangThemGio}
                    id="btn-them-gio-hang"
                    style={{ width: '100%' }}
                  >
                    {dangThemGio ? 'Đang thêm...' : '🛒 Thêm vào giỏ hàng'}
                  </button>
                  <button
                    className="btn btn-success btn-lg"
                    onClick={() => {
                      if (!user) { navigate('/dang-nhap'); return; }
                      setPopupCoc(true);
                    }}
                    style={{ width: '100%', background: '#22c55e', color: 'white', border: 'none' }}
                  >
                    🔒 Đặt cọc giữ máy ({formatGia(Math.max(300000, Math.min(1500000, Math.round(giaHienTai * 0.05))))})
                  </button>
                </>
              )}

              {(sanPham.trangThai === 3 && sanPham.daDatCocCuaToi) && (
                <>
                  <div style={{
                    padding: '12px', background: 'rgba(34,197,94,0.08)',
                    border: '1px solid #22c55e', borderRadius: '8px',
                    fontSize: '14px', color: '#22c55e', fontWeight: 600,
                    textAlign: 'center'
                  }}>
                    ✅ Bạn đã đặt cọc giữ máy này thành công!
                  </div>
                  <button
                    className="btn btn-primary btn-lg"
                    onClick={async () => {
                      await themVaoGio();
                      navigate('/dat-hang');
                    }}
                    disabled={dangThemGio}
                    id="btn-them-gio-hang"
                    style={{ width: '100%' }}
                  >
                    ⚡ Mua ngay máy này (Khấu trừ tiền cọc)
                  </button>
                </>
              )}

              {(sanPham.trangThai === 3 && !sanPham.daDatCocCuaToi) && (
                <div style={{
                  padding: '12px', background: 'rgba(239,68,68,0.08)',
                  border: '1px solid #ef4444', borderRadius: '8px',
                  fontSize: '14px', color: '#ef4444', fontWeight: 600,
                  textAlign: 'center'
                }}>
                  🔒 Sản phẩm đã có khách đặt cọc giữ máy
                </div>
              )}

              {([1, 4, 5, 6, 7, 8].includes(sanPham.trangThai) || (sanPham.trangThai === 3 && !sanPham.daDatCocCuaToi && !sanPham.daDatCocCuaToi)) && (sanPham.trangThai !== 2 && (sanPham.trangThai !== 3 || !sanPham.daDatCocCuaToi)) && (
                <button
                  className="btn btn-secondary btn-lg"
                  disabled
                  style={{ width: '100%' }}
                >
                  🚫 Sản phẩm không khả dụng
                </button>
              )}
            </div>

            {/* Cam kết & Bảo hành chính hãng */}
            <div style={{
              marginTop: '20px', padding: '16px', background: 'linear-gradient(135deg, #f0fdf4 0%, #e0f2fe 100%)',
              borderRadius: '10px', border: '1px solid #bbf7d0', display: 'flex', flexDirection: 'column', gap: '8px'
            }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <span style={{ fontSize: '22px' }}>🛡️</span>
                <div>
                  <strong style={{ color: '#15803d', fontSize: '15px', display: 'block' }}>
                    Chính sách Bảo hành: {sanPham.thoiHanBaoHanhThang > 0 ? `${sanPham.thoiHanBaoHanhThang} Tháng Phần Cứng` : '6 Tháng Phần Cứng'}
                  </strong>
                  <span style={{ fontSize: '12px', color: '#166534' }}>
                    1 đổi 1 trong 7 ngày đầu nếu có lỗi nhà sản xuất · Bảo hành tem niêm phong Shop
                  </span>
                </div>
              </div>
              <div style={{ display: 'flex', gap: '16px', flexWrap: 'wrap', paddingTop: '6px', borderTop: '1px dashed #a7f3d0', fontSize: '12px', color: '#166534', fontWeight: 600 }}>
                <span>🔒 Cam kết sạch iCloud/khóa mạng</span>
                <span>🔄 Đổi trả linh hoạt 7 ngày</span>
                <span>🛠️ Hỗ trợ phần mềm trọn đời</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* ===== POPUP ĐẶT CỌC (CHỈ VNPAY) ===== */}
      {popupCoc && (
        <div style={overlay}>
          <div className="card" style={{ maxWidth: 450, width: '100%', padding: '24px', textAlign: 'center', background: 'white', borderRadius: '12px', boxShadow: '0 4px 6px -1px rgb(0 0 0 / 0.1)', maxHeight: '90vh', overflowY: 'auto' }}>
            <div style={{ fontWeight: 700, color: '#2563eb', fontSize: '19px', marginBottom: 4 }}>
              Xác nhận đặt cọc giữ máy
            </div>
            <p style={{ color: '#64748b', fontSize: '13px', marginBottom: '16px' }}>
              Đặt cọc giữ máy cho sản phẩm <strong>{sanPham.tenModel}</strong>
            </p>
            
            <div style={{ background: '#f8fafc', padding: '16px', borderRadius: '8px', marginBottom: '16px', textAlign: 'left' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '8px' }}>
                <span style={{ color: '#475569', fontSize: '14px' }}>Số tiền cọc:</span>
                <span style={{ color: '#ef4444', fontWeight: 700, fontSize: '16px' }}>
                  {formatGia(Math.max(300000, Math.min(1500000, Math.round(giaHienTai * 0.05))))}
                </span>
              </div>
              <ul style={{ fontSize: '13px', color: '#334155', margin: 0, paddingLeft: '20px', lineHeight: 1.6 }}>
                <li>Hệ thống sẽ tạm khóa máy trong <strong>15 phút</strong> để bạn thanh toán.</li>
                <li>Sau khi thanh toán thành công, máy sẽ được <strong>giữ riêng cho bạn trong 48 giờ</strong>.</li>
                <li>Bạn có thể đến trực tiếp shop để xem máy và thanh toán phần còn lại.</li>
                <li><strong style={{ color: '#ef4444' }}>Lưu ý:</strong> Quá 48 giờ nếu bạn không nhận máy hoặc đổi ý, hệ thống sẽ tự động hủy cọc và <strong>bạn sẽ mất số tiền cọc này</strong>.</li>
              </ul>
            </div>

            {/* PHƯƠNG THỨC: VNPAY SANDBOX */}
            <div style={{ border: '1px solid #e2e8f0', borderRadius: '8px', padding: '16px', marginBottom: '16px', background: '#eff6ff' }}>
              <p style={{ fontWeight: 600, fontSize: '14px', marginBottom: '8px', color: '#1e3a8a' }}>
                Thanh toán qua Cổng VNPay Sandbox
              </p>
              <p style={{ fontSize: '12px', color: '#60a5fa', marginBottom: '10px' }}>
                (Sử dụng tài khoản ngân hàng thử nghiệm, duyệt cọc lập tức)
              </p>
              <button 
                className="btn" 
                style={{ width: '100%', background: '#2563eb', color: 'white', border: 'none', fontWeight: 600 }} 
                onClick={() => xacNhanDatCoc(true)} 
                disabled={dangXuLyCoc}
              >
                💳 Tiến hành thanh toán VNPay
              </button>
            </div>

            <div style={{ display: 'flex', justifyContent: 'center' }}>
              <button className="btn btn-ghost" style={{ color: '#ef4444' }} onClick={() => setPopupCoc(false)} disabled={dangXuLyCoc}>
                Hủy / Đóng
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

const overlay = { position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 };
