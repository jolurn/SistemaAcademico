using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class AulaCreateDTO
    {
        [Required, DefaultValue("A-101")]
        public string Codigo { get; set; } = string.Empty;
        [Required, DefaultValue(40)]
        public int Capacidad { get; set; }
        [DefaultValue("Pabellón A, Piso 1")]
        public string Ubicacion { get; set; } = string.Empty;

        [Required, DefaultValue(1)]
        public int SedeId { get; set; } // FK hacia la Sede
    }
}
