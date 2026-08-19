import { Link } from 'react-router-dom';

// =====================================================================
// MAP TÌNH TRẠNG NGOẠI HÌNH: Chuyển số từ backend thành text tiếng Việt
// =====================================================================
const TINH_TRANG_MAP = {
  1: { label: 'Like New 99%', class: 'badge-success' },
  2: { label: 'Đẹp 97%', class: 'badge-primary' },
  3: { label: 'Tốt 95%', class: 'badge-info' },
  4: { label: 'Dùng tốt 90%', class: 'badge-warning' },
  5: { label: 'Cần sửa nhỏ', class: 'badge-danger' },
};

// =====================================================================
// HÀM FORMAT GIÁ: Chuyển số 15000000 thành chuỗi "15.000.000₫"
// =====================================================================
export function formatGia(gia) {
  if (gia == null) return '';
  return gia.toLocaleString('vi-VN') + '₫';
}

// =====================================================================
// COMPONENT: ProductCard — Thẻ hiển thị 1 sản phẩm trong danh sách
// =====================================================================
// Props nhận vào:
//   - sanPham: object chứa thông tin sản phẩm (tên, giá, ảnh, tình trạng...)

export default function ProductCard({ sanPham }) {
  // Lấy thông tin tình trạng ngoại hình
  const tinhTrang = TINH_TRANG_MAP[sanPham.tinhTrangNgoaiHinh] || {};

  return (
    // Bọc toàn bộ thẻ trong Link để click vào sẽ chuyển đến trang chi tiết
    <Link
      to={`/san-pham/${sanPham.itemID}`}
      className="card"
      style={{ textDecoration: 'none', position: 'relative' }}
    >
      {/* Badge tình trạng ngoại hình (góc trái trên ảnh) */}
      {tinhTrang.label && (
        <div className="condition-badge">
          <span className={`badge ${tinhTrang.class}`}>{tinhTrang.label}</span>
        </div>
      )}

      {/* Tag hiển thị đặc biệt: Trending, Xả kho... (góc phải trên ảnh) */}
      {sanPham.tagHienThi && (
        <div style={{ position: 'absolute', top: '8px', right: '8px', zIndex: 2 }}>
          <span className="badge badge-danger">🔥 {sanPham.tagHienThi}</span>
        </div>
      )}

      {/* Ảnh sản phẩm */}
      <div style={{ position: 'relative', overflow: 'hidden' }}>
        {/* Nếu không phải Đang Bán hoặc Bị Ẩn (Chỉ admin mới thấy) -> Phủ một lớp cảnh báo */}
        {(sanPham.biAn || sanPham.trangThai !== 2) && (
          <div style={{
            position: 'absolute', inset: 0, background: 'rgba(0,0,0,0.6)',
            display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', zIndex: 10, pointerEvents: 'none'
          }}>
            {sanPham.biAn && <span className="badge badge-warning" style={{ marginBottom: 4, transform: 'scale(1.1)' }}>ĐANG BỊ ẨN</span>}
            {sanPham.trangThai === 1 && <span className="badge badge-secondary" style={{ transform: 'scale(1.1)' }}>CHỜ KIỂM TRA</span>}
            {sanPham.trangThai === 3 && <span className="badge badge-info" style={{ transform: 'scale(1.1)' }}>ĐÃ ĐẶT CỌC</span>}
            {sanPham.trangThai === 4 && <span className="badge badge-danger" style={{ transform: 'scale(1.1)' }}>ĐÃ BÁN</span>}
            {sanPham.trangThai === 6 && <span className="badge badge-danger" style={{ transform: 'scale(1.1)' }}>LỖI KHO</span>}
            {sanPham.trangThai === 7 && <span className="badge badge-secondary" style={{ transform: 'scale(1.1)' }}>KÝ GỬI (CHỜ)</span>}
            {sanPham.trangThai === 8 && <span className="badge badge-warning" style={{ transform: 'scale(1.1)' }}>ĐANG GIỮ CHỖ</span>}
          </div>
        )}

        <img
          className="card__image"
          src={sanPham.anhChinh || '/placeholder-product.svg'}
          alt={sanPham.tenModel}
          loading="lazy"
          onError={(e) => { e.target.src = '/placeholder-product.svg'; }}
        />
      </div>

      {/* Thông tin sản phẩm bên dưới ảnh */}
      <div className="card__body">
        {/* Tên hãng */}
        <p style={{ fontSize: '11px', color: '#94a3b8', marginBottom: '2px' }}>
          {sanPham.hang}
        </p>
        {/* Tên model */}
        <h3 className="card__title">{sanPham.tenModel}</h3>

        {/* Phần trăm pin (nếu có) */}
        {sanPham.phanTramPin != null && (
          <p style={{ fontSize: '11px', color: '#64748b', marginBottom: '6px' }}>
            🔋 Pin {sanPham.phanTramPin}%
          </p>
        )}

        {/* Giá bán */}
        <div style={{ display: 'flex', alignItems: 'baseline', gap: '6px' }}>
          <span className="card__price">
            {formatGia(sanPham.giaFlashSale || sanPham.giaBan)}
          </span>
          {/* Nếu có Flash Sale thì hiện giá cũ gạch ngang */}
          {sanPham.giaFlashSale && sanPham.giaFlashSale < sanPham.giaBan && (
            <span className="card__price-old">{formatGia(sanPham.giaBan)}</span>
          )}
        </div>

        {/* Lượt xem */}
        <p style={{ fontSize: '11px', color: '#94a3b8', marginTop: '6px' }}>
          👁 {sanPham.luotXem || 0} lượt xem
        </p>
      </div>
    </Link>
  );
}
