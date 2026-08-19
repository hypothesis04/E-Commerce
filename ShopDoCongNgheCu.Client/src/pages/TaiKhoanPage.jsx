import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
// Dùng emoji thay react-icons cho đơn giản
import toast from 'react-hot-toast';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import { DANH_SACH_TINH } from '../data/tinhThanh';

// Trang quản lý cá nhân — 3 tab: Hồ sơ, Sổ địa chỉ, Đổi mật khẩu.
export default function TaiKhoanPage() {
  const { user, capNhatUser } = useAuth();
  const navigate = useNavigate();
  const [tab, setTab] = useState('ho-so');

  useEffect(() => {
    if (!user) navigate('/dang-nhap');
  }, [user]);

  if (!user) return null;

  return (
    <div className="page-content"><div className="container">
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>
        Tài khoản của tôi
      </h1>

      <div style={{ display: 'flex', gap: 'var(--spacing-xl)', alignItems: 'flex-start', flexWrap: 'wrap' }}>
        {/* Menu tab bên trái */}
        <div className="card" style={{ padding: 'var(--spacing-sm)', width: 220, flexShrink: 0 }}>
          {[
            { key: 'ho-so', label: 'Hồ sơ', icon: '👤' },
            { key: 'dia-chi', label: 'Sổ địa chỉ', icon: '📍' },
            { key: 'doi-mk', label: 'Đổi mật khẩu', icon: '🔒' },
          ].map((t) => (
            <button
              key={t.key}
              onClick={() => setTab(t.key)}
              className="btn"
              style={{
                width: '100%', justifyContent: 'flex-start', gap: 8, marginBottom: 4,
                background: tab === t.key ? 'var(--color-primary-50)' : 'transparent',
                color: tab === t.key ? 'var(--color-primary-700)' : 'var(--color-text-secondary)',
                fontWeight: tab === t.key ? 600 : 400,
              }}
            >
              {t.icon} {t.label}
            </button>
          ))}
        </div>

        {/* Nội dung tab bên phải */}
        <div style={{ flex: 1, minWidth: 320 }}>
          {tab === 'ho-so' && <TabHoSo capNhatUser={capNhatUser} />}
          {tab === 'dia-chi' && <TabDiaChi />}
          {tab === 'doi-mk' && <TabDoiMatKhau />}
        </div>
      </div>
    </div></div>
  );
}

// ---------- TAB HỒ SƠ ----------
function TabHoSo({ capNhatUser }) {
  const [hoSo, setHoSo] = useState(null);
  const [form, setForm] = useState({ hoTen: '', email: '', ngaySinh: '' });
  const [dangLuu, setDangLuu] = useState(false);

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    try {
      const res = await api.get('/api/tai-khoan/ho-so');
      setHoSo(res.data);
      setForm({
        hoTen: res.data.hoTen || '',
        email: res.data.email || '',
        ngaySinh: res.data.ngaySinh ? res.data.ngaySinh.substring(0, 10) : '',
      });
    } catch { toast.error('Không tải được hồ sơ.'); }
  };

  const luu = async () => {
    setDangLuu(true);
    try {
      const body = {
        hoTen: form.hoTen || null,
        email: form.email || null,
        ngaySinh: form.ngaySinh || null,
      };
      const res = await api.put('/api/tai-khoan/ho-so', body);
      setHoSo(res.data);
      capNhatUser({ hoTen: res.data.hoTen }); // cập nhật tên hiển thị ở header
      toast.success('Đã lưu hồ sơ.');
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lưu thất bại.');
    } finally { setDangLuu(false); }
  };

  if (!hoSo) return <div className="skeleton" style={{ height: 300, borderRadius: 'var(--radius-lg)' }} />;

  const TEN_HANG = { 1: 'Đồng', 2: 'Bạc', 3: 'Vàng', 4: 'VIP' };

  return (
    <div className="card" style={{ padding: 'var(--spacing-lg)' }}>
      <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-lg)' }}>Thông tin hồ sơ</h3>

      <div className="form-group">
        <label className="form-label">Số điện thoại</label>
        <input className="form-input" value={hoSo.soDienThoai} disabled style={{ opacity: 0.7 }} />
        <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginTop: 4 }}>
          Số điện thoại là tài khoản đăng nhập, không thể thay đổi.
        </p>
      </div>

      <div className="form-group">
        <label className="form-label">Họ và tên</label>
        <input className="form-input" placeholder="Nhập họ tên" value={form.hoTen}
          onChange={(e) => setForm({ ...form, hoTen: e.target.value })} />
      </div>

      <div className="form-group">
        <label className="form-label">Email</label>
        <input className="form-input" type="email" placeholder="Nhập email" value={form.email}
          onChange={(e) => setForm({ ...form, email: e.target.value })} />
      </div>

      <div className="form-group">
        <label className="form-label">Ngày sinh</label>
        <input className="form-input" type="date" value={form.ngaySinh}
          onChange={(e) => setForm({ ...form, ngaySinh: e.target.value })} />
      </div>

      {/* Thông tin chỉ đọc: điểm tích lũy */}
      <div style={{ display: 'flex', gap: 'var(--spacing-md)', margin: 'var(--spacing-md) 0', flexWrap: 'wrap' }}>
        <div style={{ flex: 1, minWidth: 120, padding: 'var(--spacing-md)', background: 'var(--color-primary-50)', borderRadius: 'var(--radius-md)' }}>
          <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>Điểm tích lũy</div>
          <div style={{ fontWeight: 700, color: 'var(--color-primary-700)' }}>{hoSo.diemTichLuy?.toLocaleString('vi-VN') || 0}</div>
        </div>
      </div>

      <button className="btn btn-primary" onClick={luu} disabled={dangLuu}>
        {dangLuu ? 'Đang lưu...' : 'Lưu thay đổi'}
      </button>
    </div>
  );
}

