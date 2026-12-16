using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class PlanCurso
    {
        public int Id { get; set; }
        public int Ciclo { get; set; }
        public bool Obligatorio { get; set; }
        public int Orden { get; set; }
        public int CursoId { get; set; }
        public Curso? Curso { get; set; }
        public int PlanEstudiosId { get; set; }
        public PlanEstudios? PlanEstudios { get; set; }
    }
}
