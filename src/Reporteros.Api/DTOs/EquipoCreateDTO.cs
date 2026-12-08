using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class EquipoCreateDTO
    {
        [Required, StringLength(120)] public string Nombre { get; set; } = string.Empty;
        [Required, StringLength(80), RegularExpression("[a-z0-9]+(?:-[a-z0-9]+)*")] public string Slug { get; set; } = string.Empty;
        [StringLength(60)] public string? Region { get; set; }
        [StringLength(300)] public string? UrlLogo { get; set; }
    }
}
