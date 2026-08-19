import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import toast from 'react-hot-toast';

const TRANG_THAI_TRA_HANG = {
  1: { nhan: 'Chờ duyệt', mau: 'var(--color-warning)' },
  2: { nhan: 'Chờ bạn gửi hàng', mau: 'var(--color-primary-600)' },
  3: { nhan: 'Đang hoàn về', mau: 'var(--color-primary-600)' },
  4: { nhan: 'Đang kiểm tra', mau: 'var(--color-warning)' },
  5: { nhan: 'Đã hoàn tiền', mau: 'var(--color-success)' },
  6: { nhan: 'Từ chối (Trả máy)', mau: 'var(--color-danger)' }
};

// SĐT chủ cửa hàng để khách liên hệ khi có vấn đề
const SDT_SHOP = '0900 123 456';

export default function TraHangCuaToiPage() {
  const { user } = useAuth();
  const [dsTraHang, setDsTraHang] = useState([]);

  useEffect(() => {
    if (!user) return;
    api.get('/api/giao-dich/tra-hang/cua-toi')
      .then(res => setDsTraHang(res.data))
      .catch(() => toast.error('Không tải được lịch sử đổi trả'));
  }, [user]);

  if (!user) return <div className="container" style={{padding:'4rem 0', textAlign:'center'}}>Vui lòng đăng nhập để xem lịch sử trả hàng.</div>;

  return (
    <div className="container" style={{ padding: '2rem 0' }}>
      <h1 style={{ marginBottom: '1.5rem', borderBottom: '2px solid var(--color-border)', paddingBottom: '0.5rem' }}>
        Lịch sử đổi/trả hàng
      </h1>

      {dsTraHang.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '3rem', background: 'var(--color-bg-card)', borderRadius: 'var(--radius-lg)' }}>
          <p style={{ color: 'var(--color-text-secondary)', marginBottom: '1rem' }}>Bạn chưa có yêu cầu đổi/trả hàng nào.</p>
          <Link to="/don-hang/cua-toi" className="btn btn-primary">Xem Đơn hàng của tôi</Link>
        </div>
      ) : (
        <div style={{ display: 'grid', gap: '1rem' }}>
          {dsTraHang.map(th => (
            <div key={th.traTraID} style={{
              background: 'var(--color-bg-card)', padding: '1.5rem', borderRadius: 'var(--radius-lg)',
              boxShadow: 'var(--shadow-sm)', borderLeft: `4px solid ${TRANG_THAI_TRA_HANG[th.trangThai]?.mau}`
            }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1rem' }}>
                <span style={{ fontWeight: 600, fontSize: '1.1rem' }}>{th.tenModel}</span>
                <span style={{
                  background: TRANG_THAI_TRA_HANG[th.trangThai]?.mau,
                  color: 'white', padding: '4px 12px', borderRadius: '20px', fontSize: '0.85rem', fontWeight: 600
                }}>
                  {TRANG_THAI_TRA_HANG[th.trangThai]?.nhan}
                </span>
              </div>
              
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '1rem', fontSize: '0.9rem', color: 'var(--color-text-secondary)' }}>
                <div><strong>Mã đơn hàng:</strong> #{th.donHangID}</div>
                <div><strong>Ngày yêu cầu:</strong> {new Date(th.ngayYeuCau).toLocaleString('vi-VN')}</div>
                <div><strong>Lý do:</strong> {th.lyDo === 1 ? 'Lỗi nguồn' : th.lyDo === 2 ? 'Lỗi màn hình' : th.lyDo === 3 ? 'Sai mô tả' : 'Khác'}</div>
                <div><strong>Giá tiền:</strong> {th.giaThanhToanThucTe?.toLocaleString('vi-VN')} đ</div>
              </div>

              {th.trangThai === 2 && (
                <div style={{ marginTop: '1rem', padding: '1rem', background: 'rgba(0,102,255,0.05)', borderRadius: '8px', color: 'var(--color-primary-600)' }}>
                  <strong>Lưu ý:</strong> Yêu cầu đã được Shop duyệt sơ bộ! Vui lòng đóng gói cẩn thận và gửi máy về địa chỉ: 
                  <em> 123 Đường Công Nghệ, Quận 1, TP.HCM</em>. Hãy ghi kèm số điện thoại trên kiện hàng nhé.
                  <div style={{ marginTop: '8px', fontWeight: 600 }}>
                    📞 Liên hệ shop: <span style={{ color: 'var(--color-primary-600)' }}>{SDT_SHOP}</span>
                  </div>
                </div>
              )}

              {th.trangThai === 5 && th.soTienHoan > 0 && (
                <div style={{ marginTop: '1rem', padding: '1rem', background: 'rgba(0,200,83,0.1)', borderRadius: '8px', color: 'var(--color-success)', fontWeight: 'bold' }}>
                  ✓ Đã hoàn tiền: {th.soTienHoan.toLocaleString('vi-VN')} đ
                  {th.ketQuaKiemTra && <span style={{display:'block', fontWeight:'normal', marginTop:'4px', fontSize:'0.85rem'}}>Ghi chú: {th.ketQuaKiemTra}</span>}
                </div>
              )}

              {th.trangThai === 6 && th.ketQuaKiemTra && (
                <div style={{ marginTop: '1rem', padding: '1rem', background: 'rgba(255,59,48,0.1)', borderRadius: '8px', color: 'var(--color-danger)' }}>
                  <strong>Lý do từ chối:</strong> {th.ketQuaKiemTra}
                  <div style={{ marginTop: '8px', color: 'var(--color-text-secondary)', fontSize: '0.9rem' }}>
                    Nếu bạn có thắc mắc, vui lòng liên hệ shop qua số điện thoại: {' '}
                    <span style={{ color: 'var(--color-primary-600)', fontWeight: 600 }}>{SDT_SHOP}</span>
                  </div>
                </div>
              )}

            </div>
          ))}
        </div>
      )}
    </div>
  );
}
