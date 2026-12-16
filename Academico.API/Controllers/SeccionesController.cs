using Academico.Core.Models;
using Academico.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SeccionesController : ControllerBase
    {
        private readonly AcademicoDbContext _context;
        public SeccionesController(AcademicoDbContext context) => _context = context;

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearSeccion(int cursoId, int periodoId, int docenteId, int aulaId, int planEstudiosId)
        {
            try
            {
                var oferta = new OfertaCurso
                {
                    CursoId = cursoId,
                    PeriodoId = periodoId,
                    SedeId = 1,
                    PlanEstudiosId = planEstudiosId, // 👈 AQUÍ AGREGAMOS EL PLAN
                    CupoMaximo = 40,
                    CupoMinimo = 10,
                    FechaInicio = DateTime.Now,
                    FechaFin = DateTime.Now.AddMonths(4),
                    Estado = "Activa"
                };
                await _context.OfertasCursos.AddAsync(oferta);
                await _context.SaveChangesAsync();

                var seccion = new Seccion
                {
                    Codigo = "A",
                    Cupo = 40,
                    Modalidad = "Presencial",
                    FechaCierreActa = DateTime.Now.AddMonths(4),
                    OfertaCursoId = oferta.Id,
                    DocenteId = docenteId,
                    AulaId = aulaId
                };
                await _context.Secciones.AddAsync(seccion);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Sección creada exitosamente", id = seccion.Id });
            }
            catch (Exception ex) { return BadRequest(ex.InnerException?.Message ?? ex.Message); }
        }
    }
}
