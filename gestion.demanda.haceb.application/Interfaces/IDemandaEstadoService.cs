using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.domain.Common;

namespace gestion.demanda.haceb.application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de aplicación para DemandaEstado.
    /// </summary>
    public interface IDemandaEstadoService
    {
        Task<Result<IEnumerable<DemandaEstadoResponse>>> GetEstadosAsync();
        Task<Result<DemandaEstadoResponse>> GetEstadoByIdAsync(int estadoId);
        Task<Result> CrearEstadoAsync(DemandaEstadoRequestDto request);
        Task<Result> ActualizarEstadoAsync(DemandaEstadoRequestDto request);
    }
}
