using Academico.API.DTOs;
using Academico.Core.Enums;
using Academico.Core.Interfaces;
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
    public class MatriculasController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;

        public MatriculasController(IMatriculaService matriculaService)
        {
            _matriculaService = matriculaService;
        }

        [HttpPost]
        public async Task<IActionResult> Matricular([FromBody] MatriculaCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _matriculaService.MatricularAsync(
                dto.AlumnoId,
                dto.PeriodoId,
                dto.SeccionIds);

            if (!resultado.Exito)
                return BadRequest(new { mensaje = resultado.Mensaje });

            return Ok(new { mensaje = resultado.Mensaje, matriculaId = resultado.MatriculaId });
        }

        /// <summary>
        /// Lista todas las matrículas activas con sus cursos (Para el Admin)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMatriculas()
        {
            var matriculas = await _matriculaService.ObtenerTodasAsync();

            var respuesta = matriculas.Select(m => new
            {
                MatriculaId = m.Id,
                Alumno = m.AlumnoPrograma?.Alumno != null
                    ? $"{m.AlumnoPrograma.Alumno.PrimerNombre} {m.AlumnoPrograma.Alumno.PrimerApellido}"
                    : string.Empty,
                Periodo = m.Periodo?.Codigo ?? string.Empty,
                Fecha = m.FechaMatricula,
                Estado = m.Estado.ToString(),
                Cursos = m.DetallesMatriculas.Select(d => new
                {
                    Curso = d.Seccion?.OfertaCurso?.Curso?.Nombre ?? string.Empty,
                    Seccion = d.Seccion?.Codigo ?? string.Empty,
                    NotaFinal = d.NotaFinal
                })
            });

            return Ok(respuesta);
        }
    }
}
