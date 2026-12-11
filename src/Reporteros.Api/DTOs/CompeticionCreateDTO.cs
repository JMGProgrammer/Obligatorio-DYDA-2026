using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class CompeticionCreateDTO
    {
        [Range(1, long.MaxValue)] public long DeporteId { get; set; }
        public long? JuegoId { get; set; }
        [Required, StringLength(120)] public string Nombre { get; set; } = string.Empty;
        [Required, StringLength(40)] public string Ambito { get; set; } = string.Empty;
        [Required, StringLength(40)] public string Formato { get; set; } = string.Empty;
        [Url, StringLength(1000)] public string? UrlLogo { get; set; }
    }
}
