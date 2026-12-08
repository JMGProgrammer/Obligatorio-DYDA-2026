using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Reporteros.Api.Data;
using Reporteros.Api.Models;

namespace Reporteros.Api.IntegrationTests;

public class ReporterosWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=reporteros_test;User=root;Password=;SslMode=None;");
        builder.UseSetting("Jwt:Key", "ReporterosIntegrationTestSigningKey_AtLeast32Chars!");
        builder.UseSetting("Simulacion:HabilitarBackgroundService", "false");

        builder.ConfigureServices(services =>
        {
            var toRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(AppDbContext) ||
                    (d.ServiceType.IsGenericType &&
                     d.ServiceType.GetGenericArguments().Contains(typeof(AppDbContext))))
                .ToList();

            foreach (var descriptor in toRemove)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        await EnsureTestUsersAsync(db);
    }

    private static async Task EnsureTestUsersAsync(AppDbContext db)
    {
        var hasher = new PasswordHasher<Usuario>();
        var usuarios = new[]
        {
            ("test-admin@reporteros.uy", "Admin Test", "admin", "Test1234!"),
            ("test-editor@reporteros.uy", "Editor Test", "editor", "Test1234!"),
            ("test-revisor@reporteros.uy", "Revisor Test", "revisor", "Test1234!"),
            ("test-visitante@reporteros.uy", "Visitante Test", "visitante", "Test1234!")
        };

        foreach (var (correo, nombre, rol, password) in usuarios)
        {
            if (await db.Usuarios.AnyAsync(u => u.Correo == correo))
                continue;

            var usuario = new Usuario
            {
                Correo = correo,
                NombreMostrado = nombre,
                Rol = rol
            };
            usuario.PasswordHash = hasher.HashPassword(usuario, password);
            db.Usuarios.Add(usuario);
        }

        await db.SaveChangesAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _connection.DisposeAsync();
        await base.DisposeAsync();
    }
}
