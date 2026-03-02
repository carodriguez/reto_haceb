using gestion.demanda.haceb.infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace gestion.demanda.haceb.infrastructure
{
    public class DatabaseUtils
    {
        public static void RecreateAndSeedDatabase(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            Console.WriteLine("Eliminando la base de datos...");
            db.Database.EnsureDeleted();

            Console.WriteLine("Creando la base de datos...");
            db.Database.EnsureCreated();

            Console.WriteLine("Insertando datos semilla...");
            SeedAllData(db);

            Console.WriteLine("Base de datos recreada y datos semilla insertados.");
        }

        private static void SeedAllData(ApplicationDbContext db)
        {
            SeedRoles(db);
            SeedDemandaTipos(db);
            SeedDemandaEstados(db);
            SeedUsuarios(db);
        }

        private static void SeedRoles(ApplicationDbContext db)
        {
            if (db.Roles.Any()) return;

            var roles = new List<RolModel>
            {
                new() { RolId = 1, Nombre = "Administrador" },
                new() { RolId = 2, Nombre = "Coordinador TI" },
                new() { RolId = 3, Nombre = "Analista TI" },
                new() { RolId = 4, Nombre = "Solicitante Financiera" },
                new() { RolId = 5, Nombre = "Solicitante Negociación" },
                new() { RolId = 6, Nombre = "Solicitante Operaciones" },
                new() { RolId = 7, Nombre = "Solicitante I+D+I" },
                new() { RolId = 8, Nombre = "Solicitante Comercial" },
                new() { RolId = 9, Nombre = "Solicitante Mercadeo" },
                new() { RolId = 10, Nombre = "Solicitante Talento Humano" }
            };

            db.Roles.AddRange(roles);
            db.SaveChanges();
            Console.WriteLine("  - Roles insertados.");
        }

        private static void SeedDemandaTipos(ApplicationDbContext db)
        {
            if (db.DemandaTipos.Any()) return;

            var tipos = new List<DemandaTipoModel>
            {
                new() { TipoId = 1, Nombre = "Proyecto", Activo = true },
                new() { TipoId = 2, Nombre = "Requerimiento", Activo = true },
                new() { TipoId = 3, Nombre = "Soporte", Activo = true },
                new() { TipoId = 4, Nombre = "Incidente", Activo = true },
                new() { TipoId = 5, Nombre = "Tema Legal", Activo = true },
                new() { TipoId = 6, Nombre = "Vulnerabilidad", Activo = true },
                new() { TipoId = 7, Nombre = "Apoyo", Activo = true }
            };

            db.DemandaTipos.AddRange(tipos);
            db.SaveChanges();
            Console.WriteLine("  - Tipos de demanda insertados.");
        }

        private static void SeedDemandaEstados(ApplicationDbContext db)
        {
            if (db.DemandaEstados.Any()) return;

            var estados = new List<DemandaEstadoModel>
            {
                new() { EstadoId = 1, Nombre = "Registrada", EsFinal = false, Orden = 1 },
                new() { EstadoId = 2, Nombre = "En Análisis", EsFinal = false, Orden = 2 },
                new() { EstadoId = 3, Nombre = "En Diseño", EsFinal = false, Orden = 3 },
                new() { EstadoId = 4, Nombre = "En Desarrollo", EsFinal = false, Orden = 4 },
                new() { EstadoId = 5, Nombre = "En Pruebas", EsFinal = false, Orden = 5 },
                new() { EstadoId = 6, Nombre = "Implementada", EsFinal = false, Orden = 6 },
                new() { EstadoId = 7, Nombre = "Cerrada", EsFinal = true, Orden = 7 },
                new() { EstadoId = 8, Nombre = "Cancelada", EsFinal = true, Orden = 8 }
            };

            db.DemandaEstados.AddRange(estados);
            db.SaveChanges();
            Console.WriteLine("  - Estados de demanda insertados.");
        }

        private static void SeedUsuarios(ApplicationDbContext db)
        {
            if (db.Usuarios.Any()) return;

            // Generar hash en tiempo de ejecución
            var passwordHash = gestion.demanda.haceb.domain.Common.PasswordHasher.Hash("Admin123!");
            Console.WriteLine($"  - Hash generado para 'Admin123!': {passwordHash}");

            var usuarios = new List<UsuarioModel>
            {
                new() { UsuarioId = 1, NombreUsuario = "admin", NombreCompleto = "Administrador del Sistema", Correo = "admin@haceb.com", PasswordHash = passwordHash, RolId = 1, Activo = true },
                new() { UsuarioId = 2, NombreUsuario = "coordinador.ti", NombreCompleto = "Coordinador de Tecnología", Correo = "coordinador.ti@haceb.com", PasswordHash = passwordHash, RolId = 2, Activo = true },
                new() { UsuarioId = 3, NombreUsuario = "analista.ti", NombreCompleto = "Analista de Tecnología", Correo = "analista.ti@haceb.com", PasswordHash = passwordHash, RolId = 3, Activo = true },
                new() { UsuarioId = 4, NombreUsuario = "usuario.financiera", NombreCompleto = "Usuario Dirección Financiera", Correo = "financiera@haceb.com", PasswordHash = passwordHash, RolId = 4, Activo = true },
                new() { UsuarioId = 5, NombreUsuario = "usuario.comercial", NombreCompleto = "Usuario Dirección Comercial", Correo = "comercial@haceb.com", PasswordHash = passwordHash, RolId = 8, Activo = true },
                new() { UsuarioId = 6, NombreUsuario = "usuario.operaciones", NombreCompleto = "Usuario Dirección Operaciones", Correo = "operaciones@haceb.com", PasswordHash = passwordHash, RolId = 6, Activo = true }
            };

            db.Usuarios.AddRange(usuarios);
            db.SaveChanges();
            Console.WriteLine("  - Usuarios insertados.");
        }
    }
}
