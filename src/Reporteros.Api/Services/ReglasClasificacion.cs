using System.Text.Json;

namespace Reporteros.Api.Services;

internal static class ReglasClasificacion
{
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web);
    private sealed record Puntos(int? PuntosVictoria, int? PuntosEmpate, int? PuntosDerrota);

    public static (int Victoria, int Empate, int Derrota) Obtener(string deporte, string? configuracion, bool validar = false)
    {
        (int Victoria, int Empate, int Derrota) defecto = deporte switch
        {
            "basquetbol" => (2, 1, 0),
            "esports" => (3, 0, 0),
            _ => (3, 1, 0)
        };
        if (string.IsNullOrWhiteSpace(configuracion))
            return defecto;
        try
        {
            var reglas = JsonSerializer.Deserialize<Puntos>(configuracion, Opciones);
            if (reglas is not null && reglas.PuntosVictoria is not (< 0 or > 100) &&
                reglas.PuntosEmpate is not (< 0 or > 100) && reglas.PuntosDerrota is not (< 0 or > 100))
                return (reglas.PuntosVictoria ?? defecto.Victoria, reglas.PuntosEmpate ?? defecto.Empate, reglas.PuntosDerrota ?? defecto.Derrota);
        }
        catch (JsonException) when (!validar)
        {
            return defecto;
        }
        catch (JsonException error)
        {
            throw new ArgumentException("Las reglas deben ser un objeto JSON válido.", error);
        }
        return validar ? throw new ArgumentException("Los puntos por resultado deben estar entre 0 y 100.") : defecto;
    }
}
