import { useEffect, useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';

export default function VnPayReturnPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const [dangXuLy, setDangXuLy] = useState(true);

  useEffect(() => {
    // location.search chứa toàn bộ query string (vnp_Amount, vnp_ResponseCode...) do VNPay trả về
    const xacNhanThanhToan = async () => {
      try {
        // Gọi xuống backend để backend kiểm tra chữ ký và cập nhật DB
        await api.get(`/api/don-hang/vnpay-return${location.search}`);
        toast.success('Thanh toán VNPay thành công! Đơn hàng đang được giao.');
        navigate('/don-hang/cua-toi');
      } catch (err) {
        toast.error('Thanh toán thất bại hoặc đã bị hủy.');
        navigate('/don-hang/cua-toi');
      } finally {
        setDangXuLy(false);
      }
    };

    if (location.search) {
      xacNhanThanhToan();
    } else {
      navigate('/');
    }
  }, [location, navigate]);

  return (
    <div className="page-content container" style={{ textAlign: 'center', padding: '100px 0' }}>
      {dangXuLy ? (
        <>
          <h2 style={{ fontSize: '24px', marginBottom: '16px' }}>Đang xử lý kết quả thanh toán...</h2>
          <p>Vui lòng không đóng trình duyệt.</p>
        </>
      ) : (
        <h2 style={{ fontSize: '24px' }}>Đã xử lý xong. Chuyển hướng...</h2>
      )}
    </div>
  );
}
