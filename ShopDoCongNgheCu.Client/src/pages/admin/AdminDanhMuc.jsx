import { useState, useEffect } from 'react';
import toast from 'react-hot-toast';
import api from '../../api';
import { formatGia } from '../../components/ProductCard';

// Gộp Danh mục + Voucher trong 1 trang (2 khối) — đều là cấu hình cửa hàng.
export default function AdminDanhMuc() {
  return (
    <div>
      <h1 style={{ fontSize: 'var(--font-size-2xl)', fontWeight: 700, marginBottom: 'var(--spacing-lg)' }}>Danh mục & Voucher</h1>
      <div style={{ display: 'flex', gap: 'var(--spacing-xl)', flexWrap: 'wrap', alignItems: 'flex-start' }}>
        <KhoiDanhMuc />
        <KhoiVoucher />
      </div>
    </div>
  );
}

function KhoiDanhMuc() {
  const [list, setList] = useState([]);
  const [ten, setTen] = useState('');
  const [danhMucChaId, setDanhMucChaId] = useState(''); // Thêm state chọn danh mục cha
  const [suaId, setSuaId] = useState(null);   // id danh mục đang sửa
  const [suaTen, setSuaTen] = useState('');   // tên đang sửa
  const [suaChaId, setSuaChaId] = useState(''); // danh mục cha khi đang sửa

  useEffect(() => { tai(); }, []);
  const tai = async () => {
    try { const res = await api.get('/api/danh-muc'); setList(res.data || []); }
    catch { toast.error('Không tải được danh mục.'); }
  };
  const them = async () => {
    if (!ten.trim()) return;
    try {
      await api.post('/api/danh-muc', { 
        tenDanhMuc: ten.trim(),
        danhMucChaID: danhMucChaId ? parseInt(danhMucChaId) : null
      });
      toast.success('Đã thêm danh mục.'); 
      setTen(''); 
      setDanhMucChaId('');
      tai();
    } catch (err) { toast.error(err.response?.data?.message || 'Thêm thất bại.'); }
  };

  // Lưu tên đã sửa.
  const luuSua = async (id) => {
    if (!suaTen.trim()) { toast.error('Tên không được trống.'); return; }
    try {
      await api.put(`/api/danh-muc/${id}`, { 
        tenDanhMuc: suaTen.trim(),
        danhMucChaID: suaChaId ? parseInt(suaChaId) : null
      });
      toast.success('Đã cập nhật danh mục.'); setSuaId(null); tai();
    } catch (err) { toast.error(err.response?.data?.message || 'Cập nhật thất bại.'); }
  };

  // Xóa danh mục (backend chặn nếu còn model/sản phẩm hoặc danh mục con).
  const xoa = async (d) => {
    if (!confirm(`Xóa danh mục "${d.tenDanhMuc}"?`)) return;
    try {
      await api.delete(`/api/danh-muc/${d.danhMucID}`);
      toast.success('Đã xóa danh mục.'); tai();
    } catch (err) {
      toast.error(err.response?.data?.message || 'Không xóa được (có thể còn sản phẩm thuộc danh mục này).');
    }
  };

  return (
    <div className="card" style={{ padding: 'var(--spacing-lg)', flex: 1, minWidth: 300 }}>
      <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Danh mục</h3>
      <div style={{ display: 'flex', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-md)', flexWrap: 'wrap' }}>
        <input className="form-input" style={{ flex: '2 1 150px', minWidth: 150 }} placeholder="Tên danh mục mới" value={ten}
          onChange={(e) => setTen(e.target.value)} onKeyDown={(e) => e.key === 'Enter' && them()} />
        <select className="form-input" style={{ flex: '1 1 150px', minWidth: 150 }} value={danhMucChaId} onChange={(e) => setDanhMucChaId(e.target.value)}>
          <option value="">-- Danh mục gốc --</option>
          {list.filter(x => !x.danhMucChaID).map(x => (
            <option key={x.danhMucID} value={x.danhMucID}>{x.tenDanhMuc}</option>
          ))}
        </select>
        <button className="btn btn-primary" onClick={them}>Thêm</button>
      </div>

      {list.map((d) => (
        <div key={d.danhMucID} style={{ display: 'flex', alignItems: 'center', gap: 8, padding: '8px 0', borderBottom: '1px solid var(--color-border)' }}>
          {suaId === d.danhMucID ? (
            <div style={{ flex: 1, display: 'flex', gap: 8, flexWrap: 'wrap' }}>
              <input className="form-input" style={{ flex: '2 1 100px', minWidth: 100 }} value={suaTen}
                onChange={(e) => setSuaTen(e.target.value)} onKeyDown={(e) => e.key === 'Enter' && luuSua(d.danhMucID)} autoFocus />
              <select className="form-input" style={{ flex: '1 1 100px', minWidth: 100 }} value={suaChaId} onChange={(e) => setSuaChaId(e.target.value)}>
                <option value="">-- Gốc --</option>
                {list.filter(x => !x.danhMucChaID && x.danhMucID !== d.danhMucID).map(x => (
                  <option key={x.danhMucID} value={x.danhMucID}>{x.tenDanhMuc}</option>
                ))}
              </select>
              <button className="btn btn-primary" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px' }} onClick={() => luuSua(d.danhMucID)}>Lưu</button>
              <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px' }} onClick={() => setSuaId(null)}>Hủy</button>
            </div>
          ) : (
            <>
              <span style={{ flex: 1 }}>
                {d.danhMucChaID ? <span style={{ color: 'var(--color-primary-400)', marginRight: 4 }}>↳</span> : ''}
                {d.tenDanhMuc}
                {d.tenDanhMucCha && <span style={{ color: 'var(--color-text-muted)', fontSize: '0.85em', marginLeft: 8 }}>(Thuộc: {d.tenDanhMucCha})</span>}
              </span>
              <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px' }}
                onClick={() => { setSuaId(d.danhMucID); setSuaTen(d.tenDanhMuc); setSuaChaId(d.danhMucChaID || ''); }}>Sửa</button>
              <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', padding: '4px 10px', color: 'var(--color-danger)' }}
                onClick={() => xoa(d)}>Xóa</button>
            </>
          )}
        </div>
      ))}
      {list.length === 0 && <p style={{ color: 'var(--color-text-muted)' }}>Chưa có danh mục.</p>}
    </div>
  );
}

function KhoiVoucher() {
  const [list, setList] = useState([]);
  const [form, setForm] = useState({ maCode: '', loaiGiam: '1', giaTriGiam: 100000, donToiThieu: 0, soLuongTong: '', soLanMoiKhach: '' });

  useEffect(() => { tai(); }, []);
  const tai = async () => {
    try { const res = await api.get('/api/van-hanh/voucher'); setList(res.data || []); }
    catch { toast.error('Không tải được voucher.'); }
  };
  const them = async () => {
    if (!form.maCode.trim()) { toast.error('Nhập mã voucher.'); return; }
    try {
      const now = new Date();
      const sau3thang = new Date(); sau3thang.setMonth(now.getMonth() + 3);
      await api.post('/api/van-hanh/voucher', {
        maCode: form.maCode.trim().toUpperCase(),
        loaiGiam: Number(form.loaiGiam),
        giaTriGiam: Number(form.giaTriGiam),
        donToiThieu: Number(form.donToiThieu) || null,
        soLuongTong: form.soLuongTong ? Number(form.soLuongTong) : null,
        soLanMoiKhach: form.soLanMoiKhach ? Number(form.soLanMoiKhach) : null,
        ngayBatDau: now.toISOString(),
        ngayKetThuc: sau3thang.toISOString(),
        loaiVoucher: 1,
      });
      toast.success('Đã tạo voucher.');
      setForm({ maCode: '', loaiGiam: '1', giaTriGiam: 100000, donToiThieu: 0, soLuongTong: '', soLanMoiKhach: '' });
      tai();
    } catch (err) { toast.error(err.response?.data?.message || 'Tạo thất bại.'); }
  };
  const doiTrangThai = async (v) => {
    try { await api.put(`/api/van-hanh/voucher/${v.voucherID}/trang-thai`, null, { params: { kichHoat: !v.dangKichHoat } }); tai(); }
    catch (err) { toast.error(err.response?.data?.message || 'Thất bại.'); }
  };

  return (
    <div className="card" style={{ padding: 'var(--spacing-lg)', flex: 1, minWidth: 320 }}>
      <h3 style={{ fontSize: 'var(--font-size-lg)', fontWeight: 600, marginBottom: 'var(--spacing-md)' }}>Voucher</h3>
      <div style={{ display: 'grid', gap: 'var(--spacing-sm)', marginBottom: 'var(--spacing-md)' }}>
        <input className="form-input" placeholder="Mã (VD GIAM10K, CHAOMUNG)" value={form.maCode}
          onChange={(e) => setForm({ ...form, maCode: e.target.value })} />
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <select className="form-input" value={form.loaiGiam} onChange={(e) => setForm({ ...form, loaiGiam: e.target.value })} style={{ flex: 1 }}>
            <option value="1">Giảm số tiền (đ)</option>
            <option value="2">Giảm phần trăm (%)</option>
            <option value="3">Freeship</option>
          </select>
          <input className="form-input" type="number" placeholder="Giá trị giảm" value={form.giaTriGiam}
            onChange={(e) => setForm({ ...form, giaTriGiam: e.target.value })} style={{ flex: 1 }} />
        </div>
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <input className="form-input" type="number" placeholder="Đơn tối thiểu (đ)" value={form.donToiThieu}
            onChange={(e) => setForm({ ...form, donToiThieu: e.target.value })} style={{ flex: 1 }} />
          <input className="form-input" type="number" placeholder="Tổng lượt (trống=∞)" value={form.soLuongTong}
            onChange={(e) => setForm({ ...form, soLuongTong: e.target.value })} style={{ flex: 1 }} />
        </div>
        <div style={{ display: 'flex', gap: 'var(--spacing-sm)' }}>
          <input className="form-input" type="number" placeholder="Mỗi khách tối đa (trống=∞)" value={form.soLanMoiKhach}
            onChange={(e) => setForm({ ...form, soLanMoiKhach: e.target.value })} style={{ flex: 1 }} />
          <button className="btn btn-primary" onClick={them}>Tạo</button>
        </div>
      </div>
      {list.map((v) => (
        <div key={v.voucherID} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '8px 0', borderBottom: '1px solid var(--color-border)' }}>
          <div>
            <strong style={{ marginRight: 6 }}>{v.maCode}</strong>
            <span style={{
              padding: '2px 8px',
              borderRadius: 12,
              fontSize: 'var(--font-size-xs)',
              fontWeight: 600,
              backgroundColor: v.dangKichHoat ? 'rgba(34, 197, 94, 0.15)' : 'rgba(239, 68, 68, 0.15)',
              color: v.dangKichHoat ? '#16a34a' : '#dc2626',
              marginRight: 6
            }}>
              {v.dangKichHoat ? '🟢 Đang chạy' : '🔴 Đã tắt'}
            </span>
            <span style={{ color: 'var(--color-text-muted)', fontSize: 'var(--font-size-xs)' }}>
              {v.loaiGiam === 2 ? `−${v.giaTriGiam}%` : v.loaiGiam === 3 ? 'Freeship' : `−${formatGia(v.giaTriGiam)}`}
              {' · '}
              {v.soLuongTong != null ? `còn ${v.soLuongTong - v.soLuongDaDung}/${v.soLuongTong}` : 'Không giới hạn'}
            </span>
          </div>
          <button className="btn btn-ghost" style={{ fontSize: 'var(--font-size-xs)', color: v.dangKichHoat ? 'var(--color-danger)' : 'var(--color-success)' }}
            onClick={() => doiTrangThai(v)}>
            {v.dangKichHoat ? 'Tắt mã' : 'Kích hoạt mã'}
          </button>
        </div>
      ))}
      {list.length === 0 && <p style={{ color: 'var(--color-text-muted)' }}>Chưa có voucher.</p>}
    </div>
  );
}
