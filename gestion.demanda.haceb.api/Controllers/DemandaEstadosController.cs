using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para gestión de estados de demanda.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class DemandaEstadosController : ControllerBase
    {
        private readonly IDemandaEstadoService _estadoService;

        public DemandaEstadosController(IDemandaEstadoService estadoService)
        {
            _estadoService = estadoService;
        }

        /// <summary>
        /// Obtiene todos los estados de demanda.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DemandaEstadoResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEstados()
        {
            var result = await _estadoService.GetEstadosAsync();

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene un estado de demanda por su ID.
        /// </summary>
        /// <param name="id">ID del estado</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DemandaEstadoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEstado(int id)
        {
            var result = await _estadoService.GetEstadoByIdAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea un nuevo estado de demanda.
        /// </summary>
        /// <param name="request">Datos del estado</param>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CrearEstado([FromBody] DemandaEstadoRequestDto request)
        {
            var result = await _estadoService.CrearEstadoAsync(request);

            if (result.IsWarning || result.IsError)
                return BadRequest(new { message = result.Message });

            return CreatedAtAction(nameof(GetEstado), new { id = request.EstadoId }, new { message = result.Message });
        }

        /// <summary>
        /// Actualiza un estado de demanda existente.
        /// </summary>
        /// <param name="id">ID del estado</param>
        /// <param name="request">Datos a actualizar</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] DemandaEstadoRequestDto request)
        {
            request.EstadoId = id;
            var result = await _estadoService.ActualizarEstadoAsync(request);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
