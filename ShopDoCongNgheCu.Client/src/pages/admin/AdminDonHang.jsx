import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';
import { formatGia } from '../../components/ProductCard';

// Quản lý đơn hàng theo luồng mới:
// Đang xử lý (1) -> admin Duyệt (chuyển Đang giao) hoặc Từ chối (hủy + lý do).
// Đang giao (4) -> admin xác nhận Đã giao (khách nhận).
const TRANG_THAI = {
  1: 'Chờ thanh toán', 2: 'Đã xác nhận', 3: 'Đang chuẩn bị', 4: 'Đang giao', 5: 'Đã giao',
  6: 'Hoàn tất', 7: 'Đã hủy', 8: 'Xử lý trả hàng',
  9: 'Chờ khách xác nhận hủy', 10: 'Đã hủy - chờ hoàn tiền',
};

export default function AdminDonHang() {
  const [list, setList] = useState([]);
  const [loc, setLoc] = useState('');
  const [dangTai, setDangTai] = useState(true);
  
  // State lưu trữ đơn hàng đang được chọn để xem chi tiết
  const [donDangXem, setDonDangXem] = useState(null);

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try {
      const params = { kichThuoc: 100 };
      if (loc) params.trangThai = loc;
      const res = await api.get('/api/don-hang', { params });
      setList(res.data.danhSach || res.data || []);
    } catch (err) {
      toast.error('Không tải được đơn hàng.');
    } finally {
      setDangTai(false);
    }
  };

  // Admin duyệt đơn -> Đang giao (nhập mã vận đơn, để trống thì backend tự sinh).
  const duyetDon = async (don) => {
    const maVanDon = prompt('Nhập mã vận đơn (để trống sẽ tự sinh):') ?? '';
    try {
      await api.put(`/api/don-hang/${don.donHangID}/trang-thai`, { trangThaiMoi: 4, maVanDon: maVanDon.trim() || null });
      toast.success('Đã duyệt, đơn chuyển sang Đang giao.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Duyệt thất bại.');
    }
  };

  // Admin từ chối -> hủy đơn kèm lý do.
  const tuChoiDon = async (don) => {
    const lyDo = prompt('Lý do từ chối/hủy đơn:');
    if (!lyDo) { toast.error('Cần nhập lý do.'); return; }
    try {
      await api.put(`/api/don-hang/${don.donHangID}/trang-thai`, { trangThaiMoi: 7, lyDo });
      toast.success('Đã hủy đơn.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Hủy thất bại.');
    }
  };

  // Admin xác nhận khách đã nhận hàng.
  // Admin yêu cầu hủy đơn đang giao -> chờ khách đồng ý.
  const yeuCauHuy = async (don) => {
    const lyDo = prompt('Lý do yêu cầu hủy đơn (khách sẽ thấy):');
    if (!lyDo) { toast.error('Cần nhập lý do.'); return; }
    try {
      await api.post(`/api/don-hang/${don.donHangID}/yeu-cau-huy`, JSON.stringify(lyDo),
        { headers: { 'Content-Type': 'application/json' } });
      toast.success('Đã gửi yêu cầu hủy tới khách.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thất bại.');
    }
  };

  // Admin xác nhận đã hoàn tiền -> hủy đơn hẳn.
  const daHoanTien = async (don) => {
    if (!confirm(`Xác nhận đã hoàn tiền cho đơn #${don.donHangID}?`)) return;
    try {
      await api.post(`/api/don-hang/${don.donHangID}/da-hoan-tien`);
      toast.success('Đã hoàn tiền, đơn đã hủy.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thất bại.');
    }
  };

  const xacNhanGiao = async (don) => {
    if (!confirm(`Xác nhận đơn #${don.donHangID} đã giao tới khách?`)) return;
    try {
      await api.post(`/api/don-hang/${don.donHangID}/da-nhan`);
      toast.success('Đã xác nhận giao hàng.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    }
  };

  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-lg)' }}>Đơn hàng</h1>

      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-lg)', flexWrap: 'wrap' }}>
        <select className="form-input" style={{ width: 200 }} value={loc} onChange={(e) => setLoc(e.target.value)}>
          <option value="">Tất cả trạng thái</option>
          {Object.entries(TRANG_THAI).map(([v, t]) => <option key={v} value={v}>{t}</option>)}
        </select>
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
                  <th style={th}>Mã đơn</th><th style={th}>Sản phẩm</th><th style={th}>Tổng tiền</th>
                  <th style={th}>Thanh toán</th><th style={th}>Trạng thái</th><th style={th}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {list.length === 0 && (
                  <tr><td colSpan={6} style={{ padding: 'var(--spacing-lg)', textAlign: 'center', color: 'var(--color-text-muted)' }}>Không có đơn hàng.</td></tr>
                )}
                {list.map((d) => (
                  <tr key={d.donHangID} style={{ borderTop: '1px solid var(--color-border)' }}>
                    <td style={td}>#{d.donHangID}</td>
                    <td style={td}>{(d.chiTiet || []).map((c) => c.tenModel).join(', ') || '—'}</td>
                    <td style={td}>{formatGia(d.tongThanhToan)}</td>
                    <td style={td}>{d.phuongThucThanhToan === 2 ? 'VNPay' : 'COD'}</td>
                    <td style={td}><span className="badge badge-info">{TRANG_THAI[d.trangThaiDonHang] || d.trangThaiDonHang}</span></td>
                    <td style={td}>
                      <div style={{ display: 'flex', gap: 4, flexWrap: 'wrap' }}>
                        <button className="btn btn-outline" style={btnNho} onClick={() => setDonDangXem(d)}>Chi tiết</button>
                        {(d.trangThaiDonHang === 1 || d.trangThaiDonHang === 2 || d.trangThaiDonHang === 3) && (
                          <>
                            {/* Nút Duyệt: Chuyển đơn sang trạng thái Đang giao, admin nhập mã vận đơn nếu có */}
                            <button className="btn btn-primary" style={btnNho} onClick={() => duyetDon(d)}>Duyệt</button>
                            {/* Nút Hủy đơn: Hủy đơn luôn và nhả máy về kho ngay lập tức */}
                            <button className="btn btn-ghost" style={{ ...btnNho, color: 'var(--color-danger)' }} onClick={() => tuChoiDon(d)}>Hủy đơn</button>
                          </>
                        )}
                        {d.trangThaiDonHang === 4 && (
                          <>
                            <button className="btn btn-primary" style={btnNho} onClick={() => xacNhanGiao(d)}>Xác nhận đã giao</button>
                            <button className="btn btn-ghost" style={{ ...btnNho, color: 'var(--color-danger)' }} onClick={() => tuChoiDon(d)}>Hủy đơn</button>
                          </>
                        )}
                        {d.trangThaiDonHang === 9 && (
                          <span style={{ color: 'var(--color-warning)', fontSize: 'var(--font-size-xs)' }}>Đang chờ khách xác nhận hủy</span>
                        )}
                        {d.trangThaiDonHang === 10 && (
                          <button className="btn btn-primary" style={{ ...btnNho, background: 'var(--color-success)' }} onClick={() => daHoanTien(d)}>Đã hoàn tiền</button>
                        )}
                        {(d.trangThaiDonHang === 5 || d.trangThaiDonHang === 7) && (
                          <span style={{ color: 'var(--color-text-muted)' }}>—</span>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* MODAL CHI TIẾT ĐƠN HÀNG */}
      {/* Khi biến donDangXem có dữ liệu (khác null), khối HTML này sẽ hiển thị lên đè trên nền trang */}
      {donDangXem && (
        <div className="modal-overlay">
          <div className="modal-content" style={{ maxWidth: 600 }}>
            <div className="modal-header">
              <h3>Chi tiết Đơn hàng #{donDangXem.donHangID}</h3>
              {/* Nút tắt popup: set biến donDangXem về null để ẩn HTML đi */}
              <button className="close-btn" onClick={() => setDonDangXem(null)} style={{ fontSize: '2rem', background: 'none', border: 'none', cursor: 'pointer', padding: '0 8px', lineHeight: 1 }}>×</button>
            </div>
            
            <div className="modal-body">
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--spacing-md)', marginBottom: 'var(--spacing-lg)' }}>
                <div>
                  <p><strong>Ngày tạo:</strong> {new Date(donDangXem.ngayTaoDon).toLocaleString('vi-VN')}</p>
                  <p><strong>Thanh toán:</strong> {donDangXem.phuongThucThanhToan === 2 ? 'VNPay' : 'COD'}</p>
                  <p><strong>Vận chuyển:</strong> {donDangXem.loaiVanChuyen === 1 ? 'Hỏa tốc' : 'Tiêu chuẩn'}</p>
                </div>
                <div>
                  <p><strong>Trạng thái:</strong> <span className="badge badge-info">{TRANG_THAI[donDangXem.trangThaiDonHang] || donDangXem.trangThaiDonHang}</span></p>
                  <p><strong>Mã vận đơn:</strong> {donDangXem.maVanDon || 'Chưa có'}</p>
                  <p><strong>Tiền ship:</strong> {formatGia(donDangXem.phiVanChuyen)}</p>
                </div>
              </div>

              {/* THÔNG TIN KHÁCH HÀNG / ĐỊA CHỈ GIAO HÀNG */}
              <div style={{ background: 'var(--color-bg-secondary)', padding: 'var(--spacing-md)', borderRadius: 'var(--radius-md)', marginBottom: 'var(--spacing-lg)' }}>
                <h4 style={{ margin: '0 0 8px 0', fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)' }}>Thông tin nhận hàng</h4>
                <p style={{ margin: '0 0 4px 0' }}><strong>Người nhận:</strong> {donDangXem.tenNguoiNhan || 'Khách vãng lai'}</p>
                <p style={{ margin: '0 0 4px 0' }}><strong>SĐT:</strong> {donDangXem.soDienThoaiNhan || 'Không có'}</p>
                <p style={{ margin: 0 }}><strong>Địa chỉ:</strong> {donDangXem.diaChiChiTiet || 'Nhận tại cửa hàng'}</p>
              </div>

              <h4 style={{ borderBottom: '1px solid var(--color-border)', paddingBottom: 8, marginBottom: 8 }}>Danh sách sản phẩm</h4>
              {/* Lặp qua danh sách chi tiết (các máy khách đã mua trong đơn) để hiển thị */}
              {donDangXem.chiTiet?.map((ct, idx) => (
                <div key={idx} style={{ display: 'flex', justifyContent: 'space-between', padding: '8px 0', borderBottom: '1px dashed var(--color-border)' }}>
                  <div>
                    <div style={{ fontWeight: 600 }}>{ct.tenModel}</div>
                    <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-secondary)' }}>IMEI: {ct.imeiSnapshot || 'Chưa gán'}</div>
                  </div>
                  <div style={{ fontWeight: 600, color: 'var(--color-primary-600)' }}>
                    {formatGia(ct.giaThanhToanThucTe)}
                  </div>
                </div>
              ))}

              <div style={{ marginTop: 'var(--spacing-md)', textAlign: 'right', fontSize: 'var(--font-size-sm)' }}>
                <p style={{ margin: '0 0 4px 0', color: 'var(--color-text-secondary)' }}>Tiền hàng: {formatGia(donDangXem.tongTienHang)}</p>
                <p style={{ margin: '0 0 4px 0', color: 'var(--color-text-secondary)' }}>Phí vận chuyển: {formatGia(donDangXem.phiVanChuyen)}</p>
                {donDangXem.giaTriGiamVoucher > 0 && (
                  <p style={{ margin: '0 0 4px 0', color: 'var(--color-success)' }}>Giảm voucher: -{formatGia(donDangXem.giaTriGiamVoucher)}</p>
                )}
                {donDangXem.tienCocDaTra > 0 && (
                  <p style={{ margin: '0 0 4px 0', color: 'var(--color-primary-600)', fontWeight: 600 }}>
                    Đã đặt cọc qua VNPay: -{formatGia(donDangXem.tienCocDaTra)}
                  </p>
                )}
                <div style={{ fontSize: 'var(--font-size-lg)', fontWeight: 700, marginTop: 8 }}>
                  {donDangXem.phuongThucThanhToan === 1 && donDangXem.tienCocDaTra > 0 ? (
                    <>Còn lại thu COD: <span style={{ color: 'var(--color-danger)' }}>{formatGia(donDangXem.tongThanhToan)}</span></>
                  ) : (
                    <>Tổng thu: <span style={{ color: 'var(--color-danger)' }}>{formatGia(donDangXem.tongThanhToan)}</span></>
                  )}
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

const th = { padding: '12px 14px', fontWeight: 600, color: 'var(--color-text-secondary)', whiteSpace: 'nowrap' };
const td = { padding: '10px 14px', whiteSpace: 'nowrap' };
const btnNho = { fontSize: 'var(--font-size-xs)', padding: '4px 10px' };
