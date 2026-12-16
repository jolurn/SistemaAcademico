using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Administrativo : Persona
    {
        public string CodigoEmpleado { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
    }
}
