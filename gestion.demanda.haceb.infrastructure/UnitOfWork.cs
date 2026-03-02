using gestion.demanda.haceb.domain.Ports.Driving;
using Microsoft.EntityFrameworkCore.Storage;

namespace gestion.demanda.haceb.infrastructure
{
    /// <summary>
    /// Implementación del patrón Unit of Work que coordina las transacciones de EF Core
    /// usando <see cref="ApplicationDbContext"/> y proporciona un ciclo de vida explícito
    /// para operaciones transaccionales.
    /// </summary>
    internal sealed class UnitOfWork : IUnitOfWork
    {
        /// <summary>
        /// Instancia del DbContext de EF Core gestionada por esta unidad de trabajo.
        /// El contenedor de DI controla el ciclo de vida del DbContext y NO debe ser disposeado aquí.
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Transacción de base de datos activa, si existe.
        /// </summary>
        private IDbContextTransaction? _transaction;

        /// <summary>
        /// Indica si esta instancia ya fue liberada.
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// Crea una nueva instancia de <see cref="UnitOfWork"/>.
        /// </summary>
        /// <param name="context">El <see cref="ApplicationDbContext"/> usado para persistir los cambios.</param>
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Persiste todos los cambios pendientes en el contexto hacia la base de datos.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación opcional.</param>
        /// <returns>Número de entradas afectadas en la base de datos.</returns>
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);

        /// <summary>
        /// Inicia una nueva transacción de base de datos si no hay una ya en progreso.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación opcional.</param>
        /// <remarks>
        /// Si ya existe una transacción abierta, el método retorna inmediatamente.
        /// Use <see cref="CommitTransactionAsync"/> o <see cref="RollbackTransactionAsync"/>
        /// para finalizar la transacción.
        /// </remarks>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction is not null)
                return;

            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Realiza el commit de la transacción activa después de guardar los cambios pendientes.
        /// Si ocurre un error al guardar o al confirmar, se intenta hacer rollback.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación opcional.</param>
        /// <returns>Tarea que representa la operación asíncrona.</returns>
        /// <exception cref="Exception">Se propagan excepciones lanzadas por SaveChangesAsync o CommitAsync.</exception>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction is null)
                return;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                await _transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Realiza rollback de la transacción activa, si existe, y la dispone.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación opcional.</param>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction is null)
                return;

            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Libera los recursos usados por esta unidad de trabajo.
        /// Esta implementación dispone la transacción interna si está presente, pero NO dispone
        /// el <see cref="ApplicationDbContext"/> inyectado (el contenedor DI lo administra).
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Operación de disposición real.
        /// </summary>
        /// <param name="disposing">True cuando se llama desde <see cref="Dispose"/>, false si se llama desde el finalizador.</param>
        private void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // Solo hacer dispose de recursos que esta instancia creó (la transacción).
                // NO hacer dispose del DbContext - el contenedor DI lo maneja.
                _transaction?.Dispose();
            }

            _disposed = true;
        }
    }
}