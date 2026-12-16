using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Core.Models
{
    public class TipoDocumento
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
