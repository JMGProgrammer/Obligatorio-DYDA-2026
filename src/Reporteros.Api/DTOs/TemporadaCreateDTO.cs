using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class TemporadaCreateDTO
    {
        [Range(1, long.MaxValue)] public long CompeticionId { get; set; }
        [Required, StringLength(60)] public string Etiqueta { get; set; } = string.Empty;
        public DateTime Inicio { get; set; }
        public DateTime Fin { get; set; }
        public string Estado { get; set; } = "borrador";
        [StringLength(4000)] public string? ReglasJson { get; set; }
    }
}
