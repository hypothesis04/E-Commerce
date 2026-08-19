import { useState, useEffect } from 'react';
import { useNavigate, Link } from 'react-router-dom';
// Bỏ react-icons, dùng emoji thay thế cho đơn giản
import toast from 'react-hot-toast';
import api from '../api';
import { useAuth } from '../contexts/AuthContext';
import { formatGia } from '../components/ProductCard';
import { DANH_SACH_TINH, kmCuaTinh } from '../data/tinhThanh';

const VAN_CHUYEN = [
  { value: 2, label: 'Giao Hàng Nhanh (GHN)', moTa: 'Nhanh, giao 1-3 ngày' },
  { value: 3, label: 'Giao Hàng Tiết Kiệm (GHTK)', moTa: 'Tiết kiệm, giao 2-5 ngày' },
  { value: 4, label: 'J&T Express', moTa: 'Ổn định, giao 2-4 ngày' },
  { value: 5, label: 'Tự đến lấy tại shop', moTa: 'Miễn phí ship' },
];

const THANH_TOAN = [
  { value: 1, label: 'Thanh toán khi nhận hàng (COD)' },
  { value: 2, label: 'Chuyển khoản VNPay (thanh toán ngay)' },
];

// Phí ship = phí cơ bản + km(theo tỉnh) × đơn giá + phụ phí laptop. Khớp backend.
function tinhPhiShip(loai, tinh, coLaptop) {
  if (loai === 5) return 0;
  const km = kmCuaTinh(tinh); // km riêng của từng tỉnh
  let coBan, moiKm, phuLaptop;
  if (loai === 3) { coBan = 12000; moiKm = 22; phuLaptop = 15000; }       // GHTK
  else if (loai === 4) { coBan = 14000; moiKm = 25; phuLaptop = 18000; }  // J&T
  else { coBan = 15000; moiKm = 28; phuLaptop = 20000; }                  // GHN
  return coBan + km * moiKm + (coLaptop ? phuLaptop : 0);
}

// Đoán đơn có laptop không (qua tên model) — để tính phụ phí hàng nặng.
function coLaptopTrongGio(gio) {
  const tuKhoa = ['laptop','macbook','thinkpad','notebook','ultrabook','latitude','elitebook','probook','vivobook','zenbook','máy tính','may tinh'];
  return (gio || []).some(g => {
    const ten = (g.tenModel || '').toLowerCase();
    return tuKhoa.some(k => ten.includes(k));
  });
}

