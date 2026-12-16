
namespace Academico.Infrastructure.Services
{
    public class MatriculaValidadorService
    {
        public (bool EsValido, string Error) ValidarSolicitud(int alumnoId, int periodoId, IEnumerable<int> seccionIds)
        {
            if (alumnoId <= 0)
                return (false, "El ID del alumno debe ser mayor que cero.");

            if (periodoId <= 0)
                return (false, "El ID del periodo debe ser mayor que cero.");

            if (seccionIds == null || !seccionIds.Any())
                return (false, "Debe seleccionar al menos una sección.");

            if (seccionIds.Any(id => id <= 0))
                return (false, "Todos los IDs de sección deben ser mayores que cero.");

            return (true, string.Empty);
        }
    }
}
