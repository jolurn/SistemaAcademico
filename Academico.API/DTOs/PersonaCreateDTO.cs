using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class PersonaCreateDTO : IValidatableObject
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre solo puede contener letras.")]
        [DefaultValue("Jorge")]
        public string PrimerNombre { get; set; } = string.Empty;

        [StringLength(60, ErrorMessage = "El segundo nombre no puede exceder los 60 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]*$", ErrorMessage = "El segundo nombre solo puede contener letras.")]
        [DefaultValue("Luis")]
        public string SegundoNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [StringLength(60, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El apellido solo puede contener letras.")]
        [DefaultValue("Ramos")]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(60)]
        [DefaultValue("Nolasco")]
        public string SegundoApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [DefaultValue("2000-01-01")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El género es obligatorio.")]
        [RegularExpression("^(M|F)$", ErrorMessage = "El género debe ser 'M' (Masculino) o 'F' (Femenino).")]
        [DefaultValue("M")]
        public string Genero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(12, MinimumLength = 8, ErrorMessage = "El documento debe tener entre 8 y 12 caracteres.")]
        [DefaultValue("12345678")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [StringLength(120)]
        [DefaultValue("jorge@email.com")]
        public string EmailPersonal { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de documento válido.")]
        [DefaultValue(1)]
        public int TipoDocumentoId { get; set; }

        [Required(ErrorMessage = "El ubigeo es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un ubigeo válido.")]
        [DefaultValue(1)]
        public int UbigeoId { get; set; }

        // ==========================================================
        // 👇 LÓGICA DE VALIDACIÓN CONDICIONAL (IValidatableObject)
        // ==========================================================
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // 1. Validación de DNI vs Pasaporte
            // Asumiendo que TipoDocumentoId = 1 es DNI y 2 es Pasaporte (ajusta según tu BD)
            if (TipoDocumentoId == 1)
            {
                if (NumeroDocumento.Length != 8 || !NumeroDocumento.All(char.IsDigit))
                {
                    yield return new ValidationResult(
                        "El DNI debe tener exactamente 8 dígitos numéricos.",
                        new[] { nameof(NumeroDocumento) });
                }
            }
            else if (TipoDocumentoId == 2) // Pasaporte
            {
                if (NumeroDocumento.Length < 9 || NumeroDocumento.Length > 12)
                {
                    yield return new ValidationResult(
                        "El Pasaporte debe tener entre 9 y 12 caracteres.",
                        new[] { nameof(NumeroDocumento) });
                }
            }

            // 2. Validación de edad (No puede ser menor a 15 años ni mayor a 100)
            var edad = DateTime.Today.Year - FechaNacimiento.Year;
            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;

            if (edad < 15 || edad > 100)
            {
                yield return new ValidationResult(
                    $"La persona debe tener entre 15 y 100 años de edad. Edad actual: {edad}",
                    new[] { nameof(FechaNacimiento) });
            }
        }
    }
}
