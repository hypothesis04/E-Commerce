// =====================================================================
// COMPONENT: Footer — Chân trang, hiển thị thông tin dạng văn bản thuần
// =====================================================================

export default function Footer() {
  return (
    <footer className="footer">
      <div className="container">
        {/* Chia 4 cột: Thương hiệu | Sản phẩm | Dịch vụ | Hỗ trợ */}
        <div className="footer__grid">
          {/* Cột 1: Thông tin thương hiệu */}
          <div className="footer__brand">
            <h3>🛒 TechShop Cũ</h3>
            <p>
              Chuyên kinh doanh laptop, điện thoại cũ chất lượng cao. Mỗi sản phẩm đều
              được kiểm tra kỹ lưỡng 21 bước, cam kết sạch iCloud, bảo hành rõ ràng.
            </p>
            <div style={{ marginTop: '12px', fontSize: '13px' }}>
              <p>📞 0909 123 456</p>
              <p>📧 support@techshopcn.vn</p>
              <p>📍 123 Nguyễn Trãi, Q.1, TP.HCM</p>
            </div>
          </div>

          {/* Cột 2: Sản phẩm */}
          <div className="footer__section">
            <h4>SẢN PHẨM</h4>
            <span>Laptop cũ</span>
            <span>Điện thoại cũ</span>
            <span>Tablet cũ</span>
            <span>Phụ kiện</span>
          </div>

          {/* Cột 3: Dịch vụ */}
          <div className="footer__section">
            <h4>DỊCH VỤ</h4>
            <span>Thu mua máy cũ</span>
            <span>Ký gửi bán hộ</span>
            <span>Tra cứu bảo hành</span>
          </div>

          {/* Cột 4: Hỗ trợ */}
          <div className="footer__section">
            <h4>HỖ TRỢ</h4>
            <span>Chính sách đổi trả</span>
            <span>Chính sách bảo hành</span>
            <span>Hướng dẫn mua hàng</span>
            <span>Liên hệ</span>
          </div>
        </div>

        {/* Dòng bản quyền dưới cùng */}
        <div className="footer__bottom">
          © {new Date().getFullYear()} TechShop Cũ — Đồ án tốt nghiệp. Phát triển bởi sinh viên.
        </div>
      </div>
    </footer>
  );
}
