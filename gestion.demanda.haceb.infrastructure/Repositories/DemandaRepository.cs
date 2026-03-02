using AutoMapper;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Enums;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para Demanda. Hereda operaciones CRUD del genérico.
    /// Implementa métodos específicos con Include para relaciones complejas.
    /// </summary>
    internal sealed class DemandaRepository : EfGenericRepository<Demanda, DemandaModel>, IDemandaRepository
    {
        public DemandaRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        /// <summary>
        /// Query base con todos los Include necesarios.
        /// </summary>
        private IQueryable<DemandaModel> QueryWithIncludes => Query
            .Include(d => d.Tipo)
            .Include(d => d.Estado)
            .Include(d => d.Solicitante)
            .Include(d => d.AsignadoA);

        /// <summary>
        /// Sobrescribe AddAsync para generar el código único antes de guardar.
        /// </summary>
        public override async Task AddAsync(Demanda demanda, CancellationToken cancellationToken = default)
        {
            // Generar código único antes de insertar
            var codigo = await GenerateCodigoAsync(cancellationToken);

            // Usar reflection para establecer el código (setter privado)
            typeof(Demanda).GetProperty(nameof(Demanda.Codigo))!
                .SetValue(demanda, codigo);

            await base.AddAsync(demanda, cancellationToken);
        }

        /// <summary>
        /// Genera un código único para la demanda en formato DEM-YYYY-NNNNNN.
        /// </summary>
        private async Task<string> GenerateCodigoAsync(CancellationToken cancellationToken = default)
        {
            var year = DateTime.Now.Year;
            var prefix = $"DEM-{year}-";

            // Buscar el último código del año actual
            var lastDemanda = await DbSet
                .Where(d => d.Codigo != null && d.Codigo.StartsWith(prefix))
                .OrderByDescending(d => d.Codigo)
                .FirstOrDefaultAsync(cancellationToken);

            int nextNumber = 1;

            if (lastDemanda != null && !string.IsNullOrEmpty(lastDemanda.Codigo))
            {
                // Extraer el número del código: DEM-2025-000001 -> 000001
                var numberPart = lastDemanda.Codigo.Replace(prefix, "");
                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"{prefix}{nextNumber:D6}";
        }

        // Sobrescribir GetByIdAsync para incluir relaciones

        public override async Task<Demanda?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var model = await QueryWithIncludes
                .FirstOrDefaultAsync(d => d.DemandaId == id, cancellationToken);

            return model is null ? null : Mapper.Map<Demanda>(model);
        }




        public async Task<Demanda?> GetByCodigoAsync(string codigo, CancellationToken cancellationToken = default)
        {
            var model = await QueryWithIncludes
                .FirstOrDefaultAsync(d => d.Codigo == codigo, cancellationToken);

            return model is null ? null : Mapper.Map<Demanda>(model);
        }

        public async Task<IReadOnlyList<Demanda>> ListAsync(
            int? solicitanteId = null,
            int? asignadoAId = null,
            int? tipoId = null,
            int? estadoId = null,
            EnumPrioridad? prioridad = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<DemandaModel> query = QueryWithIncludes;

            if (solicitanteId.HasValue)
                query = query.Where(d => d.SolicitanteId == solicitanteId.Value);

            if (asignadoAId.HasValue)
                query = query.Where(d => d.AsignadoAId == asignadoAId.Value);

            if (tipoId.HasValue)
                query = query.Where(d => d.TipoId == tipoId.Value);

            if (estadoId.HasValue)
                query = query.Where(d => d.EstadoId == estadoId.Value);

            if (prioridad.HasValue)
                query = query.Where(d => d.Prioridad == prioridad.Value);

            var models = await query.OrderByDescending(d => d.FechaCreacion).ToListAsync(cancellationToken);
            return Mapper.Map<IReadOnlyList<Demanda>>(models);
        }


       

        public override void Update(Demanda demanda)
        {
            var model = Context.Demandas.FirstOrDefault(d => d.DemandaId == demanda.DemandaId);
            if (model is null)
                throw new InvalidOperationException($"Demanda con ID {demanda.DemandaId} no encontrada para actualizar.");

            model.Codigo = demanda.Codigo;
            model.Titulo = demanda.Titulo;
            model.Descripcion = demanda.Descripcion;
            model.TipoId = demanda.TipoId;
            model.EstadoId = demanda.EstadoId;
            model.Prioridad = demanda.Prioridad;
            model.AsignadoAId = demanda.AsignadoAId;
            model.FechaActualizacion = demanda.FechaActualizacion;
            model.FechaCierre = demanda.FechaCierre;
        }
    }
}
