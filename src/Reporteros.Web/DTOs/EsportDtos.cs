namespace Reporteros.Web.DTOs;

public class EsportCompetitionDto
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string JuegoNombre { get; set; } = string.Empty;
    public string Formato { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public string? UrlLogo { get; set; }
    public string? SourceUrl { get; set; }
    public string? SourceStatus { get; set; }
    public string? EditorialStatus { get; set; }
    public DateTime? LastVerifiedAt { get; set; }
}

public class EsportEditionDto
{
    public long Id { get; set; }
    public long CompeticionId { get; set; }
    public string Etiqueta { get; set; } = string.Empty;
    public string? SeasonCode { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? SourceStatus { get; set; }
    public string? EditorialStatus { get; set; }
    public string? SourceUrl { get; set; }
    public DateTime? LastVerifiedAt { get; set; }
}

public class EsportTeamDto
{
    public long Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string? UrlLogo { get; set; }
}

public class EsportMatchDto
{
    public long Id { get; set; }
    public long TemporadaId { get; set; }
    public long EquipoLocalId { get; set; }
    public string EquipoLocalNombre { get; set; } = string.Empty;
    public long EquipoVisitanteId { get; set; }
    public string EquipoVisitanteNombre { get; set; } = string.Empty;
    public DateTime ProgramadoEn { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int? PuntosLocal { get; set; }
    public int? PuntosVisitante { get; set; }
    public int? MejorDe { get; set; }
}

public class EsportStandingDto
{
    public int Posicion { get; set; }
    public long EquipoId { get; set; }
    public string EquipoNombre { get; set; } = string.Empty;
    public int Jugados { get; set; }
    public int Ganados { get; set; }
    public int Empatados { get; set; }
    public int Perdidos { get; set; }
    public int Puntos { get; set; }
}
