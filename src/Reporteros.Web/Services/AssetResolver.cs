using System.Globalization;
using System.Text;

namespace Reporteros.Web.Services;

/// <summary>
/// Resuelve rutas locales bajo wwwroot/assets/ para escudos, competiciones, disciplinas y portadas editoriales.
/// </summary>
public static class AssetResolver
{
    private static readonly Dictionary<string, string> TeamFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        ["penarol"] = "football",
        ["nacional"] = "football",
        ["defensor-sporting"] = "football",
        ["liverpool"] = "football",
        ["cerro-largo"] = "football",
        ["plaza-colonia"] = "football",
        ["boston-river"] = "football",
        ["racing"] = "football",
        ["wanderers"] = "football",
        ["danubio"] = "football",
        ["miramar-misiones"] = "football",
        ["progreso"] = "football",
        ["aguada"] = "basketball",
        ["malvin"] = "basketball",
        ["nacional-basquetbol"] = "basketball",
        ["penarol-basquetbol"] = "basketball",
        ["olimpia"] = "basketball",
        ["sayago"] = "basketball",
        ["trouville"] = "basketball",
        ["welcome"] = "basketball",
        ["team-alpha"] = "esports",
        ["team-beta"] = "esports",
        ["teros-gaming"] = "esports",
        ["rojos-esports"] = "esports",
        ["cielo-azul"] = "esports",
        ["sur-team"] = "esports",
        ["montevideo-kings"] = "esports",
        ["charrua-gg"] = "esports",
        ["punta-gaming"] = "esports",
        ["ribeira-crew"] = "esports"
    };

    private static readonly Dictionary<string, string> CompetitionSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["campeonato-uruguayo"] = "campeonato-uruguayo",
        ["liga-uruguaya-de-basquetbol"] = "liga-uruguaya-basquetbol",
        ["liga-uruguaya-de-lol"] = "liga-uruguaya-lol",
        ["copa-auf-uruguay"] = "copa-auf-uruguay",
        ["supercopa-uruguaya"] = "supercopa-uruguaya",
        ["copa-uruguaya-de-basquetbol"] = "copa-uruguaya-basquetbol",
        ["liga-uruguaya-de-cs2"] = "liga-uruguaya-cs2",
        ["copa-ea-sports-fc"] = "copa-ea-sports-fc",
        ["liga-uruguaya-de-valorant"] = "liga-uruguaya-valorant"
    };

    private static readonly Dictionary<string, string> NewsPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bienvenida-reporteros"] = "assets/news/generic/bienvenida-reporteros.svg",
        ["agenda-fin-de-semana"] = "assets/news/generic/agenda-fin-de-semana.svg",
        ["clasico-segundo-semestre"] = "assets/news/football/clasico-segundo-semestre.svg",
        ["copa-auf-sorpresa"] = "assets/news/football/copa-auf-sorpresa.svg",
        ["supercopa-definicion"] = "assets/news/football/supercopa-definicion.svg",
        ["lub-arranca-temporada"] = "assets/news/basketball/lub-arranca-temporada.svg",
        ["basquet-2025-balance"] = "assets/news/basketball/basquet-2025-balance.svg",
        ["nota-basquet-borrador"] = "assets/news/basketball/nota-basquet-borrador.svg",
        ["cierre-temporada-2025"] = "assets/news/basketball/cierre-temporada-2025.svg",
        ["teros-campeones-lol"] = "assets/news/esports/teros-campeones-lol.svg",
        ["cs2-liga-uruguaya"] = "assets/news/esports/cs2-liga-uruguaya.svg",
        ["ea-fc-final-nacional"] = "assets/news/esports/ea-fc-final-nacional.svg",
        ["valorant-nueva-liga"] = "assets/news/esports/valorant-nueva-liga.svg",
        ["entrevista-esports"] = "assets/news/esports/entrevista-esports.svg"
    };

    public static string Slugify(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var normalized = text.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        var prevDash = false;

        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;

            var lower = char.ToLowerInvariant(ch);
            if ((lower >= 'a' && lower <= 'z') || (lower >= '0' && lower <= '9'))
            {
                sb.Append(lower);
                prevDash = false;
            }
            else if (!prevDash && sb.Length > 0)
            {
                sb.Append('-');
                prevDash = true;
            }
        }

        return sb.ToString().Trim('-');
    }

    public static string ResolveTeamLogo(string? teamNameOrSlug, string? sportName = null)
    {
        var slug = Slugify(teamNameOrSlug);
        if (TeamFolders.TryGetValue(slug, out var folder))
            return $"assets/teams/{folder}/{slug}.svg";

        var sportSlug = Slugify(sportName);
        if (sportSlug.Contains("basquet"))
            return "assets/placeholders/team-basquetbol-placeholder.svg";
        if (sportSlug.Contains("esport"))
            return "assets/placeholders/team-esports-placeholder.svg";
        if (sportSlug.Contains("futbol"))
            return "assets/placeholders/team-futbol-placeholder.svg";

        return "assets/placeholders/team-placeholder.svg";
    }

    public static string ResolveCompetitionLogo(string? competitionName)
    {
        var slug = Slugify(competitionName);
        if (CompetitionSlugs.TryGetValue(slug, out var fileSlug))
            return $"assets/competitions/{fileSlug}.svg";

        return "assets/placeholders/competition-placeholder.svg";
    }

    public static string ResolveDisciplineIcon(string? sportName)
    {
        var slug = Slugify(sportName);
        if (slug.Contains("basquet"))
            return "assets/disciplines/basquetbol.svg";
        if (slug.Contains("esport"))
            return "assets/disciplines/esports.svg";
        return "assets/disciplines/futbol.svg";
    }

    public static string ResolveArticleCover(string? slug, string? titulo = null, string? resumen = null)
    {
        if (!string.IsNullOrWhiteSpace(slug) && NewsPaths.TryGetValue(slug.Trim(), out var exact))
            return exact;

        var combined = Slugify($"{titulo} {resumen} {slug}");
        if (combined.Contains("basquet") || combined.Contains("lub"))
            return "assets/news/basketball/lub-arranca-temporada.svg";
        if (combined.Contains("esport") || combined.Contains("valorant") || combined.Contains("cs2") || combined.Contains("lol") || combined.Contains("ea-sports"))
            return "assets/news/esports/teros-campeones-lol.svg";
        if (combined.Contains("clasico") || combined.Contains("copa") || combined.Contains("supercopa") || combined.Contains("futbol"))
            return "assets/news/football/clasico-segundo-semestre.svg";

        return "assets/placeholders/news-placeholder.svg";
    }
}
