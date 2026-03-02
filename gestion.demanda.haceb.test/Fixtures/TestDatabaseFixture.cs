using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace gestion.demanda.haceb.test.Fixtures
{
    /// <summary>
    /// Fixture base para tests de integración con base de datos en memoria.
    /// Proporciona un contexto de base de datos aislado para cada test.
    /// </summary>
    /// <remarks>
    /// Para habilitar tests de integración completos:
    /// 1. Agregar en Infrastructure.csproj:
    /// <code>
    /// &lt;ItemGroup&gt;
    ///   &lt;InternalsVisibleTo Include="gestion.demanda.haceb.test" /&gt;
    /// &lt;/ItemGroup&gt;
    /// </code>
    /// 2. O usar WebApplicationFactory para tests de API.
    /// </remarks>
    public class TestDatabaseFixture : IDisposable
    {
        private bool _disposed;

        /// <summary>
        /// Identificador único de la base de datos para este fixture.
        /// </summary>
        public string DatabaseName { get; } = $"TestDb_{Guid.NewGuid()}";

        /// <summary>
        /// Service Provider para resolver dependencias en tests.
        /// </summary>
        public IServiceProvider ServiceProvider { get; }

        public TestDatabaseFixture()
        {
            var services = new ServiceCollection();

            // Configurar servicios para tests aquí
            // services.AddDbContext<ApplicationDbContext>(options =>
            //     options.UseInMemoryDatabase(DatabaseName));

            ServiceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// Crea un scope nuevo para cada test.
        /// </summary>
        public IServiceScope CreateScope() => ServiceProvider.CreateScope();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                if (ServiceProvider is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            _disposed = true;
        }
    }

    /// <summary>
    /// Collection definition para compartir fixtures entre tests.
    /// </summary>
    [CollectionDefinition("Database")]
    public class DatabaseCollection : ICollectionFixture<TestDatabaseFixture>
    {
    }
}
