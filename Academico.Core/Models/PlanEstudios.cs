using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class PlanEstudios
    {
        public int Id { get; set; }
        public string Version { get; set; } = string.Empty;
        public DateTime VigenciaInicio { get; set; }
        public DateTime VigenciaFin { get; set; }
        public int TotalCreditos { get; set; }
        public int ProgramaAcademicoId { get; set; }
        public ProgramaAcademico? ProgramaAcademico { get; set; }
    }
}
