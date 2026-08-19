import { BrowserRouter, Routes, Route, useLocation } from 'react-router-dom';
import { useEffect } from 'react';
import { Toaster } from 'react-hot-toast';
import { AuthProvider } from './contexts/AuthContext';
import Header from './components/Header';
import Footer from './components/Footer';
import HomePage from './pages/HomePage';
import SanPhamPage from './pages/SanPhamPage';
import ChiTietSanPhamPage from './pages/ChiTietSanPhamPage';
import DangNhapPage from './pages/DangNhapPage';
import DangKyPage from './pages/DangKyPage';
import GioHangPage from './pages/GioHangPage';
import DatHangPage from './pages/DatHangPage';
import DonHangCuaToiPage from './pages/DonHangCuaToiPage';
import TaiKhoanPage from './pages/TaiKhoanPage';
import BaoHanhCuaToiPage from './pages/BaoHanhCuaToiPage';
import TraCuuBaoHanhPage from './pages/TraCuuBaoHanhPage';
import DaBanPage from './pages/DaBanPage';
import TraHangCuaToiPage from './pages/TraHangCuaToiPage';
import VnPayReturnPage from './pages/VnPayReturnPage';
import VnPayReturnDepositPage from './pages/VnPayReturnDepositPage';
import VoucherPage from './pages/VoucherPage';
import DatCocCuaToiPage from './pages/DatCocCuaToiPage';
// --- Admin ---
import AdminLayout from './pages/admin/AdminLayout';
import AdminDashboard from './pages/admin/AdminDashboard';
import AdminNguoiDung from './pages/admin/AdminNguoiDung';
import AdminSanPham from './pages/admin/AdminSanPham';
import AdminDonHang from './pages/admin/AdminDonHang';
import AdminDanhMuc from './pages/admin/AdminDanhMuc';
import AdminDanhGia from './pages/admin/AdminDanhGia';
import AdminBaoHanh from './pages/admin/AdminBaoHanh';
import AdminTraHang from './pages/admin/AdminTraHang';
import AdminDatCoc from './pages/admin/AdminDatCoc';
import AdminKyGui from './pages/admin/AdminKyGui';

// =====================================================================
// COMPONENT: LayoutChinh — Bọc Header + Footer cho các trang khách hàng
// =====================================================================
// Trang admin KHÔNG dùng layout này — nó có sidebar riêng.
function LayoutChinh({ children }) {
  return (
    <div className="page-wrapper">
      <Header />
      {children}
      <Footer />
    </div>
  );
}

// =====================================================================
// COMPONENT: ScrollToTop — Tự động cuộn lên đầu trang khi chuyển route
// =====================================================================
// React Router hoạt động theo SPA (không reload trang), nên cần tự cuộn lên đầu.
function ScrollToTop() {
  const { pathname } = useLocation();
  useEffect(() => {
    window.scrollTo(0, 0);
  }, [pathname]);
  return null;
}

// =====================================================================
// COMPONENT: App — Gốc của ứng dụng, chứa tất cả route
// =====================================================================
export default function App() {
  return (
    <BrowserRouter>
      <ScrollToTop />
      <AuthProvider>
        {/* Thông báo toast (hiện ở giữa trên) */}
        <Toaster
          position="top-center"
          toastOptions={{
            duration: 3000,
            style: { fontFamily: 'Inter, sans-serif', fontSize: '14px', borderRadius: '8px' },
          }}
        />

        <Routes>
          {/* ===== KHU ADMIN — layout riêng (sidebar), không có Header/Footer ===== */}
          <Route path="/admin" element={<AdminLayout />}>
            <Route index element={<AdminDashboard />} />
            <Route path="san-pham" element={<AdminSanPham />} />
            <Route path="don-hang" element={<AdminDonHang />} />
            <Route path="danh-muc" element={<AdminDanhMuc />} />
            <Route path="nguoi-dung" element={<AdminNguoiDung />} />
            <Route path="danh-gia" element={<AdminDanhGia />} />
            <Route path="bao-hanh" element={<AdminBaoHanh />} />
            <Route path="tra-hang" element={<AdminTraHang />} />
            <Route path="dat-coc" element={<AdminDatCoc />} />
            <Route path="ky-gui" element={<AdminKyGui />} />
          </Route>

          {/* ===== WEB CHÍNH — có Header + Footer ===== */}
          <Route path="/" element={<LayoutChinh><HomePage /></LayoutChinh>} />
          <Route path="/san-pham" element={<LayoutChinh><SanPhamPage /></LayoutChinh>} />
          <Route path="/san-pham/:id" element={<LayoutChinh><ChiTietSanPhamPage /></LayoutChinh>} />
          <Route path="/dang-nhap" element={<LayoutChinh><DangNhapPage /></LayoutChinh>} />
          <Route path="/dang-ky" element={<LayoutChinh><DangKyPage /></LayoutChinh>} />
          <Route path="/gio-hang" element={<LayoutChinh><GioHangPage /></LayoutChinh>} />
          <Route path="/dat-hang" element={<LayoutChinh><DatHangPage /></LayoutChinh>} />
          <Route path="/don-hang/cua-toi" element={<LayoutChinh><DonHangCuaToiPage /></LayoutChinh>} />
          <Route path="/tai-khoan" element={<LayoutChinh><TaiKhoanPage /></LayoutChinh>} />
          <Route path="/bao-hanh-cua-toi" element={<LayoutChinh><BaoHanhCuaToiPage /></LayoutChinh>} />
          <Route path="/tra-hang-cua-toi" element={<LayoutChinh><TraHangCuaToiPage /></LayoutChinh>} />
          <Route path="/dat-coc-cua-toi" element={<LayoutChinh><DatCocCuaToiPage /></LayoutChinh>} />
          <Route path="/tra-cuu-bao-hanh" element={<LayoutChinh><TraCuuBaoHanhPage /></LayoutChinh>} />
          <Route path="/da-ban" element={<LayoutChinh><DaBanPage /></LayoutChinh>} />
          <Route path="/vnpay-return" element={<LayoutChinh><VnPayReturnPage /></LayoutChinh>} />
          <Route path="/vnpay-return-deposit" element={<LayoutChinh><VnPayReturnDepositPage /></LayoutChinh>} />
          <Route path="/voucher" element={<LayoutChinh><VoucherPage /></LayoutChinh>} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}
