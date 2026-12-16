using Academico.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class Persona : ISoftDeletable
    {
        public int Id { get; set; }
        public string PrimerNombre { get; set; } = string.Empty;
        public string SegundoNombre { get; set; } = string.Empty;
        public string PrimerApellido { get; set; } = string.Empty;
        public string SegundoApellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string EmailPersonal { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public int TipoDocumentoId { get; set; }
        public TipoDocumento? TipoDocumento { get; set; }
        public int UbigeoId { get; set; }
        public Ubigeo? Ubigeo { get; set; }
    }
}
