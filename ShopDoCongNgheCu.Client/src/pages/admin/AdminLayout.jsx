import { useEffect, useState } from 'react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';
// Dùng emoji thay react-icons cho đơn giản
import { useAuth } from '../../contexts/AuthContext';
import api from '../../api';

// Layout dùng chung cho toàn khu admin: sidebar menu bên trái + vùng nội dung bên phải.
// Chặn người không phải Admin (dù có gõ thẳng URL /admin cũng bị đá ra).
export default function AdminLayout() {
  const { user, laAdmin, dangTai, dangXuat } = useAuth();
  const navigate = useNavigate();
  const [soDonChoDuyet, setSoDonChoDuyet] = useState(0);
  const [soBaoHanhCho, setSoBaoHanhCho] = useState(0);
  const [soTraHangCho, setSoTraHangCho] = useState(0);

  useEffect(() => {
    // Đang tải user từ localStorage thì đứng im chờ
    if (dangTai) return;
    
    // Chưa đăng nhập -> về trang đăng nhập. Đăng nhập nhưng không phải admin -> về trang chủ.
    if (!user) { navigate('/dang-nhap'); return; }
    if (!laAdmin) { navigate('/'); return; }
    
    // =====================================================================
    // MẸO TỐI ƯU HÓA TRUY VẤN (DÀNH CHO BẢO VỆ ĐỒ ÁN)
    // =====================================================================
    // Vấn đề: Nếu muốn đếm xem có bao nhiêu đơn hàng Đang chờ xử lý (trangThai=1). 
    // Sai lầm thường gặp: Gọi API lấy TẤT CẢ các đơn hàng đó về máy tính, rồi dùng mảng array.length để đếm. Làm vậy rất tốn băng thông và RAM nếu có 10,000 đơn hàng.
    // Giải pháp tối ưu: Truyền tham số kichThuoc=1 (nghĩa là chỉ bắt Backend trả về đúng 1 đơn hàng tượng trưng).
    // Tuy chỉ trả về 1 đơn, nhưng Backend của ta luôn có thuộc tính "tongSo" (Tổng số record đếm được trong Database).
    // Nhờ vậy, Frontend chỉ cần trích xuất res.data.tongSo là có ngay con số chính xác để in ra cục Badge màu đỏ với tốc độ siêu nhanh (O(1) payload).
    // Dùng chung một lần gọi API thống kê để lấy toàn bộ các con số (đơn hàng, bảo hành, trả hàng) cho Badge
    api.get('/api/quan-tri/thong-ke').then(res => {
      if (res.data) {
        // Lấy tất cả số đơn hàng TRỪ Đã Giao (5), Đã Hủy (7), Đã Hủy Chờ Hoàn (10)
        const counts = res.data.phanBoTrangThaiDon || [];
        const soDon = counts
          .filter(x => x.trangThai !== 5 && x.trangThai !== 7 && x.trangThai !== 10)
          .reduce((sum, item) => sum + item.soLuong, 0);
        
        setSoDonChoDuyet(soDon);
        setSoBaoHanhCho(res.data.soBaoHanhChoXuLy || 0);
        setSoTraHangCho(res.data.soTraHangChoXuLy || 0);
      }
    }).catch(() => {});
  }, [user, laAdmin, dangTai, navigate]);

  if (dangTai || !user || !laAdmin) return null;

  const menu = [
    { to: '/admin', label: 'Tổng quan', icon: '📊', end: true },
    { to: '/admin/san-pham', label: 'Thiết bị', icon: '📦' },
    { to: '/admin/don-hang', label: 'Đơn hàng', icon: '🛍️' },
    { to: '/admin/danh-muc', label: 'Danh mục & Voucher', icon: '🏷️' },
    { to: '/admin/nguoi-dung', label: 'Người dùng & Quản trị', icon: '👥' },
    { to: '/admin/danh-gia', label: 'Đánh giá', icon: '⭐' },
    { to: '/admin/bao-hanh', label: 'Bảo hành', icon: '🔧' },
    { to: '/admin/tra-hang', label: 'Trả hàng', icon: '🔄' },
    { to: '/admin/dat-coc', label: 'Đặt cọc', icon: '🔒' },
    { to: '/admin/ky-gui', label: 'Ký gửi', icon: '📝' },
  ];

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: 'var(--color-bg-page)' }}>
      {/* SIDEBAR */}
      <aside style={{
        width: 250, flexShrink: 0, background: 'var(--color-bg-card)',
        borderRight: '1px solid var(--color-border)', display: 'flex', flexDirection: 'column',
        position: 'sticky', top: 0, height: '100vh',
      }}>
        <div style={{ padding: 'var(--spacing-lg)', borderBottom: '1px solid var(--color-border)' }}>
          <div style={{ fontSize: 'var(--font-size-lg)', fontWeight: 800, color: 'var(--color-primary-600)' }}>
            ⚙️ Quản trị
          </div>
          <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginTop: 4 }}>
            {user.hoTen || user.soDienThoai}
          </div>
        </div>

        <nav style={{ flex: 1, padding: 'var(--spacing-sm)', overflowY: 'auto' }}>
          {menu.map((m) => (
            <NavLink
              key={m.to}
              to={m.to}
              end={m.end}
              style={({ isActive }) => ({
                display: 'flex', alignItems: 'center', gap: 10,
                padding: '10px 14px', marginBottom: 4, borderRadius: 'var(--radius-md)',
                fontSize: 'var(--font-size-sm)', fontWeight: isActive ? 600 : 500,
                color: isActive ? 'var(--color-primary-700)' : 'var(--color-text-secondary)',
                background: isActive ? 'var(--color-primary-50)' : 'transparent',
                textDecoration: 'none',
              })}
            >
              <span style={{ fontSize: '1.1rem', display: 'flex' }}>{m.icon}</span>
              <span style={{ flex: 1 }}>{m.label}</span>
              
              {/* Badge số đơn chờ duyệt */}
              {m.to === '/admin/don-hang' && soDonChoDuyet > 0 && (
                <span style={{
                  background: 'var(--color-danger)', color: 'white', borderRadius: '10px',
                  padding: '2px 8px', fontSize: '0.75rem', fontWeight: 700
                }}>
                  {soDonChoDuyet}
                </span>
              )}

              {/* Badge bảo hành chờ xử lý */}
              {m.to === '/admin/bao-hanh' && soBaoHanhCho > 0 && (
                <span style={{
                  background: 'var(--color-danger)', color: 'white', borderRadius: '10px',
                  padding: '2px 8px', fontSize: '0.75rem', fontWeight: 700
                }}>
                  {soBaoHanhCho}
                </span>
              )}

              {/* Badge trả hàng chờ xử lý */}
              {m.to === '/admin/tra-hang' && soTraHangCho > 0 && (
                <span style={{
                  background: 'var(--color-danger)', color: 'white', borderRadius: '10px',
                  padding: '2px 8px', fontSize: '0.75rem', fontWeight: 700
                }}>
                  {soTraHangCho}
                </span>
              )}
            </NavLink>
          ))}
        </nav>

        {/* NÚT VỀ WEB CHÍNH + ĐĂNG XUẤT */}
        <div style={{ padding: 'var(--spacing-sm)', borderTop: '1px solid var(--color-border)' }}>
          <button
            className="btn"
            onClick={() => navigate('/')}
            style={{
              width: '100%', justifyContent: 'flex-start', gap: 10, marginBottom: 4,
              color: 'var(--color-primary-600)', fontWeight: 600,
            }}
          >
            🌐 Về web chính
          </button>
          <button
            className="btn"
            onClick={() => { dangXuat(); navigate('/dang-nhap'); }}
            style={{
              width: '100%', justifyContent: 'flex-start', gap: 10,
              color: 'var(--color-danger)',
            }}
          >
            🚪 Đăng xuất
          </button>
        </div>
      </aside>

      {/* NỘI DUNG (mỗi trang con render ở đây qua <Outlet/>) */}
      <main style={{ flex: 1, padding: 'var(--spacing-xl)', overflowX: 'auto' }}>
        <Outlet />
      </main>
    </div>
  );
}
