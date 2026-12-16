using Academico.API.DTOs;
using Academico.Core.Models;
using Academico.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AcademicoController : ControllerBase
    {
        private readonly AcademicoDbContext _context;
        public AcademicoController(AcademicoDbContext context) => _context = context;

        [HttpPost("cursos")]
        public async Task<IActionResult> CrearCurso([FromBody] CursoCreateDTO dto)
        {
            var curso = new Curso
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Creditos = dto.Creditos,
                HorasTeoria = dto.HorasTeoria,
                HorasPractica = dto.HorasPractica,
                Tipo = dto.Tipo
            };
            await _context.Cursos.AddAsync(curso);
            await _context.SaveChangesAsync();
            return Ok(curso);
        }

        [HttpPost("periodos")]
        public async Task<IActionResult> CrearPeriodo([FromBody] PeriodoCreateDTO dto)
        {
            var periodo = new Periodo
            {
                Codigo = dto.Codigo,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                InicioMatricula = dto.InicioMatricula,
                FinMatricula = dto.FinMatricula,
                Estado = dto.Estado
            };
            await _context.Periodos.AddAsync(periodo);
            await _context.SaveChangesAsync();
            return Ok(periodo);
        }

        [HttpGet("cursos")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCursos() => Ok(await _context.Cursos.ToListAsync());


        [HttpPost("programas")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearPrograma([FromBody] ProgramaAcademicoCreateDTO dto)
        {
            var programa = new ProgramaAcademico
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                DuracionCiclos = dto.DuracionCiclos,
                GradoOtorgado = dto.GradoOtorgado,
                Activo = true
            };
            await _context.ProgramasAcademicos.AddAsync(programa);
            await _context.SaveChangesAsync();
            return Ok(programa);
        }

        [HttpPost("planes-estudios")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearPlanEstudios([FromBody] PlanEstudiosCreateDTO dto)
        {
            try
            {
                var plan = new PlanEstudios
                {
                    Version = dto.Version,
                    VigenciaInicio = dto.VigenciaInicio,
                    VigenciaFin = dto.VigenciaFin,
                    TotalCreditos = dto.TotalCreditos,
                    ProgramaAcademicoId = dto.ProgramaAcademicoId
                };
                await _context.PlanesEstudios.AddAsync(plan);
                await _context.SaveChangesAsync();
                return Ok(plan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
