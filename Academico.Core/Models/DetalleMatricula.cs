using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class DetalleMatricula
    {
        public int Id { get; set; }
        public decimal NotaFinal { get; set; }
        public string Estado { get; set; } = string.Empty;

        public int MatriculaId { get; set; }
        public Matricula? Matricula { get; set; }

        public int SeccionId { get; set; }
        public Seccion? Seccion { get; set; }
    }
}
