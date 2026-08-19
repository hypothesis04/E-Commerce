import { useState, useEffect } from 'react';
// Dùng emoji thay react-icons cho đơn giản
import api from '../../api';
import toast from 'react-hot-toast';

const TRANG_THAI_TRA_HANG = {
  1: { nhan: 'Chờ xử lý', mau: 'var(--color-warning)' },
  2: { nhan: 'Đã duyệt', mau: 'var(--color-primary-600)' },
  3: { nhan: 'Đang hoàn về', mau: 'var(--color-primary-600)' },
  4: { nhan: 'Đang kiểm tra', mau: 'var(--color-warning)' },
  5: { nhan: 'Đã hoàn tiền', mau: 'var(--color-success)' },
  6: { nhan: 'Từ chối', mau: 'var(--color-danger)' }
};

export default function AdminTraHang() {
  const [dsTraHang, setDsTraHang] = useState([]);
  const [tuKhoa, setTuKhoa] = useState('');
  const [trangThaiLoc, setTrangThaiLoc] = useState('');

  const [traHangDangChon, setTraHangDangChon] = useState(null);
  const [trangThaiMoi, setTrangThaiMoi] = useState(1);
  const [imeiKiemTra, setImeiKiemTra] = useState('');
  const [ketQuaKiemTra, setKetQuaKiemTra] = useState('');

  const taiDuLieu = () => {
    let url = '/api/giao-dich/tra-hang';
    if (trangThaiLoc) url += `?trangThai=${trangThaiLoc}`;
    
    api.get(url).then(res => setDsTraHang(res.data)).catch(() => toast.error('Lỗi tải danh sách'));
  };

  useEffect(() => { taiDuLieu(); }, [trangThaiLoc]);

  const hienChiTiet = (th) => {
    setTraHangDangChon(th);
    setTrangThaiMoi(th.trangThai);
    setImeiKiemTra(th.imeiKiemTraKhiNhan || '');
    setKetQuaKiemTra(th.ketQuaKiemTra || '');
  };

  const xuLyDuyetTra = async () => {
    if (!traHangDangChon) return;
    try {
      await api.post(`/api/giao-dich/tra-hang/${traHangDangChon.traTraID}/duyet`);
      toast.success('Đã duyệt yêu cầu đổi/trả');
      setTraHangDangChon(null);
      taiDuLieu();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lỗi khi duyệt');
    }
  };

  const xuLyKiemTraVe = async (e) => {
    e.preventDefault();
    if (!traHangDangChon) return;
    try {
      await api.post(`/api/giao-dich/tra-hang/${traHangDangChon.traTraID}/kiem-tra`, {
        imeiKiemTra, ketQuaKiemTra
      });
      toast.success('Cập nhật trạng thái thành công');
      setTraHangDangChon(null);
      taiDuLieu();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lỗi khi cập nhật');
    }
  };

  const locTheoTuKhoa = dsTraHang.filter(th => {
    const khopTuKhoa = !tuKhoa || 
      th.tenModel?.toLowerCase().includes(tuKhoa.toLowerCase()) ||
      th.hoTenKhach?.toLowerCase().includes(tuKhoa.toLowerCase()) ||
      th.soDienThoaiKhach?.includes(tuKhoa) ||
      th.donHangID?.toString().includes(tuKhoa) ||
      th.traTraID?.toString().includes(tuKhoa);
    
    const khopTrangThai = !trangThaiLoc || th.trangThai?.toString() === trangThaiLoc.toString();
    
    return khopTuKhoa && khopTrangThai;
  });

  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-lg)' }}>Quản lý Trả Hàng</h1>

      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-lg)', flexWrap: 'wrap' }}>
        <div style={{ display: 'flex', alignItems: 'center', background: 'var(--color-bg-secondary)', padding: '0 var(--spacing-sm)', borderRadius: 'var(--radius-md)', flex: 1, minWidth: 200 }}>
          <span style={{ marginRight: 8 }}>🔍</span>
          <input 
            type="text" placeholder="Tìm theo tên máy, tên khách..." 
            value={tuKhoa} onChange={e => setTuKhoa(e.target.value)}
            style={{ border: 'none', background: 'transparent', outline: 'none', width: '100%', padding: '10px 0' }}
          />
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--spacing-sm)' }}>
          <span>🌪️</span>
          <select className="form-input" style={{ width: 200 }} value={trangThaiLoc} onChange={e => setTrangThaiLoc(e.target.value)}>
            <option value="">Tất cả trạng thái</option>
            {Object.entries(TRANG_THAI_TRA_HANG).map(([key, val]) => (
              <option key={key} value={key}>{val.nhan}</option>
            ))}
          </select>
        </div>
      </div>

      <div className="card" style={{ padding: 0, overflow: 'hidden' }}>
        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 'var(--font-size-sm)' }}>
          <thead>
            <tr style={{ background: 'var(--color-bg-page)', textAlign: 'left', borderBottom: '2px solid var(--color-border)' }}>
              <th style={thStyle}>ID</th>
              <th style={thStyle}>Khách hàng</th>
              <th style={thStyle}>Đơn Hàng / Sản phẩm</th>
              <th style={thStyle}>Lý do</th>
              <th style={thStyle}>Trạng thái</th>
              <th style={thStyle}>Ngày yêu cầu</th>
              <th style={{...thStyle, textAlign: 'right'}}>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {locTheoTuKhoa.map(th => (
              <tr key={th.traTraID} style={{ borderBottom: '1px solid var(--color-border)' }}>
                <td style={tdStyle}>#{th.traTraID}</td>
                <td style={tdStyle}>
                  <strong>{th.hoTenKhach}</strong><br/>
                  <small style={{color:'var(--color-text-secondary)'}}>{th.soDienThoaiKhach}</small>
                </td>
                <td style={tdStyle}>
                  Đơn: #{th.donHangID}<br/>
                  <small style={{fontWeight:600}}>{th.tenModel}</small>
                </td>
                <td style={tdStyle}>
                  {th.lyDo === 1 ? 'Lỗi nguồn' : th.lyDo === 2 ? 'Lỗi màn hình' : th.lyDo === 3 ? 'Sai mô tả' : 'Khác'}
                </td>
                <td style={tdStyle}>
                  <span style={{
                    background: TRANG_THAI_TRA_HANG[th.trangThai]?.mau,
                    color: 'white', padding: '4px 10px', borderRadius: '12px', fontSize: '0.8rem', fontWeight: 600
                  }}>
                    {TRANG_THAI_TRA_HANG[th.trangThai]?.nhan}
                  </span>
                </td>
                <td style={tdStyle}>{new Date(th.ngayYeuCau).toLocaleString('vi-VN')}</td>
                <td style={{...tdStyle, textAlign: 'right'}}>
                  <button className="btn btn-outline" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px' }} onClick={() => hienChiTiet(th)}>
                    {[5, 6].includes(th.trangThai) ? '👁 Xem chi tiết' : th.trangThai === 1 ? '⚡ Duyệt sơ bộ' : '🔍 Kiểm tra máy'}
                  </button>
                </td>
              </tr>
            ))}
            {locTheoTuKhoa.length === 0 && (
              <tr><td colSpan={7} style={{ padding: 'var(--spacing-lg)', textAlign: 'center', color: 'var(--color-text-muted)' }}>Không có dữ liệu đổi/trả.</td></tr>
            )}
          </tbody>
        </table>
      </div>

      {traHangDangChon && (
        <div className="modal-overlay">
          <div className="modal-content" style={{maxWidth:'600px'}}>
            <div className="modal-header">
              <h3>
                {[5, 6].includes(traHangDangChon.trangThai) ? 'Chi tiết Trả hàng' : 'Xử lý Trả hàng'} #{traHangDangChon.traTraID}
              </h3>
              <button className="close-btn" onClick={() => setTraHangDangChon(null)}>✕</button>
            </div>
            
            <div className="modal-body">
              <div style={{ background: 'var(--color-bg-page)', padding: '1.2rem', borderRadius: '8px', border: '1px solid var(--color-border)', marginBottom: '1rem', display: 'grid', gap: '8px', fontSize: '0.9rem' }}>
                <p style={{ margin: 0 }}><strong>👤 Khách hàng:</strong> {traHangDangChon.hoTenKhach} — <strong>SĐT:</strong> <span style={{ color: 'var(--color-primary-600)', fontWeight: 600 }}>{traHangDangChon.soDienThoaiKhach}</span></p>
                <p style={{ margin: 0 }}><strong>💻 Sản phẩm trả:</strong> {traHangDangChon.tenModel} (Mã đơn #{traHangDangChon.donHangID})</p>
                <p style={{ margin: 0 }}><strong>🏷️ IMEI/Serial lúc bán:</strong> <span style={{ color: 'var(--color-primary-600)', fontWeight: 'bold' }}>{traHangDangChon.imeiGoc}</span></p>
                <p style={{ margin: 0 }}><strong>💰 Số tiền thực thanh toán:</strong> <span style={{ color: 'var(--color-danger)', fontWeight: 700 }}>{traHangDangChon.giaThanhToanThucTe?.toLocaleString('vi-VN')} đ</span></p>
                
                {traHangDangChon.maVoucherSuDung && (
                  <p style={{ margin: 0, color: 'var(--color-success)' }}>
                    <strong>🎟️ Mã giảm giá đã dùng:</strong> {traHangDangChon.maVoucherSuDung} (-{traHangDangChon.giaTriGiamVoucher?.toLocaleString('vi-VN')}đ)
                  </p>
                )}

                <div style={{ borderTop: '1px dashed var(--color-border)', margin: '4px 0', paddingTop: '8px' }}>
                  <p style={{ margin: '0 0 4px 0' }}><strong>💳 Phương thức đã trả tiền:</strong> {traHangDangChon.phuongThucThanhToanText}</p>
                  <p style={{ margin: 0 }}><strong>🚚 Hình thức gửi/trả hàng:</strong> {traHangDangChon.loaiVanChuyenText}</p>
                  {traHangDangChon.maVanDonHoanHang && (
                    <p style={{ margin: '4px 0 0 0', color: 'var(--color-primary-600)' }}><strong>📦 Mã vận đơn gửi trả:</strong> {traHangDangChon.maVanDonHoanHang}</p>
                  )}
                </div>

                <div style={{ borderTop: '1px dashed var(--color-border)', margin: '4px 0', paddingTop: '8px' }}>
                  <p style={{ margin: '0 0 4px 0' }}><strong>⚠️ Lý do xin đổi/trả:</strong> <span style={{ color: 'var(--color-danger)' }}>{traHangDangChon.moTaChiTiet}</span></p>
                  {traHangDangChon.urlVideoDocKiem && (
                    <p style={{ margin: 0 }}><strong>🎥 Video đồng kiểm/mở hộp:</strong> <a href={traHangDangChon.urlVideoDocKiem} target="_blank" rel="noreferrer" style={{ color: 'var(--color-primary-600)', fontWeight: 600, textDecoration: 'underline' }}>Xem video chứng minh</a></p>
                  )}
                </div>
              </div>

              {[5, 6].includes(traHangDangChon.trangThai) ? (
                <div style={{
                  padding: '1.2rem', borderRadius: '8px',
                  background: traHangDangChon.trangThai === 5 ? 'rgba(34,197,94,0.08)' : 'rgba(239,68,68,0.08)',
                  border: `1px solid ${traHangDangChon.trangThai === 5 ? '#22c55e' : '#ef4444'}`,
                  marginBottom: '1rem'
                }}>
                  <h4 style={{ margin: '0 0 8px 0', color: traHangDangChon.trangThai === 5 ? '#166534' : '#991b1b', fontSize: '1rem' }}>
                    {traHangDangChon.trangThai === 5 ? '✅ Đã hoàn tất thủ tục hoàn tiền' : '❌ Đã từ chối yêu cầu đổi/trả'}
                  </h4>
                  {traHangDangChon.trangThai === 5 && (
                    <p style={{ margin: '0 0 6px 0', fontSize: '0.88rem' }}>
                      <strong>💰 Số tiền đã hoàn:</strong> <span style={{ color: '#ef4444', fontWeight: 700 }}>{traHangDangChon.soTienHoan?.toLocaleString('vi-VN')} đ</span>
                    </p>
                  )}
                  {traHangDangChon.imeiKiemTraKhiNhan && (
                    <p style={{ margin: '0 0 6px 0', fontSize: '0.88rem' }}>
                      <strong>🏷️ IMEI máy nhận về khi kiểm tra:</strong> <code style={{ background: '#e2e8f0', padding: '2px 6px', borderRadius: '4px' }}>{traHangDangChon.imeiKiemTraKhiNhan}</code>
                    </p>
                  )}
                  {traHangDangChon.ketQuaKiemTra && (
                    <p style={{ margin: 0, fontSize: '0.88rem' }}>
                      <strong>📝 Ghi chú/Kết quả kiểm tra:</strong> {traHangDangChon.ketQuaKiemTra}
                    </p>
                  )}
                  <div className="form-actions" style={{ justifyContent: 'flex-end', marginTop: '1rem' }}>
                    <button type="button" className="btn btn-primary" onClick={() => setTraHangDangChon(null)}>Đóng</button>
                  </div>
                </div>
              ) : traHangDangChon.trangThai === 1 ? (
                <div className="form-group" style={{marginTop:'1rem'}}>
                  <p style={{marginBottom:'1rem', color:'var(--color-warning)', fontWeight:'bold'}}>
                    Xác nhận duyệt yêu cầu đổi trả sơ bộ dựa trên Video khách cung cấp?
                  </p>
                  <div className="form-actions">
                    <button type="button" className="btn btn-outline" onClick={() => setTraHangDangChon(null)}>Hủy</button>
                    <button type="button" className="btn btn-primary" onClick={xuLyDuyetTra}>Đồng ý & Duyệt</button>
                  </div>
                </div>
              ) : (
                <form onSubmit={xuLyKiemTraVe}>
                  <p style={{fontSize:'0.9rem', color:'var(--color-text-secondary)', marginBottom:'1rem'}}>
                    Hãy kiểm tra máy thực tế khi khách gửi trả về shop. IMEI thực tế khác IMEI lúc bán sẽ lập tức Từ chối hoàn tiền.
                  </p>
                  
                  <div className="form-group">
                    <label>IMEI nhận về (Để đối chiếu với IMEI gốc)</label>
                    <input required type="text" value={imeiKiemTra} onChange={e => setImeiKiemTra(e.target.value)} placeholder="Nhập IMEI/Serial máy nhận được" />
                  </div>
                  
                  <div className="form-group">
                    <label>Kết quả kiểm tra (Tình trạng hỏng hóc, trầy xước)</label>
                    <textarea rows="3" value={ketQuaKiemTra} onChange={e => setKetQuaKiemTra(e.target.value)} placeholder="Ghi chú chi tiết kết quả kiểm tra máy..."></textarea>
                  </div>

                  <div className="form-actions">
                    <button type="button" className="btn btn-outline" onClick={() => setTraHangDangChon(null)}>Đóng</button>
                    <button type="submit" className="btn btn-primary" disabled={!imeiKiemTra}>Hoàn tất Kiểm tra</button>
                  </div>
                </form>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

const thStyle = { padding: '12px 14px', fontWeight: 600, color: 'var(--color-text-secondary)', whiteSpace: 'nowrap' };
const tdStyle = { padding: '10px 14px', verticalAlign: 'middle' };
