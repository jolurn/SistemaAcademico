using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class AlumnoPrograma
    {
        public int Id { get; set; }
        public string CodigoAlumnoPrograma { get; set; } = string.Empty;
        public string Condicion { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaEgreso { get; set; }
        public int AlumnoId { get; set; }
        public Alumno? Alumno { get; set; }
        public int ProgramaAcademicoId { get; set; }
        public ProgramaAcademico? ProgramaAcademico { get; set; }
        public int PeriodoId { get; set; }
        public Periodo? Periodo { get; set; }
    }
}
