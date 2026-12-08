using System.ComponentModel.DataAnnotations;

namespace Reporteros.Web.DTOs
{
    public class ArticuloCreateDTO
    {
        [Required(ErrorMessage = "El slug es obligatorio.")]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "El titular es obligatorio.")]
        public string Titulo { get; set; } = string.Empty;

        public string Resumen { get; set; } = string.Empty;

        [Required(ErrorMessage = "El cuerpo de la nota es obligatorio.")]
        public string Cuerpo { get; set; } = string.Empty;
        public List<long> DeporteIds { get; set; } = [];
    }

    public class ArticuloEditarDTO : ArticuloCreateDTO
    {
        public int Version { get; set; }
    }
}
