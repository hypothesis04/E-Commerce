import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';
import { formatGia } from '../../components/ProductCard';

// Quản lý sản phẩm: xem kho, duyệt bán, đổi trạng thái (Đang bán↔Lỗi kho),
// ẩn/hiện (ngừng bán), xóa mềm/khôi phục.

// ===== Trang Sản phẩm: 2 tab — Dòng máy (model) và Kho (máy cụ thể) =====
export default function AdminSanPham() {
  const [tab, setTab] = useState('kho');
  return (
    <div>
      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-lg)', borderBottom: '2px solid var(--color-border)' }}>
        <button onClick={() => setTab('dong-may')} style={tabBtn(tab === 'dong-may')}>Dòng máy</button>
        <button onClick={() => setTab('kho')} style={tabBtn(tab === 'kho')}>Thiết bị</button>
      </div>
      {tab === 'kho' ? <TabKho /> : <TabDongMay />}
    </div>
  );
}

function tabBtn(active) {
  return {
    padding: '10px 20px', border: 'none', background: 'none', cursor: 'pointer',
    fontSize: 'var(--font-size-md)', fontWeight: 600,
    color: active ? 'var(--color-primary-600)' : 'var(--color-text-muted)',
    borderBottom: active ? '2px solid var(--color-primary-600)' : '2px solid transparent',
    marginBottom: -2,
  };
}

const TRANG_THAI_SP = {
  1: { ten: 'Chờ kiểm tra', mau: 'badge-warning' },
  2: { ten: 'Đang bán', mau: 'badge-success' },
  3: { ten: 'Đặt cọc giữ', mau: 'badge-info' },
  4: { ten: 'Đã bán', mau: 'badge-secondary' },
  5: { ten: 'Đang bảo hành', mau: 'badge-warning' },
  6: { ten: 'Lỗi kho', mau: 'badge-danger' },
  7: { ten: 'Ký gửi', mau: 'badge-info' },
  8: { ten: 'Giữ thanh toán', mau: 'badge-warning' },
};

const TINH_TRANG_MAP = {
  1: { label: 'Như mới (Like New 99%)', class: 'badge-success' },
  2: { label: 'Trầy xước nhẹ (97 - 98%)', class: 'badge-info' },
  3: { label: 'Cũ theo thời gian (90 - 95%)', class: 'badge-warning' },
  4: { label: 'Lỗi / Cần sửa chữa', class: 'badge-danger' },
};

const overlay = { position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 };
const th = { padding: '12px 14px', fontWeight: 600, color: 'var(--color-text-secondary)', whiteSpace: 'nowrap' };
const td = { padding: '10px 14px', whiteSpace: 'nowrap' };
const btnNho = { fontSize: 'var(--font-size-xs)', padding: '4px 10px' };

