using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopDoCongNgheCu.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DANHMUCSANPHAM",
                columns: table => new
                {
                    DanhMucID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDanhMuc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DanhMucChaID = table.Column<int>(type: "int", nullable: true),
                    HinhAnh = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ThuTuHienThi = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DANHMUCSANPHAM", x => x.DanhMucID);
                    table.ForeignKey(
                        name: "FK_DANHMUCSANPHAM_DANHMUCSANPHAM_DanhMucChaID",
                        column: x => x.DanhMucChaID,
                        principalTable: "DANHMUCSANPHAM",
                        principalColumn: "DanhMucID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MatKhauHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    VaiTro = table.Column<byte>(type: "tinyint", nullable: false),
                    HangThanhVien = table.Column<byte>(type: "tinyint", nullable: true),
                    TongChiTieu = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    DiemTichLuy = table.Column<int>(type: "int", nullable: false),
                    MaGioiThieu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    NguoiGioiThieuID = table.Column<int>(type: "int", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGUOIDUNG", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_NGUOIDUNG_NGUOIDUNG_NguoiGioiThieuID",
                        column: x => x.NguoiGioiThieuID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VOUCHER",
                columns: table => new
                {
                    VoucherID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LoaiGiam = table.Column<byte>(type: "tinyint", nullable: false),
                    GiaTriGiam = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    GiamToiDa = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    DonToiThieu = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    HangApDung = table.Column<byte>(type: "tinyint", nullable: true),
                    DanhMucApDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoLuongTong = table.Column<int>(type: "int", nullable: true),
                    SoLuongDaDung = table.Column<int>(type: "int", nullable: false),
                    SoLanMoiKhach = table.Column<byte>(type: "tinyint", nullable: true),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoaiVoucher = table.Column<byte>(type: "tinyint", nullable: false),
                    DangKichHoat = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VOUCHER", x => x.VoucherID);
                    table.CheckConstraint("CK_Voucher_NgayHieuLuc", "[NgayKetThuc] > [NgayBatDau]");
                    table.CheckConstraint("CK_Voucher_SoLuong", "[SoLuongTong] IS NULL OR [SoLuongDaDung] <= [SoLuongTong]");
                });

            migrationBuilder.CreateTable(
                name: "XACTHUCOTP",
                columns: table => new
                {
                    OtpID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    MaOtpHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    MucDich = table.Column<byte>(type: "tinyint", nullable: false),
                    ThoiGianTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianHetHan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoLanThuSai = table.Column<byte>(type: "tinyint", nullable: false),
                    DaXacThucThanhCong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XACTHUCOTP", x => x.OtpID);
                });

            migrationBuilder.CreateTable(
                name: "MODELSANPHAM",
                columns: table => new
                {
                    ModelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanhMucID = table.Column<int>(type: "int", nullable: false),
                    TenModel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Hang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NamSanXuat = table.Column<short>(type: "smallint", nullable: true),
                    ThongSoKyThuat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TongSoSao = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: true),
                    SoLuongDanhGia = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MODELSANPHAM", x => x.ModelID);
                    table.CheckConstraint("CK_ModelSanPham_ThongSoKyThuat_Json", "[ThongSoKyThuat] IS NULL OR ISJSON([ThongSoKyThuat]) = 1");
                    table.ForeignKey(
                        name: "FK_MODELSANPHAM_DANHMUCSANPHAM_DanhMucID",
                        column: x => x.DanhMucID,
                        principalTable: "DANHMUCSANPHAM",
                        principalColumn: "DanhMucID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CALAMVIEC",
                columns: table => new
                {
                    CaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    ThoiGianMoCa = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianDongCa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TienMatDauCa = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    TienMatCuoiCaKhaiBao = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    TienMatHeThong = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    ChenhLech = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CALAMVIEC", x => x.CaID);
                    table.ForeignKey(
                        name: "FK_CALAMVIEC_NGUOIDUNG_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DIACHI",
                columns: table => new
                {
                    DiaChiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    HoTenNguoiNhan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SdtNguoiNhan = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DiaChiChiTiet = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Quan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tinh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LaMacDinh = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DIACHI", x => x.DiaChiID);
                    table.ForeignKey(
                        name: "FK_DIACHI_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NHATKYHANHDONG",
                columns: table => new
                {
                    LogID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    BangThayDoi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecordID = table.Column<int>(type: "int", nullable: true),
                    HanhDong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GiaTriCu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GiaTriMoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChiIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHATKYHANHDONG", x => x.LogID);
                    table.ForeignKey(
                        name: "FK_NHATKYHANHDONG_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THONGBAO",
                columns: table => new
                {
                    ThongBaoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    LoaiThongBao = table.Column<byte>(type: "tinyint", nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Kenh = table.Column<byte>(type: "tinyint", nullable: false),
                    DaDoc = table.Column<bool>(type: "bit", nullable: false),
                    TrangThaiGui = table.Column<byte>(type: "tinyint", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THONGBAO", x => x.ThongBaoID);
                    table.ForeignKey(
                        name: "FK_THONGBAO_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SANPHAMITEM",
                columns: table => new
                {
                    ItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelID = table.Column<int>(type: "int", nullable: false),
                    ImeiSerial = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaSKU = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TinhTrangNgoaiHinh = table.Column<byte>(type: "tinyint", nullable: false),
                    PhanTramPin = table.Column<byte>(type: "tinyint", nullable: true),
                    MoTaChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaVon = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    GiaBan = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    GiaFlashSale = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    LoaiHang = table.Column<byte>(type: "tinyint", nullable: false),
                    NgayNhapKho = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayDangBan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayBanCuoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ViTriKho = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DaKiemTraiCloud = table.Column<bool>(type: "bit", nullable: false),
                    NgayKiemTraiCloud = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NhanVienKiemTraID = table.Column<int>(type: "int", nullable: true),
                    TagHienThi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LuotXem = table.Column<int>(type: "int", nullable: false),
                    NguonIMEI = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SANPHAMITEM", x => x.ItemID);
                    table.CheckConstraint("CK_SanPhamItem_Gia", "[GiaBan] >= 0 AND [GiaVon] >= 0");
                    table.CheckConstraint("CK_SanPhamItem_PhanTramPin", "[PhanTramPin] IS NULL OR ([PhanTramPin] BETWEEN 0 AND 100)");
                    table.ForeignKey(
                        name: "FK_SANPHAMITEM_MODELSANPHAM_ModelID",
                        column: x => x.ModelID,
                        principalTable: "MODELSANPHAM",
                        principalColumn: "ModelID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SANPHAMITEM_NGUOIDUNG_NhanVienKiemTraID",
                        column: x => x.NhanVienKiemTraID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BAOHANH",
                columns: table => new
                {
                    BaoHanhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaBaoHanh = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ImeiXacNhan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MoTaLoi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    ChiPhiLinhKien = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    NhanVienKyThuatID = table.Column<int>(type: "int", nullable: true),
                    NgayNhanMay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHenTra = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTraMay = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BAOHANH", x => x.BaoHanhID);
                    table.ForeignKey(
                        name: "FK_BAOHANH_NGUOIDUNG_NhanVienKyThuatID",
                        column: x => x.NhanVienKyThuatID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BAOHANH_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BAOHANH_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DATCOC",
                columns: table => new
                {
                    DatCocID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    SoTienCoc = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    ThoiHanGiu = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    GhiChuChinhSach = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATCOC", x => x.DatCocID);
                    table.ForeignKey(
                        name: "FK_DATCOC_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DATCOC_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GIOHANG",
                columns: table => new
                {
                    GioHangID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    NgayThem = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false),
                    ThoiGianHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuestSessionID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentGioHangID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GIOHANG", x => x.GioHangID);
                    table.ForeignKey(
                        name: "FK_GIOHANG_GIOHANG_ParentGioHangID",
                        column: x => x.ParentGioHangID,
                        principalTable: "GIOHANG",
                        principalColumn: "GioHangID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GIOHANG_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GIOHANG_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HINHANHSANPHAM",
                columns: table => new
                {
                    HinhAnhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    UrlHinhAnh = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LoaiAnh = table.Column<byte>(type: "tinyint", nullable: false),
                    LaChinh = table.Column<bool>(type: "bit", nullable: false),
                    ThuTu = table.Column<byte>(type: "tinyint", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HINHANHSANPHAM", x => x.HinhAnhID);
                    table.ForeignKey(
                        name: "FK_HINHANHSANPHAM_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HOPDONGKYGUI",
                columns: table => new
                {
                    HopDongID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    GiaSan = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    PhanTramHoaHong = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HOPDONGKYGUI", x => x.HopDongID);
                    table.CheckConstraint("CK_HopDongKyGui_NgayHetHan", "[NgayHetHan] > [NgayBatDau]");
                    table.ForeignKey(
                        name: "FK_HOPDONGKYGUI_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HOPDONGKYGUI_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LICHSUGIASANPHAM",
                columns: table => new
                {
                    LichSuGiaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    GiaCu = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    GiaMoi = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    NgayThayDoi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LICHSUGIASANPHAM", x => x.LichSuGiaID);
                    table.ForeignKey(
                        name: "FK_LICHSUGIASANPHAM_NGUOIDUNG_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LICHSUGIASANPHAM_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "THUMUAMAY",
                columns: table => new
                {
                    ThuMuaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    TenNguoiBan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SdtNguoiBan = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CccdNguoiBan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UrlAnhCCCD = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TenMay = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ImeiSerial = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TinhTrangKhaiTao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    GiaBaoGiaDuKien = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    GiaThucMua = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    LyDoChenhLech = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    ItemIDTao = table.Column<int>(type: "int", nullable: true),
                    NgayYeuCau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayGiaoDich = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THUMUAMAY", x => x.ThuMuaID);
                    table.ForeignKey(
                        name: "FK_THUMUAMAY_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_THUMUAMAY_SANPHAMITEM_ItemIDTao",
                        column: x => x.ItemIDTao,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DONHANG",
                columns: table => new
                {
                    DonHangID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVanDon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    DiaChiID = table.Column<int>(type: "int", nullable: true),
                    VoucherID = table.Column<int>(type: "int", nullable: true),
                    DatCocID = table.Column<int>(type: "int", nullable: true),
                    CaLamViecID = table.Column<int>(type: "int", nullable: true),
                    TongTienHang = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    PhiVanChuyen = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    GiaTriGiamVoucher = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    DiemSuDung = table.Column<int>(type: "int", nullable: true),
                    TongThanhToan = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    PhuongThucThanhToan = table.Column<byte>(type: "tinyint", nullable: false),
                    TrangThaiDonHang = table.Column<byte>(type: "tinyint", nullable: false),
                    TrangThaiThanhToan = table.Column<byte>(type: "tinyint", nullable: false),
                    LoaiVanChuyen = table.Column<byte>(type: "tinyint", nullable: false),
                    GhiChuKhach = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NguonTaoDon = table.Column<byte>(type: "tinyint", nullable: true),
                    DiemTichLuyNhan = table.Column<int>(type: "int", nullable: true),
                    NgayTaoDon = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayGiao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayHoanTat = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DONHANG", x => x.DonHangID);
                    table.CheckConstraint("CK_DonHang_PhiShip", "[PhiVanChuyen] >= 0 AND ([GiaTriGiamVoucher] IS NULL OR [GiaTriGiamVoucher] >= 0)");
                    table.CheckConstraint("CK_DonHang_TongTien", "[TongThanhToan] >= 0 AND [TongTienHang] >= 0");
                    table.ForeignKey(
                        name: "FK_DONHANG_CALAMVIEC_CaLamViecID",
                        column: x => x.CaLamViecID,
                        principalTable: "CALAMVIEC",
                        principalColumn: "CaID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONHANG_DATCOC_DatCocID",
                        column: x => x.DatCocID,
                        principalTable: "DATCOC",
                        principalColumn: "DatCocID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONHANG_DIACHI_DiaChiID",
                        column: x => x.DiaChiID,
                        principalTable: "DIACHI",
                        principalColumn: "DiaChiID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONHANG_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DONHANG_VOUCHER_VoucherID",
                        column: x => x.VoucherID,
                        principalTable: "VOUCHER",
                        principalColumn: "VoucherID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CHITIETDONHANG",
                columns: table => new
                {
                    ChiTietID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    GiaThanhToanThucTe = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    LoaiChiTiet = table.Column<byte>(type: "tinyint", nullable: false),
                    ImeiSnapshot = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETDONHANG", x => x.ChiTietID);
                    table.ForeignKey(
                        name: "FK_CHITIETDONHANG_DONHANG_DonHangID",
                        column: x => x.DonHangID,
                        principalTable: "DONHANG",
                        principalColumn: "DonHangID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETDONHANG_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "THANHTOANTRAGOP",
                columns: table => new
                {
                    TraGopID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    DonViTraGop = table.Column<byte>(type: "tinyint", nullable: false),
                    SoKyHan = table.Column<byte>(type: "tinyint", nullable: false),
                    LaiSuat = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SoTienMoiKy = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false),
                    KyDaThanhToan = table.Column<byte>(type: "tinyint", nullable: false),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_THANHTOANTRAGOP", x => x.TraGopID);
                    table.CheckConstraint("CK_TraGop_KyDaThanhToan", "[KyDaThanhToan] >= 0 AND [KyDaThanhToan] <= [SoKyHan]");
                    table.CheckConstraint("CK_TraGop_SoKyHan", "[SoKyHan] IN (3, 6, 12, 24)");
                    table.ForeignKey(
                        name: "FK_THANHTOANTRAGOP_DONHANG_DonHangID",
                        column: x => x.DonHangID,
                        principalTable: "DONHANG",
                        principalColumn: "DonHangID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TRAHANG",
                columns: table => new
                {
                    TraTraID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    LyDo = table.Column<byte>(type: "tinyint", nullable: false),
                    MoTaChiTiet = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    UrlVideoDocKiem = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UrlAnhMinhChung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    MaVanDonHoanHang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImeiKiemTraKhiNhan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    KetQuaKiemTra = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoTienHoan = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: true),
                    NgayYeuCau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayXuLy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminXuLyID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRAHANG", x => x.TraTraID);
                    table.ForeignKey(
                        name: "FK_TRAHANG_DONHANG_DonHangID",
                        column: x => x.DonHangID,
                        principalTable: "DONHANG",
                        principalColumn: "DonHangID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TRAHANG_NGUOIDUNG_AdminXuLyID",
                        column: x => x.AdminXuLyID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TRAHANG_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TRAHANG_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DANHGIA",
                columns: table => new
                {
                    DanhGiaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiTietDonHangID = table.Column<int>(type: "int", nullable: false),
                    ItemID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    SoSao = table.Column<byte>(type: "tinyint", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    UrlMedia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TagPhanLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThai = table.Column<byte>(type: "tinyint", nullable: false),
                    PhanHoiShop = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayDanhGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayPhanHoi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DANHGIA", x => x.DanhGiaID);
                    table.CheckConstraint("CK_DanhGia_SoSao", "[SoSao] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_DANHGIA_CHITIETDONHANG_ChiTietDonHangID",
                        column: x => x.ChiTietDonHangID,
                        principalTable: "CHITIETDONHANG",
                        principalColumn: "ChiTietID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DANHGIA_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DANHGIA_SANPHAMITEM_ItemID",
                        column: x => x.ItemID,
                        principalTable: "SANPHAMITEM",
                        principalColumn: "ItemID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LICHSUDIEMTHUONG",
                columns: table => new
                {
                    LichSuDiemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    SoDiemThayDoi = table.Column<int>(type: "int", nullable: false),
                    LoaiGiaoDich = table.Column<byte>(type: "tinyint", nullable: false),
                    DonHangID = table.Column<int>(type: "int", nullable: true),
                    TraTraID = table.Column<int>(type: "int", nullable: true),
                    NgayGiaoDich = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LICHSUDIEMTHUONG", x => x.LichSuDiemID);
                    table.ForeignKey(
                        name: "FK_LICHSUDIEMTHUONG_DONHANG_DonHangID",
                        column: x => x.DonHangID,
                        principalTable: "DONHANG",
                        principalColumn: "DonHangID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LICHSUDIEMTHUONG_NGUOIDUNG_UserID",
                        column: x => x.UserID,
                        principalTable: "NGUOIDUNG",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LICHSUDIEMTHUONG_TRAHANG_TraTraID",
                        column: x => x.TraTraID,
                        principalTable: "TRAHANG",
                        principalColumn: "TraTraID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BAOHANH_ItemID",
                table: "BAOHANH",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_BAOHANH_MaBaoHanh",
                table: "BAOHANH",
                column: "MaBaoHanh",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BAOHANH_NhanVienKyThuatID",
                table: "BAOHANH",
                column: "NhanVienKyThuatID");

            migrationBuilder.CreateIndex(
                name: "IX_BAOHANH_UserID",
                table: "BAOHANH",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "UX_CaLamViec_NhanVien_DangMo",
                table: "CALAMVIEC",
                column: "NhanVienID",
                unique: true,
                filter: "[TrangThai] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONHANG_DonHangID",
                table: "CHITIETDONHANG",
                column: "DonHangID");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETDONHANG_ItemID",
                table: "CHITIETDONHANG",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_DANHGIA_ChiTietDonHangID",
                table: "DANHGIA",
                column: "ChiTietDonHangID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DANHGIA_ItemID",
                table: "DANHGIA",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_DANHGIA_UserID",
                table: "DANHGIA",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_DANHMUCSANPHAM_DanhMucChaID",
                table: "DANHMUCSANPHAM",
                column: "DanhMucChaID");

            migrationBuilder.CreateIndex(
                name: "IX_DANHMUCSANPHAM_Slug",
                table: "DANHMUCSANPHAM",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DANHMUCSANPHAM_TenDanhMuc",
                table: "DANHMUCSANPHAM",
                column: "TenDanhMuc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DATCOC_UserID",
                table: "DATCOC",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "UX_DatCoc_ItemID_Active",
                table: "DATCOC",
                column: "ItemID",
                unique: true,
                filter: "[TrangThai] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_DIACHI_UserID",
                table: "DIACHI",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_CaLamViecID",
                table: "DONHANG",
                column: "CaLamViecID");

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_DatCocID",
                table: "DONHANG",
                column: "DatCocID");

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_DiaChiID",
                table: "DONHANG",
                column: "DiaChiID");

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_MaVanDon",
                table: "DONHANG",
                column: "MaVanDon",
                unique: true,
                filter: "[MaVanDon] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_TrangThaiThanhToan_NgayTaoDon",
                table: "DONHANG",
                columns: new[] { "TrangThaiThanhToan", "NgayTaoDon" });

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_UserID_TrangThaiDonHang",
                table: "DONHANG",
                columns: new[] { "UserID", "TrangThaiDonHang" });

            migrationBuilder.CreateIndex(
                name: "IX_DONHANG_VoucherID",
                table: "DONHANG",
                column: "VoucherID");

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_ItemID",
                table: "GIOHANG",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_ParentGioHangID",
                table: "GIOHANG",
                column: "ParentGioHangID");

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_UserID",
                table: "GIOHANG",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_HINHANHSANPHAM_ItemID",
                table: "HINHANHSANPHAM",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_HOPDONGKYGUI_ItemID",
                table: "HOPDONGKYGUI",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_HOPDONGKYGUI_UserID",
                table: "HOPDONGKYGUI",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUDIEMTHUONG_DonHangID",
                table: "LICHSUDIEMTHUONG",
                column: "DonHangID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUDIEMTHUONG_TraTraID",
                table: "LICHSUDIEMTHUONG",
                column: "TraTraID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUDIEMTHUONG_UserID",
                table: "LICHSUDIEMTHUONG",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUGIASANPHAM_ItemID",
                table: "LICHSUGIASANPHAM",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_LICHSUGIASANPHAM_NhanVienID",
                table: "LICHSUGIASANPHAM",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_MODELSANPHAM_DanhMucID",
                table: "MODELSANPHAM",
                column: "DanhMucID");

            migrationBuilder.CreateIndex(
                name: "IX_MODELSANPHAM_Slug",
                table: "MODELSANPHAM",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_Email",
                table: "NGUOIDUNG",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_MaGioiThieu",
                table: "NGUOIDUNG",
                column: "MaGioiThieu",
                unique: true,
                filter: "[MaGioiThieu] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_NguoiGioiThieuID",
                table: "NGUOIDUNG",
                column: "NguoiGioiThieuID");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_SoDienThoai",
                table: "NGUOIDUNG",
                column: "SoDienThoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NHATKYHANHDONG_BangThayDoi_RecordID_ThoiGian",
                table: "NHATKYHANHDONG",
                columns: new[] { "BangThayDoi", "RecordID", "ThoiGian" });

            migrationBuilder.CreateIndex(
                name: "IX_NHATKYHANHDONG_UserID",
                table: "NHATKYHANHDONG",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_ImeiSerial",
                table: "SANPHAMITEM",
                column: "ImeiSerial",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_MaSKU",
                table: "SANPHAMITEM",
                column: "MaSKU",
                unique: true,
                filter: "[MaSKU] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_ModelID_TrangThai",
                table: "SANPHAMITEM",
                columns: new[] { "ModelID", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_NgayBanCuoi",
                table: "SANPHAMITEM",
                column: "NgayBanCuoi");

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_NhanVienKiemTraID",
                table: "SANPHAMITEM",
                column: "NhanVienKiemTraID");

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAMITEM_TrangThai_NgayDangBan",
                table: "SANPHAMITEM",
                columns: new[] { "TrangThai", "NgayDangBan" });

            migrationBuilder.CreateIndex(
                name: "IX_THANHTOANTRAGOP_DonHangID",
                table: "THANHTOANTRAGOP",
                column: "DonHangID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_THONGBAO_UserID",
                table: "THONGBAO",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_THUMUAMAY_ItemIDTao",
                table: "THUMUAMAY",
                column: "ItemIDTao");

            migrationBuilder.CreateIndex(
                name: "IX_THUMUAMAY_UserID",
                table: "THUMUAMAY",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TRAHANG_AdminXuLyID",
                table: "TRAHANG",
                column: "AdminXuLyID");

            migrationBuilder.CreateIndex(
                name: "IX_TRAHANG_DonHangID",
                table: "TRAHANG",
                column: "DonHangID");

            migrationBuilder.CreateIndex(
                name: "IX_TRAHANG_ItemID",
                table: "TRAHANG",
                column: "ItemID");

            migrationBuilder.CreateIndex(
                name: "IX_TRAHANG_UserID",
                table: "TRAHANG",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_VOUCHER_MaCode",
                table: "VOUCHER",
                column: "MaCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XACTHUCOTP_SoDienThoai_MucDich_ThoiGianTao",
                table: "XACTHUCOTP",
                columns: new[] { "SoDienThoai", "MucDich", "ThoiGianTao" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BAOHANH");

            migrationBuilder.DropTable(
                name: "DANHGIA");

            migrationBuilder.DropTable(
                name: "GIOHANG");

            migrationBuilder.DropTable(
                name: "HINHANHSANPHAM");

            migrationBuilder.DropTable(
                name: "HOPDONGKYGUI");

            migrationBuilder.DropTable(
                name: "LICHSUDIEMTHUONG");

            migrationBuilder.DropTable(
                name: "LICHSUGIASANPHAM");

            migrationBuilder.DropTable(
                name: "NHATKYHANHDONG");

            migrationBuilder.DropTable(
                name: "THANHTOANTRAGOP");

            migrationBuilder.DropTable(
                name: "THONGBAO");

            migrationBuilder.DropTable(
                name: "THUMUAMAY");

            migrationBuilder.DropTable(
                name: "XACTHUCOTP");

            migrationBuilder.DropTable(
                name: "CHITIETDONHANG");

            migrationBuilder.DropTable(
                name: "TRAHANG");

            migrationBuilder.DropTable(
                name: "DONHANG");

            migrationBuilder.DropTable(
                name: "CALAMVIEC");

            migrationBuilder.DropTable(
                name: "DATCOC");

            migrationBuilder.DropTable(
                name: "DIACHI");

            migrationBuilder.DropTable(
                name: "VOUCHER");

            migrationBuilder.DropTable(
                name: "SANPHAMITEM");

            migrationBuilder.DropTable(
                name: "MODELSANPHAM");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG");

            migrationBuilder.DropTable(
                name: "DANHMUCSANPHAM");
        }
    }
}
