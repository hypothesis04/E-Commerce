import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import { formatGia } from '../components/ProductCard';

// =====================================================================
// TRANG GIỎ HÀNG
// =====================================================================
// Hiển thị danh sách sản phẩm đã thêm vào giỏ
// Cho phép xóa sản phẩm, xem tổng tiền, tiến hành đặt hàng

// Map trạng thái sản phẩm từ backend
const TRANG_THAI_MAP = {
  2: { label: 'Đang bán', class: 'badge-success' },
  3: { label: 'Đang giữ cọc', class: 'badge-warning' },
  4: { label: 'Đã bán', class: 'badge-danger' },
  8: { label: 'Đang giữ thanh toán', class: 'badge-info' },
};

export default function GioHangPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [gioHang, setGioHang] = useState([]);
  const [dangTai, setDangTai] = useState(true);

  const guestSession = localStorage.getItem('guestSession');

  // Hàm lấy giỏ hàng từ API
  const layGioHang = async () => {
    setDangTai(true);
    try {
      const params = user ? {} : { guestSession };
      const res = await api.get('/api/don-hang/gio-hang', { params });
      setGioHang(res.data || []);
    } catch (err) {
      console.error('Lỗi tải giỏ hàng:', err);
    } finally {
      setDangTai(false);
    }
  };

  // Gọi lại khi user thay đổi (đăng nhập/đăng xuất)
  useEffect(() => { layGioHang(); }, [user]);

  // Xóa 1 sản phẩm khỏi giỏ
  const xoaKhoiGio = async (gioHangID) => {
    try {
      await api.delete(`/api/don-hang/gio-hang/${gioHangID}`, {
        params: user ? {} : { guestSession },
      });
      toast.success('Đã xóa khỏi giỏ hàng.');
      // Phát event để Header cập nhật số
      window.dispatchEvent(new Event('cartUpdated'));
      // Xóa khỏi state local (không cần gọi lại API)
      setGioHang(prev => prev.filter(g => g.gioHangID !== gioHangID));
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể xóa.');
    }
  };

  // Tính tổng — chỉ tính sản phẩm đang bán hoặc đã cọc bởi bạn
  const spConBan = gioHang.filter(g => g.trangThaiSanPham === 2 || (g.trangThaiSanPham === 3 && g.daDatCocCuaToi));
  const tongTien = spConBan.reduce((sum, g) => sum + g.giaHienTai, 0);

  // === Đang tải ===
  if (dangTai) {
    return (
      <div className="page-content">
        <div className="container">
          <h1 style={{ fontSize: '22px', fontWeight: 700, marginBottom: '20px' }}>🛒 Giỏ hàng</h1>
          {[1, 2, 3].map(i => (
            <div key={i} className="skeleton" style={{ height: 70, marginBottom: '12px', borderRadius: '8px' }} />
          ))}
        </div>
      </div>
    );
  }

  return (
    <div className="page-content">
      <div className="container">
        <h1 style={{ fontSize: '22px', fontWeight: 700, marginBottom: '20px' }}>
          🛒 Giỏ hàng ({gioHang.length})
        </h1>

        {/* Giỏ trống */}
        {gioHang.length === 0 ? (
          <div className="empty-state">
            <div className="empty-state__icon">🛒</div>
            <h3>Giỏ hàng trống</h3>
            <p>Hãy thêm sản phẩm vào giỏ hàng nhé!</p>
            <Link to="/san-pham" className="btn btn-primary" style={{ marginTop: '12px' }}>
              Xem sản phẩm
            </Link>
          </div>
        ) : (
          <div style={{ display: 'flex', gap: '24px', alignItems: 'flex-start' }}>
            {/* Danh sách sản phẩm */}
            <div style={{ flex: 1 }}>
              {gioHang.map((item) => {
                const trangThai = item.trangThaiSanPham === 3 && item.daDatCocCuaToi
                  ? { label: 'Bạn đã cọc giữ máy', class: 'badge-success' }
                  : TRANG_THAI_MAP[item.trangThaiSanPham];
                const hetHang = item.trangThaiSanPham !== 2 && !(item.trangThaiSanPham === 3 && item.daDatCocCuaToi);

                return (
                  <div key={item.gioHangID} className="card"
                    style={{
                      display: 'flex', padding: '12px', gap: '12px',
                      marginBottom: '10px', opacity: hetHang ? 0.5 : 1,
                    }}>
                    {/* Ảnh sản phẩm */}
                    <Link to={`/san-pham/${item.itemID}`}>
                      <img src={item.anhChinh || '/placeholder-product.svg'} alt={item.tenModel}
                        style={{ width: 90, height: 68, objectFit: 'cover', borderRadius: '6px' }}
                        onError={(e) => { e.target.src = '/placeholder-product.svg'; }} />
                    </Link>

                    {/* Thông tin */}
                    <div style={{ flex: 1 }}>
                      <Link to={`/san-pham/${item.itemID}`} style={{ textDecoration: 'none' }}>
                        <h3 style={{ fontSize: '14px', fontWeight: 600, color: '#1e293b' }}>
                          {item.tenModel}
                        </h3>
                      </Link>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '6px', marginTop: '4px' }}>
                        <span style={{ fontSize: '16px', fontWeight: 700, color: '#ef4444' }}>
                          {formatGia(item.giaHienTai)}
                        </span>
                        {trangThai && <span className={`badge ${trangThai.class}`}>{trangThai.label}</span>}
                      </div>
                      {hetHang && (
                        <p style={{ fontSize: '12px', color: '#ef4444', marginTop: '4px' }}>
                          ⚠️ Sản phẩm này không còn khả dụng
                        </p>
                      )}
                    </div>

                    {/* Nút xóa */}
                    <button className="btn btn-ghost btn-icon"
                      onClick={() => xoaKhoiGio(item.gioHangID)}
                      title="Xóa khỏi giỏ"
                      style={{ color: '#ef4444', alignSelf: 'center', fontSize: '18px' }}>
                      🗑️
                    </button>
                  </div>
                );
              })}
            </div>

            {/* Tóm tắt đơn hàng */}
            <div style={{ width: 300, flexShrink: 0, position: 'sticky', top: '76px' }}>
              <div className="card" style={{ padding: '16px' }}>
                <h3 style={{ fontSize: '16px', fontWeight: 600, marginBottom: '12px' }}>
                  Tóm tắt đơn hàng
                </h3>

                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '8px', fontSize: '13px', color: '#64748b' }}>
                  <span>Sản phẩm khả dụng</span>
                  <span>{spConBan.length} máy</span>
                </div>

                <div style={{
                  display: 'flex', justifyContent: 'space-between',
                  padding: '12px 0', marginTop: '8px',
                  borderTop: '2px solid #e2e8f0',
                  fontSize: '18px', fontWeight: 700,
                }}>
                  <span>Tạm tính</span>
                  <span style={{ color: '#ef4444' }}>{formatGia(tongTien)}</span>
                </div>

                <p style={{ fontSize: '11px', color: '#94a3b8', marginBottom: '12px' }}>
                  Chưa bao gồm phí vận chuyển và mã giảm giá
                </p>

                {/* Nút đặt hàng: đăng nhập rồi mới được đặt */}
                {user ? (
                  <button className="btn btn-primary btn-lg" style={{ width: '100%' }}
                    disabled={spConBan.length === 0}
                    onClick={() => navigate('/dat-hang')}>
                    Tiến hành đặt hàng
                  </button>
                ) : (
                  <Link to="/dang-nhap" className="btn btn-primary btn-lg"
                    style={{ width: '100%', textAlign: 'center' }}>
                    Đăng nhập để đặt hàng
                  </Link>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
