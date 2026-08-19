import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import toast from 'react-hot-toast';

// =====================================================================
// TRANG ĐĂNG NHẬP
// =====================================================================
// Người dùng nhập SĐT + mật khẩu → gọi API đăng nhập
// Nếu thành công: admin vào /admin, khách vào trang chủ

export default function DangNhapPage() {
  const { dangNhap } = useAuth();
  const navigate = useNavigate();

  const [soDienThoai, setSoDienThoai] = useState('');
  const [matKhau, setMatKhau] = useState('');
  const [dangGui, setDangGui] = useState(false);

  // Xử lý khi bấm nút Đăng nhập
  const handleSubmit = async (e) => {
    e.preventDefault(); // Ngăn form reload trang
    if (!soDienThoai.trim() || !matKhau.trim()) {
      toast.error('Vui lòng nhập đầy đủ thông tin.');
      return;
    }
    setDangGui(true);
    try {
      const user = await dangNhap(soDienThoai.trim(), matKhau);
      toast.success(`Xin chào, ${user.hoTen || user.soDienThoai}!`);
      navigate(user.vaiTro === 4 ? '/admin' : '/');
    } catch (err) {
      const msg = err.response?.data?.message || 'Đăng nhập thất bại. Thử lại sau.';
      toast.error(msg);
    } finally {
      setDangGui(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div style={{ textAlign: 'center', marginBottom: '8px' }}>
          <span style={{ fontSize: '40px' }}>🔐</span>
        </div>
        <h1>Đăng nhập</h1>
        <p className="subtitle">Chào mừng quay lại TechShop Cũ</p>

        <form onSubmit={handleSubmit}>
          {/* Ô nhập số điện thoại */}
          <div className="form-group">
            <label className="form-label" htmlFor="soDienThoai">📱 Số điện thoại</label>
            <input
              id="soDienThoai"
              className="form-input"
              type="tel"
              placeholder="VD: 0909123456"
              value={soDienThoai}
              onChange={(e) => setSoDienThoai(e.target.value)}
              autoFocus
            />
          </div>

          {/* Ô nhập mật khẩu */}
          <div className="form-group">
            <label className="form-label" htmlFor="matKhau">🔒 Mật khẩu</label>
            <input
              id="matKhau"
              className="form-input"
              type="password"
              placeholder="Nhập mật khẩu"
              value={matKhau}
              onChange={(e) => setMatKhau(e.target.value)}
            />
          </div>

          {/* Nút đăng nhập */}
          <button
            type="submit"
            className="btn btn-primary btn-lg"
            style={{ width: '100%', marginTop: '8px' }}
            disabled={dangGui}
            id="btn-dang-nhap"
          >
            {dangGui ? 'Đang xử lý...' : 'Đăng nhập'}
          </button>
        </form>

        <div className="auth-divider">hoặc</div>

        <p style={{ textAlign: 'center', fontSize: '13px', color: '#64748b' }}>
          Chưa có tài khoản?{' '}
          <Link to="/dang-ky" style={{ fontWeight: 600 }}>Đăng ký ngay</Link>
        </p>
      </div>
    </div>
  );
}
