import { useEffect, useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import toast from 'react-hot-toast';
import api from '../api';

export default function VnPayReturnDepositPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const [dangXuLy, setDangXuLy] = useState(true);

  useEffect(() => {
    const xacNhanThanhToan = async () => {
      try {
        await api.get(`/api/giao-dich/dat-coc/vnpay-return${location.search}`);
        toast.success('Thanh toán đặt cọc thành công! Máy đã được giữ cho bạn.');
        navigate('/dat-coc-cua-toi');
      } catch (err) {
        toast.error('Thanh toán đặt cọc thất bại hoặc đã bị hủy.');
        navigate('/san-pham');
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
          <h2 style={{ fontSize: '24px', marginBottom: '16px' }}>Đang xử lý kết quả thanh toán đặt cọc...</h2>
          <p>Vui lòng không đóng trình duyệt.</p>
        </>
      ) : (
        <h2 style={{ fontSize: '24px' }}>Đã xử lý xong. Chuyển hướng...</h2>
      )}
    </div>
  );
}
