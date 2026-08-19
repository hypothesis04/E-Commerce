import { useState } from 'react';
import api from '../api';

// Trang công khai: nhập mã phiếu bảo hành -> xem tình trạng. Không cần đăng nhập.
const NHAN_TRANG_THAI = {
  1: 'Đã nhận máy', 2: 'Đang chẩn đoán', 3: 'Đang sửa chữa',
  4: 'Sẵn sàng trả máy', 5: 'Hoàn tất', 6: 'Từ chối bảo hành',
};

export default function TraCuuBaoHanhPage() {
  const [ma, setMa] = useState('');
  const [kq, setKq] = useState(null);
  const [loi, setLoi] = useState('');
  const [dangTra, setDangTra] = useState(false);

  const traCuu = async () => {
    if (!ma.trim()) { setLoi('Vui lòng nhập mã bảo hành.'); return; }
    setDangTra(true); setLoi(''); setKq(null);
    try {
      const res = await api.get(`/api/bao-hanh/tra-cuu/${encodeURIComponent(ma.trim())}`);
      setKq(res.data);
    } catch (err) {
      setLoi(err.response?.data?.message || 'Không tìm thấy phiếu bảo hành.');
    } finally {
      setDangTra(false);
    }
  };

  const fmtNgay = (d) => d ? new Date(d).toLocaleDateString('vi-VN') : '—';

  return (
    <div className="page-content"><div className="container" style={{ maxWidth: 640 }}>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-sm)' }}>🔧 Tra cứu bảo hành</h1>
      <p style={{ color: 'var(--color-text-secondary)', marginBottom: 'var(--spacing-lg)' }}>
        Nhập mã phiếu bảo hành (in trên phiếu shop đưa bạn) để xem tình trạng sửa chữa.
      </p>

      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-lg)' }}>
        <input className="form-input" style={{ flex: 1 }} placeholder="VD: BH20260703-4821" value={ma}
          onChange={(e) => setMa(e.target.value)} onKeyDown={(e) => e.key === 'Enter' && traCuu()} />
        <button className="btn btn-primary" onClick={traCuu} disabled={dangTra}>{dangTra ? 'Đang tra...' : 'Tra cứu'}</button>
      </div>

      {loi && (
        <div className="card" style={{ padding: 'var(--spacing-md)', color: 'var(--color-danger)', textAlign: 'center' }}>{loi}</div>
      )}

      {kq && (
        <div className="card" style={{ padding: 'var(--spacing-xl)' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-md)' }}>
            <h2 style={{ fontSize: 'var(--font-size-xl)' }}>{kq.maBaoHanh}</h2>
            <span className="badge badge-info">{kq.tenTrangThai || NHAN_TRANG_THAI[kq.trangThai]}</span>
          </div>

          <InfoRow nhan="Sản phẩm" giaTri={kq.tenModel} />
          <InfoRow nhan="IMEI" giaTri={kq.imeiXacNhan} />
          <InfoRow nhan="Mô tả lỗi" giaTri={kq.moTaLoi} />
          <InfoRow nhan="Ngày nhận máy" giaTri={fmtNgay(kq.ngayNhanMay)} />
          <InfoRow nhan="Hẹn trả" giaTri={fmtNgay(kq.ngayHenTra)} />
          {kq.ngayTraMay && <InfoRow nhan="Đã trả máy" giaTri={fmtNgay(kq.ngayTraMay)} />}
          <InfoRow nhan="Bảo hành" giaTri={kq.trongThoiHan ? 'Còn hạn' : 'Hết hạn'} />
          {kq.linhKienThay && <InfoRow nhan="Linh kiện thay" giaTri={kq.linhKienThay} />}

          {/* Nếu bị từ chối -> hiện lý do cho khách */}
          {kq.trangThai === 6 && kq.lyDoTuChoi && (
            <div style={{ marginTop: 'var(--spacing-md)', padding: 'var(--spacing-md)', background: 'rgba(239,68,68,0.08)', borderRadius: 'var(--radius-md)', color: 'var(--color-danger)' }}>
              <strong>Lý do từ chối:</strong> {kq.lyDoTuChoi}
            </div>
          )}
        </div>
      )}
    </div></div>
  );
}

function InfoRow({ nhan, giaTri }) {
  return (
    <div style={{ display: 'flex', justifyContent: 'space-between', padding: '8px 0', borderBottom: '1px solid var(--color-border)', gap: 'var(--spacing-md)' }}>
      <span style={{ color: 'var(--color-text-muted)', fontSize: 'var(--font-size-sm)', flexShrink: 0 }}>{nhan}</span>
      <span style={{ fontSize: 'var(--font-size-sm)', textAlign: 'right' }}>{giaTri || '—'}</span>
    </div>
  );
}
