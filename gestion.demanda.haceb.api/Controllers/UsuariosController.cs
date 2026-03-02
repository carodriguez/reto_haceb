using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.application.DTOs.Usuario;
using gestion.demanda.haceb.application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para gestión de usuarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Obtiene todos los usuarios.
        /// </summary>
        /// <param name="soloActivos">Filtrar solo activos (opcional)</param>
        [HttpGet]
        [Authorize(Roles = "Administrador,GestorTI")]
        [ProducesResponseType(typeof(IEnumerable<UsuarioResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsuarios([FromQuery] bool? soloActivos = null)
        {
            var result = await _usuarioService.GetUsuariosAsync(soloActivos);

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene un usuario por su ID.
        /// </summary>
        /// <param name="id">ID del usuario</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUsuario(int id)
        {
            var result = await _usuarioService.GetUsuarioByIdAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea un nuevo usuario.
        /// </summary>
        /// <param name="request">Datos del usuario</param>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CrearUsuario([FromBody] UsuarioRequestDto request)
        {
            var result = await _usuarioService.CrearUsuarioAsync(request);

            if (result.IsWarning)
                return BadRequest(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return CreatedAtAction(nameof(GetUsuario), new { id = request.UsuarioId }, new { message = result.Message });
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="request">Datos a actualizar</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UsuarioRequestDto request)
        {
            request.UsuarioId = id;
            var result = await _usuarioService.ActualizarUsuarioAsync(request);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Cambia la contraseña de un usuario.
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="request">Nueva contraseña</param>
        [HttpPatch("{id:int}/password")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarPassword(int id, [FromBody] CambiarPasswordDto request)
        {
            var result = await _usuarioService.CambiarPasswordAsync(id, request.NuevaPassword);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Activa un usuario.
        /// </summary>
        /// <param name="id">ID del usuario</param>
        [HttpPatch("{id:int}/activar")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActivarUsuario(int id)
        {
            var result = await _usuarioService.ActivarUsuarioAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Desactiva un usuario.
        /// </summary>
        /// <param name="id">ID del usuario</param>
        [HttpPatch("{id:int}/desactivar")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DesactivarUsuario(int id)
        {
            var result = await _usuarioService.DesactivarUsuarioAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
