import { useState, useEffect } from 'react';
// Dùng emoji thay react-icons cho đơn giản
import api from '../../api';
import { formatGia } from '../../components/ProductCard';

// Trang Tổng quan (Dashboard) — số liệu dạng THẺ, không dùng chart (theo quyết định giữ đơn giản).
export default function AdminDashboard() {
  const [tk, setTk] = useState(null);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => { tai(); }, []);

  const tai = async () => {
    setDangTai(true);
    try {
      const res = await api.get('/api/quan-tri/thong-ke');
      setTk(res.data);
    } catch (err) {
      console.error(err);
    } finally {
      setDangTai(false);
    }
  };

  if (dangTai) {
    return (
      <div>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>Tổng quan</h1>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(220px, 1fr))', gap: 'var(--spacing-md)' }}>
          {[1, 2, 3, 4].map((i) => (
            <div key={i} className="skeleton" style={{ height: 110, borderRadius: 'var(--radius-lg)' }} />
          ))}
        </div>
      </div>
    );
  }

  if (!tk) return <p>Không tải được số liệu.</p>;

  // Các thẻ số liệu chính.
  const the = [
    { label: 'Doanh thu tháng này', value: formatGia(tk.doanhThuThang), icon: '💰', mau: 'var(--color-primary-600)' },
    { label: 'Doanh thu tổng', value: formatGia(tk.doanhThuTong), icon: '💵', mau: 'var(--color-success)' },
    { label: 'Đơn trong tháng', value: tk.soDonThang, icon: '🛍️', mau: 'var(--color-primary-600)' },
    { label: 'Đơn chờ xử lý', value: tk.soDonChoXuLy, icon: '🕒', mau: 'var(--color-warning)' },
    { label: 'Bảo hành chờ xử lý', value: tk.soBaoHanhChoXuLy, icon: '🔧', mau: 'var(--color-danger)' },
    { label: 'Trả hàng chờ xử lý', value: tk.soTraHangChoXuLy, icon: '🔄', mau: 'var(--color-danger)' },
    { label: 'Sản phẩm đang bán', value: tk.soSanPhamDangBan, icon: '📦', mau: 'var(--color-primary-600)' },
    { label: 'Hàng chờ kiểm tra', value: tk.soSanPhamChoKiemTra, icon: '🔍', mau: 'var(--color-warning)' },
    { label: 'Khách hàng', value: tk.soKhachHang, icon: '👥', mau: 'var(--color-primary-600)' },
    { label: 'Quản trị viên', value: tk.soNhanVien, icon: '🛡️', mau: 'var(--color-text-secondary)' },
  ];

  const TEN_TRANG_THAI = {
    1: 'Chờ thanh toán', 2: 'Đã xác nhận', 3: 'Đang chuẩn bị', 4: 'Đang giao',
    5: 'Đã giao', 6: 'Hoàn tất', 7: 'Đã hủy', 8: 'Xử lý trả hàng',
    9: 'Chờ khách xác nhận hủy', 10: 'Đã hủy - chờ hoàn tiền'
  };

  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-xl)' }}>Tổng quan</h1>

      {/* THẺ SỐ LIỆU */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(220px, 1fr))', gap: 'var(--spacing-md)', marginBottom: 'var(--spacing-xl)' }}>
        {the.map((t, i) => (
          <div key={i} className="card" style={{ padding: 'var(--spacing-lg)' }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: 8, color: t.mau, fontSize: '1.4rem', marginBottom: 8 }}>
              {t.icon}
            </div>
            <div style={{ fontSize: 'var(--font-size-xl)', fontWeight: 800, color: 'var(--color-text-primary)' }}>{t.value}</div>
            <div style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-muted)', marginTop: 4 }}>{t.label}</div>
          </div>
        ))}
      </div>

      <div style={{ display: 'flex', gap: 'var(--spacing-xl)', flexWrap: 'wrap', alignItems: 'flex-start' }}>
        {/* TOP BÁN CHẠY */}
        <div className="card" style={{ padding: 'var(--spacing-lg)', flex: 1, minWidth: 320 }}>
          <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Top sản phẩm bán chạy</h3>
          {tk.topBanChay.length === 0 ? (
            <p style={{ color: 'var(--color-text-muted)' }}>Chưa có dữ liệu bán hàng.</p>
          ) : (
            tk.topBanChay.map((m, i) => (
              <div key={i} style={{ display: 'flex', justifyContent: 'space-between', padding: '8px 0', borderBottom: i < tk.topBanChay.length - 1 ? '1px solid var(--color-border)' : 'none' }}>
                <span>{i + 1}. {m.tenModel}</span>
                <span style={{ fontWeight: 600 }}>{m.soLuongBan} máy · {formatGia(m.doanhThu)}</span>
              </div>
            ))
          )}
        </div>

        {/* DOANH THU 6 THÁNG (dạng khối, không chart) */}
        <div className="card" style={{ padding: 'var(--spacing-lg)', flex: 1, minWidth: 320 }}>
          <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Doanh thu 6 tháng gần nhất</h3>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(140px, 1fr))', gap: 'var(--spacing-sm)' }}>
            {tk.doanhThu6Thang.map((d, i) => (
              <div key={i} style={{ 
                padding: 'var(--spacing-md)', 
                background: i === 0 ? 'var(--color-primary-50)' : 'var(--color-bg-page)', 
                border: i === 0 ? '1px solid var(--color-primary-300)' : '1px solid var(--color-border)',
                borderRadius: 'var(--radius-md)', 
                textAlign: 'center' 
              }}>
                <div style={{ fontSize: 'var(--font-size-sm)', color: i === 0 ? 'var(--color-primary-700)' : 'var(--color-text-muted)', fontWeight: i === 0 ? 600 : 500, marginBottom: 8 }}>
                  {i === 0 ? `Tháng hiện tại (${d.thang})` : `Tháng ${d.thang}`}
                </div>
                <div style={{ fontSize: 'var(--font-size-lg)', fontWeight: 700, color: i === 0 ? 'var(--color-primary-600)' : 'var(--color-text-primary)', marginBottom: 4 }}>
                  {formatGia(d.doanhThu)}
                </div>
                <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-secondary)' }}>
                  {d.soDon} đơn hàng
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* PHÂN BỐ TRẠNG THÁI ĐƠN */}
      <div className="card" style={{ padding: 'var(--spacing-lg)', marginTop: 'var(--spacing-xl)' }}>
        <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Đơn hàng theo trạng thái</h3>
        <div style={{ display: 'flex', gap: 'var(--spacing-md)', flexWrap: 'wrap' }}>
          {tk.phanBoTrangThaiDon.map((p, i) => (
            <div key={i} style={{ padding: '10px 16px', background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', minWidth: 130 }}>
              <div style={{ fontSize: 'var(--font-size-xl)', fontWeight: 700 }}>{p.soLuong}</div>
              <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>{TEN_TRANG_THAI[p.trangThai] || `TT ${p.trangThai}`}</div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
