using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class ReworkCompeticionesEsportsAUDV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 7L,
                columns: new[] { "JuegoId", "Nombre", "UrlLogo" },
                values: new object[] { 3L, "eLiga FUFV", "/assets/competitions/eliga-fufv/eliga-fufv-logo.webp" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 8L,
                columns: new[] { "Formato", "Nombre", "UrlLogo" },
                values: new object[] { "liga", "SuperLiga FUFV", "/assets/competitions/superliga-fufv/superliga-fufv-logo.webp" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 9L,
                columns: new[] { "Formato", "JuegoId", "Nombre", "UrlLogo" },
                values: new object[] { "copa", 3L, "Copa Uruguay FUFV", "/assets/competitions/copa-uy-fufv/copa-uy-fufv-logo.png" });

            migrationBuilder.InsertData(
                table: "Competiciones",
                columns: new[] { "Id", "Ambito", "DeporteId", "EditorialStatus", "Formato", "JuegoId", "LastVerifiedAt", "Nombre", "SourceStatus", "SourceUrl", "UrlLogo" },
                values: new object[] { 20L, "nacional", 3L, "unconfirmed", "liga", 1L, new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "Liga Uruguaya de League of Legends", "listado", "https://audv.uy/tournaments", null });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 102L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "De Rebote eSports", "de-rebote-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 105L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Sportivo Bella Italia eSports", "sportivo-bella-italia-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 107L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Snake Eaters eSports", "snake-eaters-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 108L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Lynx Gaming eSports", "lynx-gaming-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 109L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Team Evermeet eSports", "team-evermeet-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 110L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Saihun eSports", "saihun-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 111L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Ursus eSports", "ursus-esports" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 11L,
                columns: new[] { "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { "historical", "eLiga FUFV T32 - Apertura", "T32" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 12L,
                columns: new[] { "CompeticionId", "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { 7L, "historical", "eLiga FUFV T32 - Clausura", "T32" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 13L,
                columns: new[] { "CompeticionId", "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { 7L, "historical", "eLiga FUFV T31 - Apertura", "T31" });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "CompeticionId", "EditorialStatus", "Estado", "Etiqueta", "Fin", "Inicio", "LastVerifiedAt", "ReglasJson", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[,]
                {
                    { 20L, 7L, "unconfirmed", "historical", "eLiga FUFV T31 - Clausura", new DateTime(2026, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, "T31", "listado", "https://audv.uy/tournaments" },
                    { 21L, 9L, "unconfirmed", "historical", "Copa Uruguay FUFV T30 - Grupo A", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, "T30", "listado", "https://audv.uy/tournaments/68" },
                    { 22L, 8L, "unconfirmed", "historical", "SuperLiga FUFV - Edición histórica", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, null, "listado", "https://audv.uy/tournaments" },
                    { 23L, 20L, "unconfirmed", "historical", "LPU Season 1", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, null, "listado", "https://blog.audv.uy/2022/10/penarol-campeon-en-la-season-1-lpu-league-of-legends/" },
                    { 24L, 20L, "unconfirmed", "historical", "LPU Season 2", new DateTime(2026, 5, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 1, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, null, "listado", "https://blog.audv.uy/2023/02/final-presencial-lpu-en-lifecinemas/" },
                    { 25L, 20L, "unconfirmed", "historical", "LPU T-7", new DateTime(2026, 12, 31, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 28, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), null, "T-7", "listado", "https://audv.uy/tournaments/80" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 7L,
                columns: new[] { "JuegoId", "Nombre", "UrlLogo" },
                values: new object[] { 2L, "Liga Uruguaya de CS2", null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 8L,
                columns: new[] { "Formato", "Nombre", "UrlLogo" },
                values: new object[] { "copa", "Copa EA Sports FC", null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 9L,
                columns: new[] { "Formato", "JuegoId", "Nombre", "UrlLogo" },
                values: new object[] { "liga", 4L, "Liga Uruguaya de Valorant", null });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 102L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "De Rebote", "de-rebote" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 105L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Sportivo Bella Italia", "sportivo-bella-italia" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 107L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Snake Eaters", "snake-eaters" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 108L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Lynx Gaming", "lynx-gaming" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 109L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Team Evermeet", "team-evermeet" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 110L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Saihun", "saihun" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 111L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Ursus", "ursus" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 11L,
                columns: new[] { "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { "en_curso", "2026", "T-1" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 12L,
                columns: new[] { "CompeticionId", "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { 8L, "en_curso", "2026", "T-1" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 13L,
                columns: new[] { "CompeticionId", "Estado", "Etiqueta", "SeasonCode" },
                values: new object[] { 9L, "en_curso", "2026", "T-1" });
        }
    }
}
