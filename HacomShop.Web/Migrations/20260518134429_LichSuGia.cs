using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class LichSuGia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LichSuGiaSanPhams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSanPham = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GiaCu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GiaMoi = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NgayThayDoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiThayDoi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuGiaSanPhams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuGiaSanPhams_SanPhams_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPhams",
                        principalColumn: "MaSanPham",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuGiaSanPhams_MaSanPham",
                table: "LichSuGiaSanPhams",
                column: "MaSanPham");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LichSuGiaSanPhams");
        }
    }
}
