namespace Reporteros.Web.DTOs;

public class TituloEquipoDTO
{
    public long CompeticionId { get; set; }
    public string CompeticionNombre { get; set; } = string.Empty;
    public long TemporadaId { get; set; }
    public string TemporadaEtiqueta { get; set; } = string.Empty;
    public string DeporteNombre { get; set; } = string.Empty;
    public int Puntos { get; set; }
}

public class EquipoPerfilDTO
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string? UrlLogo { get; set; }
    public List<TituloEquipoDTO> Titulos { get; set; } = new();
    public List<TemporadaReadDTO> Temporadas { get; set; } = new();
    public List<PartidoReadDTO> Partidos { get; set; } = new();
}
