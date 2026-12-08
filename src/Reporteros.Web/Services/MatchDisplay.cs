using Reporteros.Web.DTOs;

namespace Reporteros.Web.Services;

public static class MatchDisplay
{
    public static DateTime UruguayTime(DateTime utc) => utc.AddHours(-3);

    public static bool IsFinal(PartidoReadDTO match) => match.Estado is "finalizado" or "publicado" or "aprobado" or "corregido";

    public static string StateLabel(string state) => state switch
    {
        "en_juego" => "En directo",
        "provisional" => "Provisional",
        "finalizado" or "publicado" or "aprobado" => "Finalizado",
        "corregido" => "Rectificado",
        "programado" => "Programado",
        "suspendido" => "Suspendido",
        "cancelado" => "Cancelado",
        _ => state.Replace('_', ' ')
    };

    public static string StateClass(string state) => state switch
    {
        "en_juego" => "st-live",
        "corregido" or "provisional" => "st-corr",
        "suspendido" or "cancelado" => "st-void",
        _ => "st-prog"
    };
}
