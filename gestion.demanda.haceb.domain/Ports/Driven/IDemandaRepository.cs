using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz de repositorio para la entidad Demanda.
    /// </summary>
    public interface IDemandaRepository
    {
        Task<Demanda?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Demanda?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Demanda>> ListAsync(
            int? solicitanteId = null,
            int? asignadoAId = null,
            int? tipoId = null,
            int? estadoId = null,
            EnumPrioridad? prioridad = null,
            CancellationToken cancellationToken = default);
        Task AddAsync(Demanda demanda, CancellationToken cancellationToken = default);
        void Update(Demanda demanda);
    }
}
