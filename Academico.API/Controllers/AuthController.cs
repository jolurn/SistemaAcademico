using Academico.API.DTOs;
using Academico.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academico.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService) => _authService = authService;

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegisterDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _authService.RegistrarAsync(dto.Username, dto.Password, dto.RolId, dto.PersonaId);
            if (user == null) return BadRequest("El usuario ya existe.");
            return Ok(new { mensaje = "Usuario creado", id = user.Id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var token = await _authService.LoginAsync(dto.Username, dto.Password);
            if (token == null) return Unauthorized("Credenciales inválidas.");
            return Ok(new { token });
        }
    }
}
