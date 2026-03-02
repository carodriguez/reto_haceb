using gestion.demanda.haceb.webapp.Helper;

namespace gestion.demanda.haceb.webapp
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddHelperServices(this IServiceCollection services)
        {

            services.AddTransient<INotificacionServiceHelper, NotificacionServiceHelper>();
            services.AddScoped<IUsuarioServiceHelper, UsuarioServiceHelper>();

            return services;
        }
    }
}
