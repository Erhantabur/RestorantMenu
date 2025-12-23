using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestorantMenu.Migrations
{
    /// <inheritdoc />
    public partial class AddResimYoluToAltKategori : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResimYolu",
                table: "AltKategoriler",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResimYolu",
                table: "AltKategoriler");
        }
    }
}
