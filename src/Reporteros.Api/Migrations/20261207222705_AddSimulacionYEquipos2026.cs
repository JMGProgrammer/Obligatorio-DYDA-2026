using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSimulacionYEquipos2026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EstadosSimulacion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Activa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaSimuladaActual = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    VelocidadMultiplicador = table.Column<int>(type: "int", nullable: false),
                    UltimaEjecucionReal = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AutoGenerarFixtures = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AutoPublicarNoticias = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TotalPartidosSimulados = table.Column<int>(type: "int", nullable: false),
                    TotalNoticiasGeneradas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosSimulacion", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Nombre", "Region", "Slug", "UrlLogo" },
                values: new object[,]
                {
                    { 31L, "Albion", "Montevideo", "albion", null },
                    { 32L, "Central Español", "Montevideo", "central-espanol", null },
                    { 33L, "Cerro", "Montevideo", "cerro", null },
                    { 34L, "Deportivo Maldonado", "Maldonado", "deportivo-maldonado", null },
                    { 35L, "Juventud", "Las Piedras", "juventud", null },
                    { 36L, "Montevideo City Torque", "Montevideo", "montevideo-city-torque", null },
                    { 37L, "Biguá", "Montevideo", "bigua", null },
                    { 38L, "Hebraica Macabi", "Montevideo", "hebraica-macabi", null },
                    { 39L, "Goes", "Montevideo", "goes", null },
                    { 40L, "Unión Atlética", "Montevideo", "union-atletica", null },
                    { 41L, "Urunday Universitario", "Montevideo", "urunday-universitario", null },
                    { 42L, "Atenas", "Montevideo", "atenas", null },
                    { 43L, "Larrañaga", "Montevideo", "larranaga", null }
                });

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 83L, 3L, 2L },
                    { 77L, 31L, 1L },
                    { 78L, 32L, 1L },
                    { 79L, 33L, 1L },
                    { 80L, 34L, 1L },
                    { 81L, 35L, 1L },
                    { 82L, 36L, 1L },
                    { 84L, 37L, 2L },
                    { 85L, 38L, 2L },
                    { 86L, 39L, 2L },
                    { 87L, 40L, 2L },
                    { 88L, 41L, 2L },
                    { 89L, 42L, 2L },
                    { 90L, 43L, 2L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstadosSimulacion");

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 77L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 78L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 79L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 80L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 81L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 82L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 83L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 84L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 85L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 86L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 87L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 88L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 89L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 90L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 43L);
        }
    }
}
