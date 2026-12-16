using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class MatriculaCreateDTO
    {
        [Required, DefaultValue(1)]
        public int AlumnoId { get; set; }

        [Required, DefaultValue(1)]
        public int PeriodoId { get; set; }

        // 👇 EL CAMBIO CLAVE: Ahora es una lista de enteros
        [Required(ErrorMessage = "Debe seleccionar al menos un curso.")]
        public List<int> SeccionIds { get; set; } = new List<int>();
    }
}
