using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty; // Admin, Docente, Alumno
    }
}
