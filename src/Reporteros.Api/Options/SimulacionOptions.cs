namespace Reporteros.Api.Options
{
    public class SimulacionOptions
    {
        public const string SectionName = "Simulacion";

        public bool Activa { get; set; } = true;
        public bool HabilitarBackgroundService { get; set; } = true;
        public int TickIntervalSeconds { get; set; } = 30;
        public int VelocidadMultiplicador { get; set; } = 1;
        public bool AutoGenerarFixtures { get; set; } = true;
        public bool AutoPublicarNoticias { get; set; } = true;
        public double ProbabilidadSuspensionPorcentaje { get; set; } = 2.0;
        public int MinutosMargenProvisional { get; set; } = 30;
        public long AutorNoticiasUsuarioId { get; set; } = 2;
        public long FuenteSimulacionId { get; set; } = 5;

        public Dictionary<string, ReglaDeporteOptions> ReglasPorDeporte { get; set; } = new(StringComparer.OrdinalIgnoreCase)
        {
            ["futbol"] = new ReglaDeporteOptions
            {
                DuracionMinutos = 115,
                DiasPermitidos = new() { DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday, DayOfWeek.Monday },
                HorariosUruguay = new() { "10:30", "15:30", "17:00", "19:30", "20:30" },
                MarcadorMinimo = 0,
                MarcadorMaximo = 4,
                DiasEntreFechas = 7
            },
            ["basquetbol"] = new ReglaDeporteOptions
            {
                DuracionMinutos = 115,
                DiasPermitidos = new() { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday },
                HorariosUruguay = new() { "19:30", "21:30" },
                MarcadorMinimo = 68,
                MarcadorMaximo = 104,
                DiasEntreFechas = 4
            },
            ["esports"] = new ReglaDeporteOptions
            {
                DuracionMinutos = 140,
                DiasPermitidos = new() { DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday },
                HorariosUruguay = new() { "19:00", "21:00" },
                MarcadorMinimo = 0,
                MarcadorMaximo = 2,
                DiasEntreFechas = 7
            }
        };

        public List<PlantillaNoticiaOptions> PlantillasPrevia { get; set; } = new()
        {
            new PlantillaNoticiaOptions
            {
                Titulo = "Previa: {Local} y {Visitante} se miden por {Competicion}",
                Resumen = "Todo listo para el duelo entre {Local} y {Visitante} este {FechaCorta} a las {HoraUruguay} h.",
                Cuerpo = "{Competicion} entra en acción con un cruce atractivo: {Local} recibe a {Visitante} a partir de las {HoraUruguay} horas (UY). Ambos planteles llegan con la mira puesta en sumar puntos clave en la tabla de posiciones."
            },
            new PlantillaNoticiaOptions
            {
                Titulo = "{Local} recibe a {Visitante} en una nueva jornada de {Competicion}",
                Resumen = "El encuentro comenzará a las {HoraUruguay} h y promete emociones en {Deporte}.",
                Cuerpo = "La agenda de {Deporte} marca el enfrentamiento entre {Local} y {Visitante} por {Competicion}. El cuerpo técnico de ambos conjuntos ultimó detalles tácticos de cara al pitazo inicial de las {HoraUruguay} horas."
            }
        };

        public List<PlantillaNoticiaOptions> PlantillasCronica { get; set; } = new()
        {
            new PlantillaNoticiaOptions
            {
                Titulo = "{Local} {PuntosLocal}-{PuntosVisitante} {Visitante}: crónica de un duelo intenso en {Competicion}",
                Resumen = "Repaso del encuentro disputado por {Competicion} con marcador final {PuntosLocal}-{PuntosVisitante}.",
                Cuerpo = "En una nueva jornada de {Competicion}, {Local} y {Visitante} protagonizaron un encuentro que finalizó {PuntosLocal}-{PuntosVisitante}. {ResumenEventos} Con este resultado, ambos equipos ya piensan en la próxima fecha del calendario."
            },
            new PlantillaNoticiaOptions
            {
                Titulo = "Victoria de {Ganador} ante {Perdedor} ({MarcadorGanador}-{MarcadorPerdedor}) en {Competicion}",
                Resumen = "{Ganador} se quedó con los puntos tras imponerse en un partido vibrante de {Deporte}.",
                Cuerpo = "{Ganador} superó a {Perdedor} por {MarcadorGanador} a {MarcadorPerdedor} en {Competicion}. {ResumenEventos} El triunfo fortalece las aspiraciones del vencedor en la temporada {Temporada}."
            }
        };
    }

    public class ReglaDeporteOptions
    {
        public int DuracionMinutos { get; set; } = 115;
        public List<DayOfWeek> DiasPermitidos { get; set; } = new() { DayOfWeek.Saturday, DayOfWeek.Sunday };
        public List<string> HorariosUruguay { get; set; } = new() { "16:00", "19:30" };
        public int MarcadorMinimo { get; set; }
        public int MarcadorMaximo { get; set; } = 3;
        public int DiasEntreFechas { get; set; } = 7;
    }

    public class PlantillaNoticiaOptions
    {
        public string Titulo { get; set; } = string.Empty;
        public string Resumen { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
    }
}
