using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class OfertaCurso
    {
        public int Id { get; set; }
        public int CupoMaximo { get; set; }
        public int CupoMinimo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int CursoId { get; set; }
        public Curso? Curso { get; set; }
        public int PlanEstudiosId { get; set; }
        public PlanEstudios? PlanEstudios { get; set; }
        public int SedeId { get; set; }
        public Sede? Sede { get; set; }
        public int PeriodoId { get; set; }
        public Periodo? Periodo { get; set; }
    }
}
