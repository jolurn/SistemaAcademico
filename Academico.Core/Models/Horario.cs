using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Horario
    {
        public int Id { get; set; }
        public string Dia { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int SeccionId { get; set; }
        public Seccion? Seccion { get; set; }
    }
}
