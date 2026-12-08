using System.ComponentModel.DataAnnotations;

namespace Reporteros.Web.DTOs;

public class UsuarioRegistroDTO
{
    [Required, EmailAddress] public string Correo { get; set; } = string.Empty;
    [Required] public string NombreMostrado { get; set; } = string.Empty;
    [Required, MinLength(12)] public string Password { get; set; } = string.Empty;
}

public class UsuarioActualizarDTO
{
    [Required] public string NombreMostrado { get; set; } = string.Empty;
    public string Rol { get; set; } = "visitante";
    public bool Activo { get; set; } = true;
}

public class JuegoDTO
{
    public long Id { get; set; }
    public long DeporteId { get; set; }
    [Required] public string Nombre { get; set; } = string.Empty;
    [Required] public string Slug { get; set; } = string.Empty;
}

public class FuenteDTO
{
    public long Id { get; set; }
    [Required] public string Titulo { get; set; } = string.Empty;
    [Url] public string? Url { get; set; }
    public DateTime? CapturadoEn { get; set; }
    public string? Confianza { get; set; }
    public string? Atribucion { get; set; }
}
