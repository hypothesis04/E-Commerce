import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';

// Màn "Bảo hành của bạn": máy đã mua + đếm ngược hạn BH + nút yêu cầu (ẩn khi hết hạn),
// và danh sách phiếu bảo hành đã gửi.
const NHAN_TRANG_THAI = {
  0: 'Chờ nhận máy', 1: 'Đã nhận máy', 2: 'Đang chẩn đoán', 3: 'Đang sửa chữa',
  4: 'Sẵn sàng trả', 5: 'Hoàn tất', 6: 'Từ chối',
};
const MAU_TRANG_THAI = {
  0: 'badge-secondary', 1: 'badge-info', 2: 'badge-warning', 3: 'badge-warning', 4: 'badge-info', 5: 'badge-success', 6: 'badge-danger',
};

export default function BaoHanhCuaToiPage() {
  const [maysList, setMaysList] = useState([]);   // máy đã mua + tình trạng BH
  const [phieuList, setPhieuList] = useState([]); // phiếu BH đã gửi
  const [dangTai, setDangTai] = useState(true);
  const [formMay, setFormMay] = useState(null);   // máy đang mở form yêu cầu

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try {
      // Lấy đơn đã giao -> gom các máy (item) đã mua.
      const [resDon, resPhieu] = await Promise.all([
        api.get('/api/don-hang/cua-toi'),
        api.get('/api/bao-hanh/cua-toi'),
      ]);
      setPhieuList(resPhieu.data || []);

      const dons = resDon.data || [];
      const items = [];
      dons.filter((d) => d.trangThaiDonHang !== 7 && d.trangThaiDonHang !== 9 && d.trangThaiDonHang !== 10)
        .forEach((d) => (d.chiTiet || []).forEach((ct) => items.push(ct)));

      // Với mỗi máy, hỏi tình trạng bảo hành (đếm ngược, còn hạn, số lần).
      const chiTietBH = await Promise.all(items.map(async (it) => {
        try {
          const res = await api.get(`/api/bao-hanh/tinh-trang/${it.itemID}`);
          return res.data;
        } catch { return null; }
      }));
      setMaysList(chiTietBH.filter(Boolean));
    } catch {
      toast.error('Không tải được thông tin bảo hành.');
    } finally {
      setDangTai(false);
    }
  };

  const fmtNgay = (d) => d ? new Date(d).toLocaleDateString('vi-VN') : '—';

  return (
    <div className="page-content"><div className="container" style={{ maxWidth: 800 }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-lg)' }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700 }}>🔧 Bảo hành của bạn</h1>
        <Link to="/tra-cuu-bao-hanh" className="btn btn-ghost">Tra cứu bằng mã</Link>
      </div>

      {dangTai ? (
        <p style={{ color: 'var(--color-text-muted)' }}>Đang tải...</p>
      ) : (
        <>
          {/* Máy đã mua + hạn bảo hành */}
          <h2 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Máy đã mua</h2>
          {maysList.length === 0 ? (
            <div className="card" style={{ padding: 'var(--spacing-lg)', color: 'var(--color-text-muted)', textAlign: 'center', marginBottom: 'var(--spacing-xl)' }}>
              Chưa có máy nào (chỉ hiện máy từ đơn đã giao).
            </div>
          ) : (
            <div style={{ display: 'grid', gap: 'var(--spacing-md)', marginBottom: 'var(--spacing-xl)' }}>
              {maysList.map((m) => (
                <div key={m.itemID} className="card" style={{ padding: 'var(--spacing-lg)', display: 'flex', gap: 'var(--spacing-md)', alignItems: 'center' }}>
                  {m.anhChinh && <img src={m.anhChinh} alt={m.tenModel} style={{ width: 72, height: 72, objectFit: 'cover', borderRadius: 'var(--radius-md)' }} />}
                  <div style={{ flex: 1 }}>
                    <div style={{ fontWeight: 600 }}>{m.tenModel}</div>
                    <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)' }}>Mua: {fmtNgay(m.ngayMua)} · Đã BH {m.soLanDaBaoHanh} lần</div>
                    <div style={{ fontSize: 'var(--font-size-sm)', marginTop: 4 }}>
                      {m.conHanBaoHanh
                        ? <span style={{ color: 'var(--color-success)' }}>⏳ Còn {m.soNgayConLai} ngày bảo hành</span>
                        : <span style={{ color: 'var(--color-danger)' }}>Đã hết hạn bảo hành</span>}
                    </div>
                  </div>
                  {m.conHanBaoHanh ? (
                    <button className="btn btn-primary" onClick={() => setFormMay(m)}>Yêu cầu bảo hành</button>
                  ) : (
                    <span style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)' }}>Hết hạn</span>
                  )}
                </div>
              ))}
            </div>
          )}

          {/* Phiếu bảo hành đã gửi */}
          <h2 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Phiếu bảo hành của bạn</h2>
          {phieuList.length === 0 ? (
            <div className="card" style={{ padding: 'var(--spacing-lg)', color: 'var(--color-text-muted)', textAlign: 'center' }}>
              Chưa có phiếu bảo hành nào.
            </div>
          ) : (
            <div style={{ display: 'grid', gap: 'var(--spacing-md)' }}>
              {phieuList.map((p) => (
                <div key={p.baoHanhID} className="card" style={{ padding: 'var(--spacing-lg)' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-sm)' }}>
                    <strong>{p.maBaoHanh}</strong>
                    <span className={`badge ${MAU_TRANG_THAI[p.trangThai]}`}>{p.tenTrangThai || NHAN_TRANG_THAI[p.trangThai]}</span>
                  </div>
                  <div style={{ fontSize: 'var(--font-size-sm)' }}>{p.tenModel}</div>
                  <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)', marginTop: 4 }}>Lỗi: {p.moTaLoi}</div>
                  {p.trangThai === 6 && p.lyDoTuChoi && (
                    <div style={{ marginTop: 'var(--spacing-sm)', fontSize: 'var(--font-size-sm)', color: 'var(--color-danger)' }}>Lý do từ chối: {p.lyDoTuChoi}</div>
                  )}
                  {p.linhKienThay && <div style={{ marginTop: 4, fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)' }}>Linh kiện thay: {p.linhKienThay}</div>}
                </div>
              ))}
            </div>
          )}
        </>
      )}

      {formMay && <FormYeuCau may={formMay} onClose={() => setFormMay(null)} onDone={() => { setFormMay(null); tai(); }} />}
    </div></div>
  );
}

