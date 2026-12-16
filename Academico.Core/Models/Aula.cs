using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Aula
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public int SedeId { get; set; }
        public Sede? Sede { get; set; }
    }
}
