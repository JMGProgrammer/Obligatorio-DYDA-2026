using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Reporteros.Api.Controllers;
using Reporteros.Api.Data;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Options;
using Reporteros.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ErroresApiHandler>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("autenticacion", contexto => RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 9, Window = TimeSpan.FromMinutes(1) }));
    options.OnRejected = async (contexto, _) =>
    {
        if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
            contexto.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(espera.TotalSeconds)).ToString(System.Globalization.CultureInfo.InvariantCulture);
        await Results.Problem(statusCode: 429, detail: "Demasiados intentos. Esperá antes de volver a intentar.").ExecuteAsync(contexto.HttpContext);
    };
});

// CORS: Blazor Web (http://localhost:5188 / https://localhost:7189) y el futuro
// cliente móvil consumen la API desde otros orígenes. La lista explícita de
// orígenes se configura en Cors:OrígenesPermitidos (appsettings.json o variables
// de entorno). En desarrollo se usan por defecto los orígenes de Blazor. En
// producción la lista debe definirse explícitamente; con la lista vacía la API
// no acepta ningún origen de cliente (failsafe, sin wildcard con credenciales).
var origenesPermitidos = builder.Configuration
    .GetSection("Cors:OrígenesPermitidos")
    .Get<string[]>()
    ?? (builder.Environment.IsDevelopment()
        ? new[] { "http://localhost:5188", "https://localhost:7189" }
        : Array.Empty<string>());

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReporterosClientes", politica =>
    {
        politica.WithOrigins(origenesPermitidos)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Autenticacion JWT (para Web y futuro cliente movil).
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]) && builder.Environment.IsDevelopment())
{
    builder.Configuration["Jwt:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
}
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Falta la configuración 'Jwt:Key' (mínimo 32 caracteres).");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Reporteros",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Reporteros",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async contexto =>
            {
                var principal = contexto.Principal!;
                var usuarioId = UsuarioActual.ObtenerId(principal);
                var db = contexto.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var usuario = await db.Usuarios.AsNoTracking().Where(u => u.Id == usuarioId && u.Activo)
                    .Select(u => new { u.Rol, u.VersionSesion }).SingleOrDefaultAsync(contexto.HttpContext.RequestAborted);
                if (usuario is null || usuario.Rol != principal.FindFirstValue(ClaimTypes.Role) ||
                    usuario.VersionSesion.ToString(System.Globalization.CultureInfo.InvariantCulture) != principal.FindFirstValue("ver"))
                    contexto.Fail("La sesión ya no es válida.");
            }
        };
    });
builder.Services.AddAuthorization();

// Persistencia: MySQL via Pomelo (proveedor EF Core). La cadena de conexion
// se toma de Configuration (User Secrets en desarrollo, variables en produccion).
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta la cadena de conexion 'DefaultConnection'.");

builder.Services.AddScoped<ICompeticionService, CompeticionService>();
builder.Services.AddScoped<ITemporadaService, TemporadaService>();
builder.Services.AddScoped<IEquipoService, EquipoService>();
builder.Services.AddScoped<IPartidoService, PartidoService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(cadenaConexion, ServerVersion.AutoDetect(cadenaConexion),
        mysql => mysql.EnableRetryOnFailure()));

builder.Services.AddScoped<IArticuloService, ArticuloService>();
builder.Services.AddScoped<IDeporteService, DeporteService>();
builder.Services.AddScoped<IStandingsService, StandingsService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IReferenciasService, ReferenciasService>();

builder.Services.Configure<SimulacionOptions>(
    builder.Configuration.GetSection(SimulacionOptions.SectionName));
builder.Services.AddScoped<IFixtureGeneratorService, FixtureGeneratorService>();
builder.Services.AddScoped<INewsGeneratorService, NewsGeneratorService>();
builder.Services.AddScoped<ISimulationTickService, SimulationTickService>();
builder.Services.AddHostedService<SimulationHostedService>();

var app = builder.Build();
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

app.UseCors("ReporterosClientes");

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

// Necesario para WebApplicationFactory en tests de integración.
public partial class Program { }
