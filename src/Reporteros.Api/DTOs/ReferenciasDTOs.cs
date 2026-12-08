using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs;

public class JuegoDTO
{
    public long Id { get; set; }
    [Range(1, long.MaxValue)] public long DeporteId { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(60), RegularExpression("[a-z0-9]+(?:-[a-z0-9]+)*")] public string Slug { get; set; } = string.Empty;
}

public class FuenteDTO
{
    public long Id { get; set; }
    [Required, StringLength(200)] public string Titulo { get; set; } = string.Empty;
    [StringLength(500), Url] public string? Url { get; set; }
    public DateTime? CapturadoEn { get; set; }
    [StringLength(20)] public string? Confianza { get; set; }
    [StringLength(200)] public string? Atribucion { get; set; }
}
