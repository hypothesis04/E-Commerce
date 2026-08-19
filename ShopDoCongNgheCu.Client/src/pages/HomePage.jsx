import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../api';
import ProductCard from '../components/ProductCard';

// =====================================================================
// TRANG CHỦ (HomePage)
// =====================================================================
// Hiển thị:
// 1. Banner giới thiệu shop
// 2. Thanh đặc điểm nổi bật (kiểm tra 21 bước, đổi trả 7 ngày, ...)
// 3. Danh mục sản phẩm (lấy từ API)
// 4. Sản phẩm nổi bật (lấy 8 sản phẩm mới nhất từ API)

export default function HomePage() {
  // State lưu danh sách sản phẩm nổi bật
  const [sanPhams, setSanPhams] = useState([]);
  // State lưu danh sách danh mục
  const [danhMucs, setDanhMucs] = useState([]);
  // State đang tải dữ liệu hay không
  const [dangTai, setDangTai] = useState(true);

  // Gọi API lấy dữ liệu khi trang vừa được mở
  useEffect(() => {
    const layDuLieu = async () => {
      try {
        // Gọi 2 API cùng lúc bằng Promise.all (nhanh hơn gọi tuần tự)
        const [spRes, dmRes] = await Promise.all([
          api.get('/api/san-pham?kichThuocTrang=8&sapXep=gia_desc'),
          api.get('/api/danh-muc'),
        ]);
        setSanPhams(spRes.data.danhSach || []);
        setDanhMucs(dmRes.data || []);
      } catch (err) {
        console.error('Lỗi tải dữ liệu trang chủ:', err);
      } finally {
        setDangTai(false);
      }
    };
    layDuLieu();
  }, []);

  return (
    <div className="page-content">
      <div className="container">

        {/* ===== BANNER GIỚI THIỆU ===== */}
        <section className="hero">
          <div className="hero__content">
            <h1 className="hero__title">
              Đồ Công Nghệ Cũ<br />
              <span style={{ opacity: 0.8 }}>Chất Lượng Như Mới</span>
            </h1>
            <p className="hero__subtitle">
              Laptop, điện thoại đã qua sử dụng — kiểm tra 21 bước, cam kết sạch iCloud,
              bảo hành rõ ràng. Tiết kiệm đến 40% so với mua mới.
            </p>
            <div className="hero__actions">
              <Link to="/san-pham" className="btn btn-primary btn-lg">
                Xem sản phẩm
              </Link>
            </div>
          </div>
        </section>

        {/* ===== ĐẶC ĐIỂM NỔI BẬT ===== */}
        <section className="features-bar">
          <div className="feature-item">
            <div className="feature-item__icon">🛡️</div>
            <div className="feature-item__text">
              <h4>Kiểm tra 21 bước</h4>
              <p>Mỗi máy đều qua quy trình kiểm tra nghiêm ngặt</p>
            </div>
          </div>
          <div className="feature-item">
            <div className="feature-item__icon">🔄</div>
            <div className="feature-item__text">
              <h4>Đổi trả 7 ngày</h4>
              <p>Hoàn tiền 100% nếu phát hiện lỗi kỹ thuật</p>
            </div>
          </div>
          <div className="feature-item">
            <div className="feature-item__icon">🚚</div>
            <div className="feature-item__text">
              <h4>Giao hàng toàn quốc</h4>
              <p>Miễn phí ship cho đơn từ 15 triệu</p>
            </div>
          </div>
          <div className="feature-item">
            <div className="feature-item__icon">✨</div>
            <div className="feature-item__text">
              <h4>Bảo hành 6 tháng</h4>
              <p>Bảo hành phần cứng toàn diện</p>
            </div>
          </div>
        </section>

        {/* ===== DANH MỤC SẢN PHẨM ===== */}
        {danhMucs.length > 0 && (
          <section style={{ marginBottom: '32px' }}>
            <div className="section-heading">
              <h2>Danh mục sản phẩm</h2>
            </div>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(160px, 1fr))', gap: '12px' }}>
              {danhMucs.map((dm) => (
                <Link
                  key={dm.danhMucID}
                  to={`/san-pham?danhMucID=${dm.danhMucID}`}
                  className="feature-item"
                  style={{ textDecoration: 'none', cursor: 'pointer' }}
                >
                  {/* Nếu danh mục có hình ảnh thì hiện */}
                  {dm.hinhAnh && (
                    <div className="feature-item__icon">
                      <img src={dm.hinhAnh} alt={dm.tenDanhMuc} style={{ width: 24, height: 24 }} />
                    </div>
                  )}
                  <div className="feature-item__text">
                    <h4>{dm.tenDanhMuc}</h4>
                  </div>
                </Link>
              ))}
            </div>
          </section>
        )}

        {/* ===== SẢN PHẨM NỔI BẬT ===== */}
        <section>
          <div className="section-heading">
            <h2>Sản phẩm nổi bật</h2>
            <Link to="/san-pham" className="view-all">
              Xem tất cả →
            </Link>
          </div>

          {/* Nếu đang tải: hiện skeleton. Nếu có sản phẩm: hiện grid. Nếu không: hiện thông báo trống */}
          {dangTai ? (
            <div className="product-grid">
              {[1, 2, 3, 4].map((i) => (
                <div key={i} className="card">
                  <div className="skeleton" style={{ width: '100%', aspectRatio: '4/3' }} />
                  <div style={{ padding: '12px' }}>
                    <div className="skeleton" style={{ height: 14, width: '60%', marginBottom: 8 }} />
                    <div className="skeleton" style={{ height: 18, width: '100%', marginBottom: 8 }} />
                    <div className="skeleton" style={{ height: 20, width: '40%' }} />
                  </div>
                </div>
              ))}
            </div>
          ) : sanPhams.length > 0 ? (
            <div className="product-grid">
              {sanPhams.map((sp) => (
                <ProductCard key={sp.itemID} sanPham={sp} />
              ))}
            </div>
          ) : (
            <div className="empty-state">
              <div className="empty-state__icon">📦</div>
              <h3>Chưa có sản phẩm nào</h3>
              <p>Hệ thống đang cập nhật sản phẩm mới. Quay lại sau nhé!</p>
            </div>
          )}
        </section>

        {/* ===== DỊCH VỤ: KÝ GỬI & THU MUA (banner nhỏ gọn ở cuối trang) ===== */}
        <section style={{
          marginTop: '40px', padding: '20px 24px', borderRadius: 'var(--radius-lg)',
          background: 'linear-gradient(135deg, #f8fafc 0%, #f1f5f9 100%)',
          border: '1px solid var(--color-border)'
        }}>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(280px, 1fr))', gap: '20px', alignItems: 'center' }}>
            <div style={{ display: 'flex', gap: '12px', alignItems: 'flex-start' }}>
              <span style={{ fontSize: '1.5rem' }}>📝</span>
              <div>
                <h4 style={{ margin: '0 0 4px', fontSize: '15px', color: '#166534' }}>Ký gửi bán hộ</h4>
                <p style={{ margin: 0, fontSize: '13px', color: '#4b5563', lineHeight: 1.6 }}>
                  Có máy cũ muốn bán? Mang đến shop — chúng tôi trưng bày và bán hộ, chỉ thu 8% hoa hồng.
                </p>
              </div>
            </div>
            <div style={{ display: 'flex', gap: '12px', alignItems: 'flex-start' }}>
              <span style={{ fontSize: '1.5rem' }}>💰</span>
              <div>
                <h4 style={{ margin: '0 0 4px', fontSize: '15px', color: '#1e40af' }}>Thu mua máy cũ</h4>
                <p style={{ margin: 0, fontSize: '13px', color: '#4b5563', lineHeight: 1.6 }}>
                  Cần bán nhanh? Shop thu mua trực tiếp, báo giá 15 phút, thanh toán ngay tại chỗ.
                </p>
              </div>
            </div>
            <div style={{ textAlign: 'center' }}>
              <span className="btn btn-primary" style={{ fontSize: '14px', cursor: 'default' }}>
                📞 Liên hệ: 0909 123 456
              </span>
            </div>
          </div>
        </section>

      </div>
    </div>
  );
}
