using AutoMapper;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para DemandaTipo. Hereda operaciones CRUD del genérico.
    /// </summary>
    internal sealed class DemandaTipoRepository : EfGenericRepository<DemandaTipo, DemandaTipoModel>, IDemandaTipoRepository
    {
        public DemandaTipoRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        // Sobrescribir GetIdPropertyName porque el ID es TipoId, no DemandaTipoId
        protected override string GetIdPropertyName() => "TipoId";

        // GetByIdAsync, AddAsync heredados del genérico

        public async Task<DemandaTipo?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            return await GetAsync(t => t.Nombre == nombre, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<DemandaTipo>> ListAsync(bool? soloActivos = null, CancellationToken cancellationToken = default)
        {
            // Construir la consulta sobre el modelo (TModel) y aplicar ordering en la base de datos.
            IQueryable<DemandaTipoModel> query = Query;

            if (soloActivos.HasValue)
                query = query.Where(m => m.Activo == soloActivos.Value);

            var models = await query
                .OrderBy(m => m.Nombre)
                .ToListAsync(cancellationToken);

            // Mapear los modelos a las entidades de dominio en memoria.
            return Mapper.Map<IReadOnlyList<DemandaTipo>>(models);
        }

        public override void Update(DemandaTipo tipo)
        {
            var model = Context.DemandaTipos.FirstOrDefault(t => t.TipoId == tipo.TipoId);
            if (model is null)
                throw new InvalidOperationException($"DemandaTipo con ID {tipo.TipoId} no encontrado para actualizar.");

            model.Nombre = tipo.Nombre;
            model.Activo = tipo.Activo;
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirTipoId = null, CancellationToken cancellationToken = default)
        {
            var query = Query.Where(t => t.Nombre == nombre);

            if (excluirTipoId.HasValue)
                query = query.Where(t => t.TipoId != excluirTipoId.Value);

            return await query.AnyAsync(cancellationToken);
        }
    }
}
