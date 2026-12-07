namespace Reporteros.Api.DTOs
{
    public class EstadoSimulacionReadDTO
    {
        public bool Activa { get; set; }
        public DateTime FechaSimuladaActual { get; set; }
        public int VelocidadMultiplicador { get; set; }
        public DateTime UltimaEjecucionReal { get; set; }
        public bool AutoGenerarFixtures { get; set; }
        public bool AutoPublicarNoticias { get; set; }
        public int TotalPartidosSimulados { get; set; }
        public int TotalNoticiasGeneradas { get; set; }
        public int PartidosEnJuego { get; set; }
        public int PartidosProgramados { get; set; }
    }

    public class SimulacionConfigUpdateDTO
    {
        public bool? Activa { get; set; }
        public int? VelocidadMultiplicador { get; set; }
        public bool? AutoGenerarFixtures { get; set; }
        public bool? AutoPublicarNoticias { get; set; }
        public DateTime? FechaSimuladaActual { get; set; }
    }

    public class SimulacionAvanceDTO
    {
        public int Horas { get; set; } = 1;
        public int Dias { get; set; } = 0;
    }

    public class SimulacionTickResultDTO
    {
        public DateTime FechaSimuladaActual { get; set; }
        public int PartidosIniciados { get; set; }
        public int EventosGenerados { get; set; }
        public int PartidosFinalizados { get; set; }
        public int FixturesGenerados { get; set; }
        public int NoticiasGeneradas { get; set; }
    }
}
