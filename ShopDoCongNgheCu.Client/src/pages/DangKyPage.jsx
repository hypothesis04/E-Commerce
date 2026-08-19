import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';

// =====================================================================
// TRANG ĐĂNG KÝ
// =====================================================================
// Đăng ký đơn giản: SĐT + mật khẩu + nhập lại mật khẩu
// Đăng ký xong tự đăng nhập luôn, hiện hộp thoại hỏi cập nhật thông tin

export default function DangKyPage() {
  const navigate = useNavigate();
  const { apDungDangNhap } = useAuth();

  const [soDienThoai, setSoDienThoai] = useState('');
  const [matKhau, setMatKhau] = useState('');
  const [xacNhanMatKhau, setXacNhanMatKhau] = useState('');
  const [email, setEmail] = useState('');
  const [dangGui, setDangGui] = useState(false);
  const [hienHoiThongTin, setHienHoiThongTin] = useState(false);

  // Xử lý đăng ký
  const dangKy = async (e) => {
    e.preventDefault();
    if (!soDienThoai.trim()) { toast.error('Vui lòng nhập số điện thoại.'); return; }
    if (matKhau.length < 6) { toast.error('Mật khẩu tối thiểu 6 ký tự.'); return; }
    if (matKhau !== xacNhanMatKhau) { toast.error('Mật khẩu nhập lại không khớp.'); return; }

    setDangGui(true);
    try {
      // Gọi API đăng ký — trả về luôn token, đăng nhập ngay
      const res = await api.post('/api/auth/dang-ky', {
        soDienThoai: soDienThoai.trim(),
        matKhau,
        xacNhanMatKhau,
        email: email.trim() || null,
      });
      await apDungDangNhap(res.data);
      toast.success('Đăng ký thành công!');
      setHienHoiThongTin(true); // Mở hộp thoại
    } catch (err) {
      toast.error(err.response?.data?.message || 'Đăng ký thất bại.');
    } finally {
      setDangGui(false);
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div style={{ textAlign: 'center', marginBottom: '8px' }}>
          <span style={{ fontSize: '40px' }}>📱</span>
        </div>
        <h1>Đăng ký tài khoản</h1>
        <p className="subtitle">Chỉ cần số điện thoại và mật khẩu là xong</p>

        <form onSubmit={dangKy}>
          <div className="form-group">
            <label className="form-label" htmlFor="reg-sdt">📱 Số điện thoại</label>
            <input id="reg-sdt" className="form-input" type="tel" placeholder="VD: 0909123456"
              value={soDienThoai} onChange={(e) => setSoDienThoai(e.target.value)} autoFocus />
          </div>

          <div className="form-group">
            <label className="form-label" htmlFor="reg-pass">🔒 Mật khẩu (tối thiểu 6 ký tự)</label>
            <input id="reg-pass" className="form-input" type="password" placeholder="Nhập mật khẩu"
              value={matKhau} onChange={(e) => setMatKhau(e.target.value)} />
          </div>

          <div className="form-group">
            <label className="form-label" htmlFor="reg-pass-confirm">Nhập lại mật khẩu</label>
            <input id="reg-pass-confirm" className="form-input" type="password" placeholder="Nhập lại mật khẩu"
              value={xacNhanMatKhau} onChange={(e) => setXacNhanMatKhau(e.target.value)} />
            {xacNhanMatKhau && matKhau !== xacNhanMatKhau && (
              <p className="form-error">Mật khẩu không khớp</p>
            )}
          </div>

          <div className="form-group">
            <label className="form-label" htmlFor="reg-email">📧 Email (không bắt buộc)</label>
            <input id="reg-email" className="form-input" type="email" placeholder="VD: email@gmail.com — nhận voucher chào mừng!"
              value={email} onChange={(e) => setEmail(e.target.value)} />
            <small style={{ color: 'var(--color-text-muted)', fontSize: '12px' }}>Nhập email để nhận mã giảm giá chào mừng từ shop 🎁</small>
          </div>

          <button type="submit" className="btn btn-primary btn-lg"
            style={{ width: '100%' }} disabled={dangGui}>
            {dangGui ? 'Đang xử lý...' : 'Đăng ký'}
          </button>
        </form>

        <div className="auth-divider">hoặc</div>
        <p style={{ textAlign: 'center', fontSize: '13px', color: '#64748b' }}>
          Đã có tài khoản?{' '}
          <Link to="/dang-nhap" style={{ fontWeight: 600 }}>Đăng nhập</Link>
        </p>
      </div>

      {/* Hộp thoại hỏi cập nhật thông tin cá nhân sau khi đăng ký */}
      {hienHoiThongTin && (
        <div className="modal-overlay" onClick={() => navigate('/')}>
          <div className="modal-content" style={{ maxWidth: 380, textAlign: 'center' }}
            onClick={(e) => e.stopPropagation()}>
            <div style={{ fontSize: '40px', marginBottom: '8px' }}>🎉</div>
            <h2 style={{ marginBottom: '8px' }}>Đăng ký thành công!</h2>
            <p style={{ color: '#64748b', marginBottom: '20px' }}>
              Bạn có muốn cập nhật thông tin cá nhân (họ tên, email, địa chỉ) ngay bây giờ không?
            </p>
            <div style={{ display: 'flex', gap: '8px' }}>
              <button className="btn btn-ghost" style={{ flex: 1 }}
                onClick={() => navigate('/')}>
                Để sau
              </button>
              <button className="btn btn-primary" style={{ flex: 1 }}
                onClick={() => navigate('/tai-khoan')}>
                Cập nhật ngay
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
