using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Periodo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime InicioMatricula { get; set; }
        public DateTime FinMatricula { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