// Form gửi yêu cầu bảo hành cho 1 máy.
function FormYeuCau({ may, onClose, onDone }) {
  const [moTaLoi, setMoTaLoi] = useState('');
  const [hinhThuc, setHinhThuc] = useState('DenShop');
  const [dangGui, setDangGui] = useState(false);

  const gui = async () => {
    if (!moTaLoi.trim()) { toast.error('Vui lòng mô tả lỗi.'); return; }
    setDangGui(true);
    try {
      await api.post('/api/bao-hanh/yeu-cau', {
        itemID: may.itemID,
        moTaLoi: moTaLoi.trim(),
        hinhThucGui: hinhThuc,
      });
      toast.success('Đã gửi yêu cầu bảo hành. Shop sẽ liên hệ với bạn sớm.');
      onDone();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Gửi yêu cầu thất bại.');
    } finally {
      setDangGui(false);
    }
  };

  return (
    <div style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }} onClick={onClose}>
      <div className="card" style={{ maxWidth: 480, width: '100%', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h2 style={{ marginBottom: 4 }}>Yêu cầu bảo hành</h2>
        <p style={{ color: 'var(--color-text-secondary)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>{may.tenModel}</p>

        <label className="form-label">Mô tả lỗi <span style={{ color: 'var(--color-danger)' }}>*</span></label>
        <textarea className="form-input" rows={4} placeholder="Máy bị lỗi gì, hiện tượng ra sao..." value={moTaLoi}
          onChange={(e) => setMoTaLoi(e.target.value)} style={{ width: '100%', marginBottom: 'var(--spacing-md)', resize: 'vertical' }} />

        <label className="form-label">Hình thức gửi máy</label>
        <div style={{ display: 'flex', gap: 'var(--spacing-md)', marginBottom: 'var(--spacing-lg)' }}>
          <label style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer' }}>
            <input type="radio" name="ht" checked={hinhThuc === 'DenShop'} onChange={() => setHinhThuc('DenShop')} /> Đến shop
          </label>
          <label style={{ display: 'flex', alignItems: 'center', gap: 6, cursor: 'pointer' }}>
            <input type="radio" name="ht" checked={hinhThuc === 'GuiShip'} onChange={() => setHinhThuc('GuiShip')} /> Gửi ship
          </label>
        </div>

        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onClose} disabled={dangGui}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 2 }} onClick={gui} disabled={dangGui}>{dangGui ? 'Đang gửi...' : 'Gửi yêu cầu'}</button>
        </div>
      </div>
    </div>
  );
}
