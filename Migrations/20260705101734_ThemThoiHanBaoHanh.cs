using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopDoCongNgheCu.Api.Migrations
{
    /// <inheritdoc />
    public partial class ThemThoiHanBaoHanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThoiHanBaoHanhThang",
                table: "MODELSANPHAM",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuNoiBo",
                table: "BAOHANH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HinhThucGui",
                table: "BAOHANH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinhKienThay",
                table: "BAOHANH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoTuChoi",
                table: "BAOHANH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBatDauBaoHanh",
                table: "BAOHANH",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHetHanBaoHanh",
                table: "BAOHANH",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TrongThoiHan",
                table: "BAOHANH",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThoiHanBaoHanhThang",
                table: "MODELSANPHAM");

            migrationBuilder.DropColumn(
                name: "GhiChuNoiBo",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "HinhThucGui",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "LinhKienThay",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "LyDoTuChoi",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "NgayBatDauBaoHanh",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "NgayHetHanBaoHanh",
                table: "BAOHANH");

            migrationBuilder.DropColumn(
                name: "TrongThoiHan",
                table: "BAOHANH");
        }
    }
}
