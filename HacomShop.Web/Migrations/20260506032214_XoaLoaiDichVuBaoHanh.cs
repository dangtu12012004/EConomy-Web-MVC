using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class XoaLoaiDichVuBaoHanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "MaNhanVienKyThuat",
            //    table: "PhieuSuaChuaDichVus");

            migrationBuilder.DropColumn(
                name: "LoaiDichVu",
                table: "ChiTietTiepNhans");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "LoaiDichVu",
                table: "ChiTietTiepNhans",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
