using Academico.Core.Enums;
using Academico.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Matricula : ISoftDeletable
    {
        public int Id { get; set; }
        public DateTime FechaMatricula { get; set; }
        public EstadoMatricula Estado { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public int AlumnoProgramaId { get; set; }
        public AlumnoPrograma? AlumnoPrograma { get; set; }
        public int PeriodoId { get; set; }
        public Periodo? Periodo { get; set; }
      
        public ICollection<DetalleMatricula> DetallesMatriculas { get; set; } = new List<DetalleMatricula>();
    }
}
