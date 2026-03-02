using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para autenticación y login.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Autentica un usuario y devuelve un token JWT.
        /// </summary>
        /// <param name="request">Credenciales del usuario</param>
        /// <returns>Token JWT y datos del usuario</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreUsuario) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "Usuario y contraseña son requeridos." });

            var result = await _authService.LoginAsync(request);

            if (result.IsWarning)
                return Unauthorized(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Endpoint para refrescar tokens usando refresh token.
        /// Ruta: /Auth/Refresh
        /// </summary>
        [HttpPost("/Auth/Refresh")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] DTOs.RefreshRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { message = "Refresh token es requerido." });

            var result = await _authService.RefreshAsync(request.RefreshToken);

            if (result.IsWarning)
                return Unauthorized(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }
    }
}
