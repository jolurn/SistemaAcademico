using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class CursoCreateDTO
    {
        [Required, DefaultValue("MAT101")]
        public string Codigo { get; set; } = string.Empty;
        [Required, DefaultValue("Matemática Básica")]
        public string Nombre { get; set; } = string.Empty;
        [Required, DefaultValue(4)]
        public int Creditos { get; set; }
        [DefaultValue(2)] public int HorasTeoria { get; set; }
        [DefaultValue(2)] public int HorasPractica { get; set; }
        [DefaultValue("Obligatorio")] public string Tipo { get; set; } = string.Empty;
    }
}