export default function DatHangPage() {
  const { user } = useAuth();
  const navigate = useNavigate();

  const [gioHang, setGioHang] = useState([]);
  const [diaChiList, setDiaChiList] = useState([]);
  const [diaChiChon, setDiaChiChon] = useState(null);
  const [vanChuyen, setVanChuyen] = useState(2);
  const [thanhToan, setThanhToan] = useState(1);
  const [maVoucher, setMaVoucher] = useState('');
  const [ghiChu, setGhiChu] = useState('');
  const [dangTai, setDangTai] = useState(true);
  const [dangDatHang, setDangDatHang] = useState(false);
  const [loiValidate, setLoiValidate] = useState(''); // hiện lỗi ngay trên nút
  const [popupVNPay, setPopupVNPay] = useState(null);  // { donHangID, soTien }
  const [dangXuLyTT, setDangXuLyTT] = useState(false);

  // ===== STATE VOUCHER =====
  const [giamGiaVoucher, setGiamGiaVoucher] = useState(0);
  const [thongBaoVoucher, setThongBaoVoucher] = useState('');
  const [dangKiemTraVoucher, setDangKiemTraVoucher] = useState(false);

  // ===== STATE ĐẶT CỌC =====
  const [datCocID, setDatCocID] = useState(null);       // lưu DatCocID sau khi cọc thành công — gắn vào đơn hàng
  const [thongTinCoc, setThongTinCoc] = useState(null);   // lưu thông tin chi tiết phiếu cọc để khấu trừ tiền

  const [hienFormDiaChi, setHienFormDiaChi] = useState(false);
  const [formDiaChi, setFormDiaChi] = useState({
    hoTenNguoiNhan: '', sdtNguoiNhan: '', diaChiChiTiet: '', quan: '', tinh: '',
  });

  const [donChuaThanhToan, setDonChuaThanhToan] = useState(null);

  useEffect(() => {
    if (!user) { navigate('/dang-nhap'); return; }
    taiDuLieu();
  }, [user]);

  const taiDuLieu = async () => {
    setDangTai(true);
    try {
      // Kiem tra neu dang co don cho thanh toan
      try {
        const resKiemTra = await api.get('/api/don-hang/kiem-tra-chua-thanh-toan');
        if (resKiemTra.data) {
          setDonChuaThanhToan(resKiemTra.data);
          setDangTai(false);
          return; // Dừng việc tải giỏ hàng vì phải xử lý đơn cũ trước
        }
      } catch (e) {
        console.error("Lỗi kiểm tra đơn pending:", e);
      }

      const [resGio, resDiaChi] = await Promise.all([
        api.get('/api/don-hang/gio-hang'),
        api.get('/api/tai-khoan/dia-chi'),
      ]);
      const spConBan = (resGio.data || []).filter(g => g.trangThaiSanPham === 2 || (g.trangThaiSanPham === 3 && g.daDatCocCuaToi));
      setGioHang(spConBan);
      const spCoCoc = spConBan.find(g => g.trangThaiSanPham === 3 && g.daDatCocCuaToi);
      if (spCoCoc) {
        try {
          const resCoc = await api.get('/api/giao-dich/dat-coc/cua-toi');
          const cocCuaSp = (resCoc.data || []).find(d => d.itemID === spCoCoc.itemID && d.trangThai === 1);
          if (cocCuaSp) {
            setDatCocID(cocCuaSp.datCocID);
            setThongTinCoc(cocCuaSp);
          }
        } catch (e) {
          console.error("Không lấy được danh sách cọc:", e);
        }
      }
      const dc = resDiaChi.data || [];
      setDiaChiList(dc);
      const macDinh = dc.find(x => x.laMacDinh) || dc[0];
      if (macDinh) setDiaChiChon(macDinh.diaChiID);
      else setHienFormDiaChi(true);
    } catch (err) {
      toast.error('Không tải được dữ liệu đặt hàng.');
    } finally {
      setDangTai(false);
    }
  };

  const themDiaChi = async () => {
    const { hoTenNguoiNhan, sdtNguoiNhan, diaChiChiTiet, quan, tinh } = formDiaChi;
    if (!hoTenNguoiNhan || !sdtNguoiNhan || !diaChiChiTiet || !quan || !tinh) {
      toast.error('Vui lòng điền đủ thông tin địa chỉ.');
      return;
    }
    try {
      const res = await api.post('/api/tai-khoan/dia-chi', { ...formDiaChi, laMacDinh: diaChiList.length === 0 });
      toast.success('Đã thêm địa chỉ.');
      setDiaChiList(prev => [...prev, res.data]);
      setDiaChiChon(res.data.diaChiID);
      setHienFormDiaChi(false);
      setLoiValidate('');
      setFormDiaChi({ hoTenNguoiNhan: '', sdtNguoiNhan: '', diaChiChiTiet: '', quan: '', tinh: '' });
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không thêm được địa chỉ.');
    }
  };

  const kiemTraVoucher = async () => {
    if (!maVoucher.trim()) {
      setGiamGiaVoucher(0);
      setThongBaoVoucher('');
      return;
    }
    setDangKiemTraVoucher(true);
    try {
      const res = await api.post('/api/don-hang/kiem-tra-voucher', {
        maVoucher: maVoucher.trim(),
        itemIDs: gioHang.map(g => g.itemID),
        loaiVanChuyen: vanChuyen,
        diaChiID: diaChiChon || 0
      });
      setGiamGiaVoucher(res.data.giaTriGiam);
      setThongBaoVoucher(res.data.thongBao);
    } catch (err) {
      setGiamGiaVoucher(0);
      setThongBaoVoucher(err.response?.data?.message || 'Lỗi kiểm tra voucher');
    } finally {
      setDangKiemTraVoucher(false);
    }
  };

  // Trả về chuỗi lỗi (rỗng = hợp lệ). Vừa toast vừa hiện chữ đỏ trên nút.
  const kiemTraTruocDat = () => {
    if (gioHang.length === 0) return 'Giỏ hàng trống, không có sản phẩm để đặt.';
    if (!diaChiChon) return 'Vui lòng chọn hoặc thêm địa chỉ giao hàng.';
    const dc = diaChiList.find(x => x.diaChiID === diaChiChon);
    if (!dc || !dc.hoTenNguoiNhan || !dc.sdtNguoiNhan || !dc.diaChiChiTiet || !dc.quan || !dc.tinh)
      return 'Địa chỉ giao hàng chưa đầy đủ thông tin.';
    if (!vanChuyen) return 'Vui lòng chọn phương thức vận chuyển.';
    if (!thanhToan) return 'Vui lòng chọn phương thức thanh toán.';
    return '';
  };

  const datHang = async () => {
    const loi = kiemTraTruocDat();
    if (loi) { setLoiValidate(loi); toast.error(loi); return; }
    setLoiValidate('');
    setDangDatHang(true);
    try {
      const resTao = await api.post('/api/don-hang/tao-don-vnpay', {
        itemIDs: gioHang.map(g => g.itemID),
        diaChiID: diaChiChon,
        maVoucher: maVoucher.trim() || null,
        diemSuDung: 0,
        phuongThucThanhToan: thanhToan,
        loaiVanChuyen: vanChuyen,
        ghiChu: ghiChu.trim() || null,
        datCocID: datCocID || null,  // gắn DatCocID nếu đã cọc trước (đơn COD > 40tr)
      });
      
      // Backend mới trả về { donHang: {}, paymentUrl: "..." }
      const don = resTao.data.donHang || resTao.data;
      
      if (resTao.data.paymentUrl) {
        // [Giải thích đồ án] Redirect sang VNPay: cho cả thanh toán full lẫn cọc COD > 20M
        window.location.href = resTao.data.paymentUrl;
      } else {
        toast.success('Đặt hàng thành công! Đơn đang chờ shop xử lý.');
        navigate('/don-hang/cua-toi');
      }
    } catch (err) {
      toast.error(err.response?.data?.message || 'Đặt hàng thất bại, vui lòng thử lại.');
    } finally {
      setDangDatHang(false);
    }
  };

  // Khách bấm "Đã chuyển khoản" -> xác nhận thanh toán giả lập -> đơn sang Đang giao.
  const daChuyenKhoan = async () => {
    setDangXuLyTT(true);
    try {
      await api.post(`/api/don-hang/${popupVNPay.donHangID}/thanh-toan-gia-lap`);
      toast.success('Đã nhận thanh toán! Đơn hàng đang được giao.');
      setPopupVNPay(null);
      navigate('/don-hang/cua-toi');
    } catch (err) {
      toast.error(err.response?.data?.message || 'Xác nhận thanh toán thất bại.');
    } finally {
      setDangXuLyTT(false);
    }
  };

  // Khách hủy giữa chừng -> gọi API hủy để NHẢ MÁY (tránh lần sau báo "máy bị giữ").
  const huyThanhToan = async () => {
    if (!confirm('Hủy đơn này? Máy sẽ được trả lại kho.')) return;
    setDangXuLyTT(true);
    try {
      await api.post(`/api/don-hang/${popupVNPay.donHangID}/huy`,
        JSON.stringify('Khách hủy khi thanh toán'), { headers: { 'Content-Type': 'application/json' } });
      toast('Đã hủy đơn.', { icon: 'ℹ️' });
    } catch (err) {
      // dù lỗi cũng đóng popup để không kẹt
    } finally {
      setPopupVNPay(null);
      setDangXuLyTT(false);
    }
  };

  const tongTienHang = gioHang.reduce((sum, g) => sum + g.giaHienTai, 0);
  const tinhGiaoHang = diaChiList.find(x => x.diaChiID === diaChiChon)?.tinh;
  const coLaptop = coLaptopTrongGio(gioHang);
  const phiShip = tinhGiaoHang ? tinhPhiShip(vanChuyen, tinhGiaoHang, coLaptop) : 0;
  const tienCocDaTra = thongTinCoc ? thongTinCoc.soTienCoc : 0;
  const tongCong = Math.max(0, tongTienHang + phiShip - giamGiaVoucher - tienCocDaTra);
  const diaChiDangChon = diaChiList.find(x => x.diaChiID === diaChiChon);

  // Nghiệp vụ COD > 20M: hiển thị thông tin cọc trên giao diện
  const tienCocCanDong = Math.max(300000, Math.min(1500000, Math.round(tongTienHang * 0.05)));
  const canCocCOD = thanhToan === 1 && tongTienHang > 20_000_000 && !datCocID;

  if (dangTai) {
    return (
      <div className="page-content"><div className="container">
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>Đặt hàng</h1>
        {[1, 2, 3].map(i => (
          <div key={i} className="skeleton" style={{ height: 90, marginBottom: 'var(--spacing-md)', borderRadius: 'var(--radius-lg)' }} />
        ))}
      </div></div>
    );
  }

  if (gioHang.length === 0 && !popupVNPay) {
    return (
      <div className="page-content"><div className="container">
        <div className="empty-state">
          <div className="empty-state__icon">🛒</div>
          <h3>Không có sản phẩm để đặt</h3>
          <p>Giỏ hàng của bạn đang trống hoặc sản phẩm đã được bán.</p>
          <Link to="/san-pham" className="btn btn-primary" style={{ marginTop: 'var(--spacing-md)' }}>Xem sản phẩm</Link>
        </div>
      </div></div>
    );
  }

  return (
    <div className="page-content"><div className="container">
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>Đặt hàng</h1>

      <div style={{ display: 'flex', gap: 'var(--spacing-xl)', alignItems: 'flex-start', flexWrap: 'wrap' }}>
        <div style={{ flex: 1, minWidth: 340 }}>
          <div className="card" style={{ padding: 'var(--spacing-lg)', marginBottom: 'var(--spacing-lg)' }}>
            <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)', display: 'flex', alignItems: 'center', gap: 8 }}>
              📍 Địa chỉ giao hàng
            </h3>
            {diaChiList.map(dc => (
              <label key={dc.diaChiID}
                style={{
                  display: 'block', padding: 'var(--spacing-md)', marginBottom: 'var(--spacing-sm)',
                  border: `2px solid ${diaChiChon === dc.diaChiID ? 'var(--color-primary-500)' : 'var(--color-border)'}`,
                  borderRadius: 'var(--radius-md)', cursor: 'pointer',
                }}>
                <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                  <input type="radio" name="diaChi" checked={diaChiChon === dc.diaChiID} onChange={() => { setDiaChiChon(dc.diaChiID); setLoiValidate(''); }} />
                  <strong>{dc.hoTenNguoiNhan}</strong>
                  <span style={{ color: 'var(--color-text-secondary)' }}>{dc.sdtNguoiNhan}</span>
                  {dc.laMacDinh && <span className="badge badge-info">Mặc định</span>}
                </div>
                <p style={{ marginLeft: 24, fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)' }}>
                  {dc.diaChiChiTiet}, {dc.quan}, {dc.tinh}
                </p>
              </label>
            ))}
            {!hienFormDiaChi ? (
              <button className="btn btn-ghost" onClick={() => setHienFormDiaChi(true)}
                style={{ marginTop: '8px', color: '#2563eb' }}>
                ➕ Thêm địa chỉ mới
              </button>
            ) : (
              <div style={{ marginTop: 'var(--spacing-md)', padding: 'var(--spacing-md)', background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)' }}>
                <div style={{ display: 'grid', gap: 'var(--spacing-sm)' }}>
                  <input className="form-input" placeholder="Họ tên người nhận" value={formDiaChi.hoTenNguoiNhan}
                    onChange={e => setFormDiaChi({ ...formDiaChi, hoTenNguoiNhan: e.target.value })} />
                  <input className="form-input" placeholder="Số điện thoại" value={formDiaChi.sdtNguoiNhan}
                    onChange={e => setFormDiaChi({ ...formDiaChi, sdtNguoiNhan: e.target.value })} />
                  <input className="form-input" placeholder="Số nhà, đường, phường/xã" value={formDiaChi.diaChiChiTiet}
                    onChange={e => setFormDiaChi({ ...formDiaChi, diaChiChiTiet: e.target.value })} />
                  <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
                    <input className="form-input" placeholder="Quận/Huyện" value={formDiaChi.quan}
                      onChange={e => setFormDiaChi({ ...formDiaChi, quan: e.target.value })} style={{ flex: 1 }} />
                    <select className="form-input" value={formDiaChi.tinh}
                      onChange={e => setFormDiaChi({ ...formDiaChi, tinh: e.target.value })} style={{ flex: 1 }}>
                      <option value="">-- Chọn Tỉnh/TP --</option>
                      {DANH_SACH_TINH.map(t => <option key={t.ten} value={t.ten}>{t.ten}</option>)}
                    </select>
                  </div>
                  <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
                    <button className="btn btn-primary" onClick={themDiaChi}>Lưu địa chỉ</button>
                    {diaChiList.length > 0 && <button className="btn btn-ghost" onClick={() => setHienFormDiaChi(false)}>Hủy</button>}
                  </div>
                </div>
              </div>
            )}
          </div>

          <div className="card" style={{ padding: 'var(--spacing-lg)', marginBottom: 'var(--spacing-lg)' }}>
            <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)', display: 'flex', alignItems: 'center', gap: 8 }}>
              🚚 Phương thức vận chuyển
            </h3>
            {!tinhGiaoHang ? (
              <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-sm)' }}>
                Chọn địa chỉ giao hàng để xem phí vận chuyển.
              </p>
            ) : (
              <>
                {VAN_CHUYEN.map(vc => {
                  const p = tinhPhiShip(vc.value, tinhGiaoHang, coLaptop);
                  const chon = vanChuyen === vc.value;
                  return (
                    <label key={vc.value}
                      style={{
                        display: 'flex', alignItems: 'center', justifyContent: 'space-between',
                        padding: 'var(--spacing-md)', marginBottom: 'var(--spacing-sm)', cursor: 'pointer',
                        border: `2px solid ${chon ? 'var(--color-primary-500)' : 'var(--color-border)'}`,
                        borderRadius: 'var(--radius-md)',
                        background: chon ? 'var(--color-primary-50, rgba(59,130,246,0.05))' : 'transparent',
                      }}>
                      <span style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
                        <input type="radio" name="vanChuyen" checked={chon} onChange={() => setVanChuyen(vc.value)} />
                        <span>
                          <span style={{ fontWeight: 600, display: 'block' }}>{vc.label}</span>
                          <span style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>{vc.moTa}</span>
                        </span>
                      </span>
                      <span style={{ fontSize: 'var(--font-size-md)', fontWeight: 700, color: p === 0 ? 'var(--color-success)' : 'var(--color-text-primary)' }}>
                        {p === 0 ? 'Miễn phí' : formatGia(p)}
                      </span>
                    </label>
                  );
                })}
                {coLaptop && vanChuyen !== 5 && (
                  <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginTop: 4 }}>
                    * Đơn có laptop/máy tính nên phụ phí hàng nặng đã được tính vào phí ship.
                  </p>
                )}
                {vanChuyen === 5 && (
                  <div style={{ marginTop: '12px', padding: '12px 16px', background: 'var(--color-primary-50, rgba(59,130,246,0.08))', border: '1px solid var(--color-primary-200, #bfdbfe)', borderRadius: 'var(--radius-md)', fontSize: 'var(--font-size-sm)' }}>
                    <p style={{ fontWeight: 600, color: 'var(--color-primary-700, #1d4ed8)', marginBottom: 4 }}>
                      📍 Địa chỉ nhận hàng tại cửa hàng:
                    </p>
                    <p style={{ margin: 0, color: 'var(--color-text-primary)' }}>
                      180 Cao Lỗ, Phường 4, Quận 8, TP. Hồ Chí Minh (STU)
                    </p>
                    <p style={{ margin: '4px 0 0 0', fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>
                      🕒 Giờ mở cửa: 8:00 - 21:00 (Tất cả các ngày trong tuần) — Vui lòng đưa Mã đơn hàng cho thu ngân khi tới nhận máy.
                    </p>
                  </div>
                )}
              </>
            )}
          </div>

          <div className="card" style={{ padding: 'var(--spacing-lg)' }}>
            <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)', display: 'flex', alignItems: 'center', gap: 8 }}>
              💳 Phương thức thanh toán
            </h3>
            {THANH_TOAN.map(tt => {
              const voHieuCOD = tt.value === 1 && tongTienHang > 100_000_000;
              return (
                <label key={tt.value} style={{ display: 'flex', alignItems: 'center', gap: 8, padding: 'var(--spacing-sm) 0', cursor: voHieuCOD ? 'not-allowed' : 'pointer', opacity: voHieuCOD ? 0.5 : 1 }}>
                  <input type="radio" name="thanhToan" disabled={voHieuCOD} checked={thanhToan === tt.value && !voHieuCOD} onChange={() => setThanhToan(tt.value)} />
                  {tt.label} {voHieuCOD && <span style={{ color: 'var(--color-danger, #ef4444)', fontSize: 12, fontWeight: 600 }}>(🚫 Đơn trên 100tr bắt buộc VNPay)</span>}
                </label>
              );
            })}

            {/* ĐƠN > 100M: CẢNH BÁO BẮT BUỘC VNPAY FULL */}
            {tongTienHang > 100_000_000 && (
              <div style={{
                marginTop: 'var(--spacing-md)', padding: 'var(--spacing-md)',
                background: 'rgba(239, 68, 68, 0.08)', border: '1px solid #ef4444',
                borderRadius: 'var(--radius-md)', fontSize: 'var(--font-size-sm)',
                color: '#991b1b', lineHeight: 1.6
              }}>
                <strong>🚫 Cảnh báo an toàn:</strong> Đơn hàng giá trị cực lớn (<strong>{formatGia(tongTienHang)}</strong> trên 100.000.000đ) không hỗ trợ giao hàng COD hoặc cọc lẻ.
                <br/>Vui lòng chọn <strong>Thanh toán trực tuyến VNPay (Full 100%)</strong> để xác nhận đơn hàng, hoặc liên hệ Hotline Shop: <strong>📞 0937 611 667</strong> để hỗ trợ hợp đồng trực tiếp.
              </div>
            )}

            {/* COD > 20M: thông báo sẽ tự động thu cọc qua VNPay khi bấm Đặt hàng */}
            {canCocCOD && tongTienHang <= 100_000_000 && (
              <div style={{
                marginTop: 'var(--spacing-md)', padding: 'var(--spacing-md)',
                background: 'rgba(37,99,235,0.06)', border: '1px solid #3b82f6',
                borderRadius: 'var(--radius-md)', fontSize: 'var(--font-size-sm)',
                color: '#1e40af', lineHeight: 1.6
              }}>
                <strong>💳 Lưu ý:</strong> Đơn hàng trên 20.000.000đ thanh toán COD sẽ cần <strong>đặt cọc {formatGia(tienCocCanDong)}</strong> qua VNPay trước khi đơn được xác nhận.
                <br/>Bấm <strong>"Đặt cọc & Đặt hàng COD"</strong> bên dưới, hệ thống sẽ tự động chuyển bạn sang VNPay để thanh toán cọc. Sau khi cọc xong, đơn hàng COD sẽ được tạo và giao bình thường.
              </div>
            )}

            {/* ĐÃ CỌC THÀNH CÔNG: hiện thông báo xanh */}
            {datCocID && thanhToan === 1 && (
              <div style={{
                marginTop: 'var(--spacing-md)', padding: 'var(--spacing-md)',
                background: 'rgba(34,197,94,0.08)', border: '1px solid var(--color-success)',
                borderRadius: 'var(--radius-md)', fontSize: 'var(--font-size-sm)',
                color: 'var(--color-success)', lineHeight: 1.6
              }}>
                ✅ <strong>Đã đặt cọc thành công!</strong> Tiền cọc đã được trừ vào tổng thanh toán.
              </div>
            )}
          </div>
        </div>

        <div style={{ width: 340, flexShrink: 0 }}>
          <div className="card" style={{ padding: 'var(--spacing-lg)' }}>
            <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Đơn hàng ({gioHang.length})</h3>
            {gioHang.map(g => (
              <div key={g.itemID} style={{ display: 'flex', justifyContent: 'space-between', gap: 8, marginBottom: 'var(--spacing-sm)', fontSize: 'var(--font-size-sm)' }}>
                <span style={{ color: 'var(--color-text-secondary)', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{g.tenModel}</span>
                <span style={{ fontWeight: 600, flexShrink: 0 }}>{formatGia(g.giaHienTai)}</span>
              </div>
            ))}

            <label className="form-label" style={{ marginTop: 'var(--spacing-md)' }}>Mã giảm giá</label>
            <div style={{ display: 'flex', gap: '8px', marginBottom: 'var(--spacing-md)' }}>
              <input className="form-input" placeholder="Nhập mã (VD: CHAOMUNG)" value={maVoucher}
                onChange={e => setMaVoucher(e.target.value)} style={{ flex: 1 }} />
              <button 
                className="btn btn-secondary" 
                onClick={kiemTraVoucher} 
                disabled={dangKiemTraVoucher || !maVoucher.trim() || gioHang.length === 0}
                style={{ whiteSpace: 'nowrap' }}
              >
                {dangKiemTraVoucher ? 'Đang kiểm tra...' : 'Áp dụng'}
              </button>
            </div>
            {thongBaoVoucher && (
              <div style={{ fontSize: 'var(--font-size-sm)', marginTop: '-8px', marginBottom: 'var(--spacing-md)', color: giamGiaVoucher > 0 ? 'var(--color-success)' : 'var(--color-danger)' }}>
                {thongBaoVoucher}
              </div>
            )}

            <label className="form-label">Ghi chú</label>
            <textarea className="form-input" placeholder="Ghi chú cho đơn hàng (tùy chọn)" value={ghiChu}
              onChange={e => setGhiChu(e.target.value)} rows={2} style={{ width: '100%', marginBottom: 'var(--spacing-md)', resize: 'vertical' }} />

            <div style={{ borderTop: '1px solid var(--color-border)', paddingTop: 'var(--spacing-md)' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 'var(--font-size-sm)', marginBottom: 6 }}>
                <span style={{ color: 'var(--color-text-secondary)' }}>Tiền hàng</span>
                <span>{formatGia(tongTienHang)}</span>
              </div>
              <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 'var(--font-size-sm)', marginBottom: 6 }}>
                <span style={{ color: 'var(--color-text-secondary)' }}>Phí vận chuyển</span>
                <span>{phiShip === 0 ? 'Miễn phí' : formatGia(phiShip)}</span>
              </div>
              {giamGiaVoucher > 0 && (
                <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 'var(--font-size-sm)', marginBottom: 6 }}>
                  <span style={{ color: 'var(--color-success)' }}>Mã giảm giá</span>
                  <span style={{ color: 'var(--color-success)' }}>- {formatGia(giamGiaVoucher)}</span>
                </div>
              )}
              {thongTinCoc && (
                <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 'var(--font-size-sm)', marginBottom: 6 }}>
                  <span style={{ color: 'var(--color-success)', fontWeight: 600 }}>🔒 Khấu trừ tiền cọc</span>
                  <span style={{ color: 'var(--color-success)', fontWeight: 700 }}>- {formatGia(thongTinCoc.soTienCoc)}</span>
                </div>
              )}
            </div>

            <div style={{ display: 'flex', justifyContent: 'space-between', paddingTop: 'var(--spacing-md)', marginTop: 6, borderTop: '2px solid var(--color-border)', fontSize: 'var(--font-size-lg)', fontWeight: 700 }}>
              <span>Tổng cộng</span>
              <span style={{ color: 'var(--color-danger)' }}>{formatGia(tongCong)}</span>
            </div>

            {loiValidate && (
              <p style={{ color: 'var(--color-danger)', fontSize: 'var(--font-size-sm)', marginTop: 'var(--spacing-sm)', textAlign: 'center' }}>
                ⚠️ {loiValidate}
              </p>
            )}

            <button className="btn btn-primary btn-lg" style={{ width: '100%', marginTop: 'var(--spacing-md)' }} onClick={datHang} disabled={dangDatHang}>
              {dangDatHang ? 'Đang xử lý...' : (
                thanhToan === 2 ? 'Thanh toán VNPay' : 
                canCocCOD ? `Đặt cọc ${formatGia(tienCocCanDong)} & Đặt hàng COD` : 
                'Đặt hàng (COD)'
              )}
            </button>
          </div>
        </div>
      </div>

      {/* MÀN CHUYỂN KHOẢN VNPAY (QR + STK) — KHÔNG đóng khi click ngoài */}
      {popupVNPay && (
        <div style={overlay}>
          <div className="card" style={{ maxWidth: 420, width: '100%', padding: 'var(--spacing-xl)', textAlign: 'center' }}>
            <div style={{ fontWeight: 700, color: 'var(--color-primary-600)', fontSize: 'var(--font-size-lg)', marginBottom: 4 }}>
              VNPay · Chuyển khoản
            </div>
            <p style={{ color: 'var(--color-text-secondary)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>
              Quét mã QR hoặc chuyển khoản theo thông tin dưới đây
            </p>

            {/* QR giả lập bằng ảnh QR sinh từ nội dung chuyển khoản */}
            <img
              src={`https://api.qrserver.com/v1/create-qr-code/?size=180x180&data=${encodeURIComponent(
                `VNPAY|STK:0937611667|Vo Hoang Truong|SoTien:${popupVNPay.soTien}|Don:${popupVNPay.donHangID}`
              )}`}
              alt="QR chuyển khoản"
              style={{ width: 180, height: 180, margin: '0 auto var(--spacing-md)', borderRadius: 'var(--radius-md)', border: '1px solid var(--color-border)' }}
            />

            <div style={{ background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', padding: 'var(--spacing-md)', marginBottom: 'var(--spacing-md)', textAlign: 'left' }}>
              <p style={{ fontSize: 'var(--font-size-sm)' }}><strong>Ngân hàng:</strong> Vietcombank</p>
              <p style={{ fontSize: 'var(--font-size-sm)' }}><strong>Chủ TK:</strong> SHOP DO CONG NGHE CU</p>
              <p style={{ fontSize: 'var(--font-size-sm)' }}><strong>Số TK:</strong> 0501234567890</p>
              <p style={{ fontSize: 'var(--font-size-sm)' }}><strong>Nội dung:</strong> DH{popupVNPay.donHangID}</p>
              <p style={{ fontSize: 'var(--font-size-md)', marginTop: 6 }}>
                <strong>Số tiền:</strong> <span style={{ color: 'var(--color-danger)', fontWeight: 700 }}>{formatGia(popupVNPay.soTien)}</span>
              </p>
            </div>

            <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginBottom: 'var(--spacing-md)' }}>
              * Đây là cổng thanh toán mô phỏng cho đồ án. Bấm "Tôi đã chuyển khoản" để hoàn tất.
            </p>

            <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
              <button className="btn btn-ghost" style={{ flex: 1, color: 'var(--color-danger)' }} onClick={huyThanhToan} disabled={dangXuLyTT}>
                Hủy đơn
              </button>
              <button className="btn btn-primary" style={{ flex: 2 }} onClick={daChuyenKhoan} disabled={dangXuLyTT}>
                {dangXuLyTT ? 'Đang xử lý...' : 'Tôi đã chuyển khoản'}
              </button>
            </div>
          </div>
        </div>
      )}


      
      {/* POPUP BÁO ĐƠN CHƯA THANH TOÁN */}
      {donChuaThanhToan && (
        <div style={overlay}>
          <div className="card" style={{ maxWidth: 450, width: '100%', padding: 'var(--spacing-xl)', textAlign: 'center' }}>
            <h2 style={{ marginBottom: 'var(--spacing-md)' }}>⚠️ Đơn hàng chờ thanh toán</h2>
            <p style={{ color: 'var(--color-text-secondary)', marginBottom: 'var(--spacing-md)' }}>
              Bạn đang có đơn hàng <strong>#{donChuaThanhToan.donHangID}</strong> chưa hoàn tất thanh toán VNPay. 
              Vui lòng xử lý đơn này trước khi đặt đơn mới.
            </p>
            <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
              <button className="btn btn-ghost" style={{ flex: 1, color: 'var(--color-danger)' }} 
                onClick={async () => {
                  try {
                    await api.post(`/api/don-hang/${donChuaThanhToan.donHangID}/huy`, JSON.stringify('Khách hủy đơn cũ đang treo'), { headers: { 'Content-Type': 'application/json' } });
                    toast.success('Đã hủy đơn cũ. Hãy tiếp tục mua sắm.');
                    setDonChuaThanhToan(null);
                    taiDuLieu();
                  } catch(e) {
                    toast.error('Lỗi khi hủy đơn cũ.');
                  }
                }}>
                Hủy đơn cũ ngay
              </button>
              <button className="btn btn-primary" style={{ flex: 1 }} onClick={() => navigate('/don-hang/cua-toi')}>
                Đến trang Đơn hàng
              </button>
            </div>
          </div>
        </div>
      )}
    </div></div>
  );
}

const overlay = { position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 };
