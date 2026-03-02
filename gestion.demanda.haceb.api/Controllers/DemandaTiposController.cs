using gestion.demanda.haceb.application.DTOs.DemandaTipo;
using gestion.demanda.haceb.application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para gestión de tipos de demanda.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class DemandaTiposController : ControllerBase
    {
        private readonly IDemandaTipoService _tipoService;

        public DemandaTiposController(IDemandaTipoService tipoService)
        {
            _tipoService = tipoService;
        }

        /// <summary>
        /// Obtiene todos los tipos de demanda.
        /// </summary>
        /// <param name="soloActivos">Filtrar solo activos (opcional)</param>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DemandaTipoResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTipos([FromQuery] bool? soloActivos = null)
        {
            var result = await _tipoService.GetTiposAsync(soloActivos);

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene un tipo de demanda por su ID.
        /// </summary>
        /// <param name="id">ID del tipo</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DemandaTipoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTipo(int id)
        {
            var result = await _tipoService.GetTipoByIdAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea un nuevo tipo de demanda.
        /// </summary>
        /// <param name="request">Datos del tipo</param>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CrearTipo([FromBody] DemandaTipoRequestDto request)
        {
            var result = await _tipoService.CrearTipoAsync(request);

            if (result.IsWarning || result.IsError)
                return BadRequest(new { message = result.Message });

            return CreatedAtAction(nameof(GetTipo), new { id = request.TipoId }, new { message = result.Message });
        }

        /// <summary>
        /// Actualiza un tipo de demanda existente.
        /// </summary>
        /// <param name="id">ID del tipo</param>
        /// <param name="request">Datos a actualizar</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarTipo(int id, [FromBody] DemandaTipoRequestDto request)
        {
            request.TipoId = id;
            var result = await _tipoService.ActualizarTipoAsync(request);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Activa un tipo de demanda.
        /// </summary>
        /// <param name="id">ID del tipo</param>
        [HttpPatch("{id:int}/activar")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActivarTipo(int id)
        {
            var result = await _tipoService.ActivarTipoAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Inactiva un tipo de demanda.
        /// </summary>
        /// <param name="id">ID del tipo</param>
        [HttpPatch("{id:int}/inactivar")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> InactivarTipo(int id)
        {
            var result = await _tipoService.InactivarTipoAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
