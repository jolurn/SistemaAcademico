using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Alumno : Persona
    {
        public string CorreoInstitucional { get; set; } = string.Empty;
        public DateTime FechaPrimerIngreso { get; set; }
    }
}
