using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporteros.Api.Migrations
{
    /// <inheritdoc />
    public partial class DemoAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Cuenta demo admin universal para defensa (MySQL: INSERT IGNORE)
            migrationBuilder.Sql(@"
                INSERT IGNORE INTO Usuarios (Id, Correo, NombreMostrado, Rol, PasswordHash, Activo, VersionSesion)
                VALUES (999, 'demo@reporteros.uy', 'Demo Admin', 'admin', 
                    'AQAAAAEAACcQAAAAEJ7ZrMTOy0Nlv3svdFreEZFqDKigiV1vlVQpnAjloQwrTNL5x5d7+e+Fu6KvcloelQ==', 1, 1);
            ");

            // Cuenta demo visitante universal para defensa (MySQL: INSERT IGNORE)
            migrationBuilder.Sql(@"
                INSERT IGNORE INTO Usuarios (Id, Correo, NombreMostrado, Rol, PasswordHash, Activo, VersionSesion)
                VALUES (998, 'demo-visitante@reporteros.uy', 'Demo Visitante', 'visitante', 
                    'AQAAAAEAACcQAAAAEAyNt1pjbDNFtFGDQFbE7qR/nYnWvkeidTAnXbPqlQJbsgXuj2RT0VAZCNLXSllxQw==', 1, 1);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Usuarios WHERE Id IN (999, 998);");
        }
    }
}
