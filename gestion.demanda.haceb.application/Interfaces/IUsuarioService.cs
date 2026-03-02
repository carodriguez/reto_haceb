using gestion.demanda.haceb.application.DTOs.Usuario;
using gestion.demanda.haceb.domain.Common;

namespace gestion.demanda.haceb.application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de aplicación para Usuario.
    /// </summary>
    public interface IUsuarioService
    {
        Task<Result<IEnumerable<UsuarioResponse>>> GetUsuariosAsync(bool? soloActivos = null);
        Task<Result<UsuarioResponse>> GetUsuarioByIdAsync(int usuarioId);
        Task<Result> CrearUsuarioAsync(UsuarioRequestDto request);
        Task<Result> ActualizarUsuarioAsync(UsuarioRequestDto request);
        Task<Result> CambiarPasswordAsync(int usuarioId, string nuevaPassword);
        Task<Result> ActivarUsuarioAsync(int usuarioId);
        Task<Result> DesactivarUsuarioAsync(int usuarioId);
    }
}
