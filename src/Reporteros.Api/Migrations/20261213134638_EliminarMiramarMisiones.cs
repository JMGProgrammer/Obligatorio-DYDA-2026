using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class EliminarMiramarMisiones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 15L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Nombre", "Region", "Slug", "UrlLogo" },
                values: new object[] { 15L, "Miramar Misiones", "Montevideo", "miramar-misiones", null });
        }
    }
}
