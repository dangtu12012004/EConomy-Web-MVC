using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class ThemPhieuGiaoHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DonViVanChuyens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDonVi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonViVanChuyens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PhieuGiaoHangs",
                columns: table => new
                {
                    MaPhieuGiao = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaDonHang = table.Column<int>(type: "int", nullable: false),
                    MaVanDon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaDVVC = table.Column<int>(type: "int", nullable: false),
                    LienHeId = table.Column<int>(type: "int", nullable: true),
                    NgayGiao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuGiaoHangs", x => x.MaPhieuGiao);
                    table.ForeignKey(
                        name: "FK_PhieuGiaoHangs_ContactSettings_LienHeId",
                        column: x => x.LienHeId,
                        principalTable: "ContactSettings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PhieuGiaoHangs_DonHangs_MaDonHang",
                        column: x => x.MaDonHang,
                        principalTable: "DonHangs",
                        principalColumn: "MaDonHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhieuGiaoHangs_DonViVanChuyens_MaDVVC",
                        column: x => x.MaDVVC,
                        principalTable: "DonViVanChuyens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuGiaoHangs_LienHeId",
                table: "PhieuGiaoHangs",
                column: "LienHeId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuGiaoHangs_MaDonHang",
                table: "PhieuGiaoHangs",
                column: "MaDonHang");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuGiaoHangs_MaDVVC",
                table: "PhieuGiaoHangs",
                column: "MaDVVC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhieuGiaoHangs");

            migrationBuilder.DropTable(
                name: "DonViVanChuyens");
        }
    }
}
