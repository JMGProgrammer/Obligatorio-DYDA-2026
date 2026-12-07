namespace Reporteros.Api.Models
{
    public class EstadoSimulacion
    {
        public long Id { get; set; }
        public bool Activa { get; set; } = true;
        public DateTime FechaSimuladaActual { get; set; } = DateTime.UtcNow;
        public int VelocidadMultiplicador { get; set; } = 1;
        public DateTime UltimaEjecucionReal { get; set; } = DateTime.UtcNow;
        public bool AutoGenerarFixtures { get; set; } = true;
        public bool AutoPublicarNoticias { get; set; } = true;
        public int TotalPartidosSimulados { get; set; }
        public int TotalNoticiasGeneradas { get; set; }
    }
}