function TabKho() {
  const [list, setList] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [spDuyet, setSpDuyet] = useState(null);
  const [xemThungRac, setXemThungRac] = useState(false); // xem hàng đã xóa mềm
  const [moNhapKho, setMoNhapKho] = useState(false);     // modal nhập máy mới
  const [spAnh, setSpAnh] = useState(null);              // modal quản lý ảnh của 1 máy
  const [spSua, setSpSua] = useState(null);             // modal sửa sản phẩm
  const [spChiTiet, setSpChiTiet] = useState(null);     // modal xem chi tiết sản phẩm

  const [tuKhoa, setTuKhoa] = useState('');
  const [locDanhMuc, setLocDanhMuc] = useState('');
  const [locTrangThai, setLocTrangThai] = useState('');
  const [danhMucs, setDanhMucs] = useState([]);
  
  const [spThongTinBan, setSpThongTinBan] = useState(null); // xem thông tin bán
  const [spBanOffline, setSpBanOffline] = useState(null); // bán offline
  
  // State phân trang
  const [trang, setTrang] = useState(1);
  const [tongSoTrang, setTongSoTrang] = useState(1);
  const kichThuocTrang = 20;

  useEffect(() => {
    api.get('/api/danh-muc').then(res => setDanhMucs(res.data || [])).catch(() => {});
  }, []);

  // Gọi tai() khi đổi trang, đổi bộ lọc, bật/tắt thùng rác
  useEffect(() => { tai(); }, [xemThungRac, locDanhMuc, trang]);

  const tai = async () => {
    setDangTai(true);
    try {
      const params = { trang, kichThuoc: kichThuocTrang, xemDaXoa: xemThungRac };
      if (tuKhoa) params.tuKhoa = tuKhoa;
      if (locDanhMuc) params.danhMucID = locDanhMuc;
      if (locTrangThai) params.trangThai = locTrangThai;

      const res = await api.get('/api/san-pham', { params });
      setList(res.data.danhSach || res.data || []);
      
      // Tính toán tổng số trang dựa trên tongSo trả về
      const tongSo = res.data.tongSo || 0;
      setTongSoTrang(Math.ceil(tongSo / kichThuocTrang) || 1);
    } catch (err) {
      toast.error('Không tải được sản phẩm.');
    } finally {
      setDangTai(false);
    }
  };

  // Xử lý sự kiện khi bấm nút "Tìm kiếm" (để không gọi API liên tục mỗi khi gõ phím)
  const handleTimKiem = (e) => {
    e.preventDefault(); // Ngăn chặn form submit gây tải lại toàn trang
    setTrang(1); // Khi tìm kiếm mới thì reset về trang 1
    tai();
  };

  const doiTrangThai = async (item, moi) => {
    try {
      await api.put(`/api/san-pham/${item.itemID}/trang-thai`, { trangThaiMoi: Number(moi) });
      toast.success('Đã đổi trạng thái.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Đổi thất bại.');
    }
  };

  const anHien = async (item) => {
    try {
      const res = await api.put(`/api/san-pham/${item.itemID}/an`, { biAn: !item.biAn });
      toast.success(item.biAn ? 'Đã hiện lại (khách thấy được).' : 'Đã ẩn (chỉ admin thấy).');
      // Cập nhật ngay dòng đó trong bảng từ kết quả API trả về — không chờ tải lại toàn danh sách,
      // để nút "Ẩn"/"Hiện" và cột hiển thị đổi tức thì.
      const spMoi = res.data;
      setList((cu) => cu.map((x) => (x.itemID === item.itemID ? { ...x, biAn: spMoi.biAn ?? !item.biAn } : x)));
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    }
  };

  const xoaMem = async (item) => {
    if (!confirm(`Xóa (mềm) máy "${item.tenModel}"? Có thể khôi phục sau.`)) return;
    try {
      await api.delete(`/api/san-pham/${item.itemID}`);
      toast.success('Đã xóa (mềm).');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Xóa thất bại.');
    }
  };

  const khoiPhuc = async (item) => {
    try {
      await api.post(`/api/san-pham/${item.itemID}/khoi-phuc`);
      toast.success('Đã khôi phục.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Khôi phục thất bại.');
    }
  };

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-md)', flexWrap: 'wrap', gap: 8 }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700 }}>Quản lý thiết bị</h1>
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginLeft: 'auto' }}>
          <button className="btn btn-primary" onClick={() => setMoNhapKho(true)}>➕ Nhập máy mới</button>
        <button
          className={xemThungRac ? 'btn btn-primary' : 'btn btn-ghost'}
          onClick={() => setXemThungRac((v) => !v)}
        >
          {xemThungRac ? '← Về danh sách' : '🗑 Thùng rác (đã xóa)'}
        </button>
        </div>
      </div>

      <div className="card" style={{ padding: 'var(--spacing-md)', marginBottom: 'var(--spacing-lg)' }}>
        <form onSubmit={handleTimKiem} style={{ display: 'flex', gap: 'var(--spacing-sm)', flexWrap: 'wrap' }}>
          <input
            className="form-input"
            style={{ flex: '1 1 200px' }}
            placeholder="Tìm theo tên máy, IMEI, mô tả..."
            value={tuKhoa}
            onChange={e => setTuKhoa(e.target.value)}
          />
          <select
            className="form-input"
            style={{ flex: '0 0 200px' }}
            value={locDanhMuc}
            onChange={e => setLocDanhMuc(e.target.value)}
          >
            <option value="">Tất cả danh mục</option>
            {danhMucs.map(dm => <option key={dm.danhMucID} value={dm.danhMucID}>{dm.tenDanhMuc}</option>)}
          </select>
          <select
            className="form-input"
            style={{ flex: '0 0 160px' }}
            value={locTrangThai}
            onChange={e => setLocTrangThai(e.target.value)}
          >
            <option value="">Tất cả trạng thái</option>
            <option value={2}>Đang bán</option>
            <option value={3}>Đặt cọc giữ</option>
            <option value={7}>Ký gửi</option>
            <option value={4}>Đã bán</option>
            <option value={1}>Chờ kiểm tra</option>
            <option value={6}>Lỗi kho</option>
          </select>
          <button type="submit" className="btn btn-primary" style={{ padding: '0 1.5rem' }}>Tìm kiếm</button>
        </form>
      </div>

      {dangTai ? (
        <div className="skeleton" style={{ height: 300, borderRadius: 'var(--radius-lg)' }} />
      ) : (
        <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 'var(--font-size-sm)' }}>
              <thead>
                <tr style={{ background: 'var(--color-bg-page)', textAlign: 'left' }}>
                  <th style={th}>ID</th><th style={th}>Model</th><th style={th}>IMEI</th>
                  <th style={th}>Giá bán</th><th style={th}>Trạng thái</th><th style={th}>Hiển thị</th>
                  <th style={th}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {list.length === 0 && (
                  <tr><td colSpan={7} style={{ padding: 'var(--spacing-lg)', textAlign: 'center', color: 'var(--color-text-muted)' }}>
                    {xemThungRac ? 'Thùng rác trống.' : 'Chưa có sản phẩm.'}
                  </td></tr>
                )}
                {list.map((sp) => {
                  const tt = TRANG_THAI_SP[sp.trangThai] || { ten: `TT ${sp.trangThai}`, mau: 'badge-secondary' };
                  return (
                    <tr key={sp.itemID} style={{ borderTop: '1px solid var(--color-border)', opacity: sp.daXoa ? 0.6 : 1 }}>
                      <td style={td}>{sp.itemID}</td>
                      <td style={td}>{sp.tenModel}</td>
                      <td style={td}>{sp.imeiSerial}</td>
                      <td style={td}>
                        {sp.giaFlashSale ? (
                          <div>
                            <span style={{ color: '#dc2626', fontWeight: 600 }}>{formatGia(sp.giaFlashSale)}</span>
                            <div style={{ fontSize: 11, textDecoration: 'line-through', color: '#94a3b8' }}>{formatGia(sp.giaBan)}</div>
                          </div>
                        ) : formatGia(sp.giaBan)}
                      </td>
                      <td style={td}>
                        {/* Đổi trạng thái tay chỉ khi đang bán hoặc lỗi kho */}
                        {(sp.trangThai === 2 || sp.trangThai === 6) ? (
                          <select className="form-input" style={{ padding: '4px 8px', fontSize: 'var(--font-size-xs)' }}
                            value={sp.trangThai} onChange={(e) => doiTrangThai(sp, e.target.value)}>
                            <option value={2}>Đang bán</option>
                            <option value={6}>Lỗi kho</option>
                          </select>
                        ) : (
                          <span className={`badge ${tt.mau}`}>{tt.ten}</span>
                        )}
                      </td>
                      <td style={td}>
                        {sp.trangThai !== 2 ? (
                          <span className="badge badge-secondary" title="Sản phẩm tự động bị ẩn khỏi trang chủ vì không ở trạng thái Đang bán">Ẩn tự động</span>
                        ) : sp.biAn
                          ? <span className="badge badge-warning">Đang ẩn (Thủ công)</span>
                          : <span className="badge badge-success">Hiển thị</span>}
                      </td>
                      <td style={td}>
                        <div style={{ display: 'flex', gap: 4, flexWrap: 'wrap' }}>
                          {sp.daXoa ? (
                            <button className="btn btn-ghost" style={{ ...btnNho, color: 'var(--color-success)' }}
                              onClick={() => khoiPhuc(sp)}>Khôi phục</button>
                          ) : (
                            <>
                              {(sp.trangThai === 1 || sp.trangThai === 7) && (
                                <button className="btn btn-primary" style={btnNho} onClick={() => setSpDuyet(sp)}>
                                  {sp.trangThai === 7 ? 'Duyệt ký gửi' : 'Duyệt bán'}
                                </button>
                              )}
                              {sp.trangThai === 2 && (
                                <button className="btn btn-primary" style={{ ...btnNho, background: '#10b981', color: 'white' }} onClick={() => setSpBanOffline(sp)}>Bán Offline</button>
                              )}
                              {sp.trangThai === 4 && (
                                <button className="btn btn-ghost" style={{ ...btnNho, border: '1px solid var(--color-border)' }} onClick={() => setSpThongTinBan(sp)}>ℹ️ Thông tin bán</button>
                              )}
                              <button className="btn btn-ghost" style={{ ...btnNho, border: '1px solid #3b82f6', color: '#2563eb' }} onClick={() => setSpChiTiet(sp)}>🔍 Chi tiết</button>
                              <button className="btn btn-ghost" style={btnNho} onClick={() => setSpSua(sp)}>✏️ Sửa</button>
                              <button className="btn btn-ghost" style={btnNho} onClick={() => setSpAnh(sp)}>🖼 Ảnh</button>
                              <button className="btn btn-ghost" style={{...btnNho, opacity: sp.trangThai !== 2 ? 0.5 : 1}} onClick={() => anHien(sp)} disabled={sp.trangThai !== 2} title={sp.trangThai !== 2 ? 'Chỉ có thể đổi trạng thái hiển thị của sản phẩm Đang bán' : ''}>
                                {sp.biAn ? 'Hiện' : 'Ẩn'}
                              </button>
                              <button className="btn btn-ghost" style={{ ...btnNho, color: 'var(--color-danger)' }}
                                onClick={() => xoaMem(sp)}>Xóa</button>
                            </>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
          
          {/* Controls phân trang */}
          {tongSoTrang > 1 && (
            <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', gap: 'var(--spacing-md)', padding: 'var(--spacing-md)', borderTop: '1px solid var(--color-border)' }}>
              <button 
                className="btn btn-outline" 
                onClick={() => setTrang(t => Math.max(1, t - 1))} 
                disabled={trang === 1}
              >
                &laquo; Trước
              </button>
              <span style={{ fontSize: 'var(--font-size-sm)', fontWeight: 500 }}>
                Trang {trang} / {tongSoTrang}
              </span>
              <button 
                className="btn btn-outline" 
                onClick={() => setTrang(t => Math.min(tongSoTrang, t + 1))} 
                disabled={trang === tongSoTrang}
              >
                Sau &raquo;
              </button>
            </div>
          )}
        </div>
      )}

      {spDuyet && <FormDuyet sp={spDuyet} onXong={() => { setSpDuyet(null); tai(); }} onHuy={() => setSpDuyet(null)} />}
      {moNhapKho && <FormNhapKho onXong={() => { setMoNhapKho(false); tai(); }} onHuy={() => setMoNhapKho(false)} />}
      {spAnh && <FormAnh sp={spAnh} onXong={() => { setSpAnh(null); tai(); }} onHuy={() => setSpAnh(null)} />}
      {spSua && <FormSua sp={spSua} onXong={() => { setSpSua(null); tai(); }} onHuy={() => setSpSua(null)} />}
      {spBanOffline && <FormBanOffline sp={spBanOffline} onXong={() => { setSpBanOffline(null); tai(); }} onHuy={() => setSpBanOffline(null)} />}
      {spThongTinBan && <FormThongTinBan sp={spThongTinBan} onHuy={() => setSpThongTinBan(null)} />}
      {spChiTiet && <FormChiTiet sp={spChiTiet} onHuy={() => setSpChiTiet(null)} onMoSua={(s) => setSpSua(s)} onMoAnh={(s) => setSpAnh(s)} />}
    </div>
  );
}

function FormBanOffline({ sp, onXong, onHuy }) {
  const [khachUserID, setKhachUserID] = useState('');
  const [tenKhach, setTenKhach] = useState('');
  const [sdtKhach, setSdtKhach] = useState('');
  const [phuongThucTT, setPhuongThucTT] = useState(6); // 6=TienMat
  const [ghiChu, setGhiChu] = useState('');
  const [dangXuLy, setDangXuLy] = useState(false);

  const thanhToan = async () => {
    setDangXuLy(true);
    try {
      await api.post('/api/don-hang/tai-quay', {
        khachUserID: khachUserID ? parseInt(khachUserID, 10) : null,
        tenKhach: tenKhach.trim() || null,
        sdtKhach: sdtKhach.trim() || null,
        imeiSerials: [sp.imeiSerial],
        phuongThucThanhToan: phuongThucTT,
        ghiChu: ghiChu || null
      });
      toast.success('Bán offline thành công!');
      onXong();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lỗi thanh toán.');
    } finally {
      setDangXuLy(false);
    }
  };

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 450, width: '100%', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h3 style={{ marginBottom: 'var(--spacing-md)' }}>Bán Offline: {sp.tenModel}</h3>
        <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-md)' }}>IMEI: {sp.imeiSerial}</p>
        
        <div style={{ marginBottom: 15 }}>
          <label className="form-label">ID Khách hàng (nếu đã có tài khoản)</label>
          <input type="text" className="form-input" style={{ width: '100%' }} placeholder="Nhập ID, hoặc để trống nếu khách mới" value={khachUserID} onChange={e => setKhachUserID(e.target.value)} />
        </div>
        {!khachUserID && (
          <div style={{ display: 'flex', gap: '10px', marginBottom: 15 }}>
            <div style={{ flex: 1 }}>
              <label className="form-label">Tên khách</label>
              <input type="text" className="form-input" style={{ width: '100%' }} placeholder="Tên để bảo hành" value={tenKhach} onChange={e => setTenKhach(e.target.value)} />
            </div>
            <div style={{ flex: 1 }}>
              <label className="form-label">Số điện thoại</label>
              <input type="text" className="form-input" style={{ width: '100%' }} placeholder="SĐT liên hệ" value={sdtKhach} onChange={e => setSdtKhach(e.target.value)} />
            </div>
          </div>
        )}
        <div style={{ marginBottom: 15 }}>
          <label className="form-label">Phương thức</label>
          <select className="form-input" style={{ width: '100%' }} value={phuongThucTT} onChange={e => setPhuongThucTT(Number(e.target.value))}>
            <option value={6}>💵 Tiền mặt</option>
            <option value={7}>💳 Chuyển khoản</option>
          </select>
        </div>
        <div style={{ marginBottom: 20 }}>
          <label className="form-label">Ghi chú</label>
          <textarea className="form-input" style={{ width: '100%', resize: 'vertical' }} rows={2} value={ghiChu} onChange={e => setGhiChu(e.target.value)} />
        </div>
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onHuy}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 1 }} onClick={thanhToan} disabled={dangXuLy}>
            {dangXuLy ? 'Đang xử lý...' : 'Thu tiền & Giao máy'}
          </button>
        </div>
      </div>
    </div>
  );
}

