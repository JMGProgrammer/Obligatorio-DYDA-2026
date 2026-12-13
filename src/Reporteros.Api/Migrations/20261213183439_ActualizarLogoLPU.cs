using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarLogoLPU : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 20L,
                column: "UrlLogo",
                value: "/assets/competitions/lpu/lpu-logo.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 20L,
                column: "UrlLogo",
                value: null);
        }
    }
}
