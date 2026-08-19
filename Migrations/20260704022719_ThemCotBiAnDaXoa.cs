using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopDoCongNgheCu.Api.Migrations
{
    /// <inheritdoc />
    public partial class ThemCotBiAnDaXoa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BiAn",
                table: "SANPHAMITEM",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DaXoa",
                table: "SANPHAMITEM",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BiAn",
                table: "SANPHAMITEM");

            migrationBuilder.DropColumn(
                name: "DaXoa",
                table: "SANPHAMITEM");
        }
    }
}
