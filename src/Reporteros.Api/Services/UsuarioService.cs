using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Reporteros.Api.Data;
using Reporteros.Api.DTOs;
using Reporteros.Api.Interfaces;
using Reporteros.Api.Models;

namespace Reporteros.Api.Services;

public sealed class UsuarioService(AppDbContext db, IConfiguration config) : IUsuarioService
{
    private static readonly PasswordHasher<Usuario> Hasher = new();

    public async Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO dto, CancellationToken ct)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.SingleOrDefaultAsync(u => u.Correo == correo && u.Activo, ct);
        if (usuario is null || !VerificarPassword(usuario, dto.Password))
            return null;

        var ahora = DateTime.UtcNow;
        var expira = ahora.AddHours(8);
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var jwt = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "Reporteros",
            audience: config["Jwt:Audience"] ?? "Reporteros",
            claims:
            [
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new(ClaimTypes.Name, usuario.NombreMostrado),
                new(ClaimTypes.Role, usuario.Rol),
                new("ver", usuario.VersionSesion.ToString(CultureInfo.InvariantCulture))
            ],
            notBefore: ahora,
            expires: expira,
            signingCredentials: new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));
        return new LoginResponseDTO { Token = new JwtSecurityTokenHandler().WriteToken(jwt), ExpiraEn = expira, Usuario = Mapear(usuario) };
    }

    public async Task<UsuarioInfoDTO> RegistrarAsync(UsuarioRegistroDTO dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.NombreMostrado) || string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 12)
            throw new ArgumentException("Indicá un nombre y una contraseña de al menos 12 caracteres.");
        var correo = dto.Correo.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(u => u.Correo == correo, ct))
            throw new ConflictoDatosException("Ya existe una cuenta con ese correo.");
        var usuario = new Usuario { Correo = correo, NombreMostrado = dto.NombreMostrado.Trim() };
        usuario.PasswordHash = Hasher.HashPassword(usuario, dto.Password);
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
        return Mapear(usuario);
    }

    public async Task<UsuarioInfoDTO?> ObtenerAsync(long id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);
        return usuario is null ? null : Mapear(usuario);
    }

    public async Task<IReadOnlyList<UsuarioInfoDTO>> ListarAsync(CancellationToken ct) => (await db.Usuarios.AsNoTracking()
        .OrderBy(u => u.NombreMostrado).ToListAsync(ct)).Select(Mapear).ToList();

    public Task<UsuarioInfoDTO> AdministrarAsync(long id, long actorId, UsuarioActualizarDTO dto, CancellationToken ct) =>
        CambiarAsync(id, actorId, dto, ct);

    public async Task DesactivarAsync(long id, long actorId, CancellationToken ct) => await CambiarAsync(id, actorId, null, ct);

    private Task<UsuarioInfoDTO> CambiarAsync(long id, long actorId, UsuarioActualizarDTO? dto, CancellationToken ct) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var transaccion = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
            if (!await db.Usuarios.AnyAsync(u => u.Id == actorId && u.Activo && u.Rol == "admin", ct))
                throw new UnauthorizedAccessException();
            var usuario = await db.Usuarios.FindAsync([id], ct) ?? throw new KeyNotFoundException("Cuenta inexistente.");
            var rol = dto?.Rol ?? usuario.Rol;
            var activo = dto?.Activo ?? false;
            if (rol is not ("admin" or "editor" or "revisor" or "visitante") || dto is not null && string.IsNullOrWhiteSpace(dto.NombreMostrado))
                throw new ArgumentException("El nombre o el rol indicado es inválido.");
            if (id == actorId && (rol != "admin" || !activo))
                throw new ConflictoDatosException("Tu cuenta debe conservar el acceso de administrador.");
            if (usuario.Rol != rol || usuario.Activo != activo)
            {
                usuario.VersionSesion++;
                db.RegistrosAuditoria.Add(new RegistroAuditoria
                {
                    ActorUsuarioId = actorId,
                    Accion = "administrar_cuenta",
                    TipoEntidad = "Usuario",
                    EntidadId = usuario.Id,
                    DetallesJson = JsonSerializer.Serialize(new { rolAnterior = usuario.Rol, activoAnterior = usuario.Activo, rol, activo })
                });
            }
            usuario.Rol = rol;
            usuario.Activo = activo;
            if (dto is not null)
                usuario.NombreMostrado = dto.NombreMostrado.Trim();
            await db.SaveChangesAsync(ct);
            await transaccion.CommitAsync(ct);
            return Mapear(usuario);
        });

    private static bool VerificarPassword(Usuario usuario, string password)
    {
        try
        {
            return !string.IsNullOrEmpty(usuario.PasswordHash) && Hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, password) != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static UsuarioInfoDTO Mapear(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Correo = usuario.Correo,
        NombreMostrado = usuario.NombreMostrado,
        Rol = usuario.Rol,
        Activo = usuario.Activo
    };
}
