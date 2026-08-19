import axios from 'axios';

// Tạo 1 instance axios chung cho toàn bộ app — tất cả API call đều đi qua đây.
// BaseURL rỗng vì Vite proxy đã chuyển tiếp "/api/..." sang backend.
const api = axios.create({
  baseURL: '',
  headers: { 'Content-Type': 'application/json' },
});

// ===== INTERCEPTOR REQUEST: tự gắn token vào mỗi request =====
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// ===== INTERCEPTOR RESPONSE: xử lý lỗi chung =====
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    // 401 = token hết hạn hoặc không hợp lệ → thử refresh
    if (error.response?.status === 401) {
      const refreshToken = localStorage.getItem('refreshToken');
      const userId = localStorage.getItem('userId');

      if (refreshToken && userId && !error.config._retry) {
        error.config._retry = true;
        try {
          const res = await axios.post('/api/auth/refresh-token', {
            userID: parseInt(userId),
            refreshToken,
          });
          localStorage.setItem('accessToken', res.data.accessToken);
          localStorage.setItem('refreshToken', res.data.refreshToken);
          error.config.headers.Authorization = `Bearer ${res.data.accessToken}`;
          return api(error.config); // thử lại request ban đầu với token mới
        } catch {
          // Refresh cũng thất bại → bắt đăng nhập lại
          localStorage.removeItem('accessToken');
          localStorage.removeItem('refreshToken');
          localStorage.removeItem('userId');
          localStorage.removeItem('user');
          window.location.href = '/dang-nhap';
        }
      }
    }
    return Promise.reject(error);
  }
);

export default api;
