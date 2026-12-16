using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class DocenteCreateDTO
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio.")]
        [DefaultValue("Roberto")]
        public string PrimerNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [DefaultValue("Gomez")]
        public string PrimerApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [DefaultValue("87654321")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un tipo de documento.")]
        [DefaultValue(1)]
        public int TipoDocumentoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un ubigeo.")]
        [DefaultValue(1)]
        public int UbigeoId { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [DefaultValue("roberto@email.com")]
        public string EmailPersonal { get; set; } = string.Empty;

        // --- Campos específicos del Docente ---

        [Required(ErrorMessage = "El código de docente es obligatorio.")]
        [DefaultValue("DOC-001")]
        public string CodigoDocente { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [DefaultValue("Matemáticas")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El grado académico es obligatorio.")]
        [DefaultValue("Magíster")]
        public string GradoAcademico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress]
        [DefaultValue("roberto@academico.edu.pe")]
        public string CorreoInstitucional { get; set; } = string.Empty;
    }
}
