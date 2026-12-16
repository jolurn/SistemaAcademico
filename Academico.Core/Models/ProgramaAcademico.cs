using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class ProgramaAcademico
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int DuracionCiclos { get; set; }
        public string GradoOtorgado { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
