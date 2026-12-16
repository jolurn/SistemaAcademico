using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class NotaComponente
    {
        public int Id { get; set; }
        public decimal Nota { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int DetalleMatriculaId { get; set; }
        public DetalleMatricula? DetalleMatricula { get; set; }
        public int EsquemaEvaluacionId { get; set; }
        public EsquemaEvaluacion? EsquemaEvaluacion { get; set; }
        public int DocenteId { get; set; }
        public Docente? Docente { get; set; }
    }
}
