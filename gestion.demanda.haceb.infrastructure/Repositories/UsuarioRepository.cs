using AutoMapper;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Repositories
{
    /// <summary>
    /// Repositorio específico para Usuario. Hereda operaciones CRUD del genérico.
    /// Implementa métodos específicos con Include para relaciones.
    /// </summary>
    internal sealed class UsuarioRepository : EfGenericRepository<Usuario, UsuarioModel>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        // Sobrescribir GetByIdAsync para incluir Rol
        public override async Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var model = await Query
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.UsuarioId == id, cancellationToken);

            return model is null ? null : Mapper.Map<Usuario>(model);
        }

        public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default)
        {
            var model = await Query
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario.ToLowerInvariant(), cancellationToken);

            return model is null ? null : Mapper.Map<Usuario>(model);
        }

        public async Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken cancellationToken = default)
        {
            var model = await Query
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == correo, cancellationToken);

            return model is null ? null : Mapper.Map<Usuario>(model);
        }

        public async Task<IReadOnlyList<Usuario>> ListAsync(bool? soloActivos = null, CancellationToken cancellationToken = default)
        {
            IQueryable<UsuarioModel> query = Query.Include(u => u.Rol);

            if (soloActivos.HasValue)
                query = query.Where(u => u.Activo == soloActivos.Value);

            var models = await query.OrderBy(u => u.NombreCompleto).ToListAsync(cancellationToken);
            return Mapper.Map<IReadOnlyList<Usuario>>(models);
        }

        public override void Update(Usuario usuario)
        {
            var model = Context.Usuarios.FirstOrDefault(u => u.UsuarioId == usuario.UsuarioId);
            if (model is null)
                throw new InvalidOperationException($"Usuario con ID {usuario.UsuarioId} no encontrado para actualizar.");

            model.NombreUsuario = usuario.NombreUsuario;
            model.NombreCompleto = usuario.NombreCompleto;
            model.Correo = usuario.Correo;
            model.PasswordHash = usuario.PasswordHash;
            model.RolId = usuario.RolId;
            model.Activo = usuario.Activo;
        }

        public async Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, int? excluirUsuarioId = null, CancellationToken cancellationToken = default)
        {
            var query = Query.Where(u => u.NombreUsuario == nombreUsuario.ToLowerInvariant());

            if (excluirUsuarioId.HasValue)
                query = query.Where(u => u.UsuarioId != excluirUsuarioId.Value);

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<bool> ExisteCorreoAsync(string correo, int? excluirUsuarioId = null, CancellationToken cancellationToken = default)
        {
            var query = Query.Where(u => u.Correo == correo);

            if (excluirUsuarioId.HasValue)
                query = query.Where(u => u.UsuarioId != excluirUsuarioId.Value);

            return await query.AnyAsync(cancellationToken);
        }
    }
}
