using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class RepararUrlLogoCompeticion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlLogo",
                table: "Competiciones",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 1L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 2L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 3L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 4L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 5L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 6L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 7L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 8L,
                column: "UrlLogo",
                value: null);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 9L,
                column: "UrlLogo",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlLogo",
                table: "Competiciones");
        }
    }
}
