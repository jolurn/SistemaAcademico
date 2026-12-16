using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class SedeCreateDTO
    {
        [Required, DefaultValue("LIM-01")]
        public string Codigo { get; set; } = string.Empty;
        [Required, DefaultValue("Sede Lima Centro")]
        public string Nombre { get; set; } = string.Empty;
        [DefaultValue("Lima")]
        public string Ciudad { get; set; } = string.Empty;
        [DefaultValue("Av. Arequipa 123")]
        public string Direccion { get; set; } = string.Empty;
    }
}
