using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [DefaultValue("admin@academico.com")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [DefaultValue("Admin123!")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Range(1, 3, ErrorMessage = "RolId debe ser 1 (Admin), 2 (Docente) o 3 (Alumno)")]
        [DefaultValue(1)]
        public int RolId { get; set; }

        [Required]
        [DefaultValue(1)] // ID de la persona asociada
        public int PersonaId { get; set; }
    }
}
