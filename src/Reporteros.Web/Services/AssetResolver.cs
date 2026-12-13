using System.Globalization;
using System.Text;

namespace Reporteros.Web.Services;

/// <summary>
/// Resuelve rutas locales bajo wwwroot/assets/ para escudos, competiciones, disciplinas y portadas editoriales.
/// </summary>
public static class AssetResolver
{
    private static string PublicPath(string path) => path.StartsWith("/", StringComparison.Ordinal) ? path : "/" + path;
    private static readonly Dictionary<string, string> TeamLogos = new(StringComparer.OrdinalIgnoreCase)
    {
        // Fútbol (1era - Campeonato Uruguayo)
        ["albion"] = "assets/teams/football/albion.png",
        ["boston-river"] = "assets/teams/football/boston-river.png",
        ["central-espanol"] = "assets/teams/football/central-espanol-fc.png",
        ["central-espanol-fc"] = "assets/teams/football/central-espanol-fc.png",
        ["cerro"] = "assets/teams/football/cerro.png",
        ["cerro-largo"] = "assets/teams/football/cerro-largo.png",
        ["danubio"] = "assets/teams/football/danubio.png",
        ["defensor-sporting"] = "assets/teams/football/defensor-sporting.webp",
        ["dep-maldonado"] = "assets/teams/football/dep-maldonado.png",
        ["deportivo-maldonado"] = "assets/teams/football/dep-maldonado.png",
        ["juventud"] = "assets/teams/football/juventud-lp.png",
        ["juventud-de-las-piedras"] = "assets/teams/football/juventud-lp.png",
        ["juventud-lp"] = "assets/teams/football/juventud-lp.png",
        ["liverpool"] = "assets/teams/football/liverpool.webp",
        ["miramar-misiones"] = "assets/teams/football/miramar-misiones.svg",
        ["montevideo-city-torque"] = "assets/teams/football/torque.png",
        ["nacional"] = "assets/teams/football/nacional.png",
        ["penarol"] = "assets/teams/football/penarol.png",
        ["plaza-colonia"] = "assets/teams/football/plaza-colonia.png",
        ["progreso"] = "assets/teams/football/progreso.png",
        ["racing"] = "assets/teams/football/racing.png",
        ["torque"] = "assets/teams/football/torque.png",
        ["wanderers"] = "assets/teams/football/wanderers.webp",

        // Básquetbol (LUB, LDA, DTA)
        ["25-de-agosto"] = "assets/teams/basketball/25-de-agosto.png",
        ["aguada"] = "assets/teams/basketball/aguada.png",
        ["albatros"] = "assets/teams/basketball/albatros.ico",
        ["ateneo"] = "assets/teams/basketball/ateneo.jpg",
        ["atenas"] = "assets/teams/basketball/ca-atenas.png",
        ["auriblanco"] = "assets/teams/basketball/auriblanco.png",
        ["bigua"] = "assets/teams/basketball/bigua.png",
        ["bohemios"] = "assets/teams/basketball/bohemios.png",
        ["ca-atenas"] = "assets/teams/basketball/ca-atenas.png",
        ["cader"] = "assets/teams/basketball/cader.webp",
        ["capitol"] = "assets/teams/basketball/capitol.png",
        ["capurro"] = "assets/teams/basketball/capurro.png",
        ["colon"] = "assets/teams/basketball/colon-fc.png",
        ["colon-fc"] = "assets/teams/basketball/colon-fc.png",
        ["cordon"] = "assets/teams/basketball/cordon.png",
        ["defensores-de-maronas"] = "assets/teams/basketball/defensores-de-maronas.png",
        ["goes"] = "assets/teams/basketball/goes.png",
        ["hebraica-macabi"] = "assets/teams/basketball/hebraica-macabi.png",
        ["hebraica-macani"] = "assets/teams/basketball/hebraica-macabi.png",
        ["hebraica-y-macabi"] = "assets/teams/basketball/hebraica-macabi.png",
        ["lagomar"] = "assets/teams/basketball/lagomar.png",
        ["larranaga"] = "assets/teams/basketball/larranaga.png",
        ["larre-borges"] = "assets/teams/basketball/larreborges.png",
        ["larreborges"] = "assets/teams/basketball/larreborges.png",
        ["layva"] = "assets/teams/basketball/layva.png",
        ["malvin"] = "assets/teams/basketball/malvin.png",
        ["marne"] = "assets/teams/basketball/marne.png",
        ["montevideo-bbc"] = "assets/teams/basketball/montevideo-bbc.png",
        ["nacional-basquetbol"] = "assets/teams/basketball/nacional-basquetbol.png",
        ["olimpia"] = "assets/teams/basketball/olimpia.png",
        ["olivol-mundial"] = "assets/teams/basketball/olivol-mundial.png",
        ["penarol-basquetbol"] = "assets/teams/basketball/penarol-basquetbol.png",
        ["reducto"] = "assets/teams/basketball/reducto.png",
        ["san-telmo"] = "assets/teams/basketball/san-telmo.png",
        ["sayago"] = "assets/teams/basketball/sayago.png",
        ["stockolmo"] = "assets/teams/basketball/stockolmo.png",
        ["taabre"] = "assets/teams/basketball/tabare.png",
        ["tabare"] = "assets/teams/basketball/tabare.png",
        ["trouville"] = "assets/teams/basketball/trouville.png",
        ["union-atletica"] = "assets/teams/basketball/union-atletica.png",
        ["urunday"] = "assets/teams/basketball/urunday.webp",
        ["urunday-universitario"] = "assets/teams/basketball/urunday.webp",
        ["urupan"] = "assets/teams/basketball/urupan.png",
        ["verdirrojo"] = "assets/teams/basketball/verdirrojo.png",
        ["welcome"] = "assets/teams/basketball/welcome.png",
        ["yale"] = "assets/teams/basketball/yale.png",

        // Esports — equipos reales del ecosistema AUDV / FUFV (logos de descargas)
        // Sufijo "-esports" para diferenciar de equipos de fútbol tradicionales
        // que comparten nombre (ej. Nacional, Peñarol, Boston River, etc.).
        ["nacional-esports"] = "assets/teams/esports/nacional-esports.png",
        ["penarol-esports"] = "assets/teams/esports/penarol-esports.webp",
        ["racing-esports"] = "assets/teams/esports/racing-esports.webp",
        ["river-plate-esports"] = "assets/teams/esports/river-plate-esports.webp",
        ["defensor-sporting-esports"] = "assets/teams/esports/defensor-sporting-esports.png",
        ["cerrito-esports"] = "assets/teams/esports/cerrito-esports.webp",
        ["cerrito-xxi-esports"] = "assets/teams/esports/cerrito-xxi-esports.webp",
        ["villa-espanola-esports"] = "assets/teams/esports/villa-espanola-esports.webp",
        ["danubio-esports"] = "assets/teams/esports/danubio-esports.webp",
        ["boston-river-esports"] = "assets/teams/esports/boston-river-esports.webp",
        ["de-rebote-esports"] = "assets/teams/esports/de-rebote-esports.webp",
        ["treinta-y-tres-esports"] = "assets/teams/esports/treinta-y-tres-esports.webp",
        ["lynx-gaming-esports"] = "assets/teams/esports/lynx-gaming-esports.webp",
        ["souls-esports"] = "assets/teams/esports/souls-esports.webp",
        ["snake-eaters-esports"] = "assets/teams/esports/snake-eaters-esports.png",
        ["sportivo-bella-italia-esports"] = "assets/teams/esports/sportivo-bella-italia-esports.webp",
        ["team-evermeet-esports"] = "assets/teams/esports/team-evermeet-esports.webp",
        ["saihun-esports"] = "assets/teams/esports/saihun-esports.webp",
        ["ursus-esports"] = "assets/teams/esports/ursus-esports.webp",
        ["pda-esports-eafc"] = "assets/teams/esports/pda-esports-eafc.webp"
    };

