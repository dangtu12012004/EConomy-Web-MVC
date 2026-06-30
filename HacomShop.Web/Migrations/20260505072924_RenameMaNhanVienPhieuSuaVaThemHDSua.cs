using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class RenameMaNhanVienPhieuSuaVaThemHDSua : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuSuaChuaDichVus_NhanViens_MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus");

            migrationBuilder.DropIndex(
                name: "IX_PhieuSuaChuaDichVus_MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus");

            migrationBuilder.AlterColumn<string>(
                name: "MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "MaNhanVien",
                table: "PhieuSuaChuaDichVus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "HoaDonSuaChuas",
                columns: table => new
                {
                    MaHoaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaPhieuSuaChua = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaNhanVien = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThaiThanhToan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDonSuaChuas", x => x.MaHoaDon);
                    table.ForeignKey(
                        name: "FK_HoaDonSuaChuas_NhanViens_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien");
                    table.ForeignKey(
                        name: "FK_HoaDonSuaChuas_PhieuSuaChuaDichVus_MaPhieuSuaChua",
                        column: x => x.MaPhieuSuaChua,
                        principalTable: "PhieuSuaChuaDichVus",
                        principalColumn: "MaPhieuSuaChua");
                });

            migrationBuilder.CreateTable(
                name: "ChiTietHoaDonSuaChuas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoaDon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenHangMuc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietHoaDonSuaChuas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietHoaDonSuaChuas_HoaDonSuaChuas_MaHoaDon",
                        column: x => x.MaHoaDon,
                        principalTable: "HoaDonSuaChuas",
                        principalColumn: "MaHoaDon",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuSuaChuaDichVus_MaNhanVien",
                table: "PhieuSuaChuaDichVus",
                column: "MaNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDonSuaChuas_MaHoaDon",
                table: "ChiTietHoaDonSuaChuas",
                column: "MaHoaDon");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonSuaChuas_MaNhanVien",
                table: "HoaDonSuaChuas",
                column: "MaNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonSuaChuas_MaPhieuSuaChua",
                table: "HoaDonSuaChuas",
                column: "MaPhieuSuaChua");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuSuaChuaDichVus_NhanViens_MaNhanVien",
                table: "PhieuSuaChuaDichVus",
                column: "MaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuSuaChuaDichVus_NhanViens_MaNhanVien",
                table: "PhieuSuaChuaDichVus");

            migrationBuilder.DropTable(
                name: "ChiTietHoaDonSuaChuas");

            migrationBuilder.DropTable(
                name: "HoaDonSuaChuas");

            migrationBuilder.DropIndex(
                name: "IX_PhieuSuaChuaDichVus_MaNhanVien",
                table: "PhieuSuaChuaDichVus");

            migrationBuilder.DropColumn(
                name: "MaNhanVien",
                table: "PhieuSuaChuaDichVus");

            migrationBuilder.AlterColumn<string>(
                name: "MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuSuaChuaDichVus_MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                column: "MaNhanVienKyThuat");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuSuaChuaDichVus_NhanViens_MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                column: "MaNhanVienKyThuat",
                principalTable: "NhanViens",
                principalColumn: "MaNhanVien");
        }
    }
}
