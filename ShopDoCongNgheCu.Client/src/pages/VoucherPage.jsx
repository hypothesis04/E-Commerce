import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../api';
import { formatGia } from '../components/ProductCard';

// Trang xem danh sách voucher/mã giảm giá đang có hiệu lực
// Khách có thể vào đây xem và copy mã để dùng khi thanh toán

const LOAI_GIAM = { 1: 'Giảm tiền', 2: 'Giảm %', 3: 'Freeship' };

export default function VoucherPage() {
  const [vouchers, setVouchers] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [copied, setCopied] = useState(null);

  useEffect(() => {
    api.get('/api/van-hanh/voucher/cong-khai')
      .then(res => setVouchers(res.data || []))
      .catch(() => toast.error('Không tải được danh sách voucher.'))
      .finally(() => setDangTai(false));
  }, []);

  const copyMa = (maCode) => {
    navigator.clipboard.writeText(maCode);
    setCopied(maCode);
    toast.success(`Đã copy mã "${maCode}"`);
    setTimeout(() => setCopied(null), 2000);
  };

  const moTaGiam = (v) => {
    if (v.loaiGiam === 3) return 'Miễn phí vận chuyển';
    if (v.loaiGiam === 2) return `Giảm ${v.giaTriGiam}%${v.giamToiDa ? ` (tối đa ${formatGia(v.giamToiDa)})` : ''}`;
    return `Giảm ${formatGia(v.giaTriGiam)}`;
  };

  return (
    <div className="page-content">
      <div className="container" style={{ maxWidth: 800 }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-sm)', textAlign: 'center' }}>
          🎁 Mã giảm giá
        </h1>
        <p style={{ textAlign: 'center', color: 'var(--color-text-secondary)', marginBottom: 'var(--spacing-xl)' }}>
          Copy mã và nhập vào ô "Mã giảm giá" khi thanh toán để được ưu đãi!
        </p>

        {dangTai ? (
          [1, 2, 3].map(i => (
            <div key={i} className="skeleton" style={{ height: 120, marginBottom: 'var(--spacing-md)', borderRadius: 'var(--radius-lg)' }} />
          ))
        ) : vouchers.length === 0 ? (
          <div className="empty-state">
            <div className="empty-state__icon">🎫</div>
            <h3>Chưa có mã giảm giá nào</h3>
            <p>Hãy quay lại sau, shop sẽ cập nhật mã khuyến mãi mới sớm!</p>
          </div>
        ) : (
          <div style={{ display: 'grid', gap: 'var(--spacing-md)' }}>
            {vouchers.map((v) => (
              <div key={v.voucherID} style={{
                background: 'var(--color-bg-card)',
                borderRadius: 'var(--radius-lg)',
                overflow: 'hidden',
                boxShadow: 'var(--shadow-sm)',
                display: 'flex',
                border: '1px solid var(--color-border)',
              }}>
                {/* Phần bên trái — hiển thị giá trị giảm */}
                <div style={{
                  background: 'linear-gradient(135deg, var(--color-primary-600), var(--color-primary-400))',
                  color: 'white',
                  padding: '20px 24px',
                  display: 'flex',
                  flexDirection: 'column',
                  alignItems: 'center',
                  justifyContent: 'center',
                  minWidth: 130,
                  textAlign: 'center',
                  borderRight: '2px dashed var(--color-border)',
                  position: 'relative',
                }}>
                  <span style={{ fontSize: '14px', opacity: 0.9 }}>{LOAI_GIAM[v.loaiGiam]}</span>
                  <span style={{ fontSize: '24px', fontWeight: 800, lineHeight: 1.2, margin: '4px 0' }}>
                    {v.loaiGiam === 3 ? '🚚' : v.loaiGiam === 2 ? `${v.giaTriGiam}%` : formatGia(v.giaTriGiam)}
                  </span>
                </div>

                {/* Phần bên phải — thông tin chi tiết + nút copy */}
                <div style={{ flex: 1, padding: '16px 20px', display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '12px' }}>
                  <div>
                    <div style={{ fontWeight: 700, fontSize: '1.1rem', marginBottom: '4px', color: 'var(--color-primary-600)' }}>
                      {v.maCode}
                    </div>
                    <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)', lineHeight: 1.5 }}>
                      {moTaGiam(v)}
                      {v.donToiThieu > 0 && <span> · Đơn từ {formatGia(v.donToiThieu)}</span>}
                    </div>
                    <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginTop: '4px' }}>
                      HSD: {new Date(v.ngayKetThuc).toLocaleDateString('vi-VN')}
                      {v.soLuongTong != null && ` · Còn ${v.soLuongTong - v.soLuongDaDung} lượt`}
                    </div>
                  </div>
                  <button
                    className="btn btn-primary"
                    style={{
                      whiteSpace: 'nowrap',
                      padding: '8px 16px',
                      fontSize: 'var(--font-size-sm)',
                      background: copied === v.maCode ? 'var(--color-success)' : undefined,
                    }}
                    onClick={() => copyMa(v.maCode)}
                  >
                    {copied === v.maCode ? '✓ Đã copy' : '📋 Copy mã'}
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
