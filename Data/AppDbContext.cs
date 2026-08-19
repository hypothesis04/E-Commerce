using Microsoft.EntityFrameworkCore;
using ShopDoCongNgheCu.Api.Entities;

namespace ShopDoCongNgheCu.Api.Data
{
    // AppDbContext — 23 bảng (22 cũ + CALAMVIEC mới).
    // Quy tắc chung: khóa ngoại Restrict (trừ dữ liệu phụ thuộc thuần túy dùng Cascade),
    // decimal mặc định (18,0), Unique+HasFilter cho cột unique được phép NULL.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
        public DbSet<DiaChi> DiaChis => Set<DiaChi>();
        public DbSet<XacThucOtp> XacThucOtps => Set<XacThucOtp>();
        public DbSet<DanhMucSanPham> DanhMucSanPhams => Set<DanhMucSanPham>();
        public DbSet<ModelSanPham> ModelSanPhams => Set<ModelSanPham>();
        public DbSet<SanPhamItem> SanPhamItems => Set<SanPhamItem>();
        public DbSet<HinhAnhSanPham> HinhAnhSanPhams => Set<HinhAnhSanPham>();
        public DbSet<LichSuGiaSanPham> LichSuGiaSanPhams => Set<LichSuGiaSanPham>();
        public DbSet<Voucher> Vouchers => Set<Voucher>();
        public DbSet<GioHang> GioHangs => Set<GioHang>();
        public DbSet<DatCoc> DatCocs => Set<DatCoc>();
        public DbSet<DonHang> DonHangs => Set<DonHang>();
        public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();
        public DbSet<TraHang> TraHangs => Set<TraHang>();
        public DbSet<BaoHanh> BaoHanhs => Set<BaoHanh>();
        public DbSet<DanhGia> DanhGias => Set<DanhGia>();
        public DbSet<ThanhToanTraGop> ThanhToanTraGops => Set<ThanhToanTraGop>();
        public DbSet<ThuMuaMay> ThuMuaMays => Set<ThuMuaMay>();
        public DbSet<ThongBao> ThongBaos => Set<ThongBao>();
        public DbSet<NhatKyHanhDong> NhatKyHanhDongs => Set<NhatKyHanhDong>();
        public DbSet<LichSuDiemThuong> LichSuDiemThuongs => Set<LichSuDiemThuong>();
        public DbSet<HopDongKyGui> HopDongKyGuis => Set<HopDongKyGui>();
        public DbSet<CaLamViec> CaLamViecs => Set<CaLamViec>(); // MỚI

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>().HavePrecision(18, 0);
            configurationBuilder.Properties<decimal?>().HavePrecision(18, 0);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== NGƯỜI DÙNG =====
            modelBuilder.Entity<NguoiDung>(e =>
            {
                e.ToTable("NGUOIDUNG");
                e.HasKey(x => x.UserID);
                e.Property(x => x.HoTen).HasMaxLength(100); // nullable — đăng ký chỉ cần SĐT
                e.Property(x => x.SoDienThoai).HasMaxLength(15).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150);
                e.Property(x => x.MatKhauHash).HasMaxLength(256).IsRequired();
                e.Property(x => x.MaGioiThieu).HasMaxLength(20);
                e.Property(x => x.RefreshToken).HasMaxLength(512);
                e.Property(x => x.RowVersion).IsRowVersion();
                e.HasIndex(x => x.SoDienThoai).IsUnique();
                e.HasIndex(x => x.Email);
                e.HasIndex(x => x.MaGioiThieu).IsUnique().HasFilter("[MaGioiThieu] IS NOT NULL");
                e.HasOne(x => x.NguoiGioiThieu).WithMany().HasForeignKey(x => x.NguoiGioiThieuID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DiaChi>(e =>
            {
                e.ToTable("DIACHI");
                e.HasKey(x => x.DiaChiID);
                e.Property(x => x.HoTenNguoiNhan).HasMaxLength(100).IsRequired();
                e.Property(x => x.SdtNguoiNhan).HasMaxLength(15).IsRequired();
                e.Property(x => x.DiaChiChiTiet).HasMaxLength(300).IsRequired();
                e.Property(x => x.Quan).HasMaxLength(100).IsRequired();
                e.Property(x => x.Tinh).HasMaxLength(100).IsRequired();
                e.HasOne(x => x.NguoiDung).WithMany(x => x.DiaChiList).HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<XacThucOtp>(e =>
            {
                e.ToTable("XACTHUCOTP");
                e.HasKey(x => x.OtpID);
                e.Property(x => x.SoDienThoai).HasMaxLength(15).IsRequired();
                e.Property(x => x.MaOtpHash).HasMaxLength(256).IsRequired();
                e.HasIndex(x => new { x.SoDienThoai, x.MucDich, x.ThoiGianTao }); // không FK — tài khoản chưa tồn tại lúc gửi OTP
            });

            // ===== SẢN PHẨM =====
            modelBuilder.Entity<DanhMucSanPham>(e =>
            {
                e.ToTable("DANHMUCSANPHAM");
                e.HasKey(x => x.DanhMucID);
                e.Property(x => x.TenDanhMuc).HasMaxLength(100).IsRequired();
                e.Property(x => x.Slug).HasMaxLength(120).IsRequired();
                e.Property(x => x.HinhAnh).HasMaxLength(300);
                e.HasIndex(x => x.TenDanhMuc).IsUnique();
                e.HasIndex(x => x.Slug).IsUnique();
                e.HasOne(x => x.DanhMucCha).WithMany().HasForeignKey(x => x.DanhMucChaID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ModelSanPham>(e =>
            {
                e.ToTable("MODELSANPHAM");
                e.HasKey(x => x.ModelID);
                e.Property(x => x.TenModel).HasMaxLength(200).IsRequired();
                e.Property(x => x.Hang).HasMaxLength(100).IsRequired();
                e.Property(x => x.Slug).HasMaxLength(250).IsRequired();
                e.Property(x => x.ThongSoKyThuat).HasColumnType("nvarchar(max)");
                e.Property(x => x.TongSoSao).HasPrecision(3, 1);
                e.HasIndex(x => x.Slug).IsUnique();
                e.HasIndex(x => x.DanhMucID);
                e.HasOne(x => x.DanhMucSanPham).WithMany(x => x.ModelSanPhamList).HasForeignKey(x => x.DanhMucID).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_ModelSanPham_ThongSoKyThuat_Json",
                    "[ThongSoKyThuat] IS NULL OR ISJSON([ThongSoKyThuat]) = 1"));
            });

            modelBuilder.Entity<SanPhamItem>(e =>
            {
                e.ToTable("SANPHAMITEM");
                e.HasKey(x => x.ItemID);
                e.Property(x => x.ImeiSerial).HasMaxLength(50).IsRequired();
                e.Property(x => x.MaSKU).HasMaxLength(30);
                e.Property(x => x.MoTaChiTiet).HasColumnType("nvarchar(max)").IsRequired();
                e.Property(x => x.ViTriKho).HasMaxLength(50);
                e.Property(x => x.TagHienThi).HasMaxLength(100);
                e.Property(x => x.NguonIMEI).HasMaxLength(100);
                e.Property(x => x.RowVersion).IsRowVersion(); // chống bán trùng 1 máy cho 2 khách
                e.HasIndex(x => x.ImeiSerial).IsUnique();
                e.HasIndex(x => x.MaSKU).IsUnique().HasFilter("[MaSKU] IS NOT NULL");
                e.HasIndex(x => new { x.TrangThai, x.NgayDangBan });
                e.HasIndex(x => new { x.ModelID, x.TrangThai });
                e.HasIndex(x => x.NgayBanCuoi); // batch job hàng tồn 30 ngày
                e.HasOne(x => x.ModelSanPham).WithMany(x => x.SanPhamItemList).HasForeignKey(x => x.ModelID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NhanVienKiemTra).WithMany().HasForeignKey(x => x.NhanVienKiemTraID).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_SanPhamItem_PhanTramPin",
                    "[PhanTramPin] IS NULL OR ([PhanTramPin] BETWEEN 0 AND 100)"));
                e.ToTable(t => t.HasCheckConstraint("CK_SanPhamItem_Gia", "[GiaBan] >= 0 AND [GiaVon] >= 0"));
            });

            modelBuilder.Entity<HinhAnhSanPham>(e =>
            {
                e.ToTable("HINHANHSANPHAM");
                e.HasKey(x => x.HinhAnhID);
                e.Property(x => x.UrlHinhAnh).HasMaxLength(500).IsRequired();
                e.HasOne(x => x.SanPhamItem).WithMany(x => x.HinhAnhList).HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Cascade); // ảnh phụ thuộc thuần túy
            });

            modelBuilder.Entity<LichSuGiaSanPham>(e =>
            {
                e.ToTable("LICHSUGIASANPHAM");
                e.HasKey(x => x.LichSuGiaID);
                e.Property(x => x.LyDo).HasMaxLength(300);
                e.HasOne(x => x.SanPhamItem).WithMany(x => x.LichSuGiaList).HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienID).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ĐƠN HÀNG =====
            modelBuilder.Entity<Voucher>(e =>
            {
                e.ToTable("VOUCHER");
                e.HasKey(x => x.VoucherID);
                e.Property(x => x.MaCode).HasMaxLength(50).IsRequired();
                e.Property(x => x.DanhMucApDung).HasMaxLength(100);
                e.Property(x => x.RowVersion).IsRowVersion(); // chống race condition lượt dùng cuối
                e.HasIndex(x => x.MaCode).IsUnique();
                e.ToTable(t => t.HasCheckConstraint("CK_Voucher_NgayHieuLuc", "[NgayKetThuc] > [NgayBatDau]"));
                e.ToTable(t => t.HasCheckConstraint("CK_Voucher_SoLuong",
                    "[SoLuongTong] IS NULL OR [SoLuongDaDung] <= [SoLuongTong]"));
            });

            modelBuilder.Entity<GioHang>(e =>
            {
                e.ToTable("GIOHANG");
                e.HasKey(x => x.GioHangID);
                e.Property(x => x.GuestSessionID).HasMaxLength(100);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ParentGioHang).WithMany().HasForeignKey(x => x.ParentGioHangID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DatCoc>(e =>
            {
                e.ToTable("DATCOC");
                e.HasKey(x => x.DatCocID);
                e.Property(x => x.GhiChuChinhSach).HasMaxLength(500);
                // 1 máy tối đa 1 cọc đang active
                e.HasIndex(x => x.ItemID).IsUnique().HasFilter("[TrangThai] = 1").HasDatabaseName("UX_DatCoc_ItemID_Active");
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DonHang>(e =>
            {
                e.ToTable("DONHANG");
                e.HasKey(x => x.DonHangID);
                e.Property(x => x.MaVanDon).HasMaxLength(50);
                e.Property(x => x.GhiChuKhach).HasMaxLength(500);
                e.HasIndex(x => x.MaVanDon).IsUnique().HasFilter("[MaVanDon] IS NOT NULL");
                e.HasIndex(x => new { x.UserID, x.TrangThaiDonHang });
                e.HasIndex(x => new { x.TrangThaiThanhToan, x.NgayTaoDon }); // batch job dọn đơn quá hạn
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.DiaChi).WithMany().HasForeignKey(x => x.DiaChiID).OnDelete(DeleteBehavior.Restrict); // nullable — đơn tại quầy
                e.HasOne(x => x.Voucher).WithMany().HasForeignKey(x => x.VoucherID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.DatCoc).WithMany().HasForeignKey(x => x.DatCocID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.CaLamViec).WithMany(x => x.DonHangList).HasForeignKey(x => x.CaLamViecID).OnDelete(DeleteBehavior.Restrict); // MỚI
                e.ToTable(t => t.HasCheckConstraint("CK_DonHang_TongTien", "[TongThanhToan] >= 0 AND [TongTienHang] >= 0"));
                e.ToTable(t => t.HasCheckConstraint("CK_DonHang_PhiShip",
                    "[PhiVanChuyen] >= 0 AND ([GiaTriGiamVoucher] IS NULL OR [GiaTriGiamVoucher] >= 0)"));
            });

            modelBuilder.Entity<ChiTietDonHang>(e =>
            {
                e.ToTable("CHITIETDONHANG");
                e.HasKey(x => x.ChiTietID);
                e.Property(x => x.ImeiSnapshot).HasMaxLength(50); // đối soát chống tráo máy khi trả hàng
                e.HasOne(x => x.DonHang).WithMany(x => x.ChiTietList).HasForeignKey(x => x.DonHangID).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== HẬU MÃI =====
            modelBuilder.Entity<TraHang>(e =>
            {
                e.ToTable("TRAHANG");
                e.HasKey(x => x.TraTraID);
                e.Property(x => x.MoTaChiTiet).HasMaxLength(1000).IsRequired();
                e.Property(x => x.UrlVideoDocKiem).HasMaxLength(500); // video tùy chọn, giúp admin xử lý nhanh hơn
                e.Property(x => x.UrlAnhMinhChung).HasColumnType("nvarchar(max)");
                e.Property(x => x.MaVanDonHoanHang).HasMaxLength(50);
                e.Property(x => x.ImeiKiemTraKhiNhan).HasMaxLength(50);
                e.Property(x => x.KetQuaKiemTra).HasMaxLength(500);
                e.HasOne(x => x.DonHang).WithMany().HasForeignKey(x => x.DonHangID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.AdminXuLy).WithMany().HasForeignKey(x => x.AdminXuLyID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BaoHanh>(e =>
            {
                e.ToTable("BAOHANH");
                e.HasKey(x => x.BaoHanhID);
                e.Property(x => x.MaBaoHanh).HasMaxLength(30).IsRequired();
                e.Property(x => x.ImeiXacNhan).HasMaxLength(50).IsRequired();
                e.Property(x => x.MoTaLoi).HasMaxLength(1000).IsRequired();
                e.HasIndex(x => x.MaBaoHanh).IsUnique();
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NhanVienKyThuat).WithMany().HasForeignKey(x => x.NhanVienKyThuatID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DanhGia>(e =>
            {
                e.ToTable("DANHGIA");
                e.HasKey(x => x.DanhGiaID);
                e.Property(x => x.NoiDung).HasMaxLength(2000);
                e.Property(x => x.UrlMedia).HasColumnType("nvarchar(max)");
                e.Property(x => x.TagPhanLoai).HasMaxLength(100);
                e.Property(x => x.PhanHoiShop).HasMaxLength(1000);
                e.HasIndex(x => x.ChiTietDonHangID).IsUnique(); // 1 lượt mua = 1 review
                e.HasOne(x => x.ChiTietDonHang).WithMany().HasForeignKey(x => x.ChiTietDonHangID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItem).WithMany().HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_DanhGia_SoSao", "[SoSao] BETWEEN 1 AND 5"));
            });

            modelBuilder.Entity<ThanhToanTraGop>(e =>
            {
                e.ToTable("THANHTOANTRAGOP");
                e.HasKey(x => x.TraGopID);
                e.Property(x => x.LaiSuat).HasPrecision(5, 2);
                e.HasIndex(x => x.DonHangID).IsUnique();
                e.HasOne(x => x.DonHang).WithMany().HasForeignKey(x => x.DonHangID).OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t => t.HasCheckConstraint("CK_TraGop_SoKyHan", "[SoKyHan] IN (3, 6, 12, 24)"));
                e.ToTable(t => t.HasCheckConstraint("CK_TraGop_KyDaThanhToan",
                    "[KyDaThanhToan] >= 0 AND [KyDaThanhToan] <= [SoKyHan]"));
            });

            modelBuilder.Entity<ThuMuaMay>(e =>
            {
                e.ToTable("THUMUAMAY");
                e.HasKey(x => x.ThuMuaID);
                e.Property(x => x.TenNguoiBan).HasMaxLength(100).IsRequired();
                e.Property(x => x.SdtNguoiBan).HasMaxLength(15).IsRequired();
                e.Property(x => x.CccdNguoiBan).HasMaxLength(20).IsRequired();
                e.Property(x => x.UrlAnhCCCD).HasMaxLength(500).IsRequired();
                e.Property(x => x.TenMay).HasMaxLength(200).IsRequired();
                e.Property(x => x.ImeiSerial).HasMaxLength(50);
                e.Property(x => x.TinhTrangKhaiTao).HasMaxLength(500).IsRequired();
                e.Property(x => x.LyDoChenhLech).HasMaxLength(300);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItemTao).WithMany().HasForeignKey(x => x.ItemIDTao).OnDelete(DeleteBehavior.Restrict);
            });

            // ===== VẬN HÀNH =====
            modelBuilder.Entity<ThongBao>(e =>
            {
                e.ToTable("THONGBAO");
                e.HasKey(x => x.ThongBaoID);
                e.Property(x => x.TieuDe).HasMaxLength(200).IsRequired();
                e.Property(x => x.NoiDung).HasMaxLength(1000).IsRequired();
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NhatKyHanhDong>(e =>
            {
                e.ToTable("NHATKYHANHDONG");
                e.HasKey(x => x.LogID);
                e.Property(x => x.BangThayDoi).HasMaxLength(100).IsRequired();
                e.Property(x => x.HanhDong).HasMaxLength(50).IsRequired();
                e.Property(x => x.GiaTriCu).HasColumnType("nvarchar(max)");
                e.Property(x => x.GiaTriMoi).HasColumnType("nvarchar(max)");
                e.Property(x => x.DiaChiIP).HasMaxLength(50);
                e.HasIndex(x => new { x.BangThayDoi, x.RecordID, x.ThoiGian });
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LichSuDiemThuong>(e =>
            {
                e.ToTable("LICHSUDIEMTHUONG");
                e.HasKey(x => x.LichSuDiemID);
                e.Property(x => x.GhiChu).HasMaxLength(200);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.DonHang).WithMany().HasForeignKey(x => x.DonHangID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.TraHang).WithMany().HasForeignKey(x => x.TraTraID).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HopDongKyGui>(e =>
            {
                e.ToTable("HOPDONGKYGUI");
                e.HasKey(x => x.HopDongID);
                e.Property(x => x.PhanTramHoaHong).HasPrecision(5, 2);
                e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.SanPhamItem).WithMany(x => x.HopDongKyGuiList).HasForeignKey(x => x.ItemID).OnDelete(DeleteBehavior.Restrict); // 1 máy ký gửi được nhiều lần
                e.ToTable(t => t.HasCheckConstraint("CK_HopDongKyGui_NgayHetHan", "[NgayHetHan] > [NgayBatDau]"));
            });

            // MỚI — ca làm việc tại quầy
            modelBuilder.Entity<CaLamViec>(e =>
            {
                e.ToTable("CALAMVIEC");
                e.HasKey(x => x.CaID);
                e.Property(x => x.GhiChu).HasMaxLength(500);
                // 1 nhân viên chỉ được mở 1 ca tại 1 thời điểm
                e.HasIndex(x => x.NhanVienID).IsUnique().HasFilter("[TrangThai] = 1").HasDatabaseName("UX_CaLamViec_NhanVien_DangMo");
                e.HasOne(x => x.NhanVien).WithMany().HasForeignKey(x => x.NhanVienID).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
