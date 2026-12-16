using Academico.Core.Models;

namespace Academico.Core.Interfaces
{
    public interface IMatriculaRepository
    {
        Task<IEnumerable<Matricula>> ObtenerTodasAsync();
        Task<Matricula?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Matricula matricula);
        Task EliminarLogicoAsync(int id); // Soft Delete
    }
}
