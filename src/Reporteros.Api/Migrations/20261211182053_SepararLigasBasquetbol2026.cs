using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class SepararLigasBasquetbol2026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Competiciones",
                columns: new[] { "Id", "Ambito", "DeporteId", "Formato", "JuegoId", "Nombre", "UrlLogo" },
                values: new object[,]
                {
                    { 10L, "nacional", 2L, "liga", null, "Liga de Ascenso (LDA)", null },
                    { 11L, "nacional", 2L, "liga", null, "Divisional Tercera de Ascenso (DTA)", null }
                });

            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Nombre", "Region", "Slug", "UrlLogo" },
                values: new object[,]
                {
                    { 44L, "25 de Agosto", "Montevideo", "25-de-agosto", null },
                    { 45L, "Ateneo", "Montevideo", "ateneo", null },
                    { 46L, "Albatros", "Montevideo", "albatros", null },
                    { 47L, "Auriblanco", "Montevideo", "auriblanco", null },
                    { 48L, "Bohemios", "Montevideo", "bohemios", null },
                    { 49L, "Cader", "Rocha", "cader", null },
                    { 50L, "Capitol", "Montevideo", "capitol", null },
                    { 51L, "Capurro", "Montevideo", "capurro", null },
                    { 52L, "Colón", "Montevideo", "colon-fc", null },
                    { 53L, "Cordón", "Montevideo", "cordon", null },
                    { 54L, "Defensores de Maroñas", "Montevideo", "defensores-de-maronas", null },
                    { 55L, "Lagomar", "Ciudad de la Costa", "lagomar", null },
                    { 56L, "Larre Borges", "Montevideo", "larreborges", null },
                    { 57L, "Layva", "Montevideo", "layva", null },
                    { 58L, "Marne", "Montevideo", "marne", null },
                    { 59L, "Montevideo BBC", "Montevideo", "montevideo-bbc", null },
                    { 60L, "Olivol Mundial", "Montevideo", "olivol-mundial", null },
                    { 61L, "Reducto", "Montevideo", "reducto", null },
                    { 62L, "San Telmo Rápido Sport", "Montevideo", "san-telmo", null },
                    { 63L, "Stockolmo", "Montevideo", "stockolmo", null },
                    { 64L, "Tabaré", "Montevideo", "tabare", null },
                    { 65L, "Urupan", "Pando", "urupan", null },
                    { 66L, "Verdirrojo", "Montevideo", "verdirrojo", null },
                    { 67L, "Yale", "Montevideo", "yale", null }
                });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "CompeticionId", "Estado", "Etiqueta", "Fin", "Inicio", "ReglasJson" },
                values: new object[,]
                {
                    { 14L, 10L, "en_curso", "2026", new DateTime(2026, 12, 20, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 20, 0, 0, 0, DateTimeKind.Utc), null },
                    { 15L, 11L, "en_curso", "2026", new DateTime(2026, 12, 20, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 1, 20, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 91L, 44L, 14L },
                    { 92L, 45L, 14L },
                    { 93L, 50L, 14L },
                    { 94L, 51L, 14L },
                    { 95L, 52L, 14L },
                    { 96L, 53L, 14L },
                    { 97L, 55L, 14L },
                    { 98L, 43L, 14L },
                    { 99L, 56L, 14L },
                    { 100L, 20L, 14L },
                    { 101L, 59L, 14L },
                    { 102L, 63L, 14L },
                    { 103L, 66L, 14L },
                    { 104L, 67L, 14L },
                    { 105L, 22L, 14L },
                    { 106L, 40L, 14L },
                    { 107L, 46L, 15L },
                    { 108L, 47L, 15L },
                    { 109L, 48L, 15L },
                    { 110L, 42L, 15L },
                    { 111L, 49L, 15L },
                    { 112L, 54L, 15L },
                    { 113L, 57L, 15L },
                    { 114L, 58L, 15L },
                    { 115L, 60L, 15L },
                    { 116L, 61L, 15L },
                    { 117L, 62L, 15L },
                    { 118L, 64L, 15L },
                    { 119L, 65L, 15L },
                    { 120L, 67L, 15L }
                });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "ActualizadoEn", "EquipoLocalId", "EquipoVisitanteId", "Estado", "FuenteId", "MejorDe", "ProgramadoEn", "PublicadoEn", "PuntosLocal", "PuntosVisitante", "TemporadaId", "Version" },
                values: new object[,]
                {
                    { 1001L, new DateTime(2026, 8, 12, 22, 0, 0, 0, DateTimeKind.Utc), 44L, 53L, "finalizado", null, null, new DateTime(2026, 8, 12, 20, 0, 0, 0, DateTimeKind.Utc), null, 82, 74, 14L, 1 },
                    { 1002L, new DateTime(2026, 8, 19, 22, 0, 0, 0, DateTimeKind.Utc), 43L, 20L, "finalizado", null, null, new DateTime(2026, 8, 19, 20, 0, 0, 0, DateTimeKind.Utc), null, 77, 80, 14L, 1 },
                    { 1003L, new DateTime(2026, 8, 14, 22, 0, 0, 0, DateTimeKind.Utc), 46L, 48L, "finalizado", null, null, new DateTime(2026, 8, 14, 20, 0, 0, 0, DateTimeKind.Utc), null, 69, 61, 15L, 1 },
                    { 1004L, new DateTime(2026, 8, 21, 22, 0, 0, 0, DateTimeKind.Utc), 42L, 64L, "finalizado", null, null, new DateTime(2026, 8, 21, 20, 0, 0, 0, DateTimeKind.Utc), null, 72, 76, 15L, 1 },
                    { 1005L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 50L, 55L, "programado", null, null, new DateTime(2026, 9, 18, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 14L, 1 },
                    { 1006L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 56L, 66L, "programado", null, null, new DateTime(2026, 9, 25, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 14L, 1 },
                    { 1007L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 47L, 60L, "programado", null, null, new DateTime(2026, 9, 19, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 15L, 1 },
                    { 1008L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 61L, 65L, "programado", null, null, new DateTime(2026, 9, 26, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 15L, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 91L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 92L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 93L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 94L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 95L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 96L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 97L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 98L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 99L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 100L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 101L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 102L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 103L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 104L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 105L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 106L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 107L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 108L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 109L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 110L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 111L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 112L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 113L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 114L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 115L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 116L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 117L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 118L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 119L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 120L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1001L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1002L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1003L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1004L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1005L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1006L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1007L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 1008L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 59L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 63L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 64L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 65L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 66L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 67L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 11L);
        }
    }
}
