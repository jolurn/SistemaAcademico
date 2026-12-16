using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class PlanEstudiosCreateDTO
    {
        [Required, DefaultValue("2026")]
        public string Version { get; set; } = string.Empty;

        [Required]
        public DateTime VigenciaInicio { get; set; }

        [Required]
        public DateTime VigenciaFin { get; set; }

        [DefaultValue(200)]
        public int TotalCreditos { get; set; }

        [Required, DefaultValue(1)]
        public int ProgramaAcademicoId { get; set; } // FK hacia el programa
    }
}
