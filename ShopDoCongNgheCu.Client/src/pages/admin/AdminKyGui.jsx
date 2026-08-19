import { useState, useEffect } from 'react';
import api from '../../api';
import toast from 'react-hot-toast';
import { formatGia } from '../../components/ProductCard';

// Mapping trạng thái hợp đồng ký gửi (theo enum TrangThaiHopDongKyGui backend)
const TRANG_THAI_KY_GUI = {
  1: { nhan: 'Đang ký gửi', mau: 'var(--color-success)', badge: 'badge-success' },
  2: { nhan: 'Đã bán xong', mau: 'var(--color-primary)', badge: 'badge-primary' },
  3: { nhan: 'Hết hạn hợp đồng', mau: 'var(--color-warning)', badge: 'badge-warning' },
  4: { nhan: 'Rút sớm', mau: 'var(--color-danger)', badge: 'badge-danger' }
};

// Mapping trạng thái máy (SanPhamItem) để admin biết máy đang ở bước nào
const TRANG_THAI_MAY = {
  1: 'Chờ kiểm tra',
  2: 'Đang bán',
  3: 'Đặt cọc giữ',
  4: 'Đã bán',
  5: 'Đang bảo hành',
  6: 'Lỗi kho',
  7: 'Ký gửi (chờ xử lý)',
  8: 'Giữ thanh toán'
};

