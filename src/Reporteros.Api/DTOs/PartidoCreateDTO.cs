using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class PartidoCreateDTO
    {
        [Range(1, long.MaxValue, ErrorMessage = "Seleccioná una temporada válida")]
        public long TemporadaId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Seleccioná el equipo local")]
        public long EquipoLocalId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Seleccioná el equipo visitante")]
        public long EquipoVisitanteId { get; set; }

        [Required(ErrorMessage = "La fecha y hora son obligatorias")]
        public DateTime ProgramadoEn { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        public string Estado { get; set; } = "programado";

        [Range(1, 99, ErrorMessage = "La serie debe ser un número impar entre 1 y 99")]
        public int? MejorDe { get; set; }

        public long? FuenteId { get; set; }

        public int? Version { get; set; }
    }
}
