# Proyecto de Tests - Gestion Demanda Haceb

## 📁 Estructura

```
gestion.demanda.haceb.test/
├── Unit/
│   ├── Domain/           # Tests de entidades (sin mocks)
│   │   ├── UsuarioTests.cs
│   │   ├── DemandaEstadoTests.cs
│   │   └── RolTests.cs
│   └── Application/      # Tests de servicios (con mocks)
│       └── DemandaEstadoServiceTests.cs
├── Integration/          # Tests con BD real (futuro)
│   └── Repositories/
├── Fixtures/             # Configuraciones compartidas
└── GlobalUsings.cs       # Usings globales
```

## 🎯 Estrategia de Testing

### Unit Tests - Domain (Sin Mocks)
```csharp
// Testear lógica pura de entidades
var usuario = Usuario.Crear("jperez", "Juan", null, "pass", 1);
usuario.NombreUsuario.Should().Be("jperez");
```

### Unit Tests - Application (Con Mocks de Driven Ports)
```csharp
// Mockear interfaces Driven
var repoMock = new Mock<IDemandaEstadoRepository>();
var uowMock = new Mock<IUnitOfWork>();

// Testear el servicio
var sut = new DemandaEstadoService(repoMock.Object, uowMock.Object, mapperMock.Object);
var result = await sut.GetEstadoByIdAsync(1);
```

### Integration Tests (Con BD Real)
```csharp
// Usar ApplicationDbContext real con BD en memoria
var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase("TestDb")
    .Options;
```

## 📦 Paquetes Utilizados

| Paquete | Propósito |
|---------|-----------|
| xUnit | Framework de testing |
| FluentAssertions | Assertions legibles |
| Moq | Mocking de interfaces |
| coverlet.collector | Cobertura de código |

## 🏃 Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Con cobertura
dotnet test --collect:"XPlat Code Coverage"

# Solo unit tests
dotnet test --filter "FullyQualifiedName~Unit"

# Solo un test específico
dotnet test --filter "FullyQualifiedName~DemandaEstadoServiceTests.CrearEstadoAsync_ConDatosValidos"
```

## ✅ Convenciones de Nombres

```
{MetodoBajoPrueba}_{Escenario}_{ResultadoEsperado}
```

Ejemplos:
- `Crear_ConDatosValidos_DebeCrearUsuarioCorrectamente`
- `GetEstadoByIdAsync_CuandoNoExiste_DebeRetornarWarning`
- `ActualizarEstadoAsync_ConNombreDuplicado_DebeRetornarWarning`

## 🔧 Qué Mockear vs Qué Testear

| Capa | ¿Qué hacer? | Interfaces |
|------|-------------|------------|
| **Domain** | TESTEAR directamente | Entidades, ValueObjects |
| **Application** | TESTEAR servicios | `IUsuarioService`, `IDemandaEstadoService` |
| **Driven Ports** | MOCKEAR | `IUsuarioRepository`, `IUnitOfWork` |
