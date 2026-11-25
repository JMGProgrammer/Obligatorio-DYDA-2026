namespace Reporteros.Web.Services;

/// <summary>
/// Sesión del circuito Blazor. La expiración se respeta en la UI y el contenido
/// se persiste en sessionStorage protegido mediante <see cref="SesionStorage"/>.
/// </summary>
public sealed class TokenStorage
{
    public string? Token { get; private set; }
    public string? Rol { get; private set; }
    public string? Nombre { get; private set; }
    public long Id { get; private set; }
    public DateTime ExpiraEn { get; private set; }

    public bool EstaAutenticado => !string.IsNullOrWhiteSpace(Token) && ExpiraEn > DateTime.UtcNow;

    public event Action? OnChange;

    public void Establecer(string token, string rol, string nombre, long id, DateTime expiraEn)
    {
        Token = token;
        Rol = rol;
        Nombre = nombre;
        Id = id;
        ExpiraEn = expiraEn;
        OnChange?.Invoke();
    }

    public void Limpiar()
    {
        Token = null;
        Rol = null;
        Nombre = null;
        Id = 0;
        ExpiraEn = default;
        OnChange?.Invoke();
    }
}
