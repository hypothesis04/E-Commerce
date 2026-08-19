import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import api from '../api';
import ProductCard from '../components/ProductCard';

// =====================================================================
// TRANG SẢN PHẨM (SanPhamPage)
// =====================================================================
// Hiển thị danh sách sản phẩm với:
// - Bộ lọc bên trái: danh mục, khoảng giá, sắp xếp
// - Lưới sản phẩm bên phải
// - Phân trang ở dưới cùng
// Filter được lưu trên URL (query params) để có thể copy link gửi người khác

export default function SanPhamPage() {
  // Hook đọc/ghi URL query params (VD: ?tuKhoa=iphone&danhMucID=1)
  const [searchParams, setSearchParams] = useSearchParams();
  const [sanPhams, setSanPhams] = useState([]);
  const [tongSo, setTongSo] = useState(0);
  const [dangTai, setDangTai] = useState(true);
  const [danhMucs, setDanhMucs] = useState([]);

  // Đọc giá trị filter từ URL
  const tuKhoa = searchParams.get('tuKhoa') || '';
  const danhMucID = searchParams.get('danhMucID') || '';
  const sapXep = searchParams.get('sapXep') || '';
  const giaTu = searchParams.get('giaTu') || '';
  const giaDen = searchParams.get('giaDen') || '';
  const trang = parseInt(searchParams.get('trang') || '1');

  // State tạm lưu giá trị người dùng nhập vào ô lọc giá (chưa áp dụng ngay)
  const [inputGiaTu, setInputGiaTu] = useState(giaTu);
  const [inputGiaDen, setInputGiaDen] = useState(giaDen);

  // Lấy danh mục 1 lần khi trang được mở
  useEffect(() => {
    api.get('/api/danh-muc').then(res => setDanhMucs(res.data || [])).catch(() => {});
  }, []);

  // Mỗi khi filter thay đổi → gọi API lấy sản phẩm mới
  useEffect(() => {
    const layData = async () => {
      setDangTai(true);
      try {
        const params = new URLSearchParams();
        if (tuKhoa) params.set('tuKhoa', tuKhoa);
        if (danhMucID) params.set('danhMucID', danhMucID);
        if (sapXep) params.set('sapXep', sapXep);
        if (giaTu) params.set('giaTu', giaTu);
        if (giaDen) params.set('giaDen', giaDen);
        params.set('trang', trang);
        params.set('kichThuocTrang', 12);

        const res = await api.get(`/api/san-pham?${params.toString()}`);
        setSanPhams(res.data.danhSach || []);
        setTongSo(res.data.tongSo || 0);
      } catch (err) {
        console.error('Lỗi tải sản phẩm:', err);
      } finally {
        setDangTai(false);
      }
    };
    layData();
  }, [tuKhoa, danhMucID, sapXep, giaTu, giaDen, trang]);

  // Hàm cập nhật 1 filter lên URL, tự reset về trang 1
  const capNhatFilter = (key, value) => {
    const params = new URLSearchParams(searchParams);
    if (value) params.set(key, value);
    else params.delete(key);
    if (key !== 'trang') params.set('trang', '1');
    setSearchParams(params);
  };

  // Bấm nút "Lọc giá" → áp dụng giá trị nhập vào lên URL
  const apDungLocGia = () => {
    const params = new URLSearchParams(searchParams);
    if (inputGiaTu) params.set('giaTu', inputGiaTu);
    else params.delete('giaTu');
    if (inputGiaDen) params.set('giaDen', inputGiaDen);
    else params.delete('giaDen');
    params.set('trang', '1');
    setSearchParams(params);
  };

  // Tính tổng số trang
  const tongTrang = Math.ceil(tongSo / 12);

  return (
    <div className="page-content">
      <div className="container">
        <div style={{ display: 'flex', gap: '24px', alignItems: 'flex-start' }}>

          {/* ===== BỘ LỌC BÊN TRÁI ===== */}
          <aside style={{ width: '220px', flexShrink: 0, position: 'sticky', top: '76px' }}>
            <div className="card" style={{ padding: '14px' }}>
              <h3 style={{ fontSize: '15px', fontWeight: 600, marginBottom: '14px' }}>
                🔍 Bộ lọc
              </h3>

              {/* --- Lọc danh mục --- */}
              <div className="form-group">
                <label className="form-label" style={{ borderBottom: '1px solid #e2e8f0', paddingBottom: 6 }}>
                  Danh mục
                </label>
                <div style={{ display: 'flex', flexDirection: 'column', gap: '4px', marginTop: '10px' }}>
                  {/* Nút "Tất cả" để xóa bộ lọc danh mục */}
                  <button
                    onClick={() => capNhatFilter('danhMucID', '')}
                    style={{
                      background: 'none', border: 'none', textAlign: 'left', cursor: 'pointer',
                      fontWeight: !danhMucID ? 700 : 500,
                      color: !danhMucID ? '#2563eb' : '#1e293b', padding: 0
                    }}
                  >
                    Tất cả sản phẩm
                  </button>

                  {/* Danh mục cha (không có danhMucChaID) */}
                  {danhMucs.filter(dm => !dm.danhMucChaID).map(cha => (
                    <div key={cha.danhMucID} style={{ marginTop: '4px' }}>
                      <button
                        onClick={() => capNhatFilter('danhMucID', cha.danhMucID.toString())}
                        style={{
                          background: 'none', border: 'none', textAlign: 'left', cursor: 'pointer',
                          fontWeight: danhMucID === cha.danhMucID.toString() ? 700 : 600,
                          color: danhMucID === cha.danhMucID.toString() ? '#2563eb' : '#1e293b',
                          padding: 0, width: '100%'
                        }}
                      >
                        {cha.tenDanhMuc}
                      </button>
                      {/* Danh mục con (có danhMucChaID = cha.danhMucID) */}
                      <div style={{ paddingLeft: '14px', display: 'flex', flexDirection: 'column', gap: '4px', marginTop: '4px' }}>
                        {danhMucs.filter(dm => dm.danhMucChaID === cha.danhMucID).map(con => (
                          <button
                            key={con.danhMucID}
                            onClick={() => capNhatFilter('danhMucID', con.danhMucID.toString())}
                            style={{
                              background: 'none', border: 'none', textAlign: 'left', cursor: 'pointer',
                              fontWeight: danhMucID === con.danhMucID.toString() ? 600 : 400,
                              color: danhMucID === con.danhMucID.toString() ? '#2563eb' : '#64748b',
                              padding: 0, fontSize: '13px'
                            }}
                          >
                            - {con.tenDanhMuc}
                          </button>
                        ))}
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              {/* --- Lọc khoảng giá --- */}
              <div className="form-group" style={{ marginTop: '20px' }}>
                <label className="form-label" style={{ borderBottom: '1px solid #e2e8f0', paddingBottom: 6 }}>
                  Khoảng giá
                </label>
                <div style={{ display: 'flex', gap: '6px', alignItems: 'center', marginTop: '10px' }}>
                  <input type="number" className="form-input" placeholder="Từ..."
                    value={inputGiaTu} onChange={e => setInputGiaTu(e.target.value)}
                    style={{ padding: '6px 8px' }} />
                  <span>-</span>
                  <input type="number" className="form-input" placeholder="Đến..."
                    value={inputGiaDen} onChange={e => setInputGiaDen(e.target.value)}
                    style={{ padding: '6px 8px' }} />
                </div>
                <button className="btn btn-outline btn-sm"
                  style={{ width: '100%', marginTop: '10px' }} onClick={apDungLocGia}>
                  Lọc giá
                </button>
              </div>

              {/* --- Sắp xếp --- */}
              <div className="form-group" style={{ marginTop: '20px' }}>
                <label className="form-label">Sắp xếp theo</label>
                <select className="form-input form-select" value={sapXep}
                  onChange={(e) => capNhatFilter('sapXep', e.target.value)} id="filter-sap-xep">
                  <option value="">Mới nhất</option>
                  <option value="gia_asc">Giá tăng dần</option>
                  <option value="gia_desc">Giá giảm dần</option>
                </select>
              </div>
            </div>
          </aside>

          {/* ===== NỘI DUNG CHÍNH ===== */}
          <main style={{ flex: 1, minWidth: 0 }}>
            {/* Tiêu đề + số lượng */}
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '16px' }}>
              <h1 style={{ fontSize: '22px', fontWeight: 700 }}>
                {tuKhoa ? `Kết quả cho "${tuKhoa}"` : 'Tất cả sản phẩm'}
              </h1>
              <span style={{ fontSize: '13px', color: '#94a3b8' }}>
                {tongSo} sản phẩm
              </span>
            </div>

            {/* Lưới sản phẩm */}
            {dangTai ? (
              <div className="product-grid">
                {[1, 2, 3, 4, 5, 6].map((i) => (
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
              <>
                <div className="product-grid">
                  {sanPhams.map(sp => <ProductCard key={sp.itemID} sanPham={sp} />)}
                </div>

                {/* Phân trang */}
                {tongTrang > 1 && (
                  <div style={{ display: 'flex', justifyContent: 'center', gap: '6px', marginTop: '24px' }}>
                    {Array.from({ length: tongTrang }, (_, i) => i + 1).map(t => (
                      <button
                        key={t}
                        className={`btn ${t === trang ? 'btn-primary' : 'btn-outline'} btn-sm`}
                        onClick={() => capNhatFilter('trang', t.toString())}
                      >
                        {t}
                      </button>
                    ))}
                  </div>
                )}
              </>
            ) : (
              <div className="empty-state">
                <div className="empty-state__icon">🔍</div>
                <h3>Không tìm thấy sản phẩm</h3>
                <p>Thử thay đổi bộ lọc hoặc từ khóa tìm kiếm.</p>
              </div>
            )}
          </main>
        </div>
      </div>
    </div>
  );
}
