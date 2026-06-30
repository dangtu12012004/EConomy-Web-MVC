using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class KhoaCascadeDeleteNCC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhapKhos_NhaCungCaps_MaNhaCungCap",
                table: "PhieuNhapKhos");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhapKhos_NhaCungCaps_MaNhaCungCap",
                table: "PhieuNhapKhos",
                column: "MaNhaCungCap",
                principalTable: "NhaCungCaps",
                principalColumn: "MaNhaCungCap",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhieuNhapKhos_NhaCungCaps_MaNhaCungCap",
                table: "PhieuNhapKhos");

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuNhapKhos_NhaCungCaps_MaNhaCungCap",
                table: "PhieuNhapKhos",
                column: "MaNhaCungCap",
                principalTable: "NhaCungCaps",
                principalColumn: "MaNhaCungCap",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
