using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class ThemPhieuNhapLai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhieuNhapLais",
                columns: table => new
                {
                    MaPhieuNhapLai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayLapPhieu = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaNhanVien = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MaDonHang = table.Column<int>(type: "int", nullable: false),
                    TenKhachHang = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TongTienHoanTra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuNhapLais", x => x.MaPhieuNhapLai);
                    table.ForeignKey(
                        name: "FK_PhieuNhapLais_DonHangs_MaDonHang",
                        column: x => x.MaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "MaDonHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhieuNhapLais_NhanViens_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanViens",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChiTietNhapLais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhieuNhapLai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SoSerial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonGiaTrenHoaDon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NgayMua = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoNgaySuDung = table.Column<int>(type: "int", nullable: false),
                    PhanTramKhauHao = table.Column<double>(type: "float", nullable: false),
                    SoTienHoanTra = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietNhapLais", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTietNhapLais_PhieuNhapLais_MaPhieuNhapLai",
                        column: x => x.MaPhieuNhapLai,
                        principalTable: "PhieuNhapLais",
                        principalColumn: "MaPhieuNhapLai",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTietNhapLais_SanPhams_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "MaSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhapLais_MaPhieuNhapLai",
                table: "ChiTietNhapLais",
                column: "MaPhieuNhapLai");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhapLais_MaSanPham",
                table: "ChiTietNhapLais",
                column: "MaSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapLais_MaDonHang",
                table: "PhieuNhapLais",
                column: "MaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuNhapLais_MaNhanVien",
                table: "PhieuNhapLais",
                column: "MaNhanVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietNhapLais");

            migrationBuilder.DropTable(
                name: "PhieuNhapLais");
        }
    }
}
