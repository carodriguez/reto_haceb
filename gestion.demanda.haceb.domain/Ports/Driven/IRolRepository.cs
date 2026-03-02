using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz de repositorio para la entidad Rol.
    /// </summary>
    public interface IRolRepository
    {
        Task<Rol?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Rol?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Rol>> ListAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Rol rol, CancellationToken cancellationToken = default);
        void Update(Rol rol);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirRolId = null, CancellationToken cancellationToken = default);
    }
}
