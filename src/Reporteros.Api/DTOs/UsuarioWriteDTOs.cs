using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs;

public class UsuarioRegistroDTO
{
    [Required, EmailAddress, StringLength(200)] public string Correo { get; set; } = string.Empty;
    [Required, StringLength(120)] public string NombreMostrado { get; set; } = string.Empty;
    [Required, StringLength(128, MinimumLength = 12)] public string Password { get; set; } = string.Empty;
}

public class UsuarioActualizarDTO
{
    [Required, StringLength(120)] public string NombreMostrado { get; set; } = string.Empty;
    [Required, RegularExpression("admin|editor|revisor|visitante")] public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
