using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eczane.API.Migrations
{
    /// <inheritdoc />
    public partial class AddEczaneAdiToTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EczaneAdi",
                table: "Satislar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EczaneAdi",
                table: "Ilaclar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EczaneAdi",
                table: "Satislar");

            migrationBuilder.DropColumn(
                name: "EczaneAdi",
                table: "Ilaclar");
        }
    }
}
