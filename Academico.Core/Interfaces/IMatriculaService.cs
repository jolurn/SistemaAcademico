using Academico.Core.Models;

namespace Academico.Core.Interfaces
{
    public interface IMatriculaService
    {
        Task<(bool Exito, string Mensaje, int? MatriculaId)> MatricularAsync(
            int alumnoId,
            int periodoId,
            IEnumerable<int> seccionIds);

        Task<IEnumerable<Matricula>> ObtenerTodasAsync();
    }
}
