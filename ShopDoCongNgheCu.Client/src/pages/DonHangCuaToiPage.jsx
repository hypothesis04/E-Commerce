import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
// Dùng emoji thay react-icons cho đơn giản
import toast from 'react-hot-toast';
import api from '../api';
import { formatGia } from '../components/ProductCard';

// Nhãn trạng thái theo luồng: 1=Đang xử lý, 2=Đã xác nhận, 3=Đang đóng gói, 4=Đang giao, 5=Đã giao, 6=Hoàn tất, 7=Đã hủy, 8=Đang xử lý trả hàng, 9=Shop đề nghị hủy, 10=Đã hủy chờ hoàn tiền.
const TRANG_THAI_DON = {
  1: { label: 'Đang xử lý', class: 'badge-warning', icon: '⏳' },
  2: { label: 'Đã xác nhận', class: 'badge-info', icon: '✅' },
  3: { label: 'Đang chuẩn bị hàng', class: 'badge-info', icon: '📦' },
  4: { label: 'Đang giao hàng', class: 'badge-info', icon: '🚚' },
  5: { label: 'Đã giao thành công', class: 'badge-success', icon: '📬' },
  6: { label: 'Hoàn tất', class: 'badge-success', icon: '🎉' },
  7: { label: 'Đã hủy', class: 'badge-danger', icon: '❌' },
  8: { label: 'Đang xử lý trả hàng', class: 'badge-warning', icon: '↩️' },
  9: { label: 'Shop yêu cầu hủy', class: 'badge-warning', icon: '⚠️' },
  10: { label: 'Đã hủy - chờ hoàn tiền', class: 'badge-danger', icon: '💸' },
};

const LOAI_VAN_CHUYEN = {
  1: '🚀 Hỏa tốc (Shop giao)',
  2: '🚚 Giao hàng nhanh (GHN)',
  3: '📦 Giao hàng tiết kiệm (GHTK)',
  4: '🚛 J&T Express',
  5: '📍 Nhận tại cửa hàng (180 Cao Lỗ, Q8, TP.HCM)'
};

const PHUONG_THUC_TT = {
  1: '💵 Thanh toán khi nhận hàng (COD)',
  2: '💳 Thanh toán VNPay Online',
  3: '📱 Ví MoMo',
  4: '📱 Ví ZaloPay',
  5: '🏦 Trả góp 0%',
  6: '💵 Tiền mặt tại quầy',
  7: '🏦 Chuyển khoản tại quầy'
};

export const parseUrlMedia = (urlMedia) => {
  if (!urlMedia) return [];
  try {
    if (urlMedia.startsWith('[')) return JSON.parse(urlMedia);
    if (urlMedia.includes(',')) return urlMedia.split(',').map(s => s.trim());
    return [urlMedia];
  } catch {
    return [urlMedia];
  }
};

// SĐT shop cố định để khách liên hệ khi đơn có vấn đề.
const SDT_SHOP = '0909 123 456';