function FormThongTinBan({ sp, onHuy }) {
  const [thongTin, setThongTin] = useState(null);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => {
    api.get(`/api/san-pham/${sp.itemID}/thong-tin-ban`)
      .then(res => setThongTin(res.data))
      .catch(() => toast.error('Lỗi khi lấy thông tin bán hàng'))
      .finally(() => setDangTai(false));
  }, [sp.itemID]);

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 450, width: '100%', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h3 style={{ marginBottom: 'var(--spacing-md)' }}>Thông tin bán hàng</h3>
        <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-md)' }}>
          {sp.tenModel} - IMEI: {sp.imeiSerial}
        </p>

        {dangTai ? (
          <p>Đang tải dữ liệu...</p>
        ) : thongTin ? (
          <div>
            <div style={{ marginBottom: 12 }}>
              <strong>Khách mua: </strong> <span>{thongTin.khachHang}</span>
            </div>
            <div style={{ marginBottom: 12 }}>
              <strong>Giá chốt bán: </strong> <span style={{ color: 'var(--color-danger)', fontWeight: 600 }}>{formatGia(thongTin.giaBanThucTe)}</span>
            </div>
            <div style={{ marginBottom: 12 }}>
              <strong>Ngày giao hàng: </strong> <span>{thongTin.ngayBan ? new Date(thongTin.ngayBan).toLocaleString('vi-VN') : '---'}</span>
            </div>
            <div style={{ marginBottom: 12 }}>
              <strong>Hạn bảo hành ({thongTin.soThangBaoHanh} tháng): </strong> 
              <span>{thongTin.hanBaoHanh ? new Date(thongTin.hanBaoHanh).toLocaleDateString('vi-VN') : '---'}</span>
              <span className={`badge ${thongTin.conHanBaoHanh ? 'badge-success' : 'badge-danger'}`} style={{ marginLeft: 8 }}>
                {thongTin.conHanBaoHanh ? 'Còn hạn' : 'Hết hạn'}
              </span>
            </div>
            {thongTin.maDonHang && (
              <div style={{ marginBottom: 12 }}>
                <strong>Mã đơn hàng: </strong> <span>#{thongTin.maDonHang}</span>
              </div>
            )}
          </div>
        ) : (
          <p>Không có dữ liệu bán hàng hợp lệ.</p>
        )}

        <button className="btn btn-outline" style={{ width: '100%', marginTop: 'var(--spacing-md)' }} onClick={onHuy}>Đóng</button>
      </div>
    </div>
  );
}

function FormDuyet({ sp, onXong, onHuy }) {
  const [daKiemTraiCloud, setDaKiemTra] = useState(false);
  const [tinhTrang, setTinhTrang] = useState(2);
  const [pin, setPin] = useState(90);
  const [dangGui, setDangGui] = useState(false);

  const duyet = async () => {
    if (!daKiemTraiCloud) { toast.error('Phải xác nhận đã kiểm tra iCloud/tài khoản trước khi bán.'); return; }
    setDangGui(true);
    try {
      await api.post(`/api/san-pham/${sp.itemID}/xac-nhan-kiem-tra`, {
        daKiemTraiCloud, tinhTrangNgoaiHinh: Number(tinhTrang), phanTramPin: Number(pin),
      });
      toast.success('Đã duyệt, sản phẩm được đăng bán.');
      onXong();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Duyệt thất bại.');
    } finally { setDangGui(false); }
  };

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 400, width: '100%', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h3 style={{ marginBottom: 'var(--spacing-md)' }}>Duyệt bán: {sp.tenModel}</h3>
        <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-md)' }}>IMEI: {sp.imeiSerial}</p>
        <label style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 'var(--spacing-md)' }}>
          <input type="checkbox" checked={daKiemTraiCloud} onChange={(e) => setDaKiemTra(e.target.checked)} />
          Đã kiểm tra iCloud/tài khoản đã đăng xuất sạch
        </label>
        <div className="form-group">
          <label className="form-label">Tình trạng ngoại hình</label>
          <select className="form-input" value={tinhTrang} onChange={(e) => setTinhTrang(e.target.value)}>
            <option value={1}>Like New 99%</option><option value={2}>Đẹp 97%</option>
            <option value={3}>Tốt 95%</option><option value={4}>Dùng tốt 90%</option><option value={5}>Cần sửa nhỏ</option>
          </select>
        </div>
        <div className="form-group">
          <label className="form-label">Phần trăm pin (%)</label>
          <input className="form-input" type="number" min={0} max={100} value={pin} onChange={(e) => setPin(e.target.value)} />
        </div>
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginTop: 'var(--spacing-md)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onHuy}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 1 }} onClick={duyet} disabled={dangGui}>
            {dangGui ? 'Đang duyệt...' : 'Duyệt bán'}
          </button>
        </div>
      </div>
    </div>
  );
}

