using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposProcedenciaEsports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EditorialStatus",
                table: "Temporadas",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastVerifiedAt",
                table: "Temporadas",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeasonCode",
                table: "Temporadas",
                type: "varchar(60)",
                maxLength: 60,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "SourceStatus",
                table: "Temporadas",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "Temporadas",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "UrlLogo",
                table: "Competiciones",
                type: "varchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "EditorialStatus",
                table: "Competiciones",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastVerifiedAt",
                table: "Competiciones",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceStatus",
                table: "Competiciones",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "Competiciones",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 6L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 7L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 8L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 9L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 10L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 11L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 23L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Nacional eSports", "nacional-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 24L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Peñarol eSports", "penarol-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 25L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Racing eSports", "Montevideo", "racing-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 26L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "River Plate eSports", "Montevideo", "river-plate-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 27L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Defensor Sporting eSports", "defensor-sporting-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 28L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Cerrito eSports", "cerrito-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 29L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Villa Española eSports", "Montevideo", "villa-espanola-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 30L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Danubio eSports", "Montevideo", "danubio-esports" });

            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Nombre", "Region", "Slug", "UrlLogo" },
                values: new object[,]
                {
                    { 101L, "Boston River eSports", "Montevideo", "boston-river-esports", null },
                    { 102L, "De Rebote", "Montevideo", "de-rebote", null },
                    { 103L, "Treinta y Tres eSports", "Treinta y Tres", "treinta-y-tres-esports", null },
                    { 104L, "PDA esports EAFC", "Montevideo", "pda-esports-eafc", null },
                    { 105L, "Sportivo Bella Italia", "Montevideo", "sportivo-bella-italia", null },
                    { 106L, "Souls Esports", "Montevideo", "souls-esports", null },
                    { 107L, "Snake Eaters", "Montevideo", "snake-eaters", null },
                    { 108L, "Lynx Gaming", "Montevideo", "lynx-gaming", null },
                    { 109L, "Team Evermeet", "Montevideo", "team-evermeet", null },
                    { 110L, "Saihun", "Montevideo", "saihun", null },
                    { 111L, "Ursus", "Montevideo", "ursus", null }
                });

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 51L,
                column: "EquipoId",
                value: 23L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 52L,
                column: "EquipoId",
                value: 24L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 53L,
                column: "EquipoId",
                value: 25L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 54L,
                column: "EquipoId",
                value: 26L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 55L,
                column: "EquipoId",
                value: 23L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 56L,
                column: "EquipoId",
                value: 24L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 57L,
                column: "EquipoId",
                value: 25L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 58L,
                column: "EquipoId",
                value: 26L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 59L,
                column: "EquipoId",
                value: 27L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 60L,
                column: "EquipoId",
                value: 28L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 67L,
                column: "EquipoId",
                value: 29L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 68L,
                column: "EquipoId",
                value: 30L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 69L,
                column: "EquipoId",
                value: 101L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 70L,
                column: "EquipoId",
                value: 102L);

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 191L, 27L, 3L },
                    { 192L, 28L, 3L }
                });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 25L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 27L, 28L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 26L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 29L, 30L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 42L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 27L, 28L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 43L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 29L, 30L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 44L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 101L, 102L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 45L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 103L, 104L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 48L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 105L, 106L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 49L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 107L, 108L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 52L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 109L, 110L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 54L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 111L, 105L });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), "T-1", "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 6L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 7L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 8L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 9L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 10L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 11L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "T-1", "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 12L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "T-1", "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 13L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { "unconfirmed", new DateTime(2026, 12, 13, 12, 0, 0, 0, DateTimeKind.Utc), "T-1", "listado", "https://audv.uy/tournaments" });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 14L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 15L,
                columns: new[] { "EditorialStatus", "LastVerifiedAt", "SeasonCode", "SourceStatus", "SourceUrl" },
                values: new object[] { null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 101L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 102L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 103L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 104L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 105L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 106L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 107L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 108L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 109L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 110L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 111L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 191L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 192L);

            migrationBuilder.DropColumn(
                name: "EditorialStatus",
                table: "Temporadas");

            migrationBuilder.DropColumn(
                name: "LastVerifiedAt",
                table: "Temporadas");

            migrationBuilder.DropColumn(
                name: "SeasonCode",
                table: "Temporadas");

            migrationBuilder.DropColumn(
                name: "SourceStatus",
                table: "Temporadas");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "Temporadas");

            migrationBuilder.DropColumn(
                name: "EditorialStatus",
                table: "Competiciones");

            migrationBuilder.DropColumn(
                name: "LastVerifiedAt",
                table: "Competiciones");

            migrationBuilder.DropColumn(
                name: "SourceStatus",
                table: "Competiciones");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "Competiciones");

            migrationBuilder.AlterColumn<string>(
                name: "UrlLogo",
                table: "Competiciones",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(300)",
                oldMaxLength: 300,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 23L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Teros Gaming", "teros-gaming" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 24L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Rojos eSports", "rojos-esports" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 25L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Cielo Azul", "Paysandú", "cielo-azul" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 26L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Sur Team", "Maldonado", "sur-team" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 27L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Montevideo Kings", "montevideo-kings" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 28L,
                columns: new[] { "Nombre", "Slug" },
                values: new object[] { "Charrúa GG", "charrua-gg" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 29L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Punta Gaming", "Punta del Este", "punta-gaming" });

            migrationBuilder.UpdateData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 30L,
                columns: new[] { "Nombre", "Region", "Slug" },
                values: new object[] { "Ribeira Crew", "Rivera", "ribeira-crew" });

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 51L,
                column: "EquipoId",
                value: 7L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 52L,
                column: "EquipoId",
                value: 8L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 53L,
                column: "EquipoId",
                value: 23L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 54L,
                column: "EquipoId",
                value: 24L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 55L,
                column: "EquipoId",
                value: 7L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 56L,
                column: "EquipoId",
                value: 8L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 57L,
                column: "EquipoId",
                value: 23L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 58L,
                column: "EquipoId",
                value: 24L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 59L,
                column: "EquipoId",
                value: 25L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 60L,
                column: "EquipoId",
                value: 26L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 67L,
                column: "EquipoId",
                value: 7L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 68L,
                column: "EquipoId",
                value: 8L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 69L,
                column: "EquipoId",
                value: 29L);

            migrationBuilder.UpdateData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 70L,
                column: "EquipoId",
                value: 30L);

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 25L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 7L, 23L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 26L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 8L, 25L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 42L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 7L, 23L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 43L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 8L, 24L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 44L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 7L, 25L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 45L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 8L, 26L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 48L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 7L, 29L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 49L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 8L, 30L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 52L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 8L, 23L });

            migrationBuilder.UpdateData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 54L,
                columns: new[] { "EquipoLocalId", "EquipoVisitanteId" },
                values: new object[] { 25L, 26L });
        }
    }
}
