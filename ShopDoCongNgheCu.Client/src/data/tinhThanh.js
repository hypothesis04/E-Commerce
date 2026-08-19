// Danh sách 63 tỉnh/thành VN + khoảng cách đường bộ ước lượng (km) từ TP.HCM (Quận 8).
// Dùng chung cho form địa chỉ + tính phí ship theo từng tỉnh (mỗi tỉnh 1 mức km riêng).
// Số km là khoảng cách đường bộ thực tế (tra Google Maps), làm tròn.

export const DANH_SACH_TINH = [
  // TP.HCM và lân cận
  { ten: 'TP. Hồ Chí Minh', km: 8 },
  { ten: 'Bình Dương', km: 30 },
  { ten: 'Đồng Nai', km: 55 },
  { ten: 'Long An', km: 45 },
  { ten: 'Tây Ninh', km: 100 },
  { ten: 'Bà Rịa - Vũng Tàu', km: 95 },
  { ten: 'Bình Phước', km: 120 },
  { ten: 'Tiền Giang', km: 70 },

  // Tây Nam Bộ (miền Tây)
  { ten: 'Bến Tre', km: 85 },
  { ten: 'Vĩnh Long', km: 135 },
  { ten: 'Trà Vinh', km: 130 },
  { ten: 'Cần Thơ', km: 170 },
  { ten: 'Hậu Giang', km: 210 },
  { ten: 'Sóc Trăng', km: 230 },
  { ten: 'Đồng Tháp', km: 165 },
  { ten: 'An Giang', km: 245 },
  { ten: 'Kiên Giang', km: 250 },
  { ten: 'Bạc Liêu', km: 280 },
  { ten: 'Cà Mau', km: 350 },

  // Nam Trung Bộ + Tây Nguyên
  { ten: 'Lâm Đồng', km: 300 },
  { ten: 'Ninh Thuận', km: 340 },
  { ten: 'Bình Thuận', km: 200 },
  { ten: 'Đắk Nông', km: 250 },
  { ten: 'Đắk Lắk', km: 350 },
  { ten: 'Gia Lai', km: 540 },
  { ten: 'Kon Tum', km: 590 },
  { ten: 'Khánh Hòa', km: 450 },
  { ten: 'Phú Yên', km: 560 },
  { ten: 'Bình Định', km: 650 },
  { ten: 'Quảng Ngãi', km: 830 },
  { ten: 'Quảng Nam', km: 870 },
  { ten: 'Đà Nẵng', km: 950 },
  { ten: 'Thừa Thiên Huế', km: 1050 },

  // Bắc Trung Bộ
  { ten: 'Quảng Trị', km: 1120 },
  { ten: 'Quảng Bình', km: 1200 },
  { ten: 'Hà Tĩnh', km: 1350 },
  { ten: 'Nghệ An', km: 1400 },
  { ten: 'Thanh Hóa', km: 1560 },

  // Miền Bắc
  { ten: 'Ninh Bình', km: 1620 },
  { ten: 'Nam Định', km: 1650 },
  { ten: 'Hà Nam', km: 1650 },
  { ten: 'Thái Bình', km: 1680 },
  { ten: 'Hà Nội', km: 1700 },
  { ten: 'Hưng Yên', km: 1690 },
  { ten: 'Hải Dương', km: 1720 },
  { ten: 'Hải Phòng', km: 1750 },
  { ten: 'Quảng Ninh', km: 1800 },
  { ten: 'Bắc Ninh', km: 1720 },
  { ten: 'Bắc Giang', km: 1750 },
  { ten: 'Vĩnh Phúc', km: 1740 },
  { ten: 'Phú Thọ', km: 1780 },
  { ten: 'Thái Nguyên', km: 1780 },
  { ten: 'Hòa Bình', km: 1680 },
  { ten: 'Sơn La', km: 1850 },
  { ten: 'Điện Biên', km: 2000 },
  { ten: 'Lai Châu', km: 2050 },
  { ten: 'Lào Cai', km: 1990 },
  { ten: 'Yên Bái', km: 1850 },
  { ten: 'Tuyên Quang', km: 1830 },
  { ten: 'Hà Giang', km: 2000 },
  { ten: 'Cao Bằng', km: 2000 },
  { ten: 'Bắc Kạn', km: 1880 },
  { ten: 'Lạng Sơn', km: 1850 },
];

// Tra số km theo tên tỉnh (khớp chính xác vì dropdown chọn từ danh sách trên).
export function kmCuaTinh(tenTinh) {
  const t = DANH_SACH_TINH.find(x => x.ten === tenTinh);
  return t ? t.km : 350; // không tìm thấy -> mặc định 350km
}
