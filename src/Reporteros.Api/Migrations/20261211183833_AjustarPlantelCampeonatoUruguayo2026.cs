using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class AjustarPlantelCampeonatoUruguayo2026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 53L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[] { 15L, 15L, 1L });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "ActualizadoEn", "EquipoLocalId", "EquipoVisitanteId", "Estado", "FuenteId", "MejorDe", "ProgramadoEn", "PublicadoEn", "PuntosLocal", "PuntosVisitante", "TemporadaId", "Version" },
                values: new object[,]
                {
                    { 13L, new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Utc), 15L, 16L, "finalizado", 1L, null, new DateTime(2026, 8, 16, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Utc), 3, 1, 1L, 1 },
                    { 53L, new DateTime(2026, 9, 28, 10, 0, 0, 0, DateTimeKind.Utc), 14L, 15L, "cancelado", null, null, new DateTime(2026, 10, 3, 17, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1L, 1 }
                });
        }
    }
}
