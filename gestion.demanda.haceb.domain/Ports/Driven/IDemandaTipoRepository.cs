using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz de repositorio para la entidad DemandaTipo.
    /// </summary>
    public interface IDemandaTipoRepository
    {
        Task<DemandaTipo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<DemandaTipo?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DemandaTipo>> ListAsync(bool? soloActivos = null, CancellationToken cancellationToken = default);
        Task AddAsync(DemandaTipo tipo, CancellationToken cancellationToken = default);
        void Update(DemandaTipo tipo);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirTipoId = null, CancellationToken cancellationToken = default);
    }
}
