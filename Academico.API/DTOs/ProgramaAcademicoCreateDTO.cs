using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class ProgramaAcademicoCreateDTO
    {
        [Required, DefaultValue("ING-SIS")]
        public string Codigo { get; set; } = string.Empty;

        [Required, DefaultValue("Ingeniería de Sistemas")]
        public string Nombre { get; set; } = string.Empty;

        [DefaultValue("Pregrado")]
        public string Tipo { get; set; } = string.Empty;

        [DefaultValue(10)]
        public int DuracionCiclos { get; set; }

        [DefaultValue("Bachiller")]
        public string GradoOtorgado { get; set; } = string.Empty;
    }
}
