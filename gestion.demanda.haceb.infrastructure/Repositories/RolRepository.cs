using AutoMapper;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para Rol. Hereda operaciones CRUD del genérico.
    /// Solo implementa métodos específicos de negocio.
    /// </summary>
    internal sealed class RolRepository : EfGenericRepository<Rol, RolModel>, IRolRepository
    {
        public RolRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        // GetByIdAsync, AddAsync heredados del genérico

        public async Task<Rol?> GetByNombreAsync(string nombre, CancellationToken cancellationToken = default)
        {
            var model = await Context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Nombre == nombre, cancellationToken);

            return model is null ? null : Mapper.Map<Rol>(model);
        }

        public  async Task<IReadOnlyList<Rol>> ListAsync(CancellationToken cancellationToken = default)
        {
            var models = await Context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Nombre)
                .ToListAsync(cancellationToken);

            return Mapper.Map<IReadOnlyList<Rol>>(models);
        }

        public override void Update(Rol rol)
        {
            var model = Context.Roles.FirstOrDefault(r => r.RolId == rol.RolId);
            if (model is null)
                throw new InvalidOperationException($"Rol con ID {rol.RolId} no encontrado para actualizar.");

            model.Nombre = rol.Nombre;
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirRolId = null, CancellationToken cancellationToken = default)
        {
            var query = Query.Where(r => r.Nombre == nombre);

            if (excluirRolId.HasValue)
                query = query.Where(r => r.RolId != excluirRolId.Value);

            return await query.AnyAsync(cancellationToken);
        }
    }
}
