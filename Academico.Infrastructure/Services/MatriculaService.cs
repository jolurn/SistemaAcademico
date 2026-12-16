using Academico.Core.Enums;
using Academico.Core.Interfaces;
using Academico.Core.Models;
using Academico.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Academico.Infrastructure.Services
{
    public class MatriculaService : IMatriculaService
    {
        private readonly AcademicoDbContext _context;
        private readonly MatriculaValidadorService _validador;

        public MatriculaService(AcademicoDbContext context, MatriculaValidadorService validador)
        {
            _context = context;
            _validador = validador;
        }

        public async Task<(bool Exito, string Mensaje, int? MatriculaId)> MatricularAsync(
            int alumnoId,
            int periodoId,
            IEnumerable<int> seccionIds)
        {
            var validacion = _validador.ValidarSolicitud(alumnoId, periodoId, seccionIds);
            if (!validacion.EsValido)
                return (false, validacion.Error, null);

            var matriculaExistente = await _context.Matriculas
                .Include(m => m.AlumnoPrograma)
                .FirstOrDefaultAsync(m => m.PeriodoId == periodoId && m.AlumnoPrograma!.AlumnoId == alumnoId);

            Matricula matricula;

            if (matriculaExistente != null)
            {
                matricula = matriculaExistente;
            }
            else
            {
                var alumnoPrograma = new AlumnoPrograma
                {
                    AlumnoId = alumnoId,
                    ProgramaAcademicoId = 1,
                    PeriodoId = periodoId,
                    CodigoAlumnoPrograma = $"ALU-{alumnoId}-{periodoId}",
                    Condicion = "Regular",
                    Estado = "Activo",
                    FechaIngreso = DateTime.Now
                };

                await _context.AlumnosProgramas.AddAsync(alumnoPrograma);
                await _context.SaveChangesAsync();

                matricula = new Matricula
                {
                    AlumnoProgramaId = alumnoPrograma.Id,
                    PeriodoId = periodoId,
                    FechaMatricula = DateTime.Now,
                    Estado = EstadoMatricula.PENDIENTE,
                    Observaciones = "Matrícula regular"
                };

                await _context.Matriculas.AddAsync(matricula);
                await _context.SaveChangesAsync();
            }

            foreach (var seccionId in seccionIds.Distinct())
            {
                var yaMatriculado = await _context.DetallesMatriculas
                    .AnyAsync(d => d.MatriculaId == matricula.Id && d.SeccionId == seccionId);

                if (!yaMatriculado)
                {
                    var detalle = new DetalleMatricula
                    {
                        MatriculaId = matricula.Id,
                        SeccionId = seccionId,
                        Estado = "Matriculado",
                        NotaFinal = 0
                    };

                    await _context.DetallesMatriculas.AddAsync(detalle);
                }
            }

            await _context.SaveChangesAsync();
            return (true, "Matrícula procesada con éxito", matricula.Id);
        }

        public async Task<IEnumerable<Matricula>> ObtenerTodasAsync()
        {
            return await _context.Matriculas
                .Include(m => m.AlumnoPrograma).ThenInclude(ap => ap!.Alumno)
                .Include(m => m.Periodo)
                .Include(m => m.DetallesMatriculas).ThenInclude(d => d.Seccion).ThenInclude(s => s!.OfertaCurso).ThenInclude(o => o!.Curso)
                .Where(m => m.Activo)
                .ToListAsync();
        }
    }
}