// ===== Modal NHẬP MÁY MỚI vào kho =====
function FormNhapKho({ onXong, onHuy }) {
  const [models, setModels] = useState([]);
  const [form, setForm] = useState({
    modelID: '', imeiSerial: '', maSKU: '', moTaChiTiet: '',
    giaVon: '', giaBan: '', viTriKho: '', nguonIMEI: '',
  });
  const [dangLuu, setDangLuu] = useState(false);

  const [tuKhoaModel, setTuKhoaModel] = useState('');
  const [moDropdownModel, setMoDropdownModel] = useState(false);

  useEffect(() => {
    (async () => {
      try { const res = await api.get('/api/model-san-pham'); setModels(res.data || []); }
      catch { toast.error('Không tải được danh sách dòng máy.'); }
    })();
  }, []);

  // Lọc danh sách model theo từ khóa tìm kiếm
  const modelDaLoc = models.filter(m =>
    m.tenModel.toLowerCase().includes(tuKhoaModel.toLowerCase()) ||
    (m.hang && m.hang.toLowerCase().includes(tuKhoaModel.toLowerCase()))
  );

  // Tìm tên model đang chọn để hiển thị
  const modelDangChon = models.find(m => m.modelID.toString() === form.modelID.toString());

  const luu = async () => {
    if (!form.modelID) { toast.error('Chọn dòng máy.'); return; }
    if (!form.imeiSerial.trim()) { toast.error('Nhập IMEI/Serial.'); return; }
    if (!form.giaVon || !form.giaBan) { toast.error('Nhập giá vốn và giá bán.'); return; }
    setDangLuu(true);
    try {
      await api.post('/api/san-pham/nhap-kho', {
        modelID: Number(form.modelID),
        imeiSerial: form.imeiSerial.trim(),
        maSKU: form.maSKU.trim() || null,
        moTaChiTiet: form.moTaChiTiet.trim() || 'Máy đã qua sử dụng, kiểm tra kỹ.',
        giaVon: Number(form.giaVon),
        giaBan: Number(form.giaBan),
        viTriKho: form.viTriKho.trim() || null,
        nguonIMEI: form.nguonIMEI.trim() || null,
        thoiHanBaoHanhThang: form.thoiHanBaoHanhThang ? Number(form.thoiHanBaoHanhThang) : null,
      });
      toast.success('Đã nhập máy vào kho. Máy ở trạng thái "Chờ kiểm tra" — bấm "Duyệt bán" để đăng bán.');
      onXong();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Nhập kho thất bại.');
    } finally { setDangLuu(false); }
  };

  const oInput = (nhan, key, type = 'text', ph = '') => (
    <div style={{ marginBottom: 'var(--spacing-sm)' }}>
      <label className="form-label">{nhan}</label>
      <input className="form-input" type={type} value={form[key]} placeholder={ph}
        onChange={(e) => setForm({ ...form, [key]: e.target.value })} style={{ width: '100%' }} />
    </div>
  );

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 520, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h2 style={{ marginBottom: 'var(--spacing-md)' }}>Nhập máy mới vào kho</h2>

        <div style={{ marginBottom: 'var(--spacing-sm)', position: 'relative' }}>
          <label className="form-label">Dòng máy <span style={{ color: 'var(--color-danger)' }}>*</span></label>
          <div
            className="form-input"
            style={{ width: '100%', cursor: 'pointer', display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}
            onClick={() => setMoDropdownModel(!moDropdownModel)}
          >
            <span style={{ color: modelDangChon ? 'var(--color-text-primary)' : 'var(--color-text-muted)' }}>
              {modelDangChon ? modelDangChon.tenModel : '-- Chọn dòng máy --'}
            </span>
            <span style={{ fontSize: '12px' }}>{moDropdownModel ? '▲' : '▼'}</span>
          </div>
          {moDropdownModel && (
            <div style={{
              position: 'absolute', top: '100%', left: 0, right: 0, zIndex: 100,
              background: 'var(--color-bg-card)', border: '1px solid var(--color-border)',
              borderRadius: 'var(--radius-md)', boxShadow: 'var(--shadow-lg)', maxHeight: 250, overflow: 'hidden',
              display: 'flex', flexDirection: 'column'
            }}>
              <input
                autoFocus
                className="form-input"
                style={{ width: '100%', borderRadius: 0, borderBottom: '1px solid var(--color-border)', boxSizing: 'border-box' }}
                placeholder="🔍 Tìm dòng máy..."
                value={tuKhoaModel}
                onChange={e => setTuKhoaModel(e.target.value)}
                onClick={e => e.stopPropagation()}
              />
              <div style={{ overflowY: 'auto', maxHeight: 200 }}>
                {modelDaLoc.length === 0 ? (
                  <div style={{ padding: '12px', color: 'var(--color-text-muted)', textAlign: 'center', fontSize: 'var(--font-size-sm)' }}>Không tìm thấy dòng máy nào</div>
                ) : modelDaLoc.map(m => (
                  <div
                    key={m.modelID}
                    onClick={() => { setForm({ ...form, modelID: m.modelID.toString() }); setMoDropdownModel(false); setTuKhoaModel(''); }}
                    style={{
                      padding: '10px 12px', cursor: 'pointer', fontSize: 'var(--font-size-sm)',
                      background: form.modelID.toString() === m.modelID.toString() ? 'var(--color-primary-50)' : 'transparent',
                      borderBottom: '1px solid var(--color-border)'
                    }}
                    onMouseEnter={e => e.target.style.background = 'var(--color-primary-50)'}
                    onMouseLeave={e => e.target.style.background = form.modelID.toString() === m.modelID.toString() ? 'var(--color-primary-50)' : 'transparent'}
                  >
                    <strong>{m.tenModel}</strong>
                    <span style={{ color: 'var(--color-text-muted)', marginLeft: 8, fontSize: '12px' }}>({m.hang})</span>
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>

        {oInput('IMEI / Serial *', 'imeiSerial', 'text', 'VD: DEMO00000701')}
        {oInput('Mã SKU (tùy chọn)', 'maSKU')}
        {oInput('Giá vốn *', 'giaVon', 'number', 'Giá shop nhập vào')}
        {oInput('Giá bán *', 'giaBan', 'number', 'Giá bán ra cho khách')}
        {oInput('Thời hạn bảo hành máy này (tháng - tùy chọn)', 'thoiHanBaoHanhThang', 'number', 'VD: 3, 6, 12 (để trống sẽ lấy theo dòng máy)')}
        {oInput('Vị trí kho (tùy chọn)', 'viTriKho', 'text', 'VD: Kệ A1')}
        {oInput('Nguồn IMEI (tùy chọn)', 'nguonIMEI')}
        <div style={{ marginBottom: 'var(--spacing-md)' }}>
          <label className="form-label">Mô tả chi tiết</label>
          <textarea className="form-input" rows={3} value={form.moTaChiTiet}
            onChange={(e) => setForm({ ...form, moTaChiTiet: e.target.value })}
            placeholder="Tình trạng máy, phụ kiện kèm theo..." style={{ width: '100%', resize: 'vertical' }} />
        </div>

        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onHuy} disabled={dangLuu}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 2 }} onClick={luu} disabled={dangLuu}>{dangLuu ? 'Đang lưu...' : 'Nhập kho'}</button>
        </div>
      </div>
    </div>
  );
}

// ===== Modal QUẢN LÝ ẢNH của 1 máy: upload file -> gán ảnh, xóa ảnh, đặt ảnh chính =====
function FormAnh({ sp, onXong, onHuy }) {
  const [danhSachAnh, setDanhSachAnh] = useState(sp.danhSachAnh || []);
  const [dangUp, setDangUp] = useState(false);
  const [dangXuLy, setDangXuLy] = useState(false);

  const taiLaiDanhSach = async () => {
    try {
      const res = await api.get(`/api/san-pham/${sp.itemID}`);
      if (res.data && res.data.danhSachAnh) {
        setDanhSachAnh(res.data.danhSachAnh);
      }
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    taiLaiDanhSach();
  }, [sp.itemID]);

  const chonFile = async (e) => {
    const file = e.target.files?.[0];
    if (!file) return;
    setDangUp(true);
    try {
      const fd = new FormData();
      fd.append('file', file);
      const resUp = await api.post('/api/upload/anh?thuMuc=san-pham', fd, { headers: { 'Content-Type': 'multipart/form-data' } });
      const url = resUp.data.url;

      const laChinh = danhSachAnh.length === 0;
      await api.post(`/api/san-pham/${sp.itemID}/anh`, { urlHinhAnh: url, loaiAnh: 1, laChinh });
      toast.success('Đã thêm ảnh.');
      await taiLaiDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Upload ảnh thất bại.');
    } finally {
      setDangUp(false);
      e.target.value = '';
    }
  };

  const xoaAnh = async (hinhAnhID) => {
    if (!hinhAnhID) return;
    if (!window.confirm('Bạn có chắc chắn muốn xóa ảnh này?')) return;
    setDangXuLy(true);
    try {
      await api.delete(`/api/san-pham/anh/${hinhAnhID}`);
      toast.success('Đã xóa ảnh.');
      await taiLaiDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Xóa ảnh thất bại.');
    } finally {
      setDangXuLy(false);
    }
  };

  const datAnhChinh = async (hinhAnhID) => {
    if (!hinhAnhID) return;
    setDangXuLy(true);
    try {
      await api.put(`/api/san-pham/anh/${hinhAnhID}/chinh`);
      toast.success('Đã đặt làm ảnh chính.');
      await taiLaiDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    } finally {
      setDangXuLy(false);
    }
  };

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 620, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h2 style={{ marginBottom: 4 }}>Ảnh sản phẩm</h2>
        <p style={{ color: 'var(--color-text-secondary)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>
          {sp.tenModel} — IMEI: {sp.imeiSerial}
        </p>

        {/* Danh sách ảnh */}
        {danhSachAnh.length > 0 ? (
          <div style={{ display: 'flex', gap: 'var(--spacing-md)', flexWrap: 'wrap', marginBottom: 'var(--spacing-lg)' }}>
            {danhSachAnh.map((a, i) => (
              <div key={i} style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 6, padding: 6, border: a.laChinh ? '2px solid var(--color-primary-500)' : '1px solid var(--color-border)', borderRadius: 'var(--radius-md)', background: '#fff', width: 120 }}>
                <div style={{ position: 'relative', width: 108, height: 108 }}>
                  <img src={a.urlHinhAnh} alt="" style={{ width: '100%', height: '100%', objectFit: 'cover', borderRadius: 'var(--radius-sm)' }} />
                  {a.laChinh && (
                    <span className="badge badge-primary" style={{ position: 'absolute', top: 4, left: 4, fontSize: 10 }}>
                      ⭐ Ảnh chính
                    </span>
                  )}
                </div>
                <div style={{ display: 'flex', gap: 4, width: '100%', flexWrap: 'wrap' }}>
                  {!a.laChinh && (
                    <button className="btn btn-outline" style={{ fontSize: 10, padding: '2px 4px', flex: 1, whiteSpace: 'nowrap' }} onClick={() => datAnhChinh(a.hinhAnhID)} disabled={dangXuLy}>
                      ⭐ Làm chính
                    </button>
                  )}
                  <button className="btn btn-danger" style={{ fontSize: 10, padding: '2px 4px', flex: a.laChinh ? 1 : 0, whiteSpace: 'nowrap' }} onClick={() => xoaAnh(a.hinhAnhID)} disabled={dangXuLy} title="Xóa ảnh">
                    🗑️ Xóa
                  </button>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <p style={{ color: 'var(--color-text-muted)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>Chưa có ảnh nào.</p>
        )}

        {/* Nút upload */}
        <label className="btn btn-primary" style={{ display: 'inline-block', cursor: 'pointer', marginBottom: 'var(--spacing-lg)' }}>
          {dangUp ? 'Đang tải lên...' : '📁 Chọn ảnh để tải lên'}
          <input type="file" accept="image/*" onChange={chonFile} disabled={dangUp} style={{ display: 'none' }} />
        </label>

        <div>
          <button className="btn btn-ghost" style={{ width: '100%' }} onClick={onXong}>Xong</button>
        </div>
      </div>
    </div>
  );
}

function FormChiTiet({ sp, onHuy, onMoSua, onMoAnh }) {
  const [spChiTiet, setSpChiTiet] = useState(sp || {});
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => {
    if (!sp?.itemID) {
      setDangTai(false);
      return;
    }
    api.get(`/api/san-pham/${sp.itemID}`)
      .then(res => {
        if (res.data) setSpChiTiet(res.data);
      })
      .catch(() => toast.error('Không tải được thông tin chi tiết máy.'))
      .finally(() => setDangTai(false));
  }, [sp?.itemID]);

  const tinhTrang = (spChiTiet?.tinhTrangNgoaiHinh && TINH_TRANG_MAP[spChiTiet.tinhTrangNgoaiHinh]) || { label: 'Bình thường (Like New)', class: 'badge-success' };
  const tt = (spChiTiet?.trangThai && TRANG_THAI_SP[spChiTiet.trangThai]) || { ten: `TT ${spChiTiet?.trangThai || ''}`, mau: 'badge-secondary' };
  
  // Tính lợi nhuận dự kiến: Giá bán thực tế - Giá vốn
  const giaThucTe = spChiTiet?.giaFlashSale || spChiTiet?.giaBan || 0;
  const loiNhuan = spChiTiet?.giaVon ? giaThucTe - spChiTiet.giaVon : 0;

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 640, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        {/* Header Modal */}
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', borderBottom: '1px solid var(--color-border)', paddingBottom: 12, marginBottom: 16 }}>
          <div>
            <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
              <h2 style={{ fontSize: '1.25rem', fontWeight: 700, margin: 0 }}>{spChiTiet.tenModel}</h2>
              <span className={`badge ${tt.mau}`}>{tt.ten}</span>
              {spChiTiet.tagHienThi && <span className="badge badge-danger">🔥 {spChiTiet.tagHienThi}</span>}
            </div>
            <p style={{ color: 'var(--color-text-secondary)', fontSize: '0.85rem', marginTop: 4 }}>
              Hãng: <strong>{spChiTiet.hang}</strong> | Danh mục: <strong>{spChiTiet.tenDanhMuc}</strong>
            </p>
          </div>
          <button className="btn btn-ghost" onClick={onHuy}>✕</button>
        </div>

        {dangTai ? (
          <p>Đang tải chi tiết máy...</p>
        ) : (
          <div>
            {/* Ảnh sản phẩm */}
            <div style={{ marginBottom: 16 }}>
              <label style={{ fontSize: '0.8rem', fontWeight: 600, color: '#64748b', display: 'block', marginBottom: 6 }}>🖼 HÌNH ẢNH MÁY ({spChiTiet.danhSachAnh?.length || 0} ảnh)</label>
              {spChiTiet.danhSachAnh && spChiTiet.danhSachAnh.length > 0 ? (
                <div style={{ display: 'flex', gap: 10, overflowX: 'auto', paddingBottom: 6 }}>
                  {spChiTiet.danhSachAnh.map((img, i) => (
                    <img key={i} src={img.urlHinhAnh} alt="" style={{ width: 100, height: 100, objectFit: 'cover', borderRadius: 8, border: img.laChinh ? '2px solid #2563eb' : '1px solid #cbd5e1' }} />
                  ))}
                </div>
              ) : (
                <div style={{ background: '#f1f5f9', padding: 12, borderRadius: 8, textAlign: 'center', color: '#94a3b8', fontSize: '0.85rem' }}>
                  Chưa có hình ảnh máy. <button className="btn btn-ghost" style={{ fontSize: '0.8rem', color: '#2563eb' }} onClick={() => { onHuy(); onMoAnh(spChiTiet); }}>Thêm ảnh ngay</button>
                </div>
              )}
            </div>

            {/* Khung Giá & Lợi Nhuận */}
            <div style={{ background: '#f0fdf4', border: '1px solid #bbf7d0', borderRadius: 8, padding: 14, marginBottom: 16 }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 10, textAlign: 'center' }}>
                <div>
                  <div style={{ fontSize: '0.75rem', color: '#166534' }}>Giá bán niêm yết</div>
                  <div style={{ fontWeight: 700, fontSize: '1rem', color: '#15803d' }}>{formatGia(spChiTiet.giaBan)}</div>
                </div>
                <div>
                  <div style={{ fontSize: '0.75rem', color: '#dc2626' }}>Giá Xả kho / Sale</div>
                  <div style={{ fontWeight: 700, fontSize: '1rem', color: '#dc2626' }}>{spChiTiet.giaFlashSale ? formatGia(spChiTiet.giaFlashSale) : '---'}</div>
                </div>
                <div>
                  <div style={{ fontSize: '0.75rem', color: '#475569' }}>Lợi nhuận dự kiến</div>
                  <div style={{ fontWeight: 700, fontSize: '1rem', color: loiNhuan > 0 ? '#2563eb' : '#dc2626' }}>
                    {formatGia(loiNhuan)}
                  </div>
                </div>
              </div>
            </div>

            {/* Chi tiết thông số kỹ thuật & Kho */}
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12, marginBottom: 16, fontSize: '0.85rem' }}>
              <div style={{ background: '#f8fafc', padding: 12, borderRadius: 8, border: '1px solid #e2e8f0' }}>
                <div style={{ fontWeight: 600, color: '#334155', marginBottom: 8 }}>📌 Thông tin định danh:</div>
                <div style={{ marginBottom: 4 }}>• <strong>IMEI/Serial:</strong> <span style={{ fontFamily: 'monospace' }}>{spChiTiet.imeiSerial}</span></div>
                <div style={{ marginBottom: 4 }}>• <strong>Mã SKU:</strong> {spChiTiet.maSKU || '---'}</div>
                <div style={{ marginBottom: 4 }}>• <strong>Tình trạng ngoại hình:</strong> <span className={`badge ${tinhTrang.class}`}>{tinhTrang.label || 'N/A'}</span></div>
                <div style={{ marginBottom: 4 }}>• <strong>Pin:</strong> {spChiTiet.phanTramPin ? `🔋 ${spChiTiet.phanTramPin}%` : '---'}</div>
              </div>

              <div style={{ background: '#f8fafc', padding: 12, borderRadius: 8, border: '1px solid #e2e8f0' }}>
                <div style={{ fontWeight: 600, color: '#334155', marginBottom: 8 }}>🏢 Quản lý & Vận hành:</div>
                <div style={{ marginBottom: 4 }}>• <strong>Vị trí kho:</strong> {spChiTiet.viTriKho || 'Chưa xếp kệ'}</div>
                <div style={{ marginBottom: 4 }}>• <strong>Bảo hành:</strong> {spChiTiet.thoiHanBaoHanhThang ? `${spChiTiet.thoiHanBaoHanhThang} tháng` : 'Theo dòng máy'}</div>
                <div style={{ marginBottom: 4 }}>• <strong>Lượt xem:</strong> 👁 {spChiTiet.luotXem || 0} lượt</div>
                <div style={{ marginBottom: 4 }}>• <strong>Hiển thị trên Web:</strong> {spChiTiet.biAn ? '❌ Đang ẩn' : '✅ Công khai'}</div>
              </div>
            </div>

            {/* Mô tả chi tiết */}
            <div style={{ marginBottom: 16 }}>
              <label style={{ fontSize: '0.8rem', fontWeight: 600, color: '#64748b', display: 'block', marginBottom: 4 }}>📝 MÔ TẢ MÁY</label>
              <div style={{ background: '#fff', border: '1px solid #cbd5e1', borderRadius: 8, padding: 12, fontSize: '0.85rem', whiteSpace: 'pre-wrap', color: '#334155' }}>
                {spChiTiet.moTaChiTiet || 'Chưa có mô tả chi tiết.'}
              </div>
            </div>

            {/* Action footer */}
            <div style={{ display: 'flex', gap: 10, borderTop: '1px solid var(--color-border)', paddingTop: 12 }}>
              <button className="btn btn-outline" style={{ flex: 1 }} onClick={onHuy}>Đóng</button>
              <button className="btn btn-ghost" style={{ flex: 1, border: '1px solid #cbd5e1' }} onClick={() => { onHuy(); onMoAnh(spChiTiet); }}>🖼 Quản lý ảnh</button>
              <button className="btn btn-primary" style={{ flex: 1 }} onClick={() => { onHuy(); onMoSua(spChiTiet); }}>✏️ Sửa máy này</button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

// ===== Modal SỬA sản phẩm: sửa mô tả/vị trí/tag + đổi giá & giảm giá =====
function FormSua({ sp, onXong, onHuy }) {
  const [moTa, setMoTa] = useState(sp.moTaChiTiet || '');
  const [viTri, setViTri] = useState(sp.viTriKho || '');
  const [tag, setTag] = useState(sp.tagHienThi || '');
  const [giaMoi, setGiaMoi] = useState(sp.giaBan || '');
  const [giaFlashSale, setGiaFlashSale] = useState(sp.giaFlashSale || '');
  const [lyDoGia, setLyDoGia] = useState('');
  const [dangLuu, setDangLuu] = useState(false);

  // Tính phần trăm giảm giá hiển thị trực tiếp
  const tinhPhanTramGiam = () => {
    if (!giaFlashSale || Number(giaFlashSale) <= 0 || Number(giaFlashSale) >= Number(giaMoi)) return 0;
    const phanTram = Math.round(((Number(giaMoi) - Number(giaFlashSale)) / Number(giaMoi)) * 100);
    return phanTram;
  };

  // Nút hỗ trợ giảm giá nhanh (%)
  const apDungGiamGiaNhanh = (pt) => {
    if (!giaMoi || Number(giaMoi) <= 0) return;
    const giaGiam = Math.round((Number(giaMoi) * (100 - pt)) / 100 / 1000) * 1000;
    setGiaFlashSale(giaGiam);
    if (!tag) setTag('Xả kho');
  };

  const luu = async () => {
    setDangLuu(true);
    try {
      const gFlash = giaFlashSale !== '' && Number(giaFlashSale) > 0 ? Number(giaFlashSale) : null;
      // Sửa thông tin cơ bản & Giá Flash Sale
      await api.put(`/api/san-pham/${sp.itemID}`, {
        moTaChiTiet: moTa, viTriKho: viTri || null, tagHienThi: tag || null, giaFlashSale: gFlash
      });
      // Nếu đổi giá bán gốc -> gọi API đổi giá riêng (có ghi lịch sử đổi giá)
      if (Number(giaMoi) !== sp.giaBan) {
        await api.post(`/api/san-pham/${sp.itemID}/doi-gia`, {
          giaMoi: Number(giaMoi),
          giaFlashSale: gFlash,
          lyDo: lyDoGia.trim() || 'Admin cập nhật giá bán'
        });
      }
      toast.success('Đã cập nhật sản phẩm thành công!');
      onXong();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Cập nhật thất bại.');
    } finally { setDangLuu(false); }
  };

  const phanTramGiam = tinhPhanTramGiam();

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 540, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 12, borderBottom: '1px solid var(--color-border)', paddingBottom: 12 }}>
          <div>
            <h2 style={{ fontSize: '1.25rem', fontWeight: 700, margin: 0 }}>⚙️ Sửa thông tin sản phẩm</h2>
            <p style={{ color: 'var(--color-text-secondary)', fontSize: '0.85rem', marginTop: 2 }}>
              {sp.tenModel} — <span style={{ fontFamily: 'monospace', color: '#2563eb' }}>IMEI: {sp.imeiSerial}</span>
            </p>
          </div>
          <button className="btn btn-ghost" style={{ padding: '4px 8px' }} onClick={onHuy}>✕</button>
        </div>

        {/* Khung 1: QUẢN LÝ GIÁ BÁN & GIẢM GIÁ */}
        <div style={{ background: '#f8fafc', border: '1px solid #e2e8f0', borderRadius: 8, padding: 14, marginBottom: 16 }}>
          <h4 style={{ margin: '0 0 10px 0', fontSize: '0.9rem', color: '#1e293b', display: 'flex', alignItems: 'center', gap: 6 }}>
            💰 <strong>Thiết lập Giá bán & Giảm giá (Flash Sale / Xả kho)</strong>
          </h4>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12, marginBottom: 10 }}>
            <div>
              <label className="form-label" style={{ fontSize: '0.8rem', fontWeight: 600 }}>Giá niêm yết (Bán gốc) *</label>
              <input className="form-input" type="number" value={giaMoi} onChange={(e) => setGiaMoi(e.target.value)} style={{ width: '100%', fontWeight: 600 }} />
              <div style={{ fontSize: '0.75rem', color: '#64748b', marginTop: 2 }}>{formatGia(Number(giaMoi))}</div>
            </div>

            <div>
              <label className="form-label" style={{ fontSize: '0.8rem', fontWeight: 600, color: '#dc2626' }}>Giá Flash Sale / Xả kho</label>
              <input className="form-input" type="number" placeholder="Để trống nếu không giảm" value={giaFlashSale} onChange={(e) => setGiaFlashSale(e.target.value)} style={{ width: '100%', borderColor: giaFlashSale ? '#f87171' : undefined, color: '#dc2626', fontWeight: 600 }} />
              <div style={{ fontSize: '0.75rem', color: '#dc2626', marginTop: 2 }}>
                {giaFlashSale && Number(giaFlashSale) > 0 ? formatGia(Number(giaFlashSale)) : 'Không giảm giá'}
              </div>
            </div>
          </div>

          {/* Nút bấm giảm giá nhanh */}
          <div style={{ marginBottom: 10 }}>
            <label style={{ fontSize: '0.75rem', color: '#475569', display: 'block', marginBottom: 4 }}>⚡ Giảm nhanh theo phần trăm (%):</label>
            <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap' }}>
              <button type="button" className="btn btn-outline" style={{ padding: '2px 8px', fontSize: '0.75rem' }} onClick={() => apDungGiamGiaNhanh(3)}>Giảm 3%</button>
              <button type="button" className="btn btn-outline" style={{ padding: '2px 8px', fontSize: '0.75rem' }} onClick={() => apDungGiamGiaNhanh(4)}>Giảm 4% (Xả kho)</button>
              <button type="button" className="btn btn-outline" style={{ padding: '2px 8px', fontSize: '0.75rem' }} onClick={() => apDungGiamGiaNhanh(5)}>Giảm 5%</button>
              <button type="button" className="btn btn-outline" style={{ padding: '2px 8px', fontSize: '0.75rem' }} onClick={() => apDungGiamGiaNhanh(10)}>Giảm 10%</button>
              {giaFlashSale && (
                <button type="button" className="btn btn-ghost" style={{ padding: '2px 8px', fontSize: '0.75rem', color: '#dc2626' }} onClick={() => setGiaFlashSale('')}>❌ Xóa giảm giá</button>
              )}
            </div>
          </div>

          {/* Thông báo preview phần trăm giảm */}
          {phanTramGiam > 0 && (
            <div style={{ background: '#fef2f2', border: '1px dashed #fca5a5', padding: '6px 10px', borderRadius: 6, fontSize: '0.8rem', color: '#991b1b' }}>
              🔥 <strong>Khách sẽ thấy:</strong> Giá gốc <del>{formatGia(Number(giaMoi))}</del> 👉 Bán <strong style={{ fontSize: '0.9rem' }}>{formatGia(Number(giaFlashSale))}</strong> <span className="badge badge-danger" style={{ marginLeft: 4 }}>-{phanTramGiam}%</span>
            </div>
          )}

          {Number(giaMoi) !== sp.giaBan && (
            <div style={{ marginTop: 10 }}>
              <label className="form-label" style={{ fontSize: '0.8rem' }}>Lý do đổi giá bán gốc</label>
              <input className="form-input" value={lyDoGia} onChange={(e) => setLyDoGia(e.target.value)} placeholder="VD: Điều chỉnh giá niêm yết theo thị trường" style={{ width: '100%' }} />
            </div>
          )}
        </div>

        {/* Khung 2: THÔNG TIN TIẾP THỊ & VỊ TRÍ KHO */}
        <div style={{ marginBottom: 14 }}>
          <label className="form-label">Tag hiển thị nổi bật</label>
          <div style={{ display: 'flex', gap: 6, marginBottom: 6 }}>
            <input className="form-input" value={tag} onChange={(e) => setTag(e.target.value)} placeholder="VD: Xả kho, Hot, Trending..." style={{ flex: 1 }} />
          </div>
          <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap', marginBottom: 12 }}>
            <span style={{ fontSize: '0.75rem', color: '#64748b', alignSelf: 'center' }}>Gợi ý nhanh:</span>
            {['Xả kho', 'Hot', 'Trending', 'Like New', 'Mới về', 'Giá sốc'].map(t => (
              <button key={t} type="button" className="btn btn-ghost" style={{ padding: '2px 6px', fontSize: '0.75rem', border: '1px dashed #cbd5e1' }} onClick={() => setTag(t)}>+{t}</button>
            ))}
            {tag && <button type="button" className="btn btn-ghost" style={{ padding: '2px 6px', fontSize: '0.75rem', color: '#94a3b8' }} onClick={() => setTag('')}>Xóa tag</button>}
          </div>

          <label className="form-label">Vị trí kho</label>
          <input className="form-input" value={viTri} onChange={(e) => setViTri(e.target.value)} placeholder="VD: Kệ A1, Tủ B2..." style={{ width: '100%', marginBottom: 12 }} />

          <label className="form-label">Mô tả chi tiết sản phẩm</label>
          <textarea className="form-input" rows={4} value={moTa} onChange={(e) => setMoTa(e.target.value)} placeholder="Tình trạng ngoại hình, phụ kiện đi kèm..." style={{ width: '100%', resize: 'vertical' }} />
        </div>

        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onHuy} disabled={dangLuu}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 2 }} onClick={luu} disabled={dangLuu}>{dangLuu ? 'Đang lưu...' : '💾 Lưu thay đổi'}</button>
        </div>
      </div>
    </div>
  );
}