export default function AdminKyGui() {
  const [dsKyGui, setDsKyGui] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const [trangThaiLoc, setTrangThaiLoc] = useState('');

  // --- State cho form tạo mới ---
  const [hienForm, setHienForm] = useState(false);
  const [models, setModels] = useState([]); // danh sách dòng máy để chọn dropdown
  const [coTaiKhoan, setCoTaiKhoan] = useState(false); // toggle: có tài khoản hay chưa
  const [formData, setFormData] = useState({
    chuHangUserID: '',
    tenChuHang: '',
    sdtChuHang: '',
    modelID: '',
    imeiSerial: '',
    moTaChiTiet: '',
    giaBanNiemYet: '',
    giaSan: '',
    phanTramHoaHong: '8',
    soNgayKyGui: '60'
  });
  const [dangTao, setDangTao] = useState(false);
  const [tuKhoaModel, setTuKhoaModel] = useState('');
  const [moDropdownModel, setMoDropdownModel] = useState(false);

  // ===== LẤY DANH SÁCH =====
  const layDanhSach = async () => {
    setDangTai(true);
    try {
      const res = await api.get('/api/giao-dich/ky-gui');
      setDsKyGui(res.data || []);
    } catch (err) {
      toast.error('Lỗi khi tải danh sách ký gửi');
    } finally {
      setDangTai(false);
    }
  };

  // Tải danh sách dòng máy cho dropdown khi mở form
  const taiModels = async () => {
    try {
      const res = await api.get('/api/model-san-pham');
      setModels(res.data || []);
    } catch { /* bỏ qua */ }
  };

  useEffect(() => {
    layDanhSach();
  }, []);

  useEffect(() => {
    if (hienForm && models.length === 0) taiModels();
  }, [hienForm]);

  // ===== RÚT SỚM =====
  const rutSom = async (id) => {
    if (!window.confirm('Xác nhận rút máy sớm? Máy sẽ bị ẩn khỏi kệ bán và chuyển về kho chờ trả chủ.')) return;
    try {
      await api.post(`/api/giao-dich/ky-gui/${id}/rut-som`);
      toast.success('Rút ký gửi sớm thành công — máy đã ẩn khỏi kệ.');
      layDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể rút ký gửi.');
    }
  };

  // ===== TẠO MỚI =====
  const taoMoi = async (e) => {
    e.preventDefault();
    if (!formData.modelID) { toast.error('Vui lòng chọn dòng máy.'); return; }
    if (!coTaiKhoan && !formData.sdtChuHang.trim()) { toast.error('Vui lòng nhập SĐT chủ hàng.'); return; }
    
    setDangTao(true);
    try {
      const body = {
        modelID: parseInt(formData.modelID),
        imeiSerial: formData.imeiSerial,
        moTaChiTiet: formData.moTaChiTiet,
        giaBanNiemYet: parseFloat(formData.giaBanNiemYet),
        giaSan: parseFloat(formData.giaSan || formData.giaBanNiemYet),
        phanTramHoaHong: parseFloat(formData.phanTramHoaHong),
        soNgayKyGui: parseInt(formData.soNgayKyGui)
      };
      // Nếu có tài khoản → gửi UserID, nếu không → gửi tên + SĐT
      if (coTaiKhoan && formData.chuHangUserID) {
        body.chuHangUserID = parseInt(formData.chuHangUserID);
      } else {
        body.tenChuHang = formData.tenChuHang;
        body.sdtChuHang = formData.sdtChuHang;
      }

      await api.post('/api/giao-dich/ky-gui', body);
      toast.success('Tạo hợp đồng ký gửi thành công!');
      setHienForm(false);
      setFormData({
        chuHangUserID: '', tenChuHang: '', sdtChuHang: '', modelID: '', imeiSerial: '', moTaChiTiet: '',
        giaBanNiemYet: '', giaSan: '', phanTramHoaHong: '8', soNgayKyGui: '60'
      });
      layDanhSach();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thể tạo hợp đồng ký gửi.');
    } finally {
      setDangTao(false);
    }
  };

  // ===== LỌC =====
  const danhSachHienThi = trangThaiLoc
    ? dsKyGui.filter(kg => kg.trangThai.toString() === trangThaiLoc)
    : dsKyGui;

  // ===== TÍNH TOÁN THỐNG KÊ NHANH =====
  const soDangKyGui = dsKyGui.filter(kg => kg.trangThai === 1).length;
  const soDaBan = dsKyGui.filter(kg => kg.trangThai === 2).length;
  const soHetHan = dsKyGui.filter(kg => kg.trangThai === 3).length;

  return (
    <div>
      {/* TIÊU ĐỀ + NÚT HÀNH ĐỘNG */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
        <h1 style={{ margin: 0, fontSize: '24px' }}>📝 Quản lý Ký gửi</h1>
        <div style={{ display: 'flex', gap: '8px' }}>
          <button className="btn btn-ghost" onClick={layDanhSach}>🔄 Làm mới</button>
          <button
            className="btn"
            style={{ background: 'var(--color-primary)', color: 'white', border: 'none' }}
            onClick={() => setHienForm(!hienForm)}
          >
            {hienForm ? '✖ Đóng' : '➕ Tạo hợp đồng'}
          </button>
        </div>
      </div>

      {/* THỐNG KÊ NHANH */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '16px', marginBottom: '24px' }}>
        <div className="card" style={{ padding: '16px', background: '#f0fdf4', textAlign: 'center' }}>
          <div style={{ fontSize: '28px', fontWeight: 800, color: '#16a34a' }}>{soDangKyGui}</div>
          <div style={{ fontSize: '13px', color: '#4b5563' }}>Đang ký gửi</div>
        </div>
        <div className="card" style={{ padding: '16px', background: '#eff6ff', textAlign: 'center' }}>
          <div style={{ fontSize: '28px', fontWeight: 800, color: '#2563eb' }}>{soDaBan}</div>
          <div style={{ fontSize: '13px', color: '#4b5563' }}>Đã bán xong</div>
        </div>
        <div className="card" style={{ padding: '16px', background: '#fefce8', textAlign: 'center' }}>
          <div style={{ fontSize: '28px', fontWeight: 800, color: '#ca8a04' }}>{soHetHan}</div>
          <div style={{ fontSize: '13px', color: '#4b5563' }}>Hết hạn</div>
        </div>
      </div>

      {/* FORM TẠO MỚI */}
      {hienForm && (
        <div className="card" style={{ padding: '24px', marginBottom: '24px', background: 'white' }}>
          <h3 style={{ marginTop: 0 }}>Lập hợp đồng ký gửi mới</h3>
          <form onSubmit={taoMoi}>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px' }}>

              {/* === THÔNG TIN CHỦ HÀNG === */}
              <div style={{ gridColumn: '1 / -1', background: '#f8fafc', padding: '16px', borderRadius: '8px', border: '1px solid #e2e8f0' }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: '12px', marginBottom: '12px' }}>
                  <strong style={{ fontSize: '14px' }}>Thông tin chủ hàng</strong>
                  <label style={{ display: 'flex', alignItems: 'center', gap: '6px', fontSize: '13px', cursor: 'pointer' }}>
                    <input
                      type="checkbox"
                      checked={coTaiKhoan}
                      onChange={e => setCoTaiKhoan(e.target.checked)}
                    />
                    Đã có tài khoản trên hệ thống
                  </label>
                </div>
                {coTaiKhoan ? (
                  <div>
                    <label style={labelStyle}>User ID *</label>
                    <input
                      type="number"
                      required
                      placeholder="VD: 5"
                      value={formData.chuHangUserID}
                      onChange={e => setFormData({ ...formData, chuHangUserID: e.target.value })}
                      style={{ ...inputStyle, maxWidth: '200px' }}
                    />
                  </div>
                ) : (
                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px' }}>
                    <div>
                      <label style={labelStyle}>Họ tên chủ hàng</label>
                      <input
                        type="text"
                        placeholder="VD: Nguyễn Văn A"
                        value={formData.tenChuHang}
                        onChange={e => setFormData({ ...formData, tenChuHang: e.target.value })}
                        style={inputStyle}
                      />
                    </div>
                    <div>
                      <label style={labelStyle}>Số điện thoại *</label>
                      <input
                        type="text"
                        required
                        placeholder="VD: 0909123456"
                        value={formData.sdtChuHang}
                        onChange={e => setFormData({ ...formData, sdtChuHang: e.target.value })}
                        style={inputStyle}
                      />
                    </div>
                  </div>
                )}
              </div>

              {/* === THÔNG TIN MÁY === */}
              <div style={{ position: 'relative' }}>
                <label style={labelStyle}>Dòng máy *</label>
                <div
                  style={{ ...inputStyle, cursor: 'pointer', display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}
                  onClick={() => setMoDropdownModel(!moDropdownModel)}
                >
                  <span style={{ color: formData.modelID ? '#1e293b' : '#94a3b8' }}>
                    {formData.modelID
                      ? (() => { const m = models.find(x => x.modelID.toString() === formData.modelID.toString()); return m ? `${m.tenModel} (${m.hang})` : '-- Chọn dòng máy --'; })()
                      : '-- Chọn dòng máy --'}
                  </span>
                  <span style={{ fontSize: '12px' }}>{moDropdownModel ? '▲' : '▼'}</span>
                </div>
                {moDropdownModel && (
                  <div style={{
                    position: 'absolute', top: '100%', left: 0, right: 0, zIndex: 100,
                    background: 'white', border: '1px solid #e2e8f0',
                    borderRadius: '6px', boxShadow: '0 10px 25px rgba(0,0,0,0.15)', maxHeight: 250, overflow: 'hidden',
                    display: 'flex', flexDirection: 'column'
                  }}>
                    <input
                      autoFocus
                      style={{ ...inputStyle, borderRadius: 0, borderBottom: '1px solid #e2e8f0' }}
                      placeholder="🔍 Tìm dòng máy..."
                      value={tuKhoaModel}
                      onChange={e => setTuKhoaModel(e.target.value)}
                      onClick={e => e.stopPropagation()}
                    />
                    <div style={{ overflowY: 'auto', maxHeight: 200 }}>
                      {models.filter(m =>
                        m.tenModel.toLowerCase().includes(tuKhoaModel.toLowerCase()) ||
                        (m.hang && m.hang.toLowerCase().includes(tuKhoaModel.toLowerCase()))
                      ).length === 0 ? (
                        <div style={{ padding: '12px', color: '#94a3b8', textAlign: 'center', fontSize: '13px' }}>Không tìm thấy dòng máy nào</div>
                      ) : models.filter(m =>
                        m.tenModel.toLowerCase().includes(tuKhoaModel.toLowerCase()) ||
                        (m.hang && m.hang.toLowerCase().includes(tuKhoaModel.toLowerCase()))
                      ).map(m => (
                        <div
                          key={m.modelID}
                          onClick={() => { setFormData({ ...formData, modelID: m.modelID.toString() }); setMoDropdownModel(false); setTuKhoaModel(''); }}
                          style={{
                            padding: '10px 12px', cursor: 'pointer', fontSize: '14px',
                            background: formData.modelID.toString() === m.modelID.toString() ? '#eff6ff' : 'transparent',
                            borderBottom: '1px solid #f1f5f9'
                          }}
                          onMouseEnter={e => e.target.style.background = '#eff6ff'}
                          onMouseLeave={e => e.target.style.background = formData.modelID.toString() === m.modelID.toString() ? '#eff6ff' : 'transparent'}
                        >
                          <strong>{m.tenModel}</strong>
                          <span style={{ color: '#64748b', marginLeft: 8, fontSize: '12px' }}>({m.hang})</span>
                        </div>
                      ))}
                    </div>
                  </div>
                )}
              </div>
              <div>
                <label style={labelStyle}>IMEI / Serial *</label>
                <input
                  type="text"
                  required
                  placeholder="VD: 354312098765432"
                  value={formData.imeiSerial}
                  onChange={e => setFormData({ ...formData, imeiSerial: e.target.value })}
                  style={inputStyle}
                />
              </div>

              {/* === GIÁ === */}
              <div>
                <label style={labelStyle}>
                  Giá bán trên web (VNĐ) *
                  <span style={tooltipStyle} title="Giá hiển thị cho khách mua trên website">❓</span>
                </label>
                <input
                  type="number"
                  required
                  min="0"
                  placeholder="VD: 5000000"
                  value={formData.giaBanNiemYet}
                  onChange={e => setFormData({ ...formData, giaBanNiemYet: e.target.value })}
                  style={inputStyle}
                />
                <small style={{ color: '#6b7280' }}>Giá khách mua sẽ thấy trên web</small>
              </div>

              {/* === HỢP ĐỒNG === */}
              <div>
                <label style={labelStyle}>% Hoa hồng shop</label>
                <input
                  type="number"
                  min="0"
                  max="100"
                  step="0.01"
                  value={formData.phanTramHoaHong}
                  onChange={e => setFormData({ ...formData, phanTramHoaHong: e.target.value })}
                  style={inputStyle}
                />
                <small style={{ color: '#6b7280' }}>Shop giữ lại khi bán được (mặc định 8%)</small>
              </div>
              <div>
                <label style={labelStyle}>Số ngày ký gửi</label>
                <input
                  type="number"
                  min="1"
                  value={formData.soNgayKyGui}
                  onChange={e => setFormData({ ...formData, soNgayKyGui: e.target.value })}
                  style={inputStyle}
                />
                <small style={{ color: '#6b7280' }}>Hết hạn → chủ hàng lấy máy về</small>
              </div>
              <div style={{ gridColumn: '1 / -1' }}>
                <label style={labelStyle}>Mô tả chi tiết tình trạng máy *</label>
                <textarea
                  required
                  rows={3}
                  placeholder="Tình trạng máy: pin 90%, xước nhẹ viền, full chức năng..."
                  value={formData.moTaChiTiet}
                  onChange={e => setFormData({ ...formData, moTaChiTiet: e.target.value })}
                  style={{ ...inputStyle, resize: 'vertical' }}
                />
              </div>
            </div>
            <div style={{ marginTop: '16px', display: 'flex', gap: '8px' }}>
              <button
                type="submit"
                className="btn"
                disabled={dangTao}
                style={{ background: 'var(--color-primary)', color: 'white', border: 'none' }}
              >
                {dangTao ? '⏳ Đang tạo...' : '✅ Lập hợp đồng'}
              </button>
              <button type="button" className="btn btn-ghost" onClick={() => setHienForm(false)}>
                Hủy
              </button>
            </div>
          </form>
        </div>
      )}

      {/* BỘ LỌC */}
      <div className="card" style={{ padding: '16px', marginBottom: '24px', background: 'white' }}>
        <div style={{ display: 'flex', gap: '12px', alignItems: 'center' }}>
          <label style={{ fontWeight: 600 }}>Lọc theo trạng thái:</label>
          <select
            value={trangThaiLoc}
            onChange={(e) => setTrangThaiLoc(e.target.value)}
            style={{ padding: '8px', borderRadius: '6px', border: '1px solid #e2e8f0' }}
          >
            <option value="">-- Tất cả hợp đồng --</option>
            <option value="1">Đang ký gửi</option>
            <option value="2">Đã bán xong</option>
            <option value="3">Hết hạn hợp đồng</option>
            <option value="4">Rút sớm</option>
          </select>
          <span style={{ fontSize: '13px', color: '#6b7280' }}>
            Hiển thị {danhSachHienThi.length} / {dsKyGui.length} hợp đồng
          </span>
        </div>
      </div>

      {/* BẢNG DỮ LIỆU */}
      <div className="card" style={{ background: 'white', padding: '0', overflow: 'hidden' }}>
        {dangTai ? (
          <div style={{ padding: '24px', textAlign: 'center' }}>Đang tải dữ liệu...</div>
        ) : (
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
              <thead>
                <tr style={{ background: '#f8fafc', borderBottom: '2px solid #e2e8f0' }}>
                  <th style={thStyle}>Mã HĐ</th>
                  <th style={thStyle}>Chủ hàng</th>
                  <th style={thStyle}>Sản phẩm</th>
                  <th style={thStyle}>Giá bán web</th>
                  <th style={thStyle}>Hoa hồng</th>
                  <th style={thStyle}>Thời hạn</th>
                  <th style={thStyle}>TT Hợp đồng</th>
                  <th style={thStyle}>TT Máy</th>
                  <th style={{ ...thStyle, textAlign: 'center' }}>Hành động</th>
                </tr>
              </thead>
              <tbody>
                {danhSachHienThi.length === 0 ? (
                  <tr>
                    <td colSpan="10" style={{ padding: '24px', textAlign: 'center', color: '#64748b' }}>
                      Không có hợp đồng ký gửi nào.
                    </td>
                  </tr>
                ) : (
                  danhSachHienThi.map((kg) => {
                    const config = TRANG_THAI_KY_GUI[kg.trangThai] || { nhan: 'Unknown', badge: 'badge-secondary' };
                    const conHan = new Date(kg.ngayHetHan) > new Date();
                    const trangThaiMayText = TRANG_THAI_MAY[kg.trangThaiMay] || 'N/A';

                    return (
                      <tr key={kg.hopDongID} style={{ borderBottom: '1px solid #e2e8f0' }}>
                        <td style={tdStyle}>
                          <span style={{ fontWeight: 700 }}>#{kg.hopDongID}</span>
                        </td>
                        <td style={tdStyle}>
                          <div style={{ fontWeight: 600 }}>{kg.tenChuHang || 'N/A'}</div>
                          <div style={{ fontSize: '12px', color: '#64748b' }}>ID: {kg.chuHangUserID}</div>
                        </td>
                        <td style={tdStyle}>
                          <div>{kg.tenModel}</div>
                          <div style={{ fontSize: '12px', color: '#64748b' }}>
                            IMEI: {kg.imeiSerial} | Item: {kg.itemID}
                          </div>
                        </td>
                        <td style={{ ...tdStyle, color: '#ef4444', fontWeight: 600 }}>
                          {formatGia(kg.giaBanNiemYet)}
                        </td>
                        <td style={tdStyle}>
                          <span style={{ fontWeight: 600 }}>{kg.phanTramHoaHong}%</span>
                        </td>
                        <td style={tdStyle}>
                          <div style={{ fontSize: '13px' }}>
                            {new Date(kg.ngayBatDau).toLocaleDateString('vi-VN')}
                          </div>
                          <div style={{ fontSize: '13px' }}>
                            → {new Date(kg.ngayHetHan).toLocaleDateString('vi-VN')}
                          </div>
                          {kg.trangThai === 1 && (
                            <div style={{ fontSize: '12px', color: conHan ? '#22c55e' : '#ef4444', fontWeight: 600 }}>
                              {conHan ? '✅ Còn hạn' : '⚠️ Đã hết hạn'}
                            </div>
                          )}
                        </td>
                        <td style={tdStyle}>
                          <span className={`badge ${config.badge}`}>{config.nhan}</span>
                        </td>
                        <td style={tdStyle}>
                          <span style={{
                            fontSize: '12px',
                            padding: '2px 8px',
                            borderRadius: '4px',
                            background: '#f1f5f9',
                            color: '#475569'
                          }}>
                            {trangThaiMayText}
                          </span>
                        </td>
                        <td style={{ ...tdStyle, textAlign: 'center' }}>
                          {kg.trangThai === 1 && (
                            <button
                              className="btn btn-sm"
                              style={{ background: '#ef4444', color: 'white', border: 'none', fontSize: '12px' }}
                              onClick={() => rutSom(kg.hopDongID)}
                            >
                              🔙 Rút sớm
                            </button>
                          )}
                          {kg.trangThai === 2 && (
                            <span style={{ fontSize: '12px', color: '#16a34a' }}>✔ Hoàn tất</span>
                          )}
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}

// ===== STYLE CHUNG =====
const thStyle = { padding: '12px 16px', fontSize: '13px', fontWeight: 600, whiteSpace: 'nowrap' };
const tdStyle = { padding: '12px 16px', fontSize: '14px' };
const labelStyle = { display: 'block', marginBottom: '4px', fontWeight: 600, fontSize: '14px' };
const inputStyle = {
  width: '100%', padding: '8px 12px', borderRadius: '6px',
  border: '1px solid #e2e8f0', fontSize: '14px', boxSizing: 'border-box'
};
const tooltipStyle = {
  cursor: 'help', marginLeft: '4px', fontSize: '12px', color: '#9ca3af'
};