export default function DonHangCuaToiPage() {
  const [donHangs, setDonHangs] = useState([]);
  const [dangTai, setDangTai] = useState(true);
  const navigate = useNavigate();
  const [popupLienHe, setPopupLienHe] = useState(false);
  const [donChiTiet, setDonChiTiet] = useState(null); // Modal chi tiết đơn hàng
  const [danhGiaChiTiet, setDanhGiaChiTiet] = useState(null); // { chiTietDonHangID, tenModel }
  const [soSao, setSoSao] = useState(5);
  const [noiDungDG, setNoiDungDG] = useState('');
  const [urlMediasDG, setUrlMediasDG] = useState([]); // Mảng URL ảnh cũ
  const [filesAnhDG, setFilesAnhDG] = useState([]);   // Mảng File ảnh mới chọn
  const [previewsAnhDG, setPreviewsAnhDG] = useState([]); // Mảng xem trước blob
  const [dangGuiDG, setDangGuiDG] = useState(false);

  // Form trả hàng
  const [traHangChiTiet, setTraHangChiTiet] = useState(null); // Lưu item cần trả
  const [lyDoTra, setLyDoTra] = useState('1');
  const [moTaTra, setMoTaTra] = useState('');
  const [fileVideoTra, setFileVideoTra] = useState(null);
  const [dangGuiTraHang, setDangGuiTraHang] = useState(false);

  useEffect(() => { tai(); }, []);

  // Khách chọn nhiều file ảnh -> Tạo xem trước local
  const xuLyChonNhieuAnhDG = (e) => {
    const files = Array.from(e.target.files || []);
    if (files.length === 0) return;
    const selectedFiles = files.slice(0, 5); // Tối đa 5 ảnh
    setFilesAnhDG(selectedFiles);
    setPreviewsAnhDG(selectedFiles.map(f => URL.createObjectURL(f)));
  };

  // Khách phản hồi yêu cầu hủy của shop.
  const xacNhanHuy = async (don, dongY) => {
    if (dongY && !confirm(`Đồng ý hủy đơn #${don.donHangID}?`)) return;
    try {
      await api.post(`/api/don-hang/${don.donHangID}/xac-nhan-huy`, dongY,
        { headers: { 'Content-Type': 'application/json' } });
      toast.success(dongY ? 'Đã đồng ý hủy đơn.' : 'Đã giữ đơn, tiếp tục giao.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    }
  };

  // Gửi đánh giá cho 1 sản phẩm đã mua (Tải nhiều ảnh lên Cloudinary tại đây).
  const guiDanhGia = async () => {
    if (soSao < 1 || soSao > 5) { toast.error('Vui lòng chọn số sao.'); return; }
    setDangGuiDG(true);
    try {
      let finalUrls = [...urlMediasDG];

      // Upload các ảnh mới chọn lên Cloudinary song song
      if (filesAnhDG.length > 0) {
        const uploadPromises = filesAnhDG.map(async (file) => {
          const fd = new FormData();
          fd.append('file', file);
          const resUp = await api.post('/api/upload/anh?thuMuc=danh-gia', fd, {
            headers: { 'Content-Type': 'multipart/form-data' }
          });
          return resUp.data.url;
        });
        const newUploadedUrls = await Promise.all(uploadPromises);
        finalUrls = [...finalUrls, ...newUploadedUrls];
      }

      const urlMediaStr = finalUrls.length > 0 ? JSON.stringify(finalUrls) : null;

      await api.post('/api/danh-gia', {
        chiTietDonHangID: danhGiaChiTiet.chiTietDonHangID,
        soSao,
        noiDung: noiDungDG.trim() || null,
        urlMedia: urlMediaStr
      });
      toast.success('Cảm ơn bạn đã gửi đánh giá!');
      setDanhGiaChiTiet(null);
      setSoSao(5);
      setNoiDungDG('');
      setPreviewAnhDG('');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Gửi đánh giá thất bại.');
    } finally {
      setDangGuiDG(false);
    }
  };

  const guiYeuCauTraHang = async (e) => {
    e.preventDefault();
    setDangGuiTraHang(true);

    try {
      // 1. Upload video nếu khách có chọn file (không bắt buộc)
      let urlVideo = null;
      if (fileVideoTra) {
        const fd = new FormData();
        fd.append('file', fileVideoTra);
        const resUp = await api.post('/api/upload/anh?thuMuc=tra-hang', fd, { headers: { 'Content-Type': 'multipart/form-data' } });
        urlVideo = resUp.data.url;
      }

      // 2. Gửi yêu cầu trả
      await api.post('/api/giao-dich/tra-hang', {
        donHangID: traHangChiTiet.donHangID,
        itemID: traHangChiTiet.itemID,
        lyDo: parseInt(lyDoTra),
        moTaChiTiet: moTaTra,
        urlVideoDocKiem: urlVideo
      });

      toast.success('Gửi yêu cầu trả hàng thành công!');
      setTraHangChiTiet(null);
      setFileVideoTra(null);
      setMoTaTra('');
      tai(); // Tải lại danh sách
    } catch (err) {
      toast.error(err.response?.data?.message || 'Lỗi khi yêu cầu trả hàng.');
    } finally {
      setDangGuiTraHang(false);
    }
  };

  const tai = async () => {
    setDangTai(true);
    try {
      const res = await api.get('/api/don-hang/cua-toi');
      setDonHangs(res.data || []);
    } catch (err) {
      console.error('Lỗi tải đơn hàng:', err);
    } finally {
      setDangTai(false);
    }
  };

  // Khách hủy đơn — chỉ được khi đơn "Đang xử lý".
  const huyDon = async (don) => {
    const lyDo = prompt('Lý do hủy đơn (tùy chọn):') || 'Khách tự hủy';
    if (!confirm(`Xác nhận hủy đơn #${don.donHangID}?`)) return;
    try {
      await api.post(`/api/don-hang/${don.donHangID}/huy`, JSON.stringify(lyDo), { headers: { 'Content-Type': 'application/json' } });
      toast.success('Đã hủy đơn.');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Hủy đơn thất bại.');
    }
  };

  // Khách xác nhận đã nhận hàng — khi đơn "Đang giao".
  const xacNhanNhan = async (don) => {
    if (!confirm(`Xác nhận bạn đã nhận được đơn #${don.donHangID}?`)) return;
    try {
      await api.post(`/api/don-hang/${don.donHangID}/da-nhan`);
      toast.success('Đã xác nhận nhận hàng. Cảm ơn bạn!');
      tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Thao tác thất bại.');
    }
  };

  return (
    <div className="page-content">
      <div className="container" style={{ maxWidth: 800 }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>
          📋 Đơn hàng của tôi
        </h1>

        {dangTai ? (
          [1, 2, 3].map(i => (
            <div key={i} className="skeleton" style={{ height: 120, marginBottom: 'var(--spacing-md)', borderRadius: 'var(--radius-lg)' }} />
          ))
        ) : donHangs.length === 0 ? (
          <div className="empty-state">
            <div className="empty-state__icon">📋</div>
            <h3>Chưa có đơn hàng nào</h3>
            <p>Hãy mua sắm và quay lại đây nhé!</p>
            <Link to="/san-pham" className="btn btn-primary" style={{ marginTop: 'var(--spacing-md)' }}>Xem sản phẩm</Link>
          </div>
        ) : (
          donHangs.map((don) => {
            const tt = TRANG_THAI_DON[don.trangThaiDonHang] || { label: `TT ${don.trangThaiDonHang}`, class: 'badge-secondary', icon: '' };
            return (
              <div key={don.donHangID} className="card" style={{ padding: 'var(--spacing-lg)', marginBottom: 'var(--spacing-md)' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 'var(--spacing-md)' }}>
                  <div>
                    <span style={{ fontWeight: 600 }}>Đơn #{don.donHangID}</span>
                    <span style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginLeft: 'var(--spacing-sm)' }}>
                      {new Date(don.ngayTaoDon).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })}
                    </span>
                  </div>
                  <span className={`badge ${tt.class}`}>{tt.icon} {tt.label}</span>
                </div>

                {don.chiTiet?.map((ct) => (
                  <div key={ct.itemID} style={{
                    display: 'flex', justifyContent: 'space-between', alignItems: 'center',
                    padding: 'var(--spacing-sm) 0', borderTop: '1px solid var(--color-border)',
                  }}>
                    <div>
                      <span style={{ fontSize: 'var(--font-size-sm)', fontWeight: 500 }}>{ct.tenModel}</span>
                      {ct.imeiSnapshot && (
                        <span style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', marginLeft: 'var(--spacing-sm)' }}>
                          IMEI: {ct.imeiSnapshot}
                        </span>
                      )}
                    </div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 'var(--spacing-md)' }}>
                      <span style={{ fontWeight: 600, color: 'var(--color-danger)' }}>{formatGia(ct.giaThanhToanThucTe)}</span>
                      {/* Đơn Đã giao -> cho đánh giá từng máy và hiển thị nút trả hàng nếu còn hạn 7 ngày */}
                      {don.trangThaiDonHang === 5 && (
                        <>
                          <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px', color: ct.daDanhGia ? 'var(--color-primary-600)' : 'var(--color-warning)' }}
                            onClick={() => {
                              setDanhGiaChiTiet({ chiTietDonHangID: ct.chiTietDonHangID, tenModel: ct.tenModel, daDanhGia: ct.daDanhGia });
                              setSoSao(ct.soSaoDaDanhGia || 5);
                              setNoiDungDG(ct.noiDungDaDanhGia || '');
                              setUrlMediaDG(ct.urlMediaDaDanhGia || '');
                            }}>
                            {ct.daDanhGia ? `✏️ Sửa đánh giá (${ct.soSaoDaDanhGia}★)` : '⭐ Đánh giá'}
                          </button>
                          
                          {(() => {
                            if (!don.ngayGiao) return null;
                            const ngayHetHan = new Date(don.ngayGiao);
                            ngayHetHan.setDate(ngayHetHan.getDate() + 7);
                            const conHan = new Date() <= ngayHetHan;

                            if (conHan) {
                              const ngayConLai = Math.ceil((ngayHetHan - new Date()) / (1000 * 60 * 60 * 24));
                              return (
                                <button className="btn btn-outline" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px' }}
                                  title={`Còn ${ngayConLai} ngày để đổi trả`}
                                  onClick={() => setTraHangChiTiet({ donHangID: don.donHangID, itemID: ct.itemID, tenModel: ct.tenModel })}>
                                  🔄 Đổi trả ({ngayConLai} ngày)
                                </button>
                              );
                            } else {
                              return (
                                <button className="btn btn-outline" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px', opacity: 0.5, cursor: 'not-allowed' }}
                                  title="Đã qua 7 ngày đổi trả miễn phí">
                                  ❌ Hết hạn đổi trả
                                </button>
                              );
                            }
                          })()}
                        </>
                      )}
                    </div>
                  </div>
                ))}

                <div style={{
                  display: 'flex', justifyContent: 'space-between', alignItems: 'center',
                  paddingTop: 'var(--spacing-md)', marginTop: 'var(--spacing-sm)',
                  borderTop: '2px solid var(--color-border)',
                }}>
                  <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)' }}>
                    {don.maVanDon && <span>📦 MVĐ: {don.maVanDon}</span>}
                  </div>
                  <div style={{ textAlign: 'right' }}>
                    <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-secondary)' }}>
                      Tiền hàng: {formatGia(don.tongTienHang)}
                    </p>
                    <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-secondary)' }}>
                      Phí ship: {don.phiVanChuyen > 0 ? formatGia(don.phiVanChuyen) : 'Miễn phí'}
                    </p>
                    {don.giaTriGiamVoucher > 0 && (
                      <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-success)' }}>
                        Giảm voucher: -{formatGia(don.giaTriGiamVoucher)}
                      </p>
                    )}
                    {don.tienCocDaTra > 0 && (
                      <p style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-primary-600)', fontWeight: 600 }}>
                        Đã cọc qua VNPay: -{formatGia(don.tienCocDaTra)}
                      </p>
                    )}
                    <span style={{ fontSize: 'var(--font-size-lg)', fontWeight: 700 }}>
                      {don.phuongThucThanhToan === 1 && don.tienCocDaTra > 0 ? (
                        <>Còn lại thanh toán COD: <span style={{ color: 'var(--color-danger)' }}>{formatGia(don.tongThanhToan)}</span></>
                      ) : (
                        <>Tổng: <span style={{ color: 'var(--color-danger)' }}>{formatGia(don.tongThanhToan)}</span></>
                      )}
                    </span>
                  </div>
                </div>

                {/* NÚT THAO TÁC theo trạng thái */}
                <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginTop: 'var(--spacing-md)', flexWrap: 'wrap', justifyContent: 'flex-end', alignItems: 'center' }}>
                  <button className="btn btn-outline" style={{ fontSize: 'var(--font-size-xs)', padding: '6px 12px' }} onClick={() => setDonChiTiet(don)}>
                    🔍 Xem chi tiết
                  </button>

                  {/* Đang xử lý -> khách được hủy */}
                  {don.trangThaiDonHang === 1 && (
                    <button className="btn btn-ghost" style={{ color: 'var(--color-danger)', fontSize: 'var(--font-size-xs)' }} onClick={() => huyDon(don)}>
                      Hủy đơn
                    </button>
                  )}
                  {/* Đang giao -> báo cáo có vấn đề + xác nhận đã nhận */}
                  {don.trangThaiDonHang === 4 && (
                    <>
                      <button className="btn btn-ghost" style={{ color: 'var(--color-warning)', fontSize: 'var(--font-size-xs)' }} onClick={() => setPopupLienHe(true)}>
                        Báo cáo có vấn đề
                      </button>
                      <button className="btn btn-primary" style={{ fontSize: 'var(--font-size-xs)' }} onClick={() => xacNhanNhan(don)}>
                        Đã nhận hàng
                      </button>
                    </>
                  )}
                  {/* Shop yêu cầu hủy -> khách đồng ý / không hủy */}
                  {don.trangThaiDonHang === 9 && (
                    <div style={{ width: '100%', marginBottom: 'var(--spacing-sm)' }}>
                      <div style={{ padding: '12px', background: 'rgba(255, 171, 0, 0.1)', borderRadius: '8px', borderLeft: '4px solid var(--color-warning)', marginBottom: '8px' }}>
                        <span style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-warning)', fontWeight: 600 }}>
                          ⚠️ Shop đề nghị hủy đơn này. Bạn có đồng ý?
                        </span>
                        {don.ghiChuKhach && (
                          <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-secondary)', marginTop: '6px' }}>
                            <strong>Lý do từ shop:</strong> {don.ghiChuKhach}
                          </div>
                        )}
                        <div style={{ marginTop: '6px', fontSize: 'var(--font-size-sm)' }}>
                          📞 Liên hệ shop: <span style={{ color: 'var(--color-primary-600)', fontWeight: 600 }}>{SDT_SHOP}</span>
                        </div>
                      </div>
                      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', justifyContent: 'flex-end' }}>
                        <button className="btn btn-ghost" onClick={() => xacNhanHuy(don, false)}>Không hủy</button>
                        <button className="btn btn-primary" style={{ background: 'var(--color-danger)' }} onClick={() => xacNhanHuy(don, true)}>
                          Đồng ý hủy
                        </button>
                      </div>
                    </div>
                  )}
                  {/* Đã hủy chờ hoàn tiền / Đã hủy -> hiển thị hotline nhận lại tiền */}
                  {(don.trangThaiDonHang === 7 || don.trangThaiDonHang === 10) && (
                    <div style={{ width: '100%', padding: '14px 16px', background: 'rgba(239, 68, 68, 0.06)', borderRadius: '10px', borderLeft: '4px solid var(--color-danger)', marginTop: '8px' }}>
                      <div style={{ fontSize: 'var(--font-size-sm)', fontWeight: 700, color: '#991b1b', marginBottom: '4px' }}>
                        ❌ {don.trangThaiDonHang === 10 ? 'Đơn hàng đã hủy (Đang chờ hoàn tiền)' : 'Đơn hàng đã bị hủy'}
                      </div>
                      
                      {/* Hiển thị lý do hủy đơn lấy trực tiếp từ cột GhiChuKhach trong DB */}
                      <div style={{ fontSize: 'var(--font-size-sm)', color: '#b91c1c', fontWeight: 600, marginTop: '4px', marginBottom: '6px' }}>
                        📌 Lý do hủy: {don.ghiChuKhach || don.lyDoHuy || 'Shop hoặc người mua hủy đơn'}
                      </div>

                      <div style={{ fontSize: 'var(--font-size-sm)', color: '#374151', lineHeight: 1.6 }}>
                        Để nhận lại tiền hoàn hoặc hỗ trợ liên quan đến đơn hàng này, bạn vui lòng gọi trực tiếp cho Shop:
                      </div>
                      <div style={{ marginTop: '6px', fontSize: 'var(--font-size-md)', fontWeight: 700, color: '#2563eb' }}>
                        📞 Hotline nhận tiền: <span style={{ color: '#2563eb', fontWeight: 700 }}>{SDT_SHOP}</span>
                      </div>
                    </div>
                  )}
                  {/* Đơn đang xử lý trả hàng */}
                  {don.trangThaiDonHang === 8 && (
                    <div style={{ width: '100%', padding: '12px', background: 'rgba(255, 171, 0, 0.08)', borderRadius: '8px', borderLeft: '4px solid var(--color-warning)' }}>
                      <span style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-warning)', fontWeight: 600 }}>
                        ↩️ Đang xử lý trả hàng: Shop đang nhận lại thiết bị và đối chiếu IMEI.
                      </span>
                    </div>
                  )}
                  {/* Đã giao -> trả hàng + bảo hành */}
                  {don.trangThaiDonHang === 5 && (
                    <>
                      <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)' }} onClick={() => navigate('/tra-hang-cua-toi')}>
                        Lịch sử trả hàng
                      </button>
                      <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)' }} onClick={() => navigate('/bao-hanh-cua-toi')}>
                        Bảo hành
                      </button>
                    </>
                  )}
                </div>
              </div>
            );
          })
        )}
      </div>

      {/* MODAL CHI TIẾT ĐƠN HÀNG NÂNG CAO */}
      {donChiTiet && (
        <div style={{
          position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.6)',
          display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16
        }} onClick={() => setDonChiTiet(null)}>
          <div className="card" style={{
            maxWidth: 640, width: '100%', maxHeight: '90vh', overflowY: 'auto',
            padding: 'var(--spacing-xl)', borderRadius: '14px', boxShadow: 'var(--shadow-xl)'
          }} onClick={(e) => e.stopPropagation()}>
            {/* Header Modal */}
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '16px', borderBottom: '1px solid var(--color-border)', paddingBottom: '12px' }}>
              <div>
                <h2 style={{ fontSize: '1.25rem', fontWeight: 700, margin: 0 }}>
                  📄 Chi tiết Đơn hàng #{donChiTiet.donHangID}
                </h2>
                <span style={{ fontSize: '12px', color: 'var(--color-text-muted)' }}>
                  Ngày đặt: {new Date(donChiTiet.ngayTaoDon).toLocaleString('vi-VN')}
                </span>
              </div>
              <button className="btn btn-ghost" style={{ fontSize: '1.2rem', padding: '4px 8px' }} onClick={() => setDonChiTiet(null)}>✕</button>
            </div>

            {/* Trạng thái Tiến trình Order Timeline */}
            <div style={{ background: '#f8fafc', padding: '16px', borderRadius: '10px', marginBottom: '16px', border: '1px solid #e2e8f0' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '12px' }}>
                <span style={{ fontWeight: 600, fontSize: '0.9rem' }}>Trạng thái đơn hàng:</span>
                <span className={`badge ${(TRANG_THAI_DON[donChiTiet.trangThaiDonHang] || {}).class || 'badge-secondary'}`}>
                  {(TRANG_THAI_DON[donChiTiet.trangThaiDonHang] || {}).icon} {(TRANG_THAI_DON[donChiTiet.trangThaiDonHang] || {}).label || `Trạng thái ${donChiTiet.trangThaiDonHang}`}
                </span>
              </div>

              {/* Progress Steps (1->2->3->4->5) */}
              {[1, 2, 3, 4, 5].includes(donChiTiet.trangThaiDonHang) && (
                <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', position: 'relative', marginTop: '16px', padding: '0 4px' }}>
                  {[
                    { step: 1, name: 'Đặt hàng' },
                    { step: 2, name: 'Xác nhận' },
                    { step: 3, name: 'Đóng gói' },
                    { step: 4, name: 'Đang giao' },
                    { step: 5, name: 'Đã giao' }
                  ].map((s) => {
                    const daQua = donChiTiet.trangThaiDonHang >= s.step;
                    const dangLamLive = donChiTiet.trangThaiDonHang === s.step;
                    return (
                      <div key={s.step} style={{ textAlign: 'center', flex: 1, zIndex: 2 }}>
                        <div style={{
                          width: 28, height: 28, borderRadius: '50%', margin: '0 auto 6px',
                          background: daQua ? '#2563eb' : '#cbd5e1',
                          color: daQua ? 'white' : '#64748b', fontWeight: 700, fontSize: '12px',
                          display: 'flex', alignItems: 'center', justifyContent: 'center',
                          boxShadow: dangLamLive ? '0 0 0 4px rgba(37, 99, 235, 0.2)' : 'none'
                        }}>
                          {daQua ? '✓' : s.step}
                        </div>
                        <span style={{ fontSize: '11px', fontWeight: daQua ? 600 : 400, color: daQua ? '#1e293b' : '#94a3b8' }}>
                          {s.name}
                        </span>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>

            {/* Giao hàng & Người nhận */}
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px', marginBottom: '16px' }}>
              <div style={{ background: '#f8fafc', padding: '12px', borderRadius: '8px', border: '1px solid #e2e8f0', fontSize: '0.85rem' }}>
                <strong style={{ color: '#1e293b', display: 'block', marginBottom: '4px' }}>👤 Người nhận hàng</strong>
                <div style={{ fontWeight: 600 }}>{donChiTiet.tenNguoiNhan || 'Khách hàng'}</div>
                <div style={{ color: '#64748b' }}>SĐT: {donChiTiet.soDienThoaiNhan || 'N/A'}</div>
                <div style={{ color: '#64748b', marginTop: '4px' }}>
                  🏠 {donChiTiet.loaiVanChuyen === 5 ? 'Nhận tại cửa hàng: 180 Cao Lỗ, Phường 4, Quận 8, TP.HCM' : (donChiTiet.diaChiChiTiet || 'Địa chỉ giao hàng')}
                </div>
              </div>

              <div style={{ background: '#f8fafc', padding: '12px', borderRadius: '8px', border: '1px solid #e2e8f0', fontSize: '0.85rem' }}>
                <strong style={{ color: '#1e293b', display: 'block', marginBottom: '4px' }}>🚚 Vận chuyển & Thanh toán</strong>
                <div>{LOAI_VAN_CHUYEN[donChiTiet.loaiVanChuyen] || 'Giao hàng tiêu chuẩn'}</div>
                {donChiTiet.maVanDon && (
                  <div style={{ color: '#2563eb', fontWeight: 600, marginTop: '2px' }}>
                    📦 Mã vận đơn: {donChiTiet.maVanDon}
                  </div>
                )}
                <div style={{ marginTop: '6px', borderTop: '1px dashed #cbd5e1', paddingTop: '6px' }}>
                  <div>{PHUONG_THUC_TT[donChiTiet.phuongThucThanhToan] || 'Thanh toán COD'}</div>
                  <span className={`badge ${donChiTiet.trangThaiThanhToan === 2 ? 'badge-success' : 'badge-warning'}`} style={{ marginTop: '4px', fontSize: '10px' }}>
                    {donChiTiet.trangThaiThanhToan === 2 ? '✓ Đã thanh toán' : '⏳ Chờ thanh toán'}
                  </span>
                </div>
              </div>
            </div>

            {/* Danh sách sản phẩm trong đơn */}
            <div style={{ marginBottom: '16px' }}>
              <h4 style={{ fontSize: '0.9rem', fontWeight: 600, marginBottom: '8px' }}>🛒 Sản phẩm trong đơn</h4>
              <div style={{ border: '1px solid #e2e8f0', borderRadius: '8px', overflow: 'hidden' }}>
                {donChiTiet.chiTiet?.map((ct, idx) => (
                  <div key={ct.itemID || idx} style={{
                    display: 'flex', gap: '12px', alignItems: 'center', padding: '10px 12px',
                    borderBottom: idx === donChiTiet.chiTiet.length - 1 ? 'none' : '1px solid #e2e8f0',
                    background: 'white'
                  }}>
                    {ct.anhChinh && (
                      <img src={ct.anhChinh} alt="" style={{ width: 44, height: 44, objectFit: 'cover', borderRadius: '6px', border: '1px solid #e2e8f0' }} />
                    )}
                    <div style={{ flex: 1 }}>
                      <strong style={{ fontSize: '0.88rem', display: 'block' }}>{ct.tenModel}</strong>
                      {ct.imeiSnapshot && (
                        <span style={{ fontSize: '0.75rem', color: '#64748b' }}>IMEI/Serial: <strong>{ct.imeiSnapshot}</strong></span>
                      )}
                    </div>
                    <div style={{ fontWeight: 700, color: 'var(--color-danger)', fontSize: '0.9rem' }}>
                      {formatGia(ct.giaThanhToanThucTe)}
                    </div>
                  </div>
                ))}
              </div>
            </div>

            {/* Bảng chi tiết tổng tiền */}
            <div style={{ background: '#f8fafc', padding: '14px', borderRadius: '8px', border: '1px solid #e2e8f0', fontSize: '0.88rem' }}>
              <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px' }}>
                <span style={{ color: '#64748b' }}>Tiền hàng:</span>
                <span>{formatGia(donChiTiet.tongTienHang)}</span>
              </div>
              <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px' }}>
                <span style={{ color: '#64748b' }}>Phí vận chuyển:</span>
                <span>{donChiTiet.phiVanChuyen > 0 ? formatGia(donChiTiet.phiVanChuyen) : 'Miễn phí'}</span>
              </div>
              {donChiTiet.giaTriGiamVoucher > 0 && (
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px', color: 'var(--color-success)' }}>
                  <span>Voucher giảm giá:</span>
                  <span>-{formatGia(donChiTiet.giaTriGiamVoucher)}</span>
                </div>
              )}
              {donChiTiet.diemSuDung > 0 && (
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px', color: '#2563eb' }}>
                  <span>Điểm thưởng đã dùng:</span>
                  <span>-{donChiTiet.diemSuDung} điểm</span>
                </div>
              )}
              {donChiTiet.tienCocDaTra > 0 && (
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px', color: 'var(--color-primary-600)', fontWeight: 600 }}>
                  <span>Đã đặt cọc qua VNPay:</span>
                  <span>-{formatGia(donChiTiet.tienCocDaTra)}</span>
                </div>
              )}
              <div style={{
                display: 'flex', justifyContent: 'space-between', marginTop: '8px', paddingTop: '8px',
                borderTop: '2px solid #e2e8f0', fontSize: '1.05rem', fontWeight: 700
              }}>
                <span>{donChiTiet.phuongThucThanhToan === 1 && donChiTiet.tienCocDaTra > 0 ? 'Còn lại thanh toán COD:' : 'Tổng cộng:'}</span>
                <span style={{ color: 'var(--color-danger)' }}>{formatGia(donChiTiet.tongThanhToan)}</span>
              </div>
            </div>

            {/* Action footer */}
            <div style={{ marginTop: '16px', display: 'flex', justifyContent: 'flex-end', gap: '8px' }}>
              <button className="btn btn-primary" onClick={() => setDonChiTiet(null)}>Đóng</button>
            </div>
          </div>
        </div>
      )}

      {/* POPUP BÁO CÁO CÓ VẤN ĐỀ — hiện SĐT shop */}
      {popupLienHe && (
        <div
          style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }}
          onClick={() => setPopupLienHe(false)}
        >
          <div className="card" style={{ maxWidth: 380, width: '100%', padding: 'var(--spacing-xl)', textAlign: 'center' }} onClick={(e) => e.stopPropagation()}>
            <div style={{ fontSize: '2.5rem', marginBottom: 'var(--spacing-sm)' }}>📞</div>
            <h2 style={{ marginBottom: 'var(--spacing-sm)' }}>Liên hệ shop</h2>
            <p style={{ color: 'var(--color-text-secondary)', marginBottom: 'var(--spacing-md)' }}>
              Đơn hàng của bạn gặp vấn đề? Vui lòng gọi hoặc nhắn tin cho shop để được hỗ trợ:
            </p>
            <span style={{ display: 'block', fontSize: 'var(--font-size-xl)', fontWeight: 700, color: 'var(--color-primary-600)', marginBottom: 'var(--spacing-lg)' }}>
              {SDT_SHOP}
            </span>
            <button className="btn btn-primary" style={{ width: '100%' }} onClick={() => setPopupLienHe(false)}>Đóng</button>
          </div>
        </div>
      )}

      {/* POPUP FORM ĐÁNH GIÁ */}
      {danhGiaChiTiet && (
        <div
          style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }}
          onClick={() => setDanhGiaChiTiet(null)}
        >
          <div className="card" style={{ maxWidth: 440, width: '100%', padding: 'var(--spacing-xl)' }} onClick={(e) => e.stopPropagation()}>
            <h2 style={{ marginBottom: 4 }}>{danhGiaChiTiet.daDanhGia ? '✏️ Cập nhật đánh giá' : '⭐ Đánh giá sản phẩm'}</h2>
            <p style={{ color: 'var(--color-text-secondary)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>
              {danhGiaChiTiet.tenModel}
            </p>

            {/* Chọn sao */}
            <div style={{ display: 'flex', gap: 6, justifyContent: 'center', marginBottom: 'var(--spacing-md)' }}>
              {[1, 2, 3, 4, 5].map((n) => (
                <button key={n} onClick={() => setSoSao(n)}
                  style={{ background: 'none', border: 'none', cursor: 'pointer', fontSize: '2rem', lineHeight: 1, color: n <= soSao ? 'var(--color-warning)' : 'var(--color-border)' }}>
                  ★
                </button>
              ))}
            </div>

            <label className="form-label">Nhận xét của bạn (tùy chọn)</label>
            <textarea className="form-input" rows={3} placeholder="Máy dùng thế nào, đúng mô tả không, pin ra sao..."
              value={noiDungDG} onChange={(e) => setNoiDungDG(e.target.value)}
              style={{ width: '100%', marginBottom: 'var(--spacing-md)', resize: 'vertical' }} />

            {/* Đính kèm ảnh thực tế */}
            <div style={{ marginBottom: 'var(--spacing-md)' }}>
              <label className="form-label">📸 Ảnh thực tế sản phẩm (tối đa 5 ảnh)</label>
              <input type="file" accept="image/*" multiple onChange={xuLyChonNhieuAnhDG} className="form-input" style={{ width: '100%', fontSize: 'var(--font-size-xs)' }} disabled={dangGuiDG} />
              
              {(previewsAnhDG.length > 0 || urlMediasDG.length > 0) && (
                <div style={{ marginTop: 10, display: 'flex', gap: 8, flexWrap: 'wrap' }}>
                  {/* Ảnh mới chọn */}
                  {previewsAnhDG.map((src, idx) => (
                    <div key={`new-${idx}`} style={{ position: 'relative', width: 65, height: 65, borderRadius: 8, overflow: 'hidden', border: '2px solid var(--color-primary-600)' }}>
                      <img src={src} alt="Mới" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                      <button onClick={() => {
                        const nextF = filesAnhDG.filter((_, i) => i !== idx);
                        const nextP = previewsAnhDG.filter((_, i) => i !== idx);
                        setFilesAnhDG(nextF);
                        setPreviewsAnhDG(nextP);
                      }} type="button" 
                        style={{ position: 'absolute', top: 2, right: 2, background: 'rgba(0,0,0,0.6)', color: '#fff', border: 'none', borderRadius: '50%', width: 18, height: 18, cursor: 'pointer', fontSize: 11, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>×</button>
                    </div>
                  ))}
                  
                  {/* Ảnh đã có từ trước */}
                  {urlMediasDG.map((src, idx) => (
                    <div key={`old-${idx}`} style={{ position: 'relative', width: 65, height: 65, borderRadius: 8, overflow: 'hidden', border: '1px solid var(--color-border)' }}>
                      <img src={src} alt="Cũ" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                      <button onClick={() => {
                        setUrlMediasDG(urlMediasDG.filter((_, i) => i !== idx));
                      }} type="button" 
                        style={{ position: 'absolute', top: 2, right: 2, background: 'rgba(0,0,0,0.6)', color: '#fff', border: 'none', borderRadius: '50%', width: 18, height: 18, cursor: 'pointer', fontSize: 11, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>×</button>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
              <button className="btn btn-ghost" style={{ flex: 1 }} onClick={() => setDanhGiaChiTiet(null)} disabled={dangGuiDG}>Hủy</button>
              <button className="btn btn-primary" style={{ flex: 2 }} onClick={guiDanhGia} disabled={dangGuiDG}>
                {dangGuiDG ? '⏳ Đang lưu & Upload...' : 'Gửi đánh giá'}
              </button>
            </div>
          </div>
        </div>
      )}

      {/* POPUP FORM TRẢ HÀNG */}
      {traHangChiTiet && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(15,23,42,0.5)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000, padding: 16 }}>
          <div className="card" style={{ maxWidth: 500, width: '100%', padding: 'var(--spacing-xl)' }}>
            <h2 style={{ marginBottom: 4 }}>Yêu cầu Trả hàng</h2>
            <p style={{ color: 'var(--color-text-secondary)', fontSize: 'var(--font-size-sm)', marginBottom: 'var(--spacing-md)' }}>
              {traHangChiTiet.tenModel}
            </p>

            <form onSubmit={guiYeuCauTraHang}>
              <div style={{marginBottom:'1rem'}}>
                <label className="form-label">Lý do trả hàng</label>
                <select className="form-input" value={lyDoTra} onChange={e => setLyDoTra(e.target.value)} style={{width:'100%'}}>
                  <option value="1">Lỗi nguồn</option>
                  <option value="2">Lỗi màn hình</option>
                  <option value="3">Sai mô tả</option>
                  <option value="4">Lý do khác</option>
                </select>
              </div>

              <div style={{marginBottom:'1rem'}}>
                <label className="form-label">Chi tiết lỗi gặp phải</label>
                <textarea required className="form-input" rows={3} value={moTaTra} onChange={e => setMoTaTra(e.target.value)} style={{width:'100%'}} placeholder="Mô tả rõ tình trạng máy..." />
              </div>

              <div style={{marginBottom:'1rem'}}>
                <label className="form-label">Video chứng minh (Tùy chọn)</label>
                <input type="file" accept="video/mp4,video/webm" className="form-input" style={{width:'100%'}} onChange={e => setFileVideoTra(e.target.files[0])} />
                <small style={{color:'var(--color-text-muted)'}}>Nếu có video quay lúc bóc hàng hoặc quay rõ tình trạng lỗi, hãy đính kèm để được xử lý nhanh hơn.</small>
              </div>

              <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
                <button type="button" className="btn btn-ghost" style={{ flex: 1 }} onClick={() => setTraHangChiTiet(null)} disabled={dangGuiTraHang}>Hủy</button>
                <button type="submit" className="btn btn-primary" style={{ flex: 2 }} disabled={dangGuiTraHang}>
                  {dangGuiTraHang ? 'Đang gửi...' : 'Gửi yêu cầu'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
