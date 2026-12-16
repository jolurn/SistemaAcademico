using Academico.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Curso : ISoftDeletable
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public int HorasTeoria { get; set; }
        public int HorasPractica { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
