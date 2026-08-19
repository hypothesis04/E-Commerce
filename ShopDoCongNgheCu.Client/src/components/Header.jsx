import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import api from '../api';

// =====================================================================
// COMPONENT: Header — Thanh điều hướng cố định trên cùng của trang web
// =====================================================================
// Chức năng:
// 1. Hiển thị logo + link đến các trang chính
// 2. Ô tìm kiếm sản phẩm
// 3. Giỏ hàng (hiện số lượng bằng badge đỏ)
// 4. Đăng nhập / Menu người dùng (đăng xuất, tài khoản, đơn hàng...)

export default function Header() {
  // Lấy thông tin user từ Context (null nếu chưa đăng nhập)
  const { user, dangXuat } = useAuth();
  const navigate = useNavigate();

  // State: thanh header có bóng khi cuộn trang
  const [scrolled, setScrolled] = useState(false);
  // State: từ khóa tìm kiếm
  const [tuKhoa, setTuKhoa] = useState('');
  // State: hiện/ẩn menu dropdown của user
  const [showUserMenu, setShowUserMenu] = useState(false);
  // State: số sản phẩm trong giỏ hàng
  const [cartCount, setCartCount] = useState(0);

  // Hàm gọi API lấy số lượng sản phẩm trong giỏ hàng
  const laySoLuongGio = async () => {
    try {
      // Nếu chưa đăng nhập, dùng guestSession để nhận diện giỏ hàng
      const guestSession = localStorage.getItem('guestSession');
      const params = guestSession ? { guestSession } : {};
      const res = await api.get('/api/don-hang/gio-hang', { params });
      // Đếm số dòng sản phẩm trong giỏ
      setCartCount(res.data?.chiTiet?.length || 0);
    } catch {
      setCartCount(0); // Lỗi thì ẩn số đi
    }
  };

  useEffect(() => {
    // Lắng nghe sự kiện cuộn trang để thêm bóng cho header
    const handleScroll = () => setScrolled(window.scrollY > 10);
    window.addEventListener('scroll', handleScroll);

    // Lấy số giỏ hàng lần đầu
    laySoLuongGio();

    // Lắng nghe sự kiện tùy chỉnh 'cartUpdated' (khi thêm/xóa giỏ hàng)
    // Kỹ thuật Custom Event: Component khác dispatch event này, Header sẽ cập nhật lại số
    window.addEventListener('cartUpdated', laySoLuongGio);

    // Cleanup: gỡ listener khi Header bị hủy (tránh rò rỉ bộ nhớ)
    return () => {
      window.removeEventListener('scroll', handleScroll);
      window.removeEventListener('cartUpdated', laySoLuongGio);
    };
  }, [user]); // Chạy lại khi user đăng nhập/đăng xuất

  // Xử lý tìm kiếm: chuyển sang trang sản phẩm kèm từ khóa
  const handleTimKiem = (e) => {
    e.preventDefault();
    if (tuKhoa.trim()) {
      navigate(`/san-pham?tuKhoa=${encodeURIComponent(tuKhoa.trim())}`);
    }
  };

  // Xử lý đăng xuất
  const handleDangXuat = () => {
    dangXuat();
    setShowUserMenu(false);
    navigate('/');
  };

  return (
    <header className={`header ${scrolled ? 'scrolled' : ''}`}>
      {/* ----- LOGO ----- */}
      <Link to="/" className="header__logo" id="logo">
        🖥️ TechShop Cũ
      </Link>

      {/* ----- Ô TÌM KIẾM ----- */}
      <form className="header__search" onSubmit={handleTimKiem}>
        <span className="header__search-icon">🔍</span>
        <input
          id="search-input"
          type="text"
          placeholder="Tìm laptop, điện thoại cũ..."
          value={tuKhoa}
          onChange={(e) => setTuKhoa(e.target.value)}
        />
      </form>

      {/* ----- THANH ĐIỀU HƯỚNG ----- */}
      <nav className="header__nav">
        {/* Link đến trang sản phẩm */}
        <Link to="/san-pham" className="btn btn-ghost" id="nav-products">
          Sản phẩm
        </Link>
        {/* Link đến trang đã bán */}
        <Link to="/da-ban" className="btn btn-ghost" id="nav-daban">
          💬 Khách hàng nói gì
        </Link>
        {/* Link đến trang tra cứu bảo hành (công khai) */}
        <Link to="/tra-cuu-bao-hanh" className="btn btn-ghost" id="nav-baohanh">
          Tra cứu bảo hành
        </Link>
        {/* Link đến trang mã giảm giá / voucher (công khai) */}
        <Link to="/voucher" className="btn btn-ghost" id="nav-voucher">
          🎁 Mã giảm giá
        </Link>

        {/* Nút giỏ hàng + badge số lượng */}
        <Link
          to="/gio-hang"
          className="btn btn-ghost"
          id="nav-cart"
          title="Giỏ hàng"
          style={{ position: 'relative', fontSize: '18px' }}
        >
          🛒
          {/* Badge đỏ hiện số sản phẩm trong giỏ */}
          {cartCount > 0 && (
            <span style={{
              position: 'absolute', top: 0, right: -2,
              background: '#ef4444', color: 'white',
              borderRadius: '50%', minWidth: '16px', height: '16px',
              fontSize: '10px', display: 'flex', alignItems: 'center',
              justifyContent: 'center', fontWeight: 'bold',
            }}>
              {cartCount}
            </span>
          )}
        </Link>

        {/* Nếu đã đăng nhập: hiện menu user. Chưa: hiện nút đăng nhập */}
        {user ? (
          <div style={{ position: 'relative' }}>
            {/* Nút bấm hiện menu */}
            <button
              className="btn btn-outline"
              id="nav-user-menu"
              onClick={() => setShowUserMenu(!showUserMenu)}
            >
              👤 {user.hoTen || user.soDienThoai}
            </button>

            {/* Dropdown menu */}
            {showUserMenu && (
              <div style={{
                position: 'absolute', right: 0, top: 'calc(100% + 4px)',
                background: '#fff', border: '1px solid #e2e8f0',
                borderRadius: '8px', boxShadow: '0 4px 12px rgba(0,0,0,0.1)',
                minWidth: '180px', zIndex: 200, overflow: 'hidden',
              }}>
                <Link to="/tai-khoan" className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                  onClick={() => setShowUserMenu(false)}>
                  👤 Tài khoản
                </Link>
                <Link to="/don-hang/cua-toi" className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                  onClick={() => setShowUserMenu(false)}>
                  📦 Đơn hàng
                </Link>
                <Link to="/bao-hanh-cua-toi" className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                  onClick={() => setShowUserMenu(false)}>
                  🔧 Bảo hành
                </Link>
                <Link to="/tra-hang-cua-toi" className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                  onClick={() => setShowUserMenu(false)}>
                  🔄 Đổi trả hàng
                </Link>
                <Link to="/dat-coc-cua-toi" className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                  onClick={() => setShowUserMenu(false)}>
                  🔒 Đặt cọc giữ máy
                </Link>
                {/* Chỉ Admin mới thấy link quản trị */}
                {user.vaiTro === 4 && (
                  <Link to="/admin" className="btn btn-ghost"
                    style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0 }}
                    onClick={() => setShowUserMenu(false)}>
                    ⚙️ Quản trị
                  </Link>
                )}
                <button className="btn btn-ghost"
                  style={{ width: '100%', justifyContent: 'flex-start', borderRadius: 0, color: '#ef4444' }}
                  onClick={handleDangXuat}>
                  🚪 Đăng xuất
                </button>
              </div>
            )}
          </div>
        ) : (
          <Link to="/dang-nhap" className="btn btn-primary" id="nav-login">
            Đăng nhập
          </Link>
        )}
      </nav>
    </header>
  );
}
