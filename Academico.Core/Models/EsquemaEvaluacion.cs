using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class EsquemaEvaluacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Peso { get; set; }
        public decimal NotaMaxima { get; set; }
        public int Orden { get; set; }
        public int SeccionId { get; set; }
        public Seccion? Seccion { get; set; }
    }
}