    private static readonly Dictionary<string, string> CompetitionLogos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["campeonato-uruguayo"] = "assets/competitions/campeonato-uruguayo.png",
        ["liga-uruguaya-de-basquetbol"] = "assets/competitions/liga-uruguaya-basquetbol.png",
        ["liga-de-ascenso"] = "assets/competitions/liga-de-ascenso.png",
        ["lda"] = "assets/competitions/liga-de-ascenso.png",
        ["divisional-tercera-de-ascenso"] = "assets/competitions/dta.png",
        ["dta"] = "assets/competitions/dta.png",
        ["liga-uruguaya-de-lol"] = "assets/competitions/liga-uruguaya-lol.svg",
        ["eliga-fufv"] = "assets/competitions/eliga-fufv.webp",
        ["superliga-fufv"] = "assets/competitions/superliga-fufv.webp",
        ["copa-uy-fufv"] = "assets/competitions/copa-uy-fufv.png",
        ["lpu"] = "assets/competitions/lpu.png",
        ["copa-auf-uruguay"] = "assets/competitions/copa-auf-uruguay.svg",
        ["supercopa-uruguaya"] = "assets/competitions/supercopa-uruguaya.svg",
        ["copa-uruguaya-de-basquetbol"] = "assets/competitions/copa-uruguaya-basquetbol.svg",
        ["liga-uruguaya-de-cs2"] = "assets/competitions/liga-uruguaya-cs2.svg",
        ["copa-ea-sports-fc"] = "assets/competitions/copa-ea-sports-fc.svg",
        ["liga-uruguaya-de-valorant"] = "assets/competitions/liga-uruguaya-valorant.svg"
    };

    private static readonly Dictionary<string, string> NewsPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        ["bienvenida-reporteros"] = "assets/news/generic/bienvenida-reporteros.svg",
        ["agenda-fin-de-semana"] = "assets/news/generic/agenda-fin-de-semana.svg",
        ["clasico-segundo-semestre"] = "assets/news/football/clasico-segundo-semestre.svg",
        ["copa-auf-sorpresa"] = "assets/news/football/copa-auf-sorpresa.svg",
        ["supercopa-definicion"] = "assets/news/football/supercopa-definicion.svg",
        ["lub-arranca-temporada"] = "assets/news/basketball/noticia-nacional-aguada.avif",
        ["basquet-2025-balance"] = "assets/news/basketball/noticia-nacional-malvin.jpeg",
        ["nota-basquet-borrador"] = "assets/news/basketball/noticia-sele-uruguaya-basket.jpg",
        ["cierre-temporada-2025"] = "assets/news/basketball/noticia-olimpia.webp",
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
        var sportSlug = Slugify(sportName);

        if (sportSlug.Contains("basquet"))
        {
            if (slug == "defensor-sporting")
                return PublicPath("assets/teams/basketball/defensor-sporting.webp");
            if (slug == "juventud" || slug == "juventud-lp" || slug == "juventud-de-las-piedras")
                return PublicPath("assets/teams/basketball/juventud-lp.png");
            if (slug == "nacional")
                return PublicPath("assets/teams/basketball/nacional-basquetbol.png");
            if (slug == "penarol")
                return PublicPath("assets/teams/basketball/penarol-basquetbol.png");
        }

        if (TeamLogos.TryGetValue(slug, out var logoPath))
            return PublicPath(logoPath);

        if (sportSlug.Contains("basquet"))
            return PublicPath("assets/placeholders/team-basquetbol-placeholder.svg");
        if (sportSlug.Contains("esport"))
            return PublicPath("assets/placeholders/team-esports-placeholder.svg");
        if (sportSlug.Contains("futbol"))
            return PublicPath("assets/placeholders/team-futbol-placeholder.svg");

        return PublicPath("assets/placeholders/team-placeholder.svg");
    }

    public static string ResolveCompetitionLogo(string? competitionName)
    {
        var slug = Slugify(competitionName);
        if (CompetitionLogos.TryGetValue(slug, out var logoPath))
            return PublicPath(logoPath);
        if (slug.Contains("divisional-tercera") || slug.EndsWith("dta", StringComparison.OrdinalIgnoreCase))
            return PublicPath("assets/competitions/dta.png");
        if (slug.Contains("liga-de-ascenso") || slug.EndsWith("lda", StringComparison.OrdinalIgnoreCase))
            return PublicPath("assets/competitions/liga-de-ascenso.png");
        if (slug.Contains("liga-uruguaya-de-basquetbol"))
            return PublicPath("assets/competitions/liga-uruguaya-basquetbol.png");

        return PublicPath("assets/placeholders/competition-placeholder.svg");
    }

    public static string ResolveDisciplineIcon(string? sportName)
    {
        var slug = Slugify(sportName);
        if (slug.Contains("basquet"))
            return PublicPath("assets/disciplines/basquetbol.svg");
        if (slug.Contains("esport"))
            return PublicPath("assets/disciplines/esports.svg");
        return PublicPath("assets/disciplines/futbol.svg");
    }

    public static string ResolveArticleCover(string? slug, string? titulo = null, string? resumen = null)
    {
        if (!string.IsNullOrWhiteSpace(slug) && NewsPaths.TryGetValue(slug.Trim(), out var exact))
            return exact;

        var combined = Slugify($"{titulo} {resumen} {slug}");
        if (combined.Contains("albatros"))
            return PublicPath("assets/news/basketball/noticia-ascenso-albatros.webp");
        if (combined.Contains("penarol") && combined.Contains("aguada"))
            return PublicPath("assets/news/basketball/noticia-penarol-aguada.webp");
        if (combined.Contains("nacional") && combined.Contains("aguada"))
            return PublicPath("assets/news/basketball/noticia-nacional-aguada.avif");
        if (combined.Contains("nacional") && combined.Contains("malvin"))
            return PublicPath("assets/news/basketball/noticia-nacional-malvin.jpeg");
        if (combined.Contains("olimpia"))
            return PublicPath("assets/news/basketball/noticia-olimpia.webp");
        if (combined.Contains("basquet") || combined.Contains("lub") || combined.Contains("lda") || combined.Contains("dta"))
        {
            if (combined.Contains("penarol"))
                return PublicPath("assets/news/basketball/noticia-penarol-basket.webp");
            if (combined.Contains("nacional"))
                return PublicPath("assets/news/basketball/noticia-nacional-basket.webp");
            if (combined.Contains("seleccion") || combined.Contains("sele-uruguaya"))
                return PublicPath("assets/news/basketball/noticia-sele-uruguaya-basket.jpg");
            return PublicPath("assets/news/basketball/noticia-nacional-aguada.avif");
        }
        if (combined.Contains("esport") || combined.Contains("valorant") || combined.Contains("cs2") || combined.Contains("lol") || combined.Contains("ea-sports"))
            return PublicPath("assets/news/esports/teros-campeones-lol.svg");
        if (combined.Contains("clasico") || combined.Contains("copa") || combined.Contains("supercopa") || combined.Contains("futbol"))
            return PublicPath("assets/news/football/clasico-segundo-semestre.svg");

        return PublicPath("assets/placeholders/news-placeholder.svg");
    }
}
