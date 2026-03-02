using gestion.demanda.haceb.application.DTOs.Rol;
using gestion.demanda.haceb.domain.Common;

namespace gestion.demanda.haceb.application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de aplicación para Rol.
    /// </summary>
    public interface IRolService
    {
        Task<Result<IEnumerable<RolResponse>>> GetRolesAsync();
        Task<Result<RolResponse>> GetRolByIdAsync(int rolId);
        Task<Result> CrearRolAsync(RolRequestDto request);
        Task<Result> ActualizarRolAsync(RolRequestDto request);
    }
}
