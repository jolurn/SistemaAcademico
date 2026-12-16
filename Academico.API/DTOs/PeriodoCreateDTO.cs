using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class PeriodoCreateDTO
    {
        [Required, DefaultValue("2026-I")]
        public string Codigo { get; set; } = string.Empty;
        [Required] public DateTime FechaInicio { get; set; }
        [Required] public DateTime FechaFin { get; set; }
        [Required] public DateTime InicioMatricula { get; set; }
        [Required] public DateTime FinMatricula { get; set; }
        [DefaultValue("Activo")] public string Estado { get; set; } = string.Empty;
    }
}
