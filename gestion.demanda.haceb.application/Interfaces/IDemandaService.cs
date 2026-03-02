using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de aplicación para Demanda.
    /// </summary>
    public interface IDemandaService
    {
        Task<Result<IEnumerable<DemandaResponse>>> GetDemandasAsync(
            int? solicitanteId = null,
            int? asignadoAId = null,
            int? tipoId = null,
            int? estadoId = null,
            EnumPrioridad? prioridad = null);
        Task<Result<DemandaResponse>> GetDemandaByIdAsync(int demandaId);
        Task<Result<DemandaResponse>> GetDemandaByCodigoAsync(string codigo);
        Task<Result> CrearDemandaAsync(DemandaRequestDto request);
        Task<Result> ActualizarDemandaAsync(DemandaRequestDto request);
        Task<Result> AsignarDemandaAsync(int demandaId, int asignadoAId);
        Task<Result> CerrarDemandaAsync(int demandaId);
    }
}
