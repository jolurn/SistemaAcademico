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
    [Authorize(Roles = "Admin")] // Solo el admin puede crear catálogos
    public class CatalogosController : ControllerBase
    {
        private readonly AcademicoDbContext _context;
        public CatalogosController(AcademicoDbContext context) => _context = context;

        // --- TIPOS DE DOCUMENTO ---
        [HttpGet("tipos-documento")]
        [AllowAnonymous] // Cualquiera puede ver los tipos de documento
        public async Task<IActionResult> GetTiposDocumento()
        {
            return Ok(await _context.TiposDocumento.ToListAsync());
        }

        [HttpPost("tipos-documento")]
        public async Task<IActionResult> CrearTipoDocumento([FromBody] TipoDocumento tipo)
        {
            await _context.TiposDocumento.AddAsync(tipo);
            await _context.SaveChangesAsync();
            return Ok(tipo);
        }

        // --- UBIGEOS ---
        [HttpGet("ubigeos")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUbigeos()
        {
            return Ok(await _context.Ubigeos.ToListAsync());
        }

        [HttpPost("ubigeos")]
        public async Task<IActionResult> CrearUbigeo([FromBody] Ubigeo ubigeo)
        {
            await _context.Ubigeos.AddAsync(ubigeo);
            await _context.SaveChangesAsync();
            return Ok(ubigeo);
        }

        // --- SEDES ---
        [HttpGet("sedes")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSedes()
        {
            return Ok(await _context.Sedes.ToListAsync());
        }

        [HttpPost("sedes")]
        public async Task<IActionResult> CrearSede([FromBody] SedeCreateDTO dto)
        {
            var sede = new Sede
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Ciudad = dto.Ciudad,
                Direccion = dto.Direccion
            };
            await _context.Sedes.AddAsync(sede);
            await _context.SaveChangesAsync();
            return Ok(sede);
        }

        // --- AULAS ---
        [HttpGet("aulas")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAulas()
        {
            return Ok(await _context.Aulas.Include(a => a.Sede).ToListAsync());
        }

        [HttpPost("aulas")]
        public async Task<IActionResult> CrearAula([FromBody] AulaCreateDTO dto)
        {
            try
            {
                var aula = new Aula
                {
                    Codigo = dto.Codigo,
                    Capacidad = dto.Capacidad,
                    Ubicacion = dto.Ubicacion,
                    SedeId = dto.SedeId
                };
                await _context.Aulas.AddAsync(aula);
                await _context.SaveChangesAsync();
                return Ok(aula);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al crear Aula: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
