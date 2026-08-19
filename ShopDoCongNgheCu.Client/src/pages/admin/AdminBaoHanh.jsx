import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';

const TRANG_THAI = {
  0: { ten: 'Chờ nhận máy', mau: 'badge-secondary' },
  1: { ten: 'Đã nhận máy', mau: 'badge-info' },
  2: { ten: 'Đang chẩn đoán', mau: 'badge-warning' },
  3: { ten: 'Đang sửa chữa', mau: 'badge-warning' },
  4: { ten: 'Sẵn sàng trả', mau: 'badge-info' },
  5: { ten: 'Hoàn tất', mau: 'badge-success' },
  6: { ten: 'Từ chối', mau: 'badge-danger' },
};

const CHUYEN_HOP_LE = {
  0: [1, 6],
  1: [2, 3, 6], 
  2: [3, 4, 6], 
  3: [4, 6], 
  4: [5], 
  5: [], 
  6: [],
};

export default function AdminBaoHanh() {
  const [activeTab, setActiveTab] = useState('yeuCau'); // 'yeuCau' | 'mayDaBan'
  
  // State cho Tab 1: Yêu cầu bảo hành
  const [list, setList] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [locTrangThai, setLocTrangThai] = useState('');
  const [tuKhoaYeuCau, setTuKhoaYeuCau] = useState('');
  const [chiTiet, setChiTiet] = useState(null);

  // State cho Tab 2: Danh sách máy đã bán & Hạn BH
  const [dsMayDaBan, setDsMayDaBan] = useState([]);
  const [dangTaiMay, setDangTaiMay] = useState(false);
  const [tuKhoaMay, setTuKhoaMay] = useState('');
  const [popupNgungBH, setPopupNgungBH] = useState(null); // { itemID, tenModel, imeiSerial }
  const [lyDoNgungBH, setLyDoNgungBH] = useState('');
  const [dangXuLyNgung, setDangXuLyNgung] = useState(false);

  useEffect(() => {
    if (activeTab === 'yeuCau') {
      taiYeuCau();
    } else {
      taiMayDaBan();
    }
  }, [activeTab, locTrangThai]);

  const taiYeuCau = async () => {
    setDangTai(true);
    try {
      const params = {};
      if (locTrangThai) params.trangThai = locTrangThai;
      const res = await api.get('/api/bao-hanh', { params });
      setList(res.data || []);
    } catch {
      toast.error('Không tải được danh sách yêu cầu bảo hành.');
    } finally {
      setDangTai(false);
    }
  };

  const taiMayDaBan = async () => {
    setDangTaiMay(true);
    try {
      const res = await api.get('/api/bao-hanh/danh-sach-may');
      setDsMayDaBan(res.data || []);
    } catch {
      toast.error('Không tải được danh sách máy đã bán.');
    } finally {
      setDangTaiMay(false);
    }
  };

  const xuLyNgungBaoHanh = async (e) => {
    e.preventDefault();
    if (!popupNgungBH || !lyDoNgungBH.trim()) {
      toast.error('Vui lòng nhập lý do hủy/ngừng bảo hành.');
      return;
    }
    setDangXuLyNgung(true);
    try {
      await api.post('/api/bao-hanh/ngung-bao-hanh', {
        itemID: popupNgungBH.itemID,
        lyDo: lyDoNgungBH.trim()
      });
      toast.success('Đã ngừng/hủy bảo hành cho thiết bị này.');
      setPopupNgungBH(null);
      setLyDoNgungBH('');
      taiMayDaBan();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể thực hiện.');
    } finally {
      setDangXuLyNgung(false);
    }
  };

  const soChoXuLy = list.filter((x) => x.trangThai < 5).length;

  const locYeuCau = list.filter(bh => {
    const k = (tuKhoaYeuCau || '').toLowerCase().trim();
    if (!k) return true;
    return (
      (bh.maBaoHanh || '').toLowerCase().includes(k) ||
      (bh.tenModel || '').toLowerCase().includes(k) ||
      (bh.imeiXacNhan || '').toLowerCase().includes(k) ||
      (bh.hoTenKhach || '').toLowerCase().includes(k) ||
      (bh.soDienThoaiKhach || '').toLowerCase().includes(k) ||
      (bh.moTaLoi || '').toLowerCase().includes(k)
    );
  });

  const locMayDaBan = dsMayDaBan.filter(m => {
    const k = (tuKhoaMay || '').toLowerCase().trim();
    if (!k) return true;
    return (
      (m.tenModel || '').toLowerCase().includes(k) ||
      (m.imeiSerial || '').toLowerCase().includes(k) ||
      (m.hoTenKhach || '').toLowerCase().includes(k) ||
      (m.soDienThoaiKhach || '').toLowerCase().includes(k)
    );
  });

  return (
    <div>
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: 'var(--spacing-lg)' }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700 }}>
          Quản Lý Bảo Hành
          {soChoXuLy > 0 && (
            <span className="badge badge-danger" style={{ marginLeft: 'var(--spacing-sm)', fontSize: 'var(--font-size-sm)' }}>
              {soChoXuLy} chờ xử lý
            </span>
          )}
        </h1>
      </div>

      {/* ===== KHU VỰC THẺ TAB ===== */}
      <div style={{ display: 'flex', gap: '8px', borderBottom: '2px solid var(--color-border)', marginBottom: 'var(--spacing-lg)' }}>
        <button
          onClick={() => setActiveTab('yeuCau')}
          style={{
            padding: '10px 20px', fontWeight: 600, fontSize: '0.95rem', cursor: 'pointer',
            border: 'none', background: 'transparent',
            borderBottom: activeTab === 'yeuCau' ? '3px solid var(--color-primary-600)' : '3px solid transparent',
            color: activeTab === 'yeuCau' ? 'var(--color-primary-600)' : 'var(--color-text-secondary)'
          }}
        >
          🛠️ Yêu cầu bảo hành / Sửa chữa ({list.length})
        </button>
        <button
          onClick={() => setActiveTab('mayDaBan')}
          style={{
            padding: '10px 20px', fontWeight: 600, fontSize: '0.95rem', cursor: 'pointer',
            border: 'none', background: 'transparent',
            borderBottom: activeTab === 'mayDaBan' ? '3px solid var(--color-primary-600)' : '3px solid transparent',
            color: activeTab === 'mayDaBan' ? 'var(--color-primary-600)' : 'var(--color-text-secondary)'
          }}
        >
          💻 Thiết bị đã bán & Hạn bảo hành ({dsMayDaBan.length})
        </button>
      </div>

      {/* ===== TAB 1: YÊU CẦU BẢO HÀNH ===== */}
      {activeTab === 'yeuCau' && (
        <div>
          <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-md)', flexWrap: 'wrap' }}>
            <div style={{ display: 'flex', alignItems: 'center', background: 'var(--color-bg-secondary)', padding: '0 var(--spacing-sm)', borderRadius: 'var(--radius-md)', flex: 1, minWidth: 220 }}>
              <span style={{ marginRight: 8 }}>🔍</span>
              <input
                type="text"
                placeholder="Tìm theo Mã BH, IMEI, Tên máy, Tên khách hoặc SĐT..."
                value={tuKhoaYeuCau}
                onChange={e => setTuKhoaYeuCau(e.target.value)}
                style={{ border: 'none', background: 'transparent', outline: 'none', width: '100%', padding: '10px 0' }}
              />
            </div>
            <select className="form-input" style={{ width: 200 }} value={locTrangThai} onChange={(e) => setLocTrangThai(e.target.value)}>
              <option value="">Tất cả trạng thái</option>
              {Object.entries(TRANG_THAI).map(([v, t]) => <option key={v} value={v}>{t.ten}</option>)}
            </select>
          </div>

          {dangTai ? (
            <p style={{ color: 'var(--color-text-muted)' }}>Đang tải dữ liệu...</p>
          ) : locYeuCau.length === 0 ? (
            <div className="card" style={{ padding: 'var(--spacing-xl)', textAlign: 'center', color: 'var(--color-text-muted)' }}>
              Không tìm thấy phiếu bảo hành nào.
            </div>
          ) : (
            <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead>
                  <tr style={{ borderBottom: '2px solid var(--color-border)', textAlign: 'left', background: 'var(--color-bg-page)' }}>
                    <th style={th}>Mã BH</th>
                    <th style={th}>Khách hàng</th>
                    <th style={th}>Sản phẩm</th>
                    <th style={th}>Mô tả lỗi</th>
                    <th style={th}>Hạn BH</th>
                    <th style={th}>Trạng thái</th>
                    <th style={th}>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {locYeuCau.map((bh) => (
                    <tr key={bh.baoHanhID} style={{ borderBottom: '1px solid var(--color-border)' }}>
                      <td style={td}><strong>{bh.maBaoHanh}</strong></td>
                      <td style={td}>
                        <strong>{bh.hoTenKhach || 'Khách mua máy'}</strong>
                        <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>{bh.soDienThoaiKhach || 'N/A'}</div>
                      </td>
                      <td style={td}>{bh.tenModel}<div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>IMEI: {bh.imeiXacNhan}</div></td>
                      <td style={{ ...td, maxWidth: 200 }}>{bh.moTaLoi?.slice(0, 60)}{bh.moTaLoi?.length > 60 ? '...' : ''}</td>
                      <td style={td}>
                        {bh.trongThoiHan
                          ? <span style={{ color: 'var(--color-success)', fontSize: 'var(--font-size-sm)', fontWeight: 600 }}>Còn hạn</span>
                          : <span style={{ color: 'var(--color-danger)', fontSize: 'var(--font-size-sm)' }}>Hết hạn</span>}
                      </td>
                      <td style={td}><span className={`badge ${TRANG_THAI[bh.trangThai]?.mau}`}>{TRANG_THAI[bh.trangThai]?.ten}</span></td>
                      <td style={td}><button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-sm)' }} onClick={() => setChiTiet(bh)}>Chi tiết & Duyệt</button></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {/* ===== TAB 2: MÁY ĐÃ BÁN & HẠN BẢO HÀNH ===== */}
      {activeTab === 'mayDaBan' && (
        <div>
          <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-md)' }}>
            <div style={{ display: 'flex', alignItems: 'center', background: 'var(--color-bg-secondary)', padding: '0 var(--spacing-sm)', borderRadius: 'var(--radius-md)', flex: 1 }}>
              <span style={{ marginRight: 8 }}>🔍</span>
              <input
                type="text"
                placeholder="Tìm theo IMEI, Tên máy, Tên khách hoặc SĐT..."
                value={tuKhoaMay}
                onChange={e => setTuKhoaMay(e.target.value)}
                style={{ border: 'none', background: 'transparent', outline: 'none', width: '100%', padding: '10px 0' }}
              />
            </div>
          </div>

          {dangTaiMay ? (
            <p style={{ color: 'var(--color-text-muted)' }}>Đang tải danh sách thiết bị...</p>
          ) : locMayDaBan.length === 0 ? (
            <div className="card" style={{ padding: 'var(--spacing-xl)', textAlign: 'center', color: 'var(--color-text-muted)' }}>
              Không tìm thấy thiết bị nào đã bán.
            </div>
          ) : (
            <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 'var(--font-size-sm)' }}>
                <thead>
                  <tr style={{ borderBottom: '2px solid var(--color-border)', textAlign: 'left', background: 'var(--color-bg-page)' }}>
                    <th style={th}>Sản phẩm & IMEI</th>
                    <th style={th}>Khách hàng</th>
                    <th style={th}>Ngày mua</th>
                    <th style={th}>Hạn bảo hành</th>
                    <th style={th}>Tình trạng BH</th>
                    <th style={{ ...th, textAlign: 'right' }}>Hành động</th>
                  </tr>
                </thead>
                <tbody>
                  {locMayDaBan.map((m) => (
                    <tr key={m.itemID} style={{ borderBottom: '1px solid var(--color-border)' }}>
                      <td style={td}>
                        <strong>{m.tenModel}</strong>
                        <div style={{ fontSize: '12px', color: 'var(--color-text-muted)' }}>IMEI/Serial: <span style={{ fontFamily: 'monospace', fontWeight: 600 }}>{m.imeiSerial}</span></div>
                      </td>
                      <td style={td}>
                        <div><strong>{m.hoTenKhach}</strong></div>
                        <div style={{ fontSize: '12px', color: 'var(--color-text-muted)' }}>{m.soDienThoaiKhach}</div>
                      </td>
                      <td style={td}>{new Date(m.ngayGiaoMay).toLocaleDateString('vi-VN')} (Đơn #{m.donHangID})</td>
                      <td style={td}>
                        {new Date(m.ngayHetHanBaoHanh).toLocaleDateString('vi-VN')} ({m.thoiHanBaoHanhThang} tháng)
                      </td>
                      <td style={td}>
                        {m.biNgungBaoHanh ? (
                          <div>
                            <span className="badge badge-danger">🚫 ĐÃ HỦY BẢO HÀNH</span>
                            <div style={{ fontSize: '11px', color: 'var(--color-danger)', marginTop: 2, maxWidth: 180 }}>
                              Lý do: {m.lyDoNgungBaoHanh}
                            </div>
                          </div>
                        ) : m.conHanBaoHanh ? (
                          <span className="badge badge-success">✅ Còn hạn ({m.soNgayConLai} ngày)</span>
                        ) : (
                          <span className="badge badge-secondary">⏰ Đã hết hạn</span>
                        )}
                      </td>
                      <td style={{ ...td, textAlign: 'right' }}>
                        {!m.biNgungBaoHanh && (
                          <button
                            className="btn btn-outline"
                            style={{ fontSize: '12px', color: 'var(--color-danger)', borderColor: 'var(--color-danger)' }}
                            onClick={() => {
                              setPopupNgungBH(m);
                              setLyDoNgungBH('Tự ý vặn ốc, tháo tem niêm phong bảo hành của shop.');
                            }}
                          >
                            🚫 Hủy / Ngừng BH
                          </button>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {/* ===== POPUP CHI TIẾT VÀ XỬ LÝ PHIẾU BẢO HÀNH ===== */}
      {chiTiet && <ChiTietPhieu bh={chiTiet} onClose={() => setChiTiet(null)} onDone={() => { setChiTiet(null); taiYeuCau(); }} />}

      {/* ===== POPUP HỦY/NGỪNG BẢO HÀNH DO VI PHẠM (TEM/ỐC/RƠI NƯỚC) ===== */}
      {popupNgungBH && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }}>
          <div className="card" style={{ maxWidth: 480, width: '100%', padding: 'var(--spacing-xl)' }}>
            <h2 style={{ fontSize: '1.2rem', color: 'var(--color-danger)', marginBottom: '8px' }}>
              🚫 Ngừng / Hủy Bảo Hành Thiết Bị
            </h2>
            <p style={{ fontSize: '0.9rem', color: 'var(--color-text-secondary)', marginBottom: '1rem' }}>
              Máy: <strong>{popupNgungBH.tenModel}</strong> (IMEI: {popupNgungBH.imeiSerial})
            </p>

            <form onSubmit={xuLyNgungBaoHanh}>
              <div className="form-group" style={{ marginBottom: '1rem' }}>
                <label style={{ fontWeight: 600, fontSize: '0.9rem', display: 'block', marginBottom: 4 }}>
                  Lý do hủy bảo hành (Khách sẽ thấy khi tra cứu):
                </label>
                <textarea
                  required
                  rows="3"
                  className="form-input"
                  style={{ width: '100%' }}
                  value={lyDoNgungBH}
                  onChange={e => setLyDoNgungBH(e.target.value)}
                  placeholder="Ví dụ: Tự ý mở máy vặn ốc, rách tem bảo hành, máy bị vào nước/rơi móp..."
                />
              </div>

              <div style={{ display: 'flex', gap: '8px', justifyContent: 'flex-end' }}>
                <button type="button" className="btn btn-ghost" onClick={() => setPopupNgungBH(null)} disabled={dangXuLyNgung}>
                  Hủy bỏ
                </button>
                <button type="submit" className="btn btn-primary" style={{ background: 'var(--color-danger)', borderColor: 'var(--color-danger)' }} disabled={dangXuLyNgung}>
                  {dangXuLyNgung ? 'Đang xử lý...' : 'Xác nhận Hủy BH'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}

// ===== Component Popup Chi Tiết Yêu Cầu =====
function ChiTietPhieu({ bh, onClose, onDone }) {
  const [trangThaiMoi, setTrangThaiMoi] = useState('');
  const [ghiChuNoiBo, setGhiChuNoiBo] = useState(bh.ghiChuNoiBo || '');
  const [linhKienThay, setLinhKienThay] = useState(bh.linhKienThay || '');
  const [lyDoTuChoi, setLyDoTuChoi] = useState('');
  const [chiPhi, setChiPhi] = useState('');
  const [dangLuu, setDangLuu] = useState(false);

  const dichHopLe = CHUYEN_HOP_LE[bh.trangThai] || [];

  const luu = async () => {
    setDangLuu(true);
    try {
      const body = {};
      if (trangThaiMoi) body.trangThai = Number(trangThaiMoi);
      if (ghiChuNoiBo !== bh.ghiChuNoiBo) body.ghiChuNoiBo = ghiChuNoiBo;
      if (linhKienThay !== bh.linhKienThay) body.linhKienThay = linhKienThay;
      if (chiPhi) body.chiPhiLinhKien = Number(chiPhi);
      if (Number(trangThaiMoi) === 6) {
        if (!lyDoTuChoi.trim()) { toast.error('Từ chối phải nhập lý do (VD: Tự vặn ốc/tháo tem).'); setDangLuu(false); return; }
        body.lyDoTuChoi = lyDoTuChoi.trim();
      }
      await api.put(`/api/bao-hanh/${bh.baoHanhID}`, body);
      toast.success('Đã cập nhật phiếu bảo hành.');
      onDone();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Cập nhật thất bại.');
    } finally {
      setDangLuu(false);
    }
  };

  return (
    <div style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }} onClick={onClose}>
      <div className="card" style={{ maxWidth: 520, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h2 style={{ marginBottom: 4 }}>Mã Phiếu #{bh.maBaoHanh}</h2>
        <p style={{ color: 'var(--color-text-secondary)', marginBottom: 'var(--spacing-md)' }}>{bh.tenModel} — IMEI: {bh.imeiXacNhan}</p>

        <div style={{ background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', padding: 'var(--spacing-md)', marginBottom: 'var(--spacing-md)' }}>
          <div style={{ fontSize: 'var(--font-size-sm)', marginBottom: 6 }}>
            <strong>👤 Khách hàng:</strong> <span style={{ fontWeight: 600 }}>{bh.hoTenKhach || 'Khách mua máy'}</span> — <strong>SĐT:</strong> <span style={{ color: 'var(--color-primary-600)', fontWeight: 600 }}>{bh.soDienThoaiKhach || 'N/A'}</span>
          </div>
          <div style={{ fontSize: 'var(--font-size-sm)', marginBottom: 4 }}><strong>Mô tả lỗi:</strong> {bh.moTaLoi}</div>
          <div style={{ fontSize: 'var(--font-size-sm)', marginBottom: 4 }}><strong>Hình thức gửi:</strong> {bh.hinhThucGui === 'GuiShip' ? 'Gửi ship bưu điện' : bh.hinhThucGui === 'DenShop' ? 'Tự mang tới shop' : '—'}</div>
          <div style={{ fontSize: 'var(--font-size-sm)' }}><strong>Bảo hành:</strong> {bh.trongThoiHan ? 'Còn hạn (miễn phí)' : 'Hết hạn (có thể tính phí)'} · Đã BH {bh.soLanDaBaoHanh} lần</div>
        </div>

        <div style={{ marginBottom: 'var(--spacing-md)' }}>
          <span style={{ fontSize: 'var(--font-size-sm)' }}>Trạng thái hiện tại: </span>
          <span className={`badge ${TRANG_THAI[bh.trangThai]?.mau}`}>{TRANG_THAI[bh.trangThai]?.ten}</span>
        </div>

        {dichHopLe.length > 0 ? (
          <>
            <label className="form-label">Chuyển trạng thái xử lý</label>
            <select className="form-input" style={{ width: '100%', marginBottom: 'var(--spacing-md)' }} value={trangThaiMoi} onChange={(e) => setTrangThaiMoi(e.target.value)}>
              <option value="">-- Giữ nguyên --</option>
              {dichHopLe.map((v) => <option key={v} value={v}>{TRANG_THAI[v].ten}</option>)}
            </select>
          </>
        ) : (
          <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-md)' }}>
            Phiếu đã ở trạng thái cuối, không thể chuyển tiếp.
          </p>
        )}

        {Number(trangThaiMoi) === 6 && (
          <>
            <label className="form-label">Lý do từ chối bảo hành (Khách sẽ thấy)</label>
            <textarea className="form-input" rows={2} value={lyDoTuChoi} onChange={(e) => setLyDoTuChoi(e.target.value)} placeholder="VD: Máy bị tháo tem, tự ý vặn ốc, chập cháy do rơi nước..." style={{ width: '100%', marginBottom: 'var(--spacing-md)' }} />
          </>
        )}

        <label className="form-label">Ghi chú kỹ thuật nội bộ (Không hiện cho khách)</label>
        <textarea className="form-input" rows={2} value={ghiChuNoiBo} onChange={(e) => setGhiChuNoiBo(e.target.value)} style={{ width: '100%', marginBottom: 'var(--spacing-md)' }} />

        <label className="form-label">Linh kiện thay thế</label>
        <input className="form-input" value={linhKienThay} onChange={(e) => setLinhKienThay(e.target.value)} placeholder="VD: Thay Màn LCD, Thay Cụm sạc" style={{ width: '100%', marginBottom: 'var(--spacing-md)' }} />

        <label className="form-label">Chi phí linh kiện (Giá vốn nội bộ)</label>
        <input className="form-input" type="number" value={chiPhi} onChange={(e) => setChiPhi(e.target.value)} placeholder="0" style={{ width: '100%', marginBottom: 'var(--spacing-lg)' }} />

        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onClose} disabled={dangLuu}>Đóng</button>
          <button className="btn btn-primary" style={{ flex: 2 }} onClick={luu} disabled={dangLuu}>{dangLuu ? 'Đang lưu...' : 'Lưu cập nhật'}</button>
        </div>
      </div>
    </div>
  );
}

const th = { padding: 'var(--spacing-md)', fontSize: 'var(--font-size-sm)', fontWeight: 600, color: 'var(--color-text-secondary)' };
const td = { padding: 'var(--spacing-md)', fontSize: 'var(--font-size-sm)' };
