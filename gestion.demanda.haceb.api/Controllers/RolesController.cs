using gestion.demanda.haceb.application.DTOs.Rol;
using gestion.demanda.haceb.application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para gestión de roles.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class RolesController : ControllerBase
    {
        private readonly IRolService _rolService;

        public RolesController(IRolService rolService)
        {
            _rolService = rolService;
        }

        /// <summary>
        /// Obtiene todos los roles.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RolResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _rolService.GetRolesAsync();

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene un rol por su ID.
        /// </summary>
        /// <param name="id">ID del rol</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RolResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRol(int id)
        {
            var result = await _rolService.GetRolByIdAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea un nuevo rol.
        /// </summary>
        /// <param name="request">Datos del rol</param>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CrearRol([FromBody] RolRequestDto request)
        {
            var result = await _rolService.CrearRolAsync(request);

            if (result.IsWarning || result.IsError)
                return BadRequest(new { message = result.Message });

            return CreatedAtAction(nameof(GetRol), new { id = request.RolId }, new { message = result.Message });
        }

        /// <summary>
        /// Actualiza un rol existente.
        /// </summary>
        /// <param name="id">ID del rol</param>
        /// <param name="request">Datos a actualizar</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarRol(int id, [FromBody] RolRequestDto request)
        {
            request.RolId = id;
            var result = await _rolService.ActualizarRolAsync(request);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
