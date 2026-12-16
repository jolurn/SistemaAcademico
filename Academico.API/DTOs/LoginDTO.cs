using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "El usuario es obligatorio")]
        [DefaultValue("admin@academico.com")] // 👈 Ejemplo para Swagger
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DefaultValue("Admin123!")] // 👈 Ejemplo para Swagger
        public string Password { get; set; } = string.Empty;
    }
}
