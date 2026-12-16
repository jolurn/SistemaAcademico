using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Seccion
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public int Cupo { get; set; }
        public string Modalidad { get; set; } = string.Empty;
        public DateTime FechaCierreActa { get; set; }
        public int OfertaCursoId { get; set; }
        public OfertaCurso? OfertaCurso { get; set; }
        public int DocenteId { get; set; }
        public Docente? Docente { get; set; }
        public int AulaId { get; set; }
        public Aula? Aula { get; set; }
    }
}
