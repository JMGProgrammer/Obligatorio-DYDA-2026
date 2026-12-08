using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class LoginRequestDTO
    {
        [Required, EmailAddress, StringLength(200)] public string Correo { get; set; } = string.Empty;
        [Required, StringLength(128)] public string Password { get; set; } = string.Empty;
    }
}
