using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Ubigeo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
    }
}
