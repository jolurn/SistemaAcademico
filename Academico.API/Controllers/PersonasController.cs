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
    [Authorize] // Requiere token
    public class PersonasController : ControllerBase
    {
        private readonly AcademicoDbContext _context;
        public PersonasController(AcademicoDbContext context) => _context = context;

        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get()
        {
            try
            {
                // El HasQueryFilter ya oculta las personas con Activo = false
                var personas = await _context.Personas.ToListAsync();
                return Ok(personas);
            }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        /// <summary>
        /// Crea un Persona genérica (no necesariamente Alumno o Docente)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Post([FromBody] PersonaCreateDTO dto)
        {
            try
            {
                var persona = new Persona
                {
                    PrimerNombre = dto.PrimerNombre,
                    SegundoNombre = dto.SegundoNombre,
                    PrimerApellido = dto.PrimerApellido,
                    SegundoApellido = dto.SegundoApellido,
                    FechaNacimiento = dto.FechaNacimiento,
                    Genero = dto.Genero,
                    NumeroDocumento = dto.NumeroDocumento,
                    EmailPersonal = dto.EmailPersonal,
                    TipoDocumentoId = dto.TipoDocumentoId,
                    UbigeoId = dto.UbigeoId,
                    Activo = true
                };

                await _context.Personas.AddAsync(persona);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Persona creada exitosamente", id = persona.Id });
            }
            catch (Exception ex)
            {
                // 👇 AQUÍ ESTÁ LA MAGIA: Leemos el InnerException
                var errorReal = ex.InnerException?.Message ?? ex.Message;

                // Si el error es por DNI duplicado, damos un mensaje amigable
                if (errorReal.Contains("duplicate key") || errorReal.Contains("UNIQUE KEY"))
                {
                    return BadRequest("El número de documento ya está registrado en el sistema.");
                }

                return BadRequest($"Error al crear persona: {errorReal}");
            }
        }

        /// <summary>
        /// Crea un Alumno directamente (Hereda de Persona)
        /// </summary>
        [HttpPost("alumno")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearAlumno([FromBody] AlumnoCreateDTO dto)
        {
            try
            {
                var alumno = new Alumno
                {
                    PrimerNombre = dto.PrimerNombre,
                    PrimerApellido = dto.PrimerApellido,
                    NumeroDocumento = dto.NumeroDocumento,
                    TipoDocumentoId = dto.TipoDocumentoId,
                    UbigeoId = dto.UbigeoId,
                    EmailPersonal = dto.EmailPersonal,
                    CorreoInstitucional = dto.CorreoInstitucional,

                    FechaNacimiento = DateTime.Now.AddYears(-18),
                    Genero = "M",
                    FechaPrimerIngreso = DateTime.Now
                };

                await _context.Alumnos.AddAsync(alumno);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Alumno creado exitosamente", id = alumno.Id });
            }
            catch (Exception ex)
            {
                // 👇 AQUÍ ESTÁ LA MAGIA PARA EL ALUMNO
                var errorReal = ex.InnerException?.Message ?? ex.Message;

                if (errorReal.Contains("duplicate key") || errorReal.Contains("UNIQUE KEY"))
                {
                    return BadRequest("El número de documento ya está registrado en el sistema. No se puede duplicar.");
                }

                return BadRequest($"Error al crear alumno: {errorReal}");
            }
        }

        /// <summary>
        /// Crea un Docente directamente (Hereda de Persona)
        /// </summary>
        [HttpPost("docente")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearDocente([FromBody] DocenteCreateDTO dto)
        {
            try
            {
                var docente = new Docente
                {
                    PrimerNombre = dto.PrimerNombre,
                    PrimerApellido = dto.PrimerApellido,
                    NumeroDocumento = dto.NumeroDocumento,
                    TipoDocumentoId = dto.TipoDocumentoId,
                    UbigeoId = dto.UbigeoId,
                    EmailPersonal = dto.EmailPersonal,

                    CodigoDocente = dto.CodigoDocente,
                    Especialidad = dto.Especialidad,
                    GradoAcademico = dto.GradoAcademico,
                    CorreoInstitucional = dto.CorreoInstitucional,

                    FechaNacimiento = DateTime.Now.AddYears(-35),
                    Genero = "M"
                };

                await _context.Docentes.AddAsync(docente);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Docente creado exitosamente", id = docente.Id });
            }
            catch (Exception ex)
            {
                // 👇 AQUÍ ESTÁ LA MAGIA PARA EL DOCENTE
                var errorReal = ex.InnerException?.Message ?? ex.Message;

                if (errorReal.Contains("duplicate key") || errorReal.Contains("UNIQUE KEY"))
                {
                    return BadRequest("El número de documento ya está registrado en el sistema. No se puede duplicar.");
                }

                return BadRequest($"Error al crear docente: {errorReal}");
            }
        }
    }
}
