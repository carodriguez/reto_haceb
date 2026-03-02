using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz de repositorio para la entidad DemandaEstado.
    /// </summary>
    public interface IDemandaEstadoRepository
    {
        Task<DemandaEstado?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<DemandaEstado?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DemandaEstado>> ListAsync(CancellationToken cancellationToken = default);
        Task AddAsync(DemandaEstado estado, CancellationToken cancellationToken = default);
        void Update(DemandaEstado estado);
        Task<bool> ExisteNombreAsync(string nombre, int? excluirEstadoId = null, CancellationToken cancellationToken = default);
    }
}
