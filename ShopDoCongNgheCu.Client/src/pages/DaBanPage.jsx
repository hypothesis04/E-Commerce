import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
// Dùng emoji thay react-icons cho đơn giản
import api from '../api';
import { formatGia } from '../components/ProductCard';

// Trang "Đã bán" — trưng bày máy đã bán + đánh giá người mua, tạo niềm tin cho shop đồ cũ.
export default function DaBanPage() {
  const [list, setList] = useState([]);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get('/api/danh-gia/da-ban', { params: { soLuong: 30 } });
        setList(res.data || []);
      } catch (err) {
        console.error(err);
      } finally {
        setDangTai(false);
      }
    })();
  }, []);

  const sao = (n) => '★'.repeat(n) + '☆'.repeat(5 - n);

  return (
    <div className="page-content"><div className="container">
      <div style={{ marginBottom: 'var(--spacing-xl)' }}>
        <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, display: 'flex', alignItems: 'center', gap: 8 }}>
          💬 Khách hàng nói gì
        </h1>
        <p style={{ color: 'var(--color-text-secondary)', marginTop: 4 }}>
          Những chiếc máy đã được giao thành công và đánh giá thực tế từ người mua.
        </p>
      </div>

      {dangTai ? (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(280px, 1fr))', gap: 'var(--spacing-lg)' }}>
          {[1, 2, 3, 4, 5, 6].map(i => (
            <div key={i} className="skeleton" style={{ height: 260, borderRadius: 'var(--radius-lg)' }} />
          ))}
        </div>
      ) : list.length === 0 ? (
        <div className="empty-state">
          <div className="empty-state__icon">📦</div>
          <h3>Chưa có sản phẩm đã bán</h3>
          <p>Khi shop bán được máy, chúng sẽ xuất hiện ở đây kèm đánh giá của khách.</p>
          <Link to="/san-pham" className="btn btn-primary" style={{ marginTop: 'var(--spacing-md)' }}>Xem sản phẩm đang bán</Link>
        </div>
      ) : (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: 'var(--spacing-lg)' }}>
          {list.map((m) => (
            <div key={m.itemID} className="card" style={{ padding: 0, overflow: 'hidden', display: 'flex', flexDirection: 'column' }}>
              {/* Ảnh + nhãn Đã bán */}
              <div style={{ position: 'relative', aspectRatio: '4/3', background: 'var(--color-bg-page)', overflow: 'hidden' }}>
                {m.anhChinh ? (
                  <img src={m.anhChinh} alt={m.tenModel} style={{ width: '100%', height: '100%', objectFit: 'cover', filter: 'grayscale(0.15)' }} />
                ) : (
                  <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', height: '100%', color: 'var(--color-text-muted)' }}>Không có ảnh</div>
                )}
                <span className="badge badge-secondary" style={{ position: 'absolute', top: 10, left: 10, background: 'var(--color-text-primary)', color: '#fff' }}>
                  Đã bán
                </span>
              </div>

              {/* Thông tin */}
              <div style={{ padding: 'var(--spacing-md)', flex: 1, display: 'flex', flexDirection: 'column' }}>
                <div style={{ fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)' }}>{m.hang}</div>
                <div style={{ fontWeight: 600, marginBottom: 4 }}>{m.tenModel}</div>
                <div style={{ color: 'var(--color-danger)', fontWeight: 700, marginBottom: 'var(--spacing-sm)' }}>{formatGia(m.giaBan)}</div>

                {/* Đánh giá người mua */}
                {m.danhGia ? (
                  <div style={{ marginTop: 'auto', background: 'var(--color-bg-page)', borderRadius: 'var(--radius-md)', padding: 'var(--spacing-md)', border: '1px solid var(--color-border)' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                      <span style={{ fontSize: 'var(--font-size-sm)', fontWeight: 600 }}>{m.danhGia.tenNguoiDanhGia || 'Khách hàng'}</span>
                      <span style={{ color: 'var(--color-warning)', fontSize: 'var(--font-size-sm)' }}>{sao(m.danhGia.soSao)}</span>
                    </div>
                    {m.danhGia.noiDung && (
                      <p style={{ fontSize: 'var(--font-size-sm)', color: 'var(--color-text-primary)', marginTop: 6, lineHeight: 1.5, fontStyle: 'italic' }}>
                        "{m.danhGia.noiDung}"
                      </p>
                    )}
                    {/* Ảnh đính kèm của khách hàng (hỗ trợ 1 hoặc nhiều ảnh) */}
                    {(() => {
                      const images = (() => {
                        if (!m.danhGia.urlMedia) return [];
                        try {
                          if (m.danhGia.urlMedia.startsWith('[')) return JSON.parse(m.danhGia.urlMedia);
                          if (m.danhGia.urlMedia.includes(',')) return m.danhGia.urlMedia.split(',').map(s => s.trim());
                          return [m.danhGia.urlMedia];
                        } catch { return [m.danhGia.urlMedia]; }
                      })();
                      if (images.length === 0) return null;
                      return (
                        <div style={{ marginTop: 8 }}>
                          <div style={{ fontSize: 11, color: 'var(--color-text-muted)', marginBottom: 4 }}>📸 Ảnh trải nghiệm thực tế ({images.length}):</div>
                          <div style={{ display: 'grid', gridTemplateColumns: images.length > 1 ? 'repeat(auto-fit, minmax(70px, 1fr))' : '1fr', gap: 6 }}>
                            {images.map((imgUrl, i) => (
                              <img key={i} src={imgUrl} alt={`Ảnh đánh giá ${i + 1}`} 
                                style={{ width: '100%', height: images.length > 1 ? 80 : 150, objectFit: 'cover', borderRadius: 'var(--radius-md)', cursor: 'pointer', border: '1px solid var(--color-border)' }}
                                onClick={() => window.open(imgUrl, '_blank')}
                                title="Bấm để xem ảnh phóng to"
                              />
                            ))}
                          </div>
                        </div>
                      );
                    })()}
                    {m.danhGia.phanHoiShop && (
                      <div style={{ fontSize: 'var(--font-size-xs)', background: 'var(--color-bg-secondary, rgba(0,0,0,0.03))', padding: '6px 10px', borderRadius: 6, color: 'var(--color-primary-600)', marginTop: 8 }}>
                        <strong>Shop phản hồi:</strong> {m.danhGia.phanHoiShop}
                      </div>
                    )}
                  </div>
                ) : (
                  <div style={{ marginTop: 'auto', fontSize: 'var(--font-size-xs)', color: 'var(--color-text-muted)', fontStyle: 'italic' }}>
                    Người mua chưa để lại đánh giá
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div></div>
  );
}
