using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestorantMenu.Migrations
{
    /// <inheritdoc />
    public partial class UrunFiyatiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Fiyat",
                table: "Urunler",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fiyat",
                table: "Urunler");
        }
    }
}
