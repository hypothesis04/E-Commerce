import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import toast from 'react-hot-toast';
import { formatGia } from '../components/ProductCard';

const TRANG_THAI_DAT_COC = {
  1: { nhan: 'Đang giữ máy', mau: 'var(--color-success)', background: 'rgba(34,197,94,0.1)' },
  2: { nhan: 'Đã mua (Chuyển thành đơn)', mau: 'var(--color-primary-600)', background: 'rgba(37,99,235,0.1)' },
  3: { nhan: 'Hủy mất cọc', mau: 'var(--color-danger)', background: 'rgba(239,68,68,0.1)' },
  4: { nhan: 'Đã hoàn cọc', mau: 'var(--color-info)', background: 'rgba(59,130,246,0.1)' },
  5: { nhan: 'Chờ hoàn tiền', mau: 'var(--color-warning)', background: 'rgba(245,158,11,0.1)' }
};

export default function DatCocCuaToiPage() {
  const { user } = useAuth();
  const [dsDatCoc, setDsDatCoc] = useState([]);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => {
    if (!user) return;
    setDangTai(true);
    api.get('/api/giao-dich/dat-coc/cua-toi')
      .then(res => setDsDatCoc(res.data || []))
      .catch(() => toast.error('Không tải được danh sách đặt cọc'))
      .finally(() => setDangTai(false));
  }, [user]);

  if (!user) {
    return (
      <div className="container" style={{ padding: '4rem 0', textAlign: 'center' }}>
        Vui lòng đăng nhập để xem lịch sử đặt cọc.
      </div>
    );
  }

  return (
    <div className="container" style={{ padding: '2rem 0' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1.5rem', borderBottom: '2px solid var(--color-border)', paddingBottom: '0.5rem' }}>
        <h1 style={{ margin: 0 }}>Danh sách đặt cọc giữ máy</h1>
        <Link to="/san-pham" className="btn btn-ghost" style={{ color: '#2563eb' }}>
          ➕ Đặt cọc máy mới
        </Link>
      </div>

      {dangTai ? (
        <div style={{ display: 'grid', gap: '1rem' }}>
          {[1, 2].map(i => (
            <div key={i} className="skeleton" style={{ height: 120, borderRadius: 'var(--radius-lg)' }} />
          ))}
        </div>
      ) : dsDatCoc.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '4rem 2rem', background: 'var(--color-bg-card)', borderRadius: 'var(--radius-lg)', boxShadow: 'var(--shadow-sm)' }}>
          <div style={{ fontSize: '3rem', marginBottom: '1rem' }}>🔒</div>
          <h3 style={{ marginBottom: '0.5rem' }}>Bạn chưa có máy đặt cọc nào</h3>
          <p style={{ color: 'var(--color-text-secondary)', marginBottom: '1.5rem' }}>
            Đặt cọc 5% giá trị để giữ máy trong 48 giờ trước khi bị người khác mua.
          </p>
          <Link to="/san-pham" className="btn btn-primary">Xem danh sách máy</Link>
        </div>
      ) : (
        <div style={{ display: 'grid', gap: '1rem' }}>
          {dsDatCoc.map(dc => {
            const config = TRANG_THAI_DAT_COC[dc.trangThai] || { nhan: 'Không xác định', mau: '#94a3b8', background: '#f1f5f9' };
            const conHan = new Date(dc.thoiHanGiu) > new Date();

            return (
              <div key={dc.datCocID} style={{
                background: 'var(--color-bg-card)', padding: '1.5rem', borderRadius: 'var(--radius-lg)',
                boxShadow: 'var(--shadow-sm)', borderLeft: `5px solid ${config.mau}`,
                transition: 'transform 0.2s', display: 'flex', flexDirection: 'column', gap: '1rem'
              }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', flexWrap: 'wrap', gap: '10px' }}>
                  <div>
                    <h3 style={{ margin: 0, fontSize: '1.2rem', fontWeight: 600 }}>{dc.tenModel}</h3>
                    <p style={{ margin: '4px 0 0', fontSize: '0.9rem', color: 'var(--color-text-muted)' }}>
                      Mã đặt cọc: <strong>#{dc.datCocID}</strong>
                    </p>
                  </div>
                  <span style={{
                    background: config.background,
                    color: config.mau,
                    padding: '6px 14px',
                    borderRadius: '20px',
                    fontSize: '0.85rem',
                    fontWeight: 600
                  }}>
                    {config.nhan} {dc.trangThai === 1 && !conHan && ' (Hết hạn)'}
                  </span>
                </div>

                <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: '1rem', padding: '12px', background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', fontSize: '0.9rem' }}>
                  <div>
                    <span style={{ color: 'var(--color-text-secondary)' }}>Tiền đặt cọc:</span>
                    <strong style={{ display: 'block', color: 'var(--color-danger)', fontSize: '1.1rem', marginTop: 2 }}>
                      {formatGia(dc.soTienCoc)}
                    </strong>
                  </div>
                  <div>
                    <span style={{ color: 'var(--color-text-secondary)' }}>Thời hạn giữ máy:</span>
                    <strong style={{ display: 'block', color: 'var(--color-text-primary)', marginTop: 2 }}>
                      {new Date(dc.thoiHanGiu).toLocaleString('vi-VN')}
                    </strong>
                  </div>
                  {dc.trangThai === 1 && (
                    <div>
                      <span style={{ color: 'var(--color-text-secondary)' }}>Thời gian còn lại:</span>
                      <strong style={{ display: 'block', color: conHan ? 'var(--color-success)' : 'var(--color-danger)', marginTop: 2 }}>
                        {conHan ? `${Math.ceil((new Date(dc.thoiHanGiu) - new Date()) / (1000 * 60 * 60))} giờ` : 'Đã hết hạn'}
                      </strong>
                    </div>
                  )}
                </div>

                {dc.trangThai === 1 && conHan && (
                  <div style={{ display: 'flex', gap: '10px', alignItems: 'center', marginTop: '4px', flexWrap: 'wrap' }}>
                    <div style={{ fontSize: '0.85rem', color: 'var(--color-text-muted)', flex: 1 }}>
                      💡 Máy đang được giữ riêng cho bạn. Bạn có thể sử dụng phiếu đặt cọc này khi thanh toán COD hoặc mua tại quầy.
                    </div>
                    <Link to={`/san-pham/${dc.itemID}`} className="btn btn-primary btn-sm">
                      Mua ngay máy này
                    </Link>
                  </div>
                )}

                {/* Nếu cọc bị hủy hoặc quá hạn -> hiện hotline hỗ trợ */}
                {(dc.trangThai === 3 || (dc.trangThai === 1 && !conHan)) && (
                  <div style={{ padding: '10px 14px', background: 'rgba(239,68,68,0.06)', borderRadius: '8px', borderLeft: '4px solid var(--color-danger)', fontSize: '0.88rem' }}>
                    <p style={{ margin: '0 0 4px 0', color: '#991b1b', fontWeight: 600 }}>
                      ⚠️ Đơn đặt cọc này đã bị hủy / quá thời hạn giữ 48h.
                    </p>
                    <p style={{ margin: 0, color: '#374151' }}>
                      📞 Nếu bạn cần thắc mắc hoặc cần admin hỗ trợ về khoản cọc này, vui lòng liên hệ Hotline shop: <span style={{ color: '#2563eb', fontWeight: 700 }}>0909 123 456</span>
                    </p>
                  </div>
                )}
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
