using AutoMapper;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para DemandaEstado. Hereda operaciones CRUD del genérico.
    /// </summary>
    internal sealed class DemandaEstadoRepository : EfGenericRepository<DemandaEstado, DemandaEstadoModel>, IDemandaEstadoRepository
    {
        public DemandaEstadoRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        // Sobrescribir GetIdPropertyName porque el ID es EstadoId, no DemandaEstadoId
        protected override string GetIdPropertyName() => "EstadoId";

        // GetByIdAsync, AddAsync heredados del genérico

        public async Task<DemandaEstado?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            return await GetAsync(e => e.Nombre == nombre, cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<DemandaEstado>> ListAsync(CancellationToken cancellationToken = default)
        {
            var models = await Context.DemandaEstados
                .AsNoTracking()
                .OrderBy(e => e.Orden)
                .ToListAsync(cancellationToken);

            return Mapper.Map<IReadOnlyList<DemandaEstado>>(models);
        }


        public override void Update(DemandaEstado estado)
        {
            var model = Context.DemandaEstados.FirstOrDefault(e => e.EstadoId == estado.EstadoId);
            if (model is null)
                throw new InvalidOperationException($"DemandaEstado con ID {estado.EstadoId} no encontrado para actualizar.");

            model.Nombre = estado.Nombre;
            model.EsFinal = estado.EsFinal;
            model.Orden = estado.Orden;
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirEstadoId = null, CancellationToken cancellationToken = default)
        {
            var query = Query.Where(e => e.Nombre == nombre);

            if (excluirEstadoId.HasValue)
                query = query.Where(e => e.EstadoId != excluirEstadoId.Value);

            return await query.AnyAsync(cancellationToken);
        }
    }
}
