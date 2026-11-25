using System.ComponentModel.DataAnnotations;

namespace Reporteros.Web.DTOs
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Ingrese su correo.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        public string Password { get; set; } = string.Empty;
    }
}
