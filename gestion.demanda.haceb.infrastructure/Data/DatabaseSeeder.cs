using Microsoft.EntityFrameworkCore;

namespace gestion.demanda.haceb.infrastructure.Data
{
    /// <summary>
    /// Clase encargada de configurar el modelo de Entity Framework.
    /// NOTA: Los datos semilla se insertan manualmente en DatabaseUtils.RecreateAndSeedDatabase()
    /// para permitir la generación dinámica del hash de contraseñas.
    /// </summary>
    public static class DatabaseSeeder
    {
        /// <summary>
        /// Configura el modelo de Entity Framework.
        /// Los datos semilla se insertan en DatabaseUtils para generar el hash en tiempo de ejecución.
        /// </summary>
        public static void SeedData(ModelBuilder modelBuilder)
        {
            // Los datos semilla se insertan manualmente en DatabaseUtils.SeedAllData()
            // porque HasData() requiere valores constantes y el hash de contraseña
            // debe generarse dinámicamente en tiempo de ejecución.
        }
    }
}
