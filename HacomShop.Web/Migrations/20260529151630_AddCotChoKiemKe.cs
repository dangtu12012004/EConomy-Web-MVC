using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HacomShop.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCotChoKiemKe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DonViTinhKiemKe",
                table: "ChiTietKiemKes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeSoQuyDoi",
                table: "ChiTietKiemKes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonViTinhKiemKe",
                table: "ChiTietKiemKes");

            migrationBuilder.DropColumn(
                name: "HeSoQuyDoi",
                table: "ChiTietKiemKes");
        }
    }
}
