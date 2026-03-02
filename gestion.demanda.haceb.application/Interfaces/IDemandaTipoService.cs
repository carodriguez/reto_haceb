using gestion.demanda.haceb.application.DTOs.DemandaTipo;
using gestion.demanda.haceb.domain.Common;

namespace gestion.demanda.haceb.application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de aplicación para DemandaTipo.
    /// </summary>
    public interface IDemandaTipoService
    {
        Task<Result<IEnumerable<DemandaTipoResponse>>> GetTiposAsync(bool? soloActivos = null);
        Task<Result<DemandaTipoResponse>> GetTipoByIdAsync(int tipoId);
        Task<Result> CrearTipoAsync(DemandaTipoRequestDto request);
        Task<Result> ActualizarTipoAsync(DemandaTipoRequestDto request);
        Task<Result> ActivarTipoAsync(int tipoId);
        Task<Result> InactivarTipoAsync(int tipoId);
    }
}
