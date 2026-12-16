using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Infrastructure.Services
{
    public class InfoSistemaService
    {
        public string NombreSistema { get; } = "Sistema Académico";
        public DateTime InicioServidorUtc { get; } = DateTime.UtcNow;
    }
}
