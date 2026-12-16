using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.API.DTOs
{
    public class AlumnoCreateDTO
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio.")]
        [DefaultValue("Jorge")]
        public string PrimerNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [DefaultValue("Ramos")]
        public string PrimerApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [DefaultValue("12345678")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un tipo de documento.")]
        [DefaultValue(1)]
        public int TipoDocumentoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un ubigeo.")]
        [DefaultValue(1)]
        public int UbigeoId { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [DefaultValue("jorge@email.com")]
        public string EmailPersonal { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo institucional no es válido.")]
        [DefaultValue("jorge@academico.edu.pe")]
        public string CorreoInstitucional { get; set; } = string.Empty;
    }
}
