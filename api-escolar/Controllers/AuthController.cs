using api_escolar.DTOs.Auth;
using api_escolar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api_escolar.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("registro")]
        public async Task<ActionResult<AuthRespuestaDto>> Registrar(
            [FromBody] RegistroDto dto)
        {
            var respuesta = await _authService.RegistrarAsync(dto);

            if (respuesta is null)
            {
                return Conflict(new
                {
                    mensaje = "El correo ya está registrado."
                });
            }

            return StatusCode(StatusCodes.Status201Created, respuesta);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<AuthRespuestaDto>> Login(
            [FromBody] LoginDto dto)
        {
            var respuesta = await _authService.LoginAsync(dto);

            if (respuesta is null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos."
                });
            }

            return Ok(respuesta);
        }

        [Authorize]
        [HttpGet("sesion")]
        public IActionResult ConsultarSesion()
        {
            return Ok(new
            {
                usuarioId = User.FindFirst("sub")?.Value
            });
        }
    }
}
