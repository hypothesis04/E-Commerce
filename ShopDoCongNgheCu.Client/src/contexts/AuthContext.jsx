import { createContext, useContext, useState, useEffect } from 'react';
import api from '../api';

const AuthContext = createContext(null);

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth phải dùng bên trong AuthProvider');
  return ctx;
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [dangTai, setDangTai] = useState(true);

  useEffect(() => {
    const saved = localStorage.getItem('user');
    if (saved) {
      try { setUser(JSON.parse(saved)); } catch { /* dữ liệu hỏng, bỏ qua */ }
    }
    setDangTai(false);
  }, []);

  // Áp dụng kết quả đăng nhập/đăng ký (data có sẵn từ API) — lưu token + thông tin user.
  // Dùng chung cho cả trang đăng nhập lẫn đăng ký (đăng ký nay cũng trả token luôn).
  const apDungDangNhap = async (data) => {
    localStorage.setItem('accessToken', data.accessToken);
    localStorage.setItem('refreshToken', data.refreshToken);
    localStorage.setItem('userId', data.userID);
    const userInfo = {
      userID: data.userID,
      hoTen: data.hoTen,
      soDienThoai: data.soDienThoai,
      vaiTro: data.vaiTro,
    };
    localStorage.setItem('user', JSON.stringify(userInfo));
    setUser(userInfo);

    // Xử lý gộp giỏ hàng sau khi đã có token
    const guestSession = localStorage.getItem('guestSession');
    if (guestSession) {
      try {
        await api.post(`/api/don-hang/gio-hang/gop?guestSession=${guestSession}`);
        localStorage.removeItem('guestSession'); // Xóa đi sau khi gộp thành công
      } catch (err) {
        console.error('Lỗi gộp giỏ hàng:', err);
      }
    }

    return userInfo;
  };

  // Đăng nhập — gọi API rồi áp dụng kết quả.
  const dangNhap = async (soDienThoai, matKhau) => {
    const res = await api.post('/api/auth/dang-nhap', { soDienThoai, matKhau });
    return apDungDangNhap(res.data);
  };

  const dangXuat = () => {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('userId');
    localStorage.removeItem('user');
    setUser(null);
  };

  // Cho phép component khác cập nhật lại thông tin user hiển thị (VD sau khi sửa hồ sơ).
  const capNhatUser = (thongTinMoi) => {
    setUser((cu) => {
      const moi = { ...cu, ...thongTinMoi };
      localStorage.setItem('user', JSON.stringify(moi));
      return moi;
    });
  };

  // Vai trò backend bắt đầu từ 1: Khach=1, NhanVienBanHang=2, NhanVienKho=3, Admin=4.
  const laNhanVien = user && [2, 3, 4].includes(user.vaiTro);
  const laAdmin = user && user.vaiTro === 4;

  return (
    <AuthContext.Provider
      value={{ user, dangTai, apDungDangNhap, dangNhap, dangXuat, capNhatUser, laNhanVien, laAdmin }}
    >
      {children}
    </AuthContext.Provider>
  );
}
