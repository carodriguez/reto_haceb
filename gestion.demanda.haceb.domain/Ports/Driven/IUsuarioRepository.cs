using gestion.demanda.haceb.domain.Entities;
using System.Linq.Expressions;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz de repositorio para la entidad Usuario.
    /// </summary>
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default);
        Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Usuario>> ListAsync(bool? soloActivos = null, CancellationToken cancellationToken = default);
        Task AddAsync(Usuario usuario, CancellationToken cancellationToken = default);
        void Update(Usuario usuario);
        Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, int? excluirUsuarioId = null, CancellationToken cancellationToken = default);
        Task<bool> ExisteCorreoAsync(string correo, int? excluirUsuarioId = null, CancellationToken cancellationToken = default);
    }
}
