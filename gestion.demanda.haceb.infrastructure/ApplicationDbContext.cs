using gestion.demanda.haceb.infrastructure.Data;
using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure
{
    internal sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets tipados
        public DbSet<UsuarioModel> Usuarios => Set<UsuarioModel>();
        public DbSet<RolModel> Roles => Set<RolModel>();
        public DbSet<DemandaModel> Demandas => Set<DemandaModel>();
        public DbSet<DemandaTipoModel> DemandaTipos => Set<DemandaTipoModel>();
        public DbSet<DemandaEstadoModel> DemandaEstados => Set<DemandaEstadoModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar datos semilla
            DatabaseSeeder.SeedData(modelBuilder);
        }
    }
}
