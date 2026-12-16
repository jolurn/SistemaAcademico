using Academico.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Direccion : ISoftDeletable
    {
        public int Id { get; set; }
        public string Via { get; set; } = string.Empty;
        public int Numero { get; set; }
        public string Referencia { get; set; } = string.Empty;
        public bool EsPrincipal { get; set; }
        public bool Activo { get; set; } = true;
        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }
    }
}