// ---------- TAB ĐỊA CHỈ ----------
function TabDiaChi() {
  const [list, setList] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [hienForm, setHienForm] = useState(false);
  const [form, setForm] = useState({ hoTenNguoiNhan: '', sdtNguoiNhan: '', diaChiChiTiet: '', quan: '', tinh: '', laMacDinh: false });

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try { const res = await api.get('/api/tai-khoan/dia-chi'); setList(res.data || []); }
    catch { toast.error('Không tải được địa chỉ.'); }
    finally { setDangTai(false); }
  };

  const them = async () => {
    const { hoTenNguoiNhan, sdtNguoiNhan, diaChiChiTiet, quan, tinh } = form;
    if (!hoTenNguoiNhan || !sdtNguoiNhan || !diaChiChiTiet || !quan || !tinh) {
      toast.error('Vui lòng điền đủ thông tin.'); return;
    }
    try {
      await api.post('/api/tai-khoan/dia-chi', form);
      toast.success('Đã thêm địa chỉ.');
      setHienForm(false);
      setForm({ hoTenNguoiNhan: '', sdtNguoiNhan: '', diaChiChiTiet: '', quan: '', tinh: '', laMacDinh: false });
      tai();
    } catch (err) { toast.error(err.response?.data?.message || 'Thêm thất bại.'); }
  };

  const xoa = async (id) => {
    if (!confirm('Xóa địa chỉ này?')) return;
    try { await api.delete(`/api/tai-khoan/dia-chi/${id}`); toast.success('Đã xóa.'); tai(); }
    catch (err) { toast.error(err.response?.data?.message || 'Xóa thất bại.'); }
  };

  const datMacDinh = async (id) => {
    try { await api.put(`/api/tai-khoan/dia-chi/${id}`, { laMacDinh: true }); tai(); }
    catch (err) { toast.error(err.response?.data?.message || 'Thất bại.'); }
  };

  return (
    <div className="card" style={{ padding: 'var(--spacing-lg)' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-lg)' }}>
        <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600 }}>Sổ địa chỉ</h3>
        {!hienForm && (
          <button className="btn btn-primary" onClick={() => setHienForm(true)}>➕ Thêm</button>
        )}
      </div>

      {dangTai ? (
        <div className="skeleton" style={{ height: 100, borderRadius: 'var(--radius-lg)' }} />
      ) : (
        <>
          {list.length === 0 && !hienForm && (
            <p style={{ color: 'var(--color-text-muted)' }}>Chưa có địa chỉ nào.</p>
          )}
          {list.map((dc) => (
            <div key={dc.diaChiID} style={{ padding: 'var(--spacing-md)', border: '1px solid var(--color-border)', borderRadius: 'var(--radius-md)', marginBottom: 'var(--spacing-sm)' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 8 }}>
                <div>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                    <strong>{dc.hoTenNguoiNhan}</strong>
                    <span style={{ color: 'var(--color-text-secondary)' }}>{dc.sdtNguoiNhan}</span>
                    {dc.laMacDinh && <span className="badge badge-info">Mặc định</span>}
                  </div>
                  <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)', marginTop: 4 }}>
                    {dc.diaChiChiTiet}, {dc.quan}, {dc.tinh}
                  </p>
                </div>
                <div style={{ display: 'flex', gap: 4, flexShrink: 0 }}>
                  {!dc.laMacDinh && (
                    <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)' }} onClick={() => datMacDinh(dc.diaChiID)}>
                      Đặt mặc định
                    </button>
                  )}
                  <button className="btn btn-ghost" style={{ color: 'var(--color-danger)' }} onClick={() => xoa(dc.diaChiID)}>
                    🗑️
                  </button>
                </div>
              </div>
            </div>
          ))}

          {hienForm && (
            <div style={{ padding: 'var(--spacing-md)', background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', marginTop: 'var(--spacing-sm)' }}>
              <div style={{ display: 'grid', gap: 'var(--spacing-sm)' }}>
                <input className="form-input" placeholder="Họ tên người nhận" value={form.hoTenNguoiNhan}
                  onChange={(e) => setForm({ ...form, hoTenNguoiNhan: e.target.value })} />
                <input className="form-input" placeholder="Số điện thoại" value={form.sdtNguoiNhan}
                  onChange={(e) => setForm({ ...form, sdtNguoiNhan: e.target.value })} />
                <input className="form-input" placeholder="Số nhà, đường, phường/xã" value={form.diaChiChiTiet}
                  onChange={(e) => setForm({ ...form, diaChiChiTiet: e.target.value })} />
                <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
                  <input className="form-input" placeholder="Quận/Huyện" value={form.quan}
                    onChange={(e) => setForm({ ...form, quan: e.target.value })} style={{ flex: 1 }} />
                  <select className="form-input" value={form.tinh}
                    onChange={(e) => setForm({ ...form, tinh: e.target.value })} style={{ flex: 1 }}>
                    <option value="">-- Chọn Tỉnh/TP --</option>
                    {DANH_SACH_TINH.map(t => <option key={t.ten} value={t.ten}>{t.ten}</option>)}
                  </select>
                </div>
                <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 'var(--font-size-sm)' }}>
                  <input type="checkbox" checked={form.laMacDinh}
                    onChange={(e) => setForm({ ...form, laMacDinh: e.target.checked })} />
                  Đặt làm địa chỉ mặc định
                </label>
                <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
                  <button className="btn btn-primary" onClick={them}>Lưu</button>
                  <button className="btn btn-ghost" onClick={() => setHienForm(false)}>Hủy</button>
                </div>
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
}

// ---------- TAB ĐỔI MẬT KHẨU ----------
function TabDoiMatKhau() {
  const [matKhauCu, setMatKhauCu] = useState('');
  const [matKhauMoi, setMatKhauMoi] = useState('');
  const [xacNhan, setXacNhan] = useState('');
  const [dangLuu, setDangLuu] = useState(false);

  const doi = async () => {
    if (matKhauMoi.length < 6) { toast.error('Mật khẩu mới tối thiểu 6 ký tự.'); return; }
    if (matKhauMoi !== xacNhan) { toast.error('Mật khẩu nhập lại không khớp.'); return; }
    setDangLuu(true);
    try {
      await api.post('/api/tai-khoan/doi-mat-khau', { matKhauCu, matKhauMoi });
      toast.success('Đã đổi mật khẩu.');
      setMatKhauCu(''); setMatKhauMoi(''); setXacNhan('');
    } catch (err) {
      toast.error(err.response?.data?.message || 'Đổi mật khẩu thất bại.');
    } finally { setDangLuu(false); }
  };

  return (
    <div className="card" style={{ padding: 'var(--spacing-lg)', maxWidth: 440 }}>
      <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-lg)' }}>Đổi mật khẩu</h3>
      <div className="form-group">
        <label className="form-label">Mật khẩu hiện tại</label>
        <input className="form-input" type="password" value={matKhauCu} onChange={(e) => setMatKhauCu(e.target.value)} />
      </div>
      <div className="form-group">
        <label className="form-label">Mật khẩu mới</label>
        <input className="form-input" type="password" value={matKhauMoi} onChange={(e) => setMatKhauMoi(e.target.value)} />
      </div>
      <div className="form-group">
        <label className="form-label">Nhập lại mật khẩu mới</label>
        <input className="form-input" type="password" value={xacNhan} onChange={(e) => setXacNhan(e.target.value)} />
        {xacNhan && matKhauMoi !== xacNhan && <p className="form-error">Mật khẩu không khớp</p>}
      </div>
      <button className="btn btn-primary" onClick={doi} disabled={dangLuu}>
        {dangLuu ? 'Đang xử lý...' : 'Đổi mật khẩu'}
      </button>
    </div>
  );
}
