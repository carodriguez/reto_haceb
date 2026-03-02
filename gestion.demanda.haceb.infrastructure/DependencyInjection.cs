using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;
using gestion.demanda.haceb.infrastructure.Mappers;
using gestion.demanda.haceb.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace gestion.demanda.haceb.infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext con SQLite
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            // AutoMapper
            services.AddAutoMapper(typeof(DomainPersistenceProfile).Assembly);

            // Repositorios específicos (heredan del genérico, agregan lógica de negocio)
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRolRepository, RolRepository>();
            services.AddScoped<IDemandaRepository, DemandaRepository>();
            services.AddScoped<IDemandaTipoRepository, DemandaTipoRepository>();
            services.AddScoped<IDemandaEstadoRepository, DemandaEstadoRepository>();

            // UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
