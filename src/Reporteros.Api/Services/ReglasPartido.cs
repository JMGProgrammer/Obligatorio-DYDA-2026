using Reporteros.Api.Models;

namespace Reporteros.Api.Services;

internal static class ReglasPartido
{
    public static bool Oficial(string estado) => estado is "finalizado" or "publicado" or "aprobado" or "corregido";

    public static bool MarcadorValido(string deporte, int? mejorDe, int? local, int? visitante, bool completo)
    {
        if (local is not >= 0 || visitante is not >= 0)
            return false;
        if (deporte == "basquetbol" && completo)
            return local != visitante;
        if (deporte != "esports" || mejorDe is null)
            return true;
        var victorias = (mejorDe.Value / 2) + 1;
        return Math.Min(local.Value, visitante.Value) < victorias &&
            (completo ? Math.Max(local.Value, visitante.Value) == victorias : Math.Max(local.Value, visitante.Value) <= victorias);
    }

    public static bool EsOficialValido(Partido partido, string deporte) => Oficial(partido.Estado) &&
        MarcadorValido(deporte, partido.MejorDe, partido.PuntosLocal, partido.PuntosVisitante, completo: deporte != "basquetbol");
}
