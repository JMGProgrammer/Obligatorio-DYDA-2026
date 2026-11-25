using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatosPruebaAmpliado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Articulos",
                columns: new[] { "Id", "ActualizadoEn", "AutorUsuarioId", "Cuerpo", "Estado", "PublicadoEn", "Resumen", "Slug", "Titulo" },
                values: new object[,]
                {
                    { 3L, new DateTime(2026, 9, 11, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "La rivalidad más grande del fútbol uruguayo vuelve a escena con dos estilos contrapuestos y un plantel renovado en cada lado.", "publicado", new DateTime(2026, 9, 11, 12, 0, 0, 0, DateTimeKind.Utc), "Peñarol y Nacional llegan con aspiraciones distintas pero igual intensidad.", "clasico-segundo-semestre", "El clásico que redefine el segundo semestre" },
                    { 5L, new DateTime(2026, 7, 16, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "Con una composición agresiva desde el draft, Teros Gaming se quedó con el título de la Liga Uruguaya de League of Legends.", "publicado", new DateTime(2026, 7, 16, 12, 0, 0, 0, DateTimeKind.Utc), "El equipo montevideano cerró la serie final sin perder mapas.", "teros-campeones-lol", "Teros Gaming se consagró en el Split 1" },
                    { 7L, new DateTime(2026, 2, 4, 12, 0, 0, 0, DateTimeKind.Utc), 3L, "Después de noventa minutos parejos, la defining se resolvió desde el punto penal con una actuación decisiva del arquero suplente.", "publicado", new DateTime(2026, 2, 4, 12, 0, 0, 0, DateTimeKind.Utc), "Empate en el tiempo reglamentario y festejo en la tanda de penales.", "supercopa-definicion", "Supercopa: definición por penales y nuevo campeón" },
                    { 8L, new DateTime(2025, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "El campeonato 2025 dejó una final de siete partidos, récord de asistencia y una generación que ya piensa en el recambio.", "publicado", new DateTime(2025, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), "La liga cerró una temporada de alto nivel competitivo.", "basquet-2025-balance", "Balance del básquetbol 2025: crecimiento y una final memorable" },
                    { 10L, new DateTime(2026, 6, 15, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "La competencia de fútbol virtual reunió a ocho jugadores y terminó con una remontada que quedó en la memoria de la comunidad.", "publicado", new DateTime(2026, 6, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Tres goles en el cierre definieron el campeonato digital.", "ea-fc-final-nacional", "La final de EA Sports FC se jugó hasta el último minuto" },
                    { 12L, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "Pendiente de confirmar los horarios de transmisión y las sedes definitivas.", "borrador", null, "Borrador con la programación provisional de las próximas fechas.", "agenda-fin-de-semana", "Agenda del fin de semana: todos los horarios" },
                    { 15L, new DateTime(2026, 1, 5, 12, 0, 0, 0, DateTimeKind.Utc), 3L, "Repaso de la temporada 2025, sus finales y el recambio que proyecta la liga para los próximos años.", "archivado", new DateTime(2025, 12, 21, 12, 0, 0, 0, DateTimeKind.Utc), "Archivo histórico con los números finales del básquetbol uruguayo.", "cierre-temporada-2025", "Cierre de temporada 2025" }
                });

            migrationBuilder.InsertData(
                table: "Competiciones",
                columns: new[] { "Id", "Ambito", "DeporteId", "Formato", "JuegoId", "Nombre" },
                values: new object[,]
                {
                    { 4L, "nacional", 1L, "copa", null, "Copa AUF Uruguay" },
                    { 5L, "nacional", 1L, "copa", null, "Supercopa Uruguaya" },
                    { 6L, "nacional", 2L, "copa", null, "Copa Uruguaya de Básquetbol" }
                });

            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Nombre", "Region", "Slug", "UrlLogo" },
                values: new object[,]
                {
                    { 9L, "Cerro Largo", "Melo", "cerro-largo", null },
                    { 10L, "Plaza Colonia", "Colonia", "plaza-colonia", null },
                    { 11L, "Boston River", "Montevideo", "boston-river", null },
                    { 12L, "Racing", "Montevideo", "racing", null },
                    { 13L, "Wanderers", "Montevideo", "wanderers", null },
                    { 14L, "Danubio", "Montevideo", "danubio", null },
                    { 15L, "Miramar Misiones", "Montevideo", "miramar-misiones", null },
                    { 16L, "Progreso", "Montevideo", "progreso", null },
                    { 17L, "Nacional Básquetbol", "Montevideo", "nacional-basquetbol", null },
                    { 18L, "Peñarol Básquetbol", "Montevideo", "penarol-basquetbol", null },
                    { 19L, "Olimpia", "Montevideo", "olimpia", null },
                    { 20L, "Sayago", "Montevideo", "sayago", null },
                    { 21L, "Trouville", "Montevideo", "trouville", null },
                    { 22L, "Welcome", "Montevideo", "welcome", null },
                    { 23L, "Teros Gaming", "Montevideo", "teros-gaming", null },
                    { 24L, "Rojos eSports", "Montevideo", "rojos-esports", null },
                    { 25L, "Cielo Azul", "Paysandú", "cielo-azul", null },
                    { 26L, "Sur Team", "Maldonado", "sur-team", null },
                    { 27L, "Montevideo Kings", "Montevideo", "montevideo-kings", null },
                    { 28L, "Charrúa GG", "Montevideo", "charrua-gg", null },
                    { 29L, "Punta Gaming", "Punta del Este", "punta-gaming", null },
                    { 30L, "Ribeira Crew", "Rivera", "ribeira-crew", null }
                });

            migrationBuilder.InsertData(
                table: "Fuentes",
                columns: new[] { "Id", "Atribucion", "CapturadoEn", "Confianza", "Titulo", "Url" },
                values: new object[,]
                {
                    { 3L, "LUB", new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), "alta", "Acta oficial LUB", "https://www.lub.org.uy" },
                    { 4L, "AUDV", new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), "media", "Registro esports AUDV", "https://audv.org.uy" },
                    { 5L, "Redacción REPORTEROS", new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), "media", "Cobertura editorial REPORTEROS", "https://reporteros.uy" }
                });

            migrationBuilder.InsertData(
                table: "Juegos",
                columns: new[] { "Id", "DeporteId", "Nombre", "Slug" },
                values: new object[,]
                {
                    { 2L, 3L, "Counter-Strike 2", "counter-strike-2" },
                    { 3L, 3L, "EA Sports FC", "ea-sports-fc" },
                    { 4L, 3L, "Valorant", "valorant" }
                });

            migrationBuilder.InsertData(
                table: "RegistrosAuditoria",
                columns: new[] { "Id", "Accion", "ActorUsuarioId", "DetallesJson", "EntidadId", "OcurridoEn", "TipoEntidad" },
                values: new object[,]
                {
                    { 1L, "crear_partido", 1L, null, 14L, new DateTime(2026, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Partido" },
                    { 2L, "publicar_resultado", 1L, null, 11L, new DateTime(2026, 8, 14, 22, 0, 0, 0, DateTimeKind.Utc), "Partido" },
                    { 3L, "corregir_resultado", 3L, null, 11L, new DateTime(2026, 8, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Partido" },
                    { 5L, "crear_borrador", 2L, null, 12L, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), "Articulo" },
                    { 8L, "publicar_resultado", 3L, null, 36L, new DateTime(2025, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), "Partido" },
                    { 9L, "archivar_articulo", 3L, null, 15L, new DateTime(2026, 1, 5, 12, 0, 0, 0, DateTimeKind.Utc), "Articulo" }
                });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "CompeticionId", "Estado", "Etiqueta", "Fin", "Inicio", "ReglasJson" },
                values: new object[,]
                {
                    { 4L, 1L, "finalizada", "2025", new DateTime(2025, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 3, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 7L, 2L, "finalizada", "2025", new DateTime(2025, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 4, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 9L, 3L, "finalizada", "2025 Split 2", new DateTime(2025, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 8, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 10L, 3L, "en_curso", "2026 Split 2", new DateTime(2026, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 12, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Correo", "NombreMostrado", "PasswordHash", "Rol" },
                values: new object[,]
                {
                    { 5L, "redactor@reporteros.uy", "Redactor", "AQAAAAEAACcQAAAAEPFtpYysK++ZyMuQ4lXZGumfPzGNLmx7Rn08JNT8JuT/mj8xjDBo5jgxqN3LjVobpw==", "editor" },
                    { 6L, "corrector@reporteros.uy", "Corrector", "AQAAAAEAACcQAAAAEPFtpYysK++ZyMuQ4lXZGumfPzGNLmx7Rn08JNT8JuT/mj8xjDBo5jgxqN3LjVobpw==", "revisor" }
                });

            migrationBuilder.InsertData(
                table: "Articulos",
                columns: new[] { "Id", "ActualizadoEn", "AutorUsuarioId", "Cuerpo", "Estado", "PublicadoEn", "Resumen", "Slug", "Titulo" },
                values: new object[,]
                {
                    { 4L, new DateTime(2026, 9, 7, 12, 0, 0, 0, DateTimeKind.Utc), 5L, "Aguada y Malvín vuelven a ser los referentes, pero la nueva camada de jugadores promete sorpresas desde la primera fecha.", "publicado", new DateTime(2026, 9, 7, 12, 0, 0, 0, DateTimeKind.Utc), "El básquetbol uruguayo inicia su temporada con expectativas altas.", "lub-arranca-temporada", "La LUB arranca con seis equipos y un favorito claro" },
                    { 6L, new DateTime(2026, 8, 10, 12, 0, 0, 0, DateTimeKind.Utc), 5L, "Un gol de contra en el segundo tiempo alcanzó para dejar fuera al favorito y meter al equipo de la Avenida 8 de Octubre en la siguiente ronda.", "publicado", new DateTime(2026, 8, 10, 12, 0, 0, 0, DateTimeKind.Utc), "La copa sigue dejando titulares inesperados.", "copa-auf-sorpresa", "Danubio dio la sorpresa y eliminó a un grande" },
                    { 9L, new DateTime(2026, 7, 20, 12, 0, 0, 0, DateTimeKind.Utc), 5L, "La escena local de CS2 dio un salto con un torneo regular, transmisiones semanales y un sistema de ranking por mapas.", "publicado", new DateTime(2026, 7, 20, 12, 0, 0, 0, DateTimeKind.Utc), "Seis equipos compiten por el primer título nacional.", "cs2-liga-uruguaya", "Counter-Strike 2 ya tiene liga uruguaya" },
                    { 11L, new DateTime(2026, 5, 25, 12, 0, 0, 0, DateTimeKind.Utc), 6L, "Con formato de mejor de tres y playoffs a fin de año, la nueva liga busca profesionalizar la escena local y dar visibilidad a los jugadores.", "publicado", new DateTime(2026, 5, 25, 12, 0, 0, 0, DateTimeKind.Utc), "El shooter táctico se incorpora al calendario esports uruguayo.", "valorant-nueva-liga", "Valorant suma una liga nacional con seis equipos" },
                    { 13L, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), 5L, "Preguntas sobre el presente del equipo, la preparación física y los objetivos de la temporada.", "borrador", null, "Entrevista pendiente de revisión editorial.", "nota-basquet-borrador", "Reportaje con la estrella del básquetbol" },
                    { 14L, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Utc), 6L, "Los jugadores de la liga local explican su día a día y la importancia de la comunicación dentro y fuera del servidor.", "borrador", null, "Rutinas, análisis de partidas y trabajo en equipo.", "entrevista-esports", "Cómo se entrena un equipo profesional de esports" }
                });

            migrationBuilder.InsertData(
                table: "ArticulosDeporte",
                columns: new[] { "ArticuloId", "DeporteId" },
                values: new object[,]
                {
                    { 3L, 1L },
                    { 5L, 3L },
                    { 7L, 1L },
                    { 8L, 2L },
                    { 10L, 3L },
                    { 12L, 1L },
                    { 15L, 2L }
                });

            migrationBuilder.InsertData(
                table: "Competiciones",
                columns: new[] { "Id", "Ambito", "DeporteId", "Formato", "JuegoId", "Nombre" },
                values: new object[,]
                {
                    { 7L, "nacional", 3L, "liga", 2L, "Liga Uruguaya de CS2" },
                    { 8L, "nacional", 3L, "copa", 3L, "Copa EA Sports FC" },
                    { 9L, "nacional", 3L, "liga", 4L, "Liga Uruguaya de Valorant" }
                });

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 9L, 9L, 1L },
                    { 10L, 10L, 1L },
                    { 11L, 11L, 1L },
                    { 12L, 12L, 1L },
                    { 13L, 13L, 1L },
                    { 14L, 14L, 1L },
                    { 15L, 15L, 1L },
                    { 16L, 16L, 1L },
                    { 17L, 17L, 2L },
                    { 18L, 18L, 2L },
                    { 19L, 19L, 2L },
                    { 20L, 20L, 2L },
                    { 21L, 21L, 2L },
                    { 22L, 22L, 2L },
                    { 23L, 23L, 3L },
                    { 24L, 24L, 3L },
                    { 25L, 25L, 3L },
                    { 26L, 26L, 3L },
                    { 27L, 1L, 4L },
                    { 28L, 2L, 4L },
                    { 29L, 3L, 4L },
                    { 30L, 4L, 4L },
                    { 31L, 9L, 4L },
                    { 32L, 10L, 4L },
                    { 41L, 5L, 7L },
                    { 42L, 6L, 7L },
                    { 43L, 17L, 7L },
                    { 44L, 18L, 7L },
                    { 51L, 7L, 9L },
                    { 52L, 8L, 9L },
                    { 53L, 23L, 9L },
                    { 54L, 24L, 9L },
                    { 55L, 7L, 10L },
                    { 56L, 8L, 10L },
                    { 57L, 23L, 10L },
                    { 58L, 24L, 10L },
                    { 59L, 25L, 10L },
                    { 60L, 26L, 10L }
                });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "ActualizadoEn", "EquipoLocalId", "EquipoVisitanteId", "Estado", "FuenteId", "MejorDe", "ProgramadoEn", "PublicadoEn", "PuntosLocal", "PuntosVisitante", "TemporadaId", "Version" },
                values: new object[,]
                {
                    { 10L, new DateTime(2026, 8, 13, 22, 0, 0, 0, DateTimeKind.Utc), 9L, 10L, "finalizado", 1L, null, new DateTime(2026, 8, 13, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 13, 22, 0, 0, 0, DateTimeKind.Utc), 1, 0, 1L, 1 },
                    { 11L, new DateTime(2026, 8, 14, 21, 0, 0, 0, DateTimeKind.Utc), 11L, 12L, "finalizado", 1L, null, new DateTime(2026, 8, 14, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 14, 21, 0, 0, 0, DateTimeKind.Utc), 2, 2, 1L, 1 },
                    { 12L, new DateTime(2026, 8, 15, 18, 0, 0, 0, DateTimeKind.Utc), 13L, 14L, "finalizado", 1L, null, new DateTime(2026, 8, 15, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 15, 18, 0, 0, 0, DateTimeKind.Utc), 0, 1, 1L, 1 },
                    { 13L, new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Utc), 15L, 16L, "finalizado", 1L, null, new DateTime(2026, 8, 16, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Utc), 3, 1, 1L, 1 },
                    { 14L, new DateTime(2026, 8, 20, 10, 0, 0, 0, DateTimeKind.Utc), 9L, 3L, "programado", null, null, new DateTime(2026, 9, 24, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1L, 1 },
                    { 15L, new DateTime(2026, 8, 20, 10, 0, 0, 0, DateTimeKind.Utc), 10L, 4L, "programado", null, null, new DateTime(2026, 9, 25, 17, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1L, 1 },
                    { 16L, new DateTime(2026, 9, 26, 20, 0, 0, 0, DateTimeKind.Utc), 11L, 13L, "suspendido", null, null, new DateTime(2026, 9, 26, 19, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1L, 1 },
                    { 17L, new DateTime(2026, 10, 1, 22, 0, 0, 0, DateTimeKind.Utc), 12L, 14L, "provisional", 2L, null, new DateTime(2026, 10, 1, 20, 0, 0, 0, DateTimeKind.Utc), null, 1, 1, 1L, 1 },
                    { 18L, new DateTime(2026, 9, 6, 23, 0, 0, 0, DateTimeKind.Utc), 17L, 18L, "finalizado", 3L, null, new DateTime(2026, 9, 6, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 6, 23, 0, 0, 0, DateTimeKind.Utc), 92, 88, 2L, 1 },
                    { 19L, new DateTime(2026, 9, 13, 22, 0, 0, 0, DateTimeKind.Utc), 19L, 20L, "finalizado", 3L, null, new DateTime(2026, 9, 13, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 13, 22, 0, 0, 0, DateTimeKind.Utc), 76, 81, 2L, 1 },
                    { 20L, new DateTime(2026, 9, 19, 23, 0, 0, 0, DateTimeKind.Utc), 21L, 22L, "publicado", 3L, null, new DateTime(2026, 9, 19, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 19, 23, 0, 0, 0, DateTimeKind.Utc), 95, 90, 2L, 1 },
                    { 21L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 5L, 17L, "programado", null, null, new DateTime(2026, 10, 3, 21, 0, 0, 0, DateTimeKind.Utc), null, null, null, 2L, 1 },
                    { 22L, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Utc), 6L, 19L, "programado", null, null, new DateTime(2026, 10, 4, 19, 0, 0, 0, DateTimeKind.Utc), null, null, null, 2L, 1 },
                    { 23L, new DateTime(2026, 6, 24, 21, 0, 0, 0, DateTimeKind.Utc), 23L, 24L, "finalizado", 4L, 3, new DateTime(2026, 6, 24, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 24, 21, 0, 0, 0, DateTimeKind.Utc), 2, 1, 3L, 1 },
                    { 24L, new DateTime(2026, 7, 1, 21, 0, 0, 0, DateTimeKind.Utc), 25L, 26L, "finalizado", 4L, 3, new DateTime(2026, 7, 1, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 21, 0, 0, 0, DateTimeKind.Utc), 0, 2, 3L, 1 },
                    { 25L, new DateTime(2026, 7, 8, 21, 0, 0, 0, DateTimeKind.Utc), 7L, 23L, "publicado", 4L, 3, new DateTime(2026, 7, 8, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 8, 21, 0, 0, 0, DateTimeKind.Utc), 2, 0, 3L, 1 },
                    { 26L, new DateTime(2026, 6, 20, 10, 0, 0, 0, DateTimeKind.Utc), 8L, 25L, "programado", null, 3, new DateTime(2026, 7, 15, 18, 0, 0, 0, DateTimeKind.Utc), null, null, null, 3L, 1 },
                    { 27L, new DateTime(2025, 9, 14, 22, 0, 0, 0, DateTimeKind.Utc), 1L, 2L, "finalizado", 1L, null, new DateTime(2025, 9, 14, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 14, 22, 0, 0, 0, DateTimeKind.Utc), 2, 1, 4L, 1 },
                    { 28L, new DateTime(2025, 9, 21, 21, 0, 0, 0, DateTimeKind.Utc), 3L, 4L, "finalizado", 1L, null, new DateTime(2025, 9, 21, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 21, 21, 0, 0, 0, DateTimeKind.Utc), 1, 1, 4L, 1 },
                    { 29L, new DateTime(2025, 10, 5, 19, 0, 0, 0, DateTimeKind.Utc), 9L, 10L, "finalizado", 1L, null, new DateTime(2025, 10, 5, 17, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 5, 19, 0, 0, 0, DateTimeKind.Utc), 0, 2, 4L, 1 },
                    { 30L, new DateTime(2025, 10, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1L, 9L, "programado", null, null, new DateTime(2025, 11, 9, 20, 0, 0, 0, DateTimeKind.Utc), null, null, null, 4L, 1 },
                    { 36L, new DateTime(2025, 10, 11, 23, 0, 0, 0, DateTimeKind.Utc), 5L, 17L, "finalizado", 3L, null, new DateTime(2025, 10, 11, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 11, 23, 0, 0, 0, DateTimeKind.Utc), 88, 79, 7L, 1 },
                    { 37L, new DateTime(2025, 10, 18, 22, 0, 0, 0, DateTimeKind.Utc), 6L, 18L, "finalizado", 3L, null, new DateTime(2025, 10, 18, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 18, 22, 0, 0, 0, DateTimeKind.Utc), 91, 85, 7L, 1 },
                    { 38L, new DateTime(2025, 11, 22, 23, 0, 0, 0, DateTimeKind.Utc), 17L, 18L, "finalizado", 3L, null, new DateTime(2025, 11, 22, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 11, 22, 23, 0, 0, 0, DateTimeKind.Utc), 77, 80, 7L, 1 },
                    { 42L, new DateTime(2025, 9, 20, 21, 0, 0, 0, DateTimeKind.Utc), 7L, 23L, "finalizado", 4L, 3, new DateTime(2025, 9, 20, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 9, 20, 21, 0, 0, 0, DateTimeKind.Utc), 2, 0, 9L, 1 },
                    { 43L, new DateTime(2025, 10, 4, 21, 0, 0, 0, DateTimeKind.Utc), 8L, 24L, "finalizado", 4L, 3, new DateTime(2025, 10, 4, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 10, 4, 21, 0, 0, 0, DateTimeKind.Utc), 1, 2, 9L, 1 },
                    { 44L, new DateTime(2026, 10, 10, 21, 0, 0, 0, DateTimeKind.Utc), 7L, 25L, "finalizado", 4L, 3, new DateTime(2026, 10, 10, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 10, 21, 0, 0, 0, DateTimeKind.Utc), 2, 1, 10L, 1 },
                    { 45L, new DateTime(2026, 9, 20, 10, 0, 0, 0, DateTimeKind.Utc), 8L, 26L, "programado", null, 3, new DateTime(2026, 10, 17, 18, 0, 0, 0, DateTimeKind.Utc), null, null, null, 10L, 1 },
                    { 52L, new DateTime(2026, 10, 24, 19, 0, 0, 0, DateTimeKind.Utc), 8L, 23L, "en_juego", 4L, 3, new DateTime(2026, 10, 24, 18, 0, 0, 0, DateTimeKind.Utc), null, 1, 1, 10L, 1 },
                    { 53L, new DateTime(2026, 9, 28, 10, 0, 0, 0, DateTimeKind.Utc), 14L, 15L, "cancelado", null, null, new DateTime(2026, 10, 3, 17, 0, 0, 0, DateTimeKind.Utc), null, null, null, 1L, 1 },
                    { 54L, new DateTime(2026, 10, 31, 21, 0, 0, 0, DateTimeKind.Utc), 25L, 26L, "finalizado", 4L, 3, new DateTime(2026, 10, 31, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 31, 21, 0, 0, 0, DateTimeKind.Utc), 3, 1, 10L, 1 }
                });

            migrationBuilder.InsertData(
                table: "RegistrosAuditoria",
                columns: new[] { "Id", "Accion", "ActorUsuarioId", "DetallesJson", "EntidadId", "OcurridoEn", "TipoEntidad" },
                values: new object[,]
                {
                    { 4L, "publicar_articulo", 5L, null, 3L, new DateTime(2026, 9, 11, 12, 0, 0, 0, DateTimeKind.Utc), "Articulo" },
                    { 6L, "crear_borrador", 5L, null, 13L, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), "Articulo" },
                    { 7L, "publicar_articulo", 6L, null, 11L, new DateTime(2026, 5, 25, 12, 0, 0, 0, DateTimeKind.Utc), "Articulo" }
                });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "CompeticionId", "Estado", "Etiqueta", "Fin", "Inicio", "ReglasJson" },
                values: new object[,]
                {
                    { 5L, 4L, "en_curso", "2026", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 6L, 5L, "finalizada", "2026", new DateTime(2026, 2, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 20, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 8L, 6L, "en_curso", "2026", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 12, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "ArticulosDeporte",
                columns: new[] { "ArticuloId", "DeporteId" },
                values: new object[,]
                {
                    { 4L, 2L },
                    { 6L, 1L },
                    { 9L, 3L },
                    { 11L, 3L },
                    { 13L, 2L },
                    { 14L, 3L }
                });

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 33L, 1L, 5L },
                    { 34L, 2L, 5L },
                    { 35L, 3L, 5L },
                    { 36L, 13L, 5L },
                    { 37L, 14L, 5L },
                    { 38L, 16L, 5L },
                    { 39L, 1L, 6L },
                    { 40L, 2L, 6L },
                    { 45L, 5L, 8L },
                    { 46L, 6L, 8L },
                    { 47L, 19L, 8L },
                    { 48L, 20L, 8L },
                    { 49L, 21L, 8L },
                    { 50L, 22L, 8L }
                });

            migrationBuilder.InsertData(
                table: "EventosPartido",
                columns: new[] { "Id", "MetadatosJson", "MinutoORonda", "PartidoId", "TipoEvento" },
                values: new object[,]
                {
                    { 1L, "{\"jugador\":\"P. Silva\"}", "23", 10L, "gol" },
                    { 2L, "{\"jugador\":\"M. Pérez\"}", "67", 10L, "gol" },
                    { 3L, null, "41", 10L, "tarjeta_amarilla" },
                    { 4L, null, "12", 11L, "gol" },
                    { 5L, null, "58", 11L, "gol" },
                    { 6L, null, "70", 11L, "cambio" },
                    { 7L, null, "Q3", 18L, "canastro" },
                    { 8L, null, "Q4", 18L, "canastro" },
                    { 9L, null, "Q2", 20L, "canastro" },
                    { 10L, null, "1", 23L, "ronda" },
                    { 11L, null, "2", 23L, "ronda" },
                    { 12L, null, "3", 25L, "ronda" },
                    { 13L, null, "35", 27L, "gol" }
                });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "ActualizadoEn", "EquipoLocalId", "EquipoVisitanteId", "Estado", "FuenteId", "MejorDe", "ProgramadoEn", "PublicadoEn", "PuntosLocal", "PuntosVisitante", "TemporadaId", "Version" },
                values: new object[,]
                {
                    { 31L, new DateTime(2026, 8, 2, 22, 0, 0, 0, DateTimeKind.Utc), 1L, 13L, "finalizado", 1L, null, new DateTime(2026, 8, 2, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 2, 22, 0, 0, 0, DateTimeKind.Utc), 3, 0, 5L, 1 },
                    { 32L, new DateTime(2026, 8, 9, 21, 0, 0, 0, DateTimeKind.Utc), 2L, 14L, "finalizado", 1L, null, new DateTime(2026, 8, 9, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 9, 21, 0, 0, 0, DateTimeKind.Utc), 1, 2, 5L, 1 },
                    { 33L, new DateTime(2026, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), 3L, 16L, "programado", null, null, new DateTime(2026, 8, 30, 18, 0, 0, 0, DateTimeKind.Utc), null, null, null, 5L, 1 },
                    { 34L, new DateTime(2026, 1, 27, 22, 0, 0, 0, DateTimeKind.Utc), 1L, 2L, "finalizado", 1L, null, new DateTime(2026, 1, 27, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 27, 22, 0, 0, 0, DateTimeKind.Utc), 1, 1, 6L, 1 },
                    { 35L, new DateTime(2026, 2, 3, 22, 0, 0, 0, DateTimeKind.Utc), 2L, 1L, "finalizado", 1L, null, new DateTime(2026, 2, 3, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 3, 22, 0, 0, 0, DateTimeKind.Utc), 0, 2, 6L, 1 },
                    { 39L, new DateTime(2026, 8, 16, 22, 0, 0, 0, DateTimeKind.Utc), 5L, 19L, "finalizado", 3L, null, new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 16, 22, 0, 0, 0, DateTimeKind.Utc), 84, 78, 8L, 1 },
                    { 40L, new DateTime(2026, 8, 23, 23, 0, 0, 0, DateTimeKind.Utc), 6L, 20L, "finalizado", 3L, null, new DateTime(2026, 8, 23, 21, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 23, 23, 0, 0, 0, DateTimeKind.Utc), 102, 96, 8L, 1 },
                    { 41L, new DateTime(2026, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), 21L, 22L, "programado", null, null, new DateTime(2026, 9, 6, 19, 0, 0, 0, DateTimeKind.Utc), null, null, null, 8L, 1 }
                });

            migrationBuilder.InsertData(
                table: "RevisionesResultado",
                columns: new[] { "Id", "AnteriorJson", "CambiadoEn", "EditorUsuarioId", "Motivo", "NuevoJson", "PartidoId" },
                values: new object[,]
                {
                    { 1L, "{\"puntosLocal\":2,\"puntosVisitante\":1}", new DateTime(2026, 8, 16, 10, 0, 0, 0, DateTimeKind.Utc), 3L, "Empate corregido según acta oficial.", "{\"puntosLocal\":2,\"puntosVisitante\":2}", 11L },
                    { 2L, "{\"puntosLocal\":1,\"puntosVisitante\":2}", new DateTime(2025, 9, 15, 10, 0, 0, 0, DateTimeKind.Utc), 5L, "Se invirtieron los goles por error de carga.", "{\"puntosLocal\":2,\"puntosVisitante\":1}", 27L },
                    { 3L, "{\"puntosLocal\":79,\"puntosVisitante\":88}", new DateTime(2025, 10, 12, 10, 0, 0, 0, DateTimeKind.Utc), 3L, "Corrección de marcador final.", "{\"puntosLocal\":88,\"puntosVisitante\":79}", 36L }
                });

            migrationBuilder.InsertData(
                table: "Temporadas",
                columns: new[] { "Id", "CompeticionId", "Estado", "Etiqueta", "Fin", "Inicio", "ReglasJson" },
                values: new object[,]
                {
                    { 11L, 7L, "en_curso", "2026", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 12L, 8L, "en_curso", "2026", new DateTime(2026, 10, 31, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 1, 12, 0, 0, 0, DateTimeKind.Utc), null },
                    { 13L, 9L, "en_curso", "2026", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 12, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                table: "EquiposTemporada",
                columns: new[] { "Id", "EquipoId", "TemporadaId" },
                values: new object[,]
                {
                    { 61L, 23L, 11L },
                    { 62L, 24L, 11L },
                    { 63L, 25L, 11L },
                    { 64L, 26L, 11L },
                    { 65L, 27L, 11L },
                    { 66L, 28L, 11L },
                    { 67L, 7L, 12L },
                    { 68L, 8L, 12L },
                    { 69L, 29L, 12L },
                    { 70L, 30L, 12L },
                    { 71L, 23L, 13L },
                    { 72L, 24L, 13L },
                    { 73L, 27L, 13L },
                    { 74L, 28L, 13L },
                    { 75L, 29L, 13L },
                    { 76L, 30L, 13L }
                });

            migrationBuilder.InsertData(
                table: "Partidos",
                columns: new[] { "Id", "ActualizadoEn", "EquipoLocalId", "EquipoVisitanteId", "Estado", "FuenteId", "MejorDe", "ProgramadoEn", "PublicadoEn", "PuntosLocal", "PuntosVisitante", "TemporadaId", "Version" },
                values: new object[,]
                {
                    { 46L, new DateTime(2026, 7, 12, 22, 0, 0, 0, DateTimeKind.Utc), 23L, 24L, "finalizado", 4L, 3, new DateTime(2026, 7, 12, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 12, 22, 0, 0, 0, DateTimeKind.Utc), 2, 0, 11L, 1 },
                    { 47L, new DateTime(2026, 7, 19, 22, 0, 0, 0, DateTimeKind.Utc), 25L, 27L, "publicado", 4L, 3, new DateTime(2026, 7, 19, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 19, 22, 0, 0, 0, DateTimeKind.Utc), 2, 1, 11L, 1 },
                    { 48L, new DateTime(2026, 6, 7, 20, 0, 0, 0, DateTimeKind.Utc), 7L, 29L, "finalizado", 5L, null, new DateTime(2026, 6, 7, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 7, 20, 0, 0, 0, DateTimeKind.Utc), 3, 2, 12L, 1 },
                    { 49L, new DateTime(2026, 6, 14, 20, 0, 0, 0, DateTimeKind.Utc), 8L, 30L, "finalizado", 5L, null, new DateTime(2026, 6, 14, 18, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 14, 20, 0, 0, 0, DateTimeKind.Utc), 1, 0, 12L, 1 },
                    { 50L, new DateTime(2026, 5, 17, 22, 0, 0, 0, DateTimeKind.Utc), 23L, 27L, "finalizado", 4L, 3, new DateTime(2026, 5, 17, 19, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 17, 22, 0, 0, 0, DateTimeKind.Utc), 2, 1, 13L, 1 },
                    { 51L, new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Utc), 24L, 29L, "programado", null, 3, new DateTime(2026, 5, 24, 19, 0, 0, 0, DateTimeKind.Utc), null, null, null, 13L, 1 }
                });

            migrationBuilder.InsertData(
                table: "RevisionesResultado",
                columns: new[] { "Id", "AnteriorJson", "CambiadoEn", "EditorUsuarioId", "Motivo", "NuevoJson", "PartidoId" },
                values: new object[] { 4L, "{\"puntosLocal\":96,\"puntosVisitante\":102}", new DateTime(2026, 8, 24, 10, 0, 0, 0, DateTimeKind.Utc), 6L, "Acta de la LUB verificada.", "{\"puntosLocal\":102,\"puntosVisitante\":96}", 40L });

            migrationBuilder.InsertData(
                table: "EventosPartido",
                columns: new[] { "Id", "MetadatosJson", "MinutoORonda", "PartidoId", "TipoEvento" },
                values: new object[] { 14L, null, "90", 48L, "gol" });

            migrationBuilder.InsertData(
                table: "RevisionesResultado",
                columns: new[] { "Id", "AnteriorJson", "CambiadoEn", "EditorUsuarioId", "Motivo", "NuevoJson", "PartidoId" },
                values: new object[] { 5L, "{\"puntosLocal\":3,\"puntosVisitante\":1}", new DateTime(2026, 6, 8, 10, 0, 0, 0, DateTimeKind.Utc), 6L, "Actualización del resultado por registro AUDV.", "{\"puntosLocal\":3,\"puntosVisitante\":2}", 48L });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 3L, 1L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 4L, 2L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 5L, 3L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 6L, 1L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 7L, 1L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 8L, 2L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 9L, 3L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 10L, 3L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 11L, 3L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 12L, 1L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 13L, 2L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 14L, 3L });

            migrationBuilder.DeleteData(
                table: "ArticulosDeporte",
                keyColumns: new[] { "ArticuloId", "DeporteId" },
                keyValues: new object[] { 15L, 2L });

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 59L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 63L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 64L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 65L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 66L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 67L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 68L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 69L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 70L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 71L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 72L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 73L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 74L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 75L);

            migrationBuilder.DeleteData(
                table: "EquiposTemporada",
                keyColumn: "Id",
                keyValue: 76L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "EventosPartido",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 31L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 32L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 47L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 49L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "RegistrosAuditoria",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "RevisionesResultado",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "RevisionesResultado",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "RevisionesResultado",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "RevisionesResultado",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "RevisionesResultado",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Articulos",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 30L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "Partidos",
                keyColumn: "Id",
                keyValue: 48L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                table: "Equipos",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "Temporadas",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "Competiciones",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Juegos",
                keyColumn: "Id",
                keyValue: 3L);
        }
    }
}
