using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using gestion.demanda.haceb.domain.Ports.Driven;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio genérico que maneja la conversión entre entidades de dominio y modelos de persistencia.
    /// </summary>
    /// <typeparam name="TDomain">Tipo de la entidad de dominio.</typeparam>
    /// <typeparam name="TModel">Tipo del modelo de persistencia (EF Core).</typeparam>
    /// <typeparam name="TId">Tipo del identificador.</typeparam>
    internal class EfGenericRepository<TDomain, TModel, TId> : IGenericRepository<TDomain, TId>
        where TDomain : class
        where TModel : class
    {
        protected readonly ApplicationDbContext Context;
        protected readonly IMapper Mapper;
        protected readonly DbSet<TModel> DbSet;

        public EfGenericRepository(ApplicationDbContext context, IMapper mapper)
        {
            Context = context;
            Mapper = mapper;
            DbSet = context.Set<TModel>();
        }

        /// <summary>
        /// Obtiene el nombre de la propiedad que representa el ID en el modelo.
        /// Por defecto busca "Id" o "{NombreClase}Id".
        /// </summary>
        protected virtual string GetIdPropertyName()
        {
            var modelType = typeof(TModel);

            // Buscar propiedad "Id"
            if (modelType.GetProperty("Id") is not null)
                return "Id";

            // Buscar propiedad "{NombreClase}Id" (ej: UsuarioId, RolId)
            var conventionName = $"{modelType.Name.Replace("Model", "")}Id";
            if (modelType.GetProperty(conventionName) is not null)
                return conventionName;

            throw new InvalidOperationException($"No se encontró propiedad de ID para {modelType.Name}");
        }

        public virtual async Task<TDomain?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
        {
            var idPropertyName = GetIdPropertyName();
            var parameter = Expression.Parameter(typeof(TModel), "x");
            var property = Expression.Property(parameter, idPropertyName);
            var constant = Expression.Constant(id);
            var equality = Expression.Equal(property, constant);
            var lambda = Expression.Lambda<Func<TModel, bool>>(equality, parameter);

            var model = await DbSet.AsNoTracking().FirstOrDefaultAsync(lambda, cancellationToken);
            return model is null ? null : Mapper.Map<TDomain>(model);
        }

        public virtual async Task<TDomain?> GetAsync(
            Expression<Func<TDomain, bool>> predicate,
            Func<IQueryable<TDomain>, IQueryable<TDomain>>? queryShaper = null,
            CancellationToken cancellationToken = default)
        {
            var query = DbSet.AsNoTracking().ProjectTo<TDomain>(Mapper.ConfigurationProvider);

            if (queryShaper is not null)
                query = queryShaper(query);

            return await query.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public virtual async Task<IReadOnlyList<TDomain>> ListAsync(
            Expression<Func<TDomain, bool>>? predicate = null,
            Func<IQueryable<TDomain>, IQueryable<TDomain>>? queryShaper = null,
            CancellationToken cancellationToken = default)
        {
            var query = DbSet.AsNoTracking().ProjectTo<TDomain>(Mapper.ConfigurationProvider);

            if (queryShaper is not null)
                query = queryShaper(query);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(cancellationToken);
        }

        public virtual async Task AddAsync(TDomain entity, CancellationToken cancellationToken = default)
        {
            var model = Mapper.Map<TModel>(entity);
            await DbSet.AddAsync(model, cancellationToken);
        }

        public virtual void Update(TDomain entity)
        {
            var model = Mapper.Map<TModel>(entity);
            DbSet.Update(model);
        }

        public virtual void Remove(TDomain entity)
        {
            var model = Mapper.Map<TModel>(entity);
            DbSet.Remove(model);
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<TDomain, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking()
                .ProjectTo<TDomain>(Mapper.ConfigurationProvider)
                .AnyAsync(predicate, cancellationToken);
        }

        /// <summary>
        /// Obtiene el DbSet para consultas personalizadas en clases derivadas.
        /// </summary>
        protected IQueryable<TModel> Query => DbSet.AsNoTracking();

        /// <summary>
        /// Obtiene el DbSet con tracking para operaciones de actualización en clases derivadas.
        /// </summary>
        protected IQueryable<TModel> QueryWithTracking => DbSet.AsQueryable();
    }

    /// <summary>
    /// Repositorio genérico con identificador int por defecto.
    /// </summary>
    internal class EfGenericRepository<TDomain, TModel> : EfGenericRepository<TDomain, TModel, int>
        where TDomain : class
        where TModel : class
    {
        public EfGenericRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }
    }
}