// ===== TAB DÒNG MÁY: quản lý model (tên, hãng, thông số, danh mục, năm SX, thời hạn BH) =====
function TabDongMay() {
  const [models, setModels] = useState([]);
  const [danhMucs, setDanhMucs] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [formModel, setFormModel] = useState(null); // {} = tạo mới, {model} = sửa
  const [timKiemModel, setTimKiemModel] = useState('');

  useEffect(() => { tai(); }, []);
  const tai = async () => {
    setDangTai(true);
    try {
      const [resM, resD] = await Promise.all([
        api.get('/api/model-san-pham'),
        api.get('/api/danh-muc'),
      ]);
      setModels(resM.data || []);
      setDanhMucs(resD.data || []);
    } catch { toast.error('Không tải được dòng máy.'); }
    finally { setDangTai(false); }
  };

  const xoa = async (m) => {
    if (!confirm(`Xóa dòng máy "${m.tenModel}"? (Chỉ xóa được khi không còn máy nào thuộc dòng này)`)) return;
    try {
      await api.delete(`/api/model-san-pham/${m.modelID}`);
      toast.success('Đã xóa dòng máy.');
      tai();
    } catch (err) { toast.error(err.response?.data?.message || 'Xóa thất bại (có thể còn máy thuộc dòng này).'); }
  };

  const modelsHienThi = models.filter(m => {
    if (!timKiemModel.trim()) return true;
    const kw = timKiemModel.toLowerCase().trim();
    return (m.tenModel || '').toLowerCase().includes(kw) || (m.hang || '').toLowerCase().includes(kw);
  });

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '16px', marginBottom: 'var(--spacing-lg)', flexWrap: 'wrap' }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, margin: 0 }}>Dòng máy</h1>
        <div style={{ display: 'flex', gap: '12px', flex: 1, maxWidth: '500px' }}>
          <input
            className="form-input"
            placeholder="🔍 Tìm dòng máy theo tên, hãng..."
            value={timKiemModel}
            onChange={e => setTimKiemModel(e.target.value)}
            style={{ flex: 1 }}
          />
          <button className="btn btn-primary" style={{ whiteSpace: 'nowrap' }} onClick={() => setFormModel({})}>➕ Thêm dòng máy</button>
        </div>
      </div>

      {dangTai ? <p style={{ color: 'var(--color-text-muted)' }}>Đang tải...</p>
        : modelsHienThi.length === 0 ? (
          <div className="card" style={{ padding: 'var(--spacing-xl)', textAlign: 'center', color: 'var(--color-text-muted)' }}>
            {timKiemModel ? 'Không tìm thấy dòng máy nào khớp từ khóa.' : 'Chưa có dòng máy nào. Bấm "Thêm dòng máy" để tạo.'}
          </div>
        ) : (
          <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ borderBottom: '2px solid var(--color-border)', textAlign: 'left' }}>
                  <th style={th}>Tên dòng máy</th><th style={th}>Hãng</th><th style={th}>Năm</th>
                  <th style={th}>BH (tháng)</th><th style={th}>Số máy</th><th style={th}></th>
                </tr>
              </thead>
              <tbody>
                {modelsHienThi.map((m) => (
                  <tr key={m.modelID} style={{ borderBottom: '1px solid var(--color-border)' }}>
                    <td style={td}><strong>{m.tenModel}</strong></td>
                    <td style={td}>{m.hang}</td>
                    <td style={td}>{m.namSanXuat || '—'}</td>
                    <td style={td}>{m.thoiHanBaoHanhThang}</td>
                    <td style={td}>{m.soLuongDangBan ?? 0}</td>
                    <td style={td}>
                      <div style={{ display: 'flex', gap: 4 }}>
                        <button className="btn btn-ghost" style={btnNho} onClick={() => setFormModel(m)}>✏️ Sửa</button>
                        <button className="btn btn-ghost" style={{ ...btnNho, color: 'var(--color-danger)' }} onClick={() => xoa(m)}>Xóa</button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

      {formModel && <FormModel model={formModel} danhMucs={danhMucs} onXong={() => { setFormModel(null); tai(); }} onHuy={() => setFormModel(null)} />}
    </div>
  );
}

// Form tạo/sửa 1 dòng máy (Model)
function FormModel({ model, danhMucs, onXong, onHuy }) {
  const laSua = !!model.modelID;

  // Hàm khởi tạo: Lấy chuỗi JSON từ Database (nếu có) và dịch thành mảng [{key, value}]
  // Ví dụ: '{"CPU":"i5"}' -> [{key: "CPU", value: "i5"}]
  const initialThongSo = () => {
    if (!model.thongSoKyThuat) return [];
    try {
      const parsed = JSON.parse(model.thongSoKyThuat);
      return Object.entries(parsed).map(([k, v]) => ({ key: k, value: v }));
    } catch {
      return []; // Nếu dữ liệu rác không phải JSON thì trả về mảng rỗng
    }
  };

  const [form, setForm] = useState({
    tenModel: model.tenModel || '',
    hang: model.hang || '',
    danhMucID: model.danhMucID || '',
    namSanXuat: model.namSanXuat || '',
    thoiHanBaoHanhThang: model.thoiHanBaoHanhThang ?? 6,
  });
  const [thongSo, setThongSo] = useState(initialThongSo());
  const [dangLuu, setDangLuu] = useState(false);

  const luu = async () => {
    if (!form.tenModel.trim()) { toast.error('Nhập tên dòng máy.'); return; }
    if (!form.hang.trim()) { toast.error('Nhập hãng.'); return; }
    if (!form.danhMucID) { toast.error('Chọn danh mục.'); return; }
    setDangLuu(true);
    try {
      // Trước khi lưu xuống DB, phải gộp mảng [{key, value}] thành 1 Object
      const thongSoObj = {};
      thongSo.forEach(item => {
        // Chỉ lấy những cặp có nhập liệu hợp lệ (không để trống)
        if (item.key.trim() && item.value.trim()) {
          thongSoObj[item.key.trim()] = item.value.trim();
        }
      });
      // Ép Object đó thành chuỗi JSON chuẩn. Nếu không có gì thì cho là null.
      const thongSoJson = Object.keys(thongSoObj).length > 0 ? JSON.stringify(thongSoObj) : null;

      const body = {
        tenModel: form.tenModel.trim(),
        hang: form.hang.trim(),
        danhMucID: Number(form.danhMucID),
        namSanXuat: form.namSanXuat ? Number(form.namSanXuat) : null,
        thongSoKyThuat: thongSoJson,
        thoiHanBaoHanhThang: Number(form.thoiHanBaoHanhThang),
      };
      if (laSua) await api.put(`/api/model-san-pham/${model.modelID}`, body);
      else await api.post('/api/model-san-pham', body);
      toast.success(laSua ? 'Đã cập nhật dòng máy.' : 'Đã thêm dòng máy.');
      onXong();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lưu thất bại.');
    } finally { setDangLuu(false); }
  };

  return (
    <div style={overlay} onClick={onHuy}>
      <div className="card" style={{ maxWidth: 500, width: '100%', maxHeight: '90vh', overflow: 'auto', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
        <h2 style={{ marginBottom: 'var(--spacing-md)' }}>{laSua ? 'Sửa dòng máy' : 'Thêm dòng máy'}</h2>

        <label className="form-label">Tên dòng máy <span style={{ color: 'var(--color-danger)' }}>*</span></label>
        <input className="form-input" value={form.tenModel} onChange={(e) => setForm({ ...form, tenModel: e.target.value })} placeholder="VD: iPhone 15 Pro Max" style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }} />

        <label className="form-label">Hãng <span style={{ color: 'var(--color-danger)' }}>*</span></label>
        <input className="form-input" value={form.hang} onChange={(e) => setForm({ ...form, hang: e.target.value })} placeholder="VD: Apple, Dell, Samsung" style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }} />

        <label className="form-label">Danh mục <span style={{ color: 'var(--color-danger)' }}>*</span></label>
        <select className="form-input" value={form.danhMucID} onChange={(e) => setForm({ ...form, danhMucID: e.target.value })} style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }}>
          <option value="">-- Chọn danh mục --</option>
          {danhMucs.map((d) => <option key={d.danhMucID} value={d.danhMucID}>{d.tenDanhMuc}</option>)}
        </select>

        <label className="form-label">Năm sản xuất</label>
        <input className="form-input" type="number" value={form.namSanXuat} onChange={(e) => setForm({ ...form, namSanXuat: e.target.value })} placeholder="VD: 2023" style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }} />

        <label className="form-label">Thời hạn bảo hành (tháng)</label>
        <input className="form-input" type="number" value={form.thoiHanBaoHanhThang} onChange={(e) => setForm({ ...form, thoiHanBaoHanhThang: e.target.value })} style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }} />

        <label className="form-label">Thông số kỹ thuật (hiện lên web cho khách xem)</label>
        {thongSo.map((ts, index) => (
          <div key={index} style={{ display: 'flex', gap: '8px', marginBottom: '8px' }}>
            <input className="form-input" placeholder="Tên (VD: CPU)" value={ts.key} onChange={(e) => {
              const newTs = [...thongSo];
              newTs[index].key = e.target.value;
              setThongSo(newTs);
            }} style={{ flex: 1 }} />
            <input className="form-input" placeholder="Giá trị (VD: Intel Core i5)" value={ts.value} onChange={(e) => {
              const newTs = [...thongSo];
              newTs[index].value = e.target.value;
              setThongSo(newTs);
            }} style={{ flex: 2 }} />
            <button className="btn btn-ghost" style={{ padding: '0 8px', color: 'var(--color-danger)' }} onClick={() => {
              setThongSo(thongSo.filter((_, i) => i !== index));
            }}>Xóa</button>
          </div>
        ))}
        <button className="btn btn-outline" style={{ fontSize: 'var(--font-size-xs)', padding: '6px 12px', marginBottom: 'var(--spacing-lg)' }} onClick={() => setThongSo([...thongSo, { key: '', value: '' }])}>
          + Thêm thông số
        </button>

        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <button className="btn btn-ghost" style={{ flex: 1 }} onClick={onHuy} disabled={dangLuu}>Hủy</button>
          <button className="btn btn-primary" style={{ flex: 2 }} onClick={luu} disabled={dangLuu}>{dangLuu ? 'Đang lưu...' : 'Lưu'}</button>
        </div>
      </div>
    </div>
  );
}
