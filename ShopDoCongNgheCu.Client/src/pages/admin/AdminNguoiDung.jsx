import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';

const VAI_TRO = { 1: 'Khách', 4: 'Admin' };

export default function AdminNguoiDung() {
  const [list, setList] = useState([]);
  const [locVaiTro, setLocVaiTro] = useState('');
  const [tuKhoa, setTuKhoa] = useState('');
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try {
      const params = {};
      if (locVaiTro) params.vaiTro = locVaiTro;
      if (tuKhoa.trim()) params.tuKhoa = tuKhoa.trim();
      const res = await api.get('/api/quan-tri/nguoi-dung', { params });
      setList(res.data || []);
    } catch (err) {
      toast.error('Không tải được danh sách.');
    } finally {
      setDangTai(false);
    }
  };

  const doiVaiTro = async (userId, vaiTroMoi) => {
    try {
      await api.put(`/api/quan-tri/nguoi-dung/${userId}/vai-tro`, { vaiTroMoi: Number(vaiTroMoi) });
      toast.success('Đã đổi vai trò.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Đổi vai trò thất bại.');
    }
  };

  const khoaMo = async (userId, dangHoatDongHienTai) => {
    try {
      await api.put(`/api/quan-tri/nguoi-dung/${userId}/khoa`, { dangHoatDong: !dangHoatDongHienTai });
      toast.success(dangHoatDongHienTai ? 'Đã khóa tài khoản.' : 'Đã mở khóa tài khoản.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    }
  };

  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-lg)' }}>
        Người dùng & Quản trị
      </h1>

      {/* Bộ lọc */}
      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-lg)', flexWrap: 'wrap' }}>
        <select className="form-input" style={{ width: 180 }} value={locVaiTro} onChange={(e) => setLocVaiTro(e.target.value)}>
          <option value="">Tất cả vai trò</option>
          <option value="1">Khách</option>
          <option value="4">Admin</option>
        </select>
        <input
          className="form-input" style={{ flex: 1, minWidth: 200 }} placeholder="Tìm theo SĐT hoặc tên..."
          value={tuKhoa} onChange={(e) => setTuKhoa(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && tai()}
        />
        <button className="btn btn-primary" onClick={tai}>Lọc</button>
      </div>

      {dangTai ? (
        <div className="skeleton" style={{ height: 300, borderRadius: 'var(--radius-lg)' }} />
      ) : (
        <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 'var(--font-size-sm)' }}>
              <thead>
                <tr style={{ background: 'var(--color-bg-page)', textAlign: 'left' }}>
                  <th style={thStyle}>ID</th>
                  <th style={thStyle}>Họ tên</th>
                  <th style={thStyle}>SĐT</th>
                  <th style={thStyle}>Chi tiêu</th>
                  <th style={thStyle}>Vai trò</th>
                  <th style={thStyle}>Trạng thái</th>
                  <th style={thStyle}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {list.length === 0 && (
                  <tr><td colSpan={8} style={{ padding: 'var(--spacing-lg)', textAlign: 'center', color: 'var(--color-text-muted)' }}>Không có dữ liệu.</td></tr>
                )}
                {list.map((u) => (
                  <tr key={u.userID} style={{ borderTop: '1px solid var(--color-border)' }}>
                    <td style={tdStyle}>{u.userID}</td>
                    <td style={tdStyle}>{u.hoTen || <span style={{ color: 'var(--color-text-muted)' }}>(chưa có)</span>}</td>
                    <td style={tdStyle}>{u.soDienThoai}</td>
                    <td style={tdStyle}>{u.tongChiTieu?.toLocaleString('vi-VN')}đ</td>
                    <td style={tdStyle}>
                      <span className={`badge ${u.vaiTro === 4 ? 'badge-secondary' : 'badge-primary'}`}>
                        {VAI_TRO[u.vaiTro] || 'Khách'}
                      </span>
                    </td>
                    <td style={tdStyle}>
                      <span className={u.dangHoatDong ? 'badge badge-success' : 'badge badge-danger'}>
                        {u.dangHoatDong ? 'Hoạt động' : 'Đã khóa'}
                      </span>
                    </td>
                    <td style={tdStyle}>
                      {u.vaiTro === 4 ? (
                        <span style={{ color: 'var(--color-text-muted)', fontSize: 'var(--font-size-xs)' }}>—</span>
                      ) : (
                        <button
                          className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', color: u.dangHoatDong ? 'var(--color-danger)' : 'var(--color-success)' }}
                          onClick={() => khoaMo(u.userID, u.dangHoatDong)}
                        >
                          {u.dangHoatDong ? 'Khóa' : 'Mở khóa'}
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}

const thStyle = { padding: '12px 14px', fontWeight: 600, color: 'var(--color-text-secondary)', whiteSpace: 'nowrap' };
const tdStyle = { padding: '10px 14px', whiteSpace: 'nowrap' };
