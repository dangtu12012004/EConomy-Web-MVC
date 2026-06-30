using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddModuleSuaChuaDichVu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhieuSuaChuaDichVus",
                columns: table => new
                {
                    MaPhieuSuaChua = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenKhachHang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TenThietBi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LyDoLapPhieu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaNhanVienKyThuat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayLapPhieu = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    TongTienDuKien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuSuaChuaDichVus", x => x.MaPhieuSuaChua);
                    table.ForeignKey(
                        name: "FK_PhieuSuaChuaDichVus_NhanViens_MaNhanVienKyThuat",
                        column: x => x.MaNhanVienKyThuat,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien");
                });

            migrationBuilder.CreateTable(
                name: "ChiTietSuaChuaDichVus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuSuaChua = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenHangMuc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietSuaChuaDichVus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietSuaChuaDichVus_PhieuSuaChuaDichVus_MaPhieuSuaChua",
                        column: x => x.MaPhieuSuaChua,
                        principalTable: "PhieuSuaChuaDichVus",
                        principalColumn: "MaPhieuSuaChua",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietSuaChuaDichVus_MaPhieuSuaChua",
                table: "ChiTietSuaChuaDichVus",
                column: "MaPhieuSuaChua");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuSuaChuaDichVus_MaNhanVienKyThuat",
                table: "PhieuSuaChuaDichVus",
                column: "MaNhanVienKyThuat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietSuaChuaDichVus");

            migrationBuilder.DropTable(
                name: "PhieuSuaChuaDichVus");
        }
    }
}
