import { useState, useEffect } from 'react';
import api from '../../api';
import toast from 'react-hot-toast';
import { formatGia } from '../../components/ProductCard';

const TRANG_THAI_DAT_COC = {
  1: { nhan: 'Đang giữ máy', mau: 'var(--color-success)', badge: 'badge-success' },
  2: { nhan: 'Đã mua (Chuyển thành đơn)', mau: 'var(--color-primary)', badge: 'badge-primary' },
  3: { nhan: 'Hủy mất cọc', mau: 'var(--color-danger)', badge: 'badge-danger' },
  4: { nhan: 'Đã hoàn cọc', mau: 'var(--color-info)', badge: 'badge-info' },
  5: { nhan: 'Chờ hoàn tiền', mau: 'var(--color-warning)', badge: 'badge-warning' }
};

export default function AdminDatCoc() {
  const [dsDatCoc, setDsDatCoc] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [trangThaiLoc, setTrangThaiLoc] = useState('');

  const layDanhSach = async () => {
    setDangTai(true);
    try {
      const res = await api.get('/api/giao-dich/dat-coc');
      setDsDatCoc(res.data || []);
    } catch (err) {
      toast.error('Lỗi khi tải danh sách đặt cọc');
    } finally {
      setDangTai(false);
    }
  };

  useEffect(() => {
    layDanhSach();
  }, []);

  const huyCoc = async (id) => {
    if (!window.confirm('Bạn có chắc chắn muốn hủy phiếu đặt cọc này? Máy sẽ được giải phóng ngay lập tức.')) return;
    try {
      await api.post(`/api/giao-dich/dat-coc/${id}/huy`);
      toast.success('Hủy đặt cọc thành công, máy đã về kho.');
      layDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể hủy đặt cọc.');
    }
  };

  const xacNhanHoanTien = async (id) => {
    if (!window.confirm('Xác nhận đã chuyển khoản hoàn tiền cọc cho khách hàng này?')) return;
    try {
      await api.post(`/api/giao-dich/dat-coc/${id}/hoan-tien`);
      toast.success('Xác nhận hoàn tiền thành công.');
      layDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể xác nhận hoàn tiền.');
    }
  };

  const danhSachHienThi = trangThaiLoc
    ? dsDatCoc.filter(dc => dc.trangThai.toString() === trangThaiLoc)
    : dsDatCoc;

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
        <h1 style={{ margin: 0, fontSize: '24px' }}>Quản lý Đặt cọc giữ máy</h1>
        <button className="btn btn-ghost" onClick={layDanhSach}>🔄 Làm mới</button>
      </div>

      <div className="card" style={{ padding: '16px', marginBottom: '24px', background: 'white' }}>
        <div style={{ display: 'flex', gap: '12px', alignItems: 'center' }}>
          <label style={{ fontWeight: 600 }}>Lọc theo trạng thái:</label>
          <select 
            value={trangThaiLoc} 
            onChange={(e) => setTrangThaiLoc(e.target.value)}
            style={{ padding: '8px', borderRadius: '6px', border: '1px solid #e2e8f0' }}
          >
            <option value="">-- Tất cả phiếu cọc --</option>
            <option value="1">Đang giữ máy</option>
            <option value="2">Đã chuyển thành đơn</option>
            <option value="3">Hủy mất cọc</option>
            <option value="5">Chờ hoàn tiền</option>
            <option value="4">Đã hoàn cọc</option>
          </select>
        </div>
      </div>

      <div className="card" style={{ background: 'white', padding: '0', overflow: 'hidden' }}>
        {dangTai ? (
          <div style={{ padding: '24px', textAlign: 'center' }}>Đang tải dữ liệu...</div>
        ) : (
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
              <thead>
                <tr style={{ background: '#f8fafc', borderBottom: '2px solid #e2e8f0' }}>
                  <th style={{ padding: '12px 16px' }}>Mã phiếu</th>
                  <th style={{ padding: '12px 16px' }}>Sản phẩm</th>
                  <th style={{ padding: '12px 16px' }}>Số tiền cọc</th>
                  <th style={{ padding: '12px 16px' }}>Thời hạn giữ</th>
                  <th style={{ padding: '12px 16px' }}>Trạng thái</th>
                  <th style={{ padding: '12px 16px', textAlign: 'center' }}>Hành động</th>
                </tr>
              </thead>
              <tbody>
                {danhSachHienThi.length === 0 ? (
                  <tr>
                    <td colSpan="6" style={{ padding: '24px', textAlign: 'center', color: '#64748b' }}>
                      Không có phiếu đặt cọc nào.
                    </td>
                  </tr>
                ) : (
                  danhSachHienThi.map((dc) => {
                    const config = TRANG_THAI_DAT_COC[dc.trangThai] || { nhan: 'Unknown', badge: 'badge-secondary' };
                    const conHan = new Date(dc.thoiHanGiu) > new Date();
                    
                    return (
                      <tr key={dc.datCocID} style={{ borderBottom: '1px solid #e2e8f0' }}>
                        <td style={{ padding: '12px 16px', fontWeight: 600 }}>#{dc.datCocID}</td>
                        <td style={{ padding: '12px 16px' }}>
                          <div>{dc.tenModel}</div>
                          <div style={{ fontSize: '12px', color: '#64748b' }}>Item ID: {dc.itemID}</div>
                        </td>
                        <td style={{ padding: '12px 16px', color: '#ef4444', fontWeight: 600 }}>
                          {formatGia(dc.soTienCoc)}
                        </td>
                        <td style={{ padding: '12px 16px' }}>
                          <div>{new Date(dc.thoiHanGiu).toLocaleString('vi-VN')}</div>
                          {dc.trangThai === 1 && (
                            <div style={{ fontSize: '12px', color: conHan ? '#22c55e' : '#ef4444', fontWeight: 600 }}>
                              {conHan ? 'Còn hạn' : 'Đã quá hạn'}
                            </div>
                          )}
                        </td>
                        <td style={{ padding: '12px 16px' }}>
                          <span className={`badge ${config.badge}`}>{config.nhan}</span>
                        </td>
                        <td style={{ padding: '12px 16px', textAlign: 'center' }}>
                          {dc.trangThai === 1 && (
                            <button 
                              className="btn btn-sm" 
                              style={{ background: '#ef4444', color: 'white', border: 'none' }}
                              onClick={() => huyCoc(dc.datCocID)}
                            >
                              Hủy cọc
                            </button>
                          )}
                          {dc.trangThai === 5 && (
                            <button 
                              className="btn btn-sm" 
                              style={{ background: '#f59e0b', color: 'white', border: 'none' }}
                              onClick={() => xacNhanHoanTien(dc.datCocID)}
                            >
                              Đã hoàn tiền
                            </button>
                          )}
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
