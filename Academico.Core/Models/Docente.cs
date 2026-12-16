using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Docente : Persona
    {
        public string CodigoDocente { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string GradoAcademico { get; set; } = string.Empty;
        public string CorreoInstitucional { get; set; } = string.Empty;
    }
}
