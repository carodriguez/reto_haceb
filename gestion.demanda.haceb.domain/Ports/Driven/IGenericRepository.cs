using System.Linq.Expressions;

namespace gestion.demanda.haceb.domain.Ports.Driven
{
    /// <summary>
    /// Interfaz genérica de repositorio para operaciones CRUD sobre entidades de dominio.
    /// </summary>
    /// <typeparam name="TDomain">Tipo de la entidad de dominio.</typeparam>
    /// <typeparam name="TId">Tipo del identificador de la entidad.</typeparam>
    public interface IGenericRepository<TDomain, TId>
        where TDomain : class
    {
        /// <summary>
        /// Obtiene una entidad por su identificador.
        /// </summary>
        Task<TDomain?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Obtiene una entidad que cumpla con el predicado especificado.
        /// </summary>
        Task<TDomain?> GetAsync(
            Expression<Func<TDomain, bool>> predicate,
            Func<IQueryable<TDomain>, IQueryable<TDomain>>? queryShaper = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Obtiene una lista de entidades que cumplan con el predicado especificado.
        /// </summary>
        Task<IReadOnlyList<TDomain>> ListAsync(
            Expression<Func<TDomain, bool>>? predicate = null,
            Func<IQueryable<TDomain>, IQueryable<TDomain>>? queryShaper = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Agrega una nueva entidad al repositorio.
        /// </summary>
        Task AddAsync(TDomain entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Actualiza una entidad existente.
        /// </summary>
        void Update(TDomain entity);

        /// <summary>
        /// Elimina una entidad del repositorio.
        /// </summary>
        void Remove(TDomain entity);

        /// <summary>
        /// Verifica si existe alguna entidad que cumpla con el predicado.
        /// </summary>
        Task<bool> ExistsAsync(Expression<Func<TDomain, bool>> predicate, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Interfaz genérica de repositorio con identificador int por defecto.
    /// </summary>
    public interface IGenericRepository<TDomain> : IGenericRepository<TDomain, int>
        where TDomain : class
    {
    }
}
