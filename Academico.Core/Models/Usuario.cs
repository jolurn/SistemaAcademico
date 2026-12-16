using Academico.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Usuario : ISoftDeletable
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime? UltimoAcceso { get; set; }
        public int RolId { get; set; }
        public Rol? Rol { get; set; }
        public int PersonaId { get; set; }
        public Persona? Persona { get; set; }
    }
}
