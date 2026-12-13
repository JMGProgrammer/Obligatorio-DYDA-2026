using System.ComponentModel.DataAnnotations;

namespace Reporteros.Api.DTOs
{
    public class PartidoResultadoDTO
    {
        [Range(0, int.MaxValue, ErrorMessage = "El marcador debe ser un número positivo")]
        public int? PuntosLocal { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El marcador debe ser un número positivo")]
        public int? PuntosVisitante { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        public string Estado { get; set; } = "finalizado";

        [Range(1, int.MaxValue, ErrorMessage = "La versión es obligatoria")]
        public int Version { get; set; }

        [StringLength(500, ErrorMessage = "El motivo no puede exceder 500 caracteres")]
        public string Motivo { get; set; } = string.Empty;
    }
}
