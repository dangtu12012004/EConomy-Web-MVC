using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class BoSungNgayHoanThanhDonHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuKiemKes_Khos_MaKho",
                table: "PhieuKiemKes");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhapKhos_Khos_MaKho",
                table: "PhieuNhapKhos");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHoanThanh",
                table: "DonHangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuKiemKes_Khos_MaKho",
                table: "PhieuKiemKes",
                column: "MaKho",
                principalTable: "Khos",
                principalColumn: "MaKho",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhapKhos_Khos_MaKho",
                table: "PhieuNhapKhos",
                column: "MaKho",
                principalTable: "Khos",
                principalColumn: "MaKho",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuKiemKes_Khos_MaKho",
                table: "PhieuKiemKes");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhapKhos_Khos_MaKho",
                table: "PhieuNhapKhos");

            migrationBuilder.DropColumn(
                name: "NgayHoanThanh",
                table: "DonHangs");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuKiemKes_Khos_MaKho",
                table: "PhieuKiemKes",
                column: "MaKho",
                principalTable: "Khos",
                principalColumn: "MaKho",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhapKhos_Khos_MaKho",
                table: "PhieuNhapKhos",
                column: "MaKho",
                principalTable: "Khos",
                principalColumn: "MaKho",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
