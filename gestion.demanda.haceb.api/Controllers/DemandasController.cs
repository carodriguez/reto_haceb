using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.api.Controllers
{
    /// <summary>
    /// Controller para gestión de demandas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class DemandasController : ControllerBase
    {
        private readonly IDemandaService _demandaService;

        public DemandasController(IDemandaService demandaService)
        {
            _demandaService = demandaService;
        }

        /// <summary>
        /// Obtiene todas las demandas con filtros opcionales.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DemandaResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDemandas(
            [FromQuery] int? solicitanteId = null,
            [FromQuery] int? asignadoAId = null,
            [FromQuery] int? tipoId = null,
            [FromQuery] int? estadoId = null,
            [FromQuery] EnumPrioridad? prioridad = null)
        {
            var result = await _demandaService.GetDemandasAsync(
                solicitanteId, asignadoAId, tipoId, estadoId, prioridad);

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene una demanda por su ID.
        /// </summary>
        /// <param name="id">ID de la demanda</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DemandaResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDemanda(int id)
        {
            var result = await _demandaService.GetDemandaByIdAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Obtiene una demanda por su código.
        /// </summary>
        /// <param name="codigo">Código de la demanda (ej: DEM-2024-000001)</param>
        [HttpGet("codigo/{codigo}")]
        [ProducesResponseType(typeof(DemandaResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDemandaPorCodigo(string codigo)
        {
            var result = await _demandaService.GetDemandaByCodigoAsync(codigo);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(result.Value);
        }

        /// <summary>
        /// Crea una nueva demanda.
        /// </summary>
        /// <param name="request">Datos de la demanda</param>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CrearDemanda([FromBody] DemandaRequestDto request)
        {
            var result = await _demandaService.CrearDemandaAsync(request);

            if (result.IsWarning || result.IsError)
                return BadRequest(new { message = result.Message });

            return CreatedAtAction(nameof(GetDemanda), new { id = request.DemandaId }, new { message = result.Message });
        }

        /// <summary>
        /// Actualiza una demanda existente.
        /// </summary>
        /// <param name="id">ID de la demanda</param>
        /// <param name="request">Datos a actualizar</param>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador,GestorTI")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarDemanda(int id, [FromBody] DemandaRequestDto request)
        {
            request.DemandaId = id;
            
            var result = await _demandaService.ActualizarDemandaAsync(request);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Asigna una demanda a un usuario.
        /// </summary>
        /// <param name="id">ID de la demanda</param>
        /// <param name="request">ID del usuario asignado</param>
        [HttpPatch("{id:int}/asignar")]
        [Authorize(Roles = "Administrador,GestorTI")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AsignarDemanda(int id, [FromBody] AsignarDemandaDto request)
        {
            var result = await _demandaService.AsignarDemandaAsync(id, request.AsignadoAId);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }

        /// <summary>
        /// Cierra una demanda.
        /// </summary>
        /// <param name="id">ID de la demanda</param>
        [HttpPatch("{id:int}/cerrar")]
        [Authorize(Roles = "Administrador,GestorTI")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CerrarDemanda(int id)
        {
            var result = await _demandaService.CerrarDemandaAsync(id);

            if (result.IsWarning)
                return NotFound(new { message = result.Message });

            if (result.IsError)
                return BadRequest(new { message = result.Message });

            return Ok(new { message = result.Message });
        }
    }
}
