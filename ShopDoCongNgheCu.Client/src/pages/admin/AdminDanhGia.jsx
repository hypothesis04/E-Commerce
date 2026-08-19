import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';

// Quản lý đánh giá: tải tất cả đánh giá, shop phản hồi, hoặc xóa (bắt buộc có lý do).
export default function AdminDanhGia() {
  const [list, setList] = useState([]);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try {
      const res = await api.get('/api/danh-gia/tat-ca');
      setList(res.data || []);
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không tải được đánh giá.');
    } finally {
      setDangTai(false);
    }
  };

  const phanHoi = async (danhGiaId) => {
    const noiDung = prompt('Nhập phản hồi của shop:');
    if (!noiDung) return;
    try {
      await api.post(`/api/danh-gia/${danhGiaId}/phan-hoi`, { phanHoi: noiDung });
      toast.success('Đã phản hồi.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Phản hồi thất bại.');
    }
  };

  // Xóa đánh giá — bắt buộc nhập lý do mới xóa được.
  const xoa = async (danhGiaId) => {
    const lyDo = prompt('Nhập lý do xóa đánh giá này (bắt buộc):');
    if (lyDo === null) return;            // bấm Cancel
    if (!lyDo.trim()) { toast.error('Phải nhập lý do mới xóa được.'); return; }
    try {
      await api.delete(`/api/danh-gia/${danhGiaId}`, {
        data: JSON.stringify(lyDo.trim()),
        headers: { 'Content-Type': 'application/json' },
      });
      toast.success('Đã xóa đánh giá.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Xóa thất bại.');
    }
  };

  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-lg)' }}>Đánh giá</h1>

      {dangTai ? (
        <p style={{ color: 'var(--color-text-muted)' }}>Đang tải...</p>
      ) : list.length === 0 ? (
        <div className="card" style={{ padding: 'var(--spacing-xl)', textAlign: 'center', color: 'var(--color-text-muted)' }}>
          Chưa có đánh giá nào.
        </div>
      ) : (
        list.map((dg) => (
          <div key={dg.danhGiaID} className="card" style={{ padding: 'var(--spacing-lg)', marginBottom: 'var(--spacing-md)' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
              <div>
                <strong>{dg.tenNguoiDanhGia}</strong>
                <span style={{ color: 'var(--color-warning)', marginLeft: 8 }}>{'★'.repeat(dg.soSao)}{'☆'.repeat(5 - dg.soSao)}</span>
                {dg.tenModel && <span style={{ marginLeft: 8, fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)' }}>· {dg.tenModel}</span>}
              </div>
              <span style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>
                {new Date(dg.ngayDanhGia).toLocaleDateString('vi-VN')}
              </span>
            </div>

            {dg.noiDung && <p style={{ margin: '8px 0', color: 'var(--color-text-secondary)' }}>{dg.noiDung}</p>}

            {dg.phanHoiShop ? (
              <div style={{ background: 'var(--color-bg-page)', padding: 'var(--spacing-sm)', borderRadius: 'var(--radius-md)', marginTop: 8 }}>
                <strong style={{ fontSize: 'var(--font-size-sm)' }}>Shop phản hồi:</strong>
                <p style={{ fontSize: 'var(--font-size-sm)' }}>{dg.phanHoiShop}</p>
              </div>
            ) : null}

            <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginTop: 'var(--spacing-sm)' }}>
              {!dg.phanHoiShop && (
                <button className="btn btn-ghost" style={{ color: 'var(--color-primary-600)', fontSize: 'var(--font-size-sm)' }}
                  onClick={() => phanHoi(dg.danhGiaID)}>Phản hồi</button>
              )}
              <button className="btn btn-ghost" style={{ color: 'var(--color-danger)', fontSize: 'var(--font-size-sm)' }}
                onClick={() => xoa(dg.danhGiaID)}>Xóa</button>
            </div>
          </div>
        ))
      )}
    </div>
  );
}
