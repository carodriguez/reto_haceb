using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.application.Mappers;
using gestion.demanda.haceb.application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace gestion.demanda.haceb.application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper
            services.AddAutoMapper(typeof(AutoMapperProfilesApplication).Assembly);

            // Servicios de aplicación
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IDemandaService, DemandaService>();
            services.AddScoped<IDemandaTipoService, DemandaTipoService>();
            services.AddScoped<IDemandaEstadoService, DemandaEstadoService>();

            return services;
        }
    }
}
