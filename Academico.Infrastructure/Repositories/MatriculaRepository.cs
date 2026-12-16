using Academico.Core.Interfaces;
using Academico.Core.Models;
using Academico.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Academico.Infrastructure.Repositories
{
    public class MatriculaRepository : IMatriculaRepository
    {
        private readonly AcademicoDbContext _context;
        public MatriculaRepository(AcademicoDbContext context) => _context = context;

        public async Task<IEnumerable<Matricula>> ObtenerTodasAsync()
        {
            return await _context.Matriculas
                .Include(m => m.AlumnoPrograma!)
                    .ThenInclude(ap => ap.Alumno)
                .Include(m => m.Periodo)
                .Include(m => m.DetallesMatriculas)
                    .ThenInclude(d => d.Seccion!)
                        .ThenInclude(s => s.OfertaCurso!)
                            .ThenInclude(o => o.Curso)
                .ToListAsync();
        }

        public async Task<Matricula?> ObtenerPorIdAsync(int id)
        {
            return await _context.Matriculas.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AgregarAsync(Matricula matricula)
        {
            await _context.Matriculas.AddAsync(matricula);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarLogicoAsync(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula != null)
            {
                matricula.Activo = false; // 👈 SOFT DELETE
                await _context.SaveChangesAsync();
            }
        }
    }
}
