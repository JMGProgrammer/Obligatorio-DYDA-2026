using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class ArticuloCreateDTO
    {
        [Required, StringLength(120), RegularExpression("[a-z0-9]+(?:-[a-z0-9]+)*")] public string Slug { get; set; } = string.Empty;
        [Required, StringLength(200)] public string Titulo { get; set; } = string.Empty;
        [Required, StringLength(500)] public string Resumen { get; set; } = string.Empty;
        [Required, StringLength(50_000)] public string Cuerpo { get; set; } = string.Empty;
        [MinLength(1), MaxLength(20)] public List<long> DeporteIds { get; set; } = [];
    }

    public class ArticuloEditarDTO : ArticuloCreateDTO
    {
        [Range(1, int.MaxValue)] public int Version { get; set; }
    }

    public class ArticuloDecisionDTO
    {
        [Required] public bool? Aprobar { get; set; }
        [StringLength(500)] public string? Motivo { get; set; }
        [Range(1, int.MaxValue)] public int Version { get; set; }
    }
}
