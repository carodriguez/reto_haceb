using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.test.Unit.Domain
{
    /// <summary>
    /// Tests unitarios para la entidad Demanda.
    /// Cubre factory methods, validaciones y métodos de dominio.
    /// </summary>
    public class DemandaTests
    {
        #region Crear Tests

        [Fact]
        public void Crear_ConDatosValidos_DebeCrearDemanda()
        {
            // Arrange
            var titulo = "Nueva Demanda de Prueba";
            var descripcion = "Descripción de la demanda";
            var tipoId = 1;
            var estadoId = 1;
            var prioridad = EnumPrioridad.Media;
            var solicitanteId = 1;

            // Act
            var demanda = Demanda.Crear(titulo, descripcion, tipoId, estadoId, prioridad, solicitanteId);

            // Assert
            demanda.Should().NotBeNull();
            demanda.Titulo.Should().Be(titulo);
            demanda.Descripcion.Should().Be(descripcion);
            demanda.TipoId.Should().Be(tipoId);
            demanda.EstadoId.Should().Be(estadoId);
            demanda.Prioridad.Should().Be(prioridad);
            demanda.SolicitanteId.Should().Be(solicitanteId);
            demanda.AsignadoAId.Should().BeNull();
            demanda.FechaCierre.Should().BeNull();
        }

        [Fact]
        public void Crear_ConAsignadoA_DebeAsignarCorrectamente()
        {
            // Arrange
            var asignadoAId = 5;

            // Act
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Alta, 1, asignadoAId);

            // Assert
            demanda.AsignadoAId.Should().Be(asignadoAId);
        }

        [Fact]
        public void Crear_ConTituloVacio_DebeLanzarExcepcion()
        {
            // Arrange & Act
            var action = () => Demanda.Crear("", "Descripción", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            action.Should().Throw<ArgumentException>()
                  .WithMessage("*Titulo*");
        }

        [Fact]
        public void Crear_ConTituloNull_DebeLanzarExcepcion()
        {
            // Arrange & Act
            var action = () => Demanda.Crear(null!, "Descripción", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Crear_ConTituloSoloEspacios_DebeLanzarExcepcion()
        {
            // Arrange & Act
            var action = () => Demanda.Crear("   ", "Descripción", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Crear_ConDescripcionVacia_DebeSerNull()
        {
            // Act
            var demanda = Demanda.Crear("Título", "", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.Descripcion.Should().BeNull();
        }

        [Fact]
        public void Crear_ConDescripcionSoloEspacios_DebeSerNull()
        {
            // Act
            var demanda = Demanda.Crear("Título", "   ", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.Descripcion.Should().BeNull();
        }

        [Fact]
        public void Crear_DebeTrimearTitulo()
        {
            // Act
            var demanda = Demanda.Crear("  Título con espacios  ", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.Titulo.Should().Be("Título con espacios");
        }

        [Fact]
        public void Crear_DebeTrimearDescripcion()
        {
            // Act
            var demanda = Demanda.Crear("Título", "  Descripción con espacios  ", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.Descripcion.Should().Be("Descripción con espacios");
        }

        [Fact]
        public void Crear_DebeEstablecerFechaCreacion()
        {
            // Arrange
            var antes = DateTime.Now;

            // Act
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            var despues = DateTime.Now;
            demanda.FechaCreacion.Should().BeOnOrAfter(antes);
            demanda.FechaCreacion.Should().BeOnOrBefore(despues);
        }

        [Fact]
        public void Crear_DebeEstablecerFechaActualizacionIgualACreacion()
        {
            // Act
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.FechaActualizacion.Should().Be(demanda.FechaCreacion);
        }

        [Fact]
        public void Crear_DebeInicializarCodigoVacio()
        {
            // Act
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Assert
            demanda.Codigo.Should().BeEmpty();
        }

        #endregion

        #region Cargar Tests

        [Fact]
        public void Cargar_DebeReconstruirEntidadCompleta()
        {
            // Arrange
            var demandaId = 10;
            var codigo = "DEM-2025-000010";
            var titulo = "Título Cargado";
            var descripcion = "Descripción Cargada";
            var tipoId = 2;
            var estadoId = 3;
            var prioridad = EnumPrioridad.Alta;
            var solicitanteId = 5;
            var asignadoAId = 7;
            var fechaCreacion = new DateTime(2025, 1, 1);
            var fechaActualizacion = new DateTime(2025, 1, 15);
            var fechaCierre = new DateTime(2025, 1, 20);

            // Act
            var demanda = Demanda.Cargar(
                demandaId, codigo, titulo, descripcion, tipoId, estadoId,
                prioridad, solicitanteId, asignadoAId, fechaCreacion, fechaActualizacion, fechaCierre);

            // Assert
            demanda.DemandaId.Should().Be(demandaId);
            demanda.Codigo.Should().Be(codigo);
            demanda.Titulo.Should().Be(titulo);
            demanda.Descripcion.Should().Be(descripcion);
            demanda.TipoId.Should().Be(tipoId);
            demanda.EstadoId.Should().Be(estadoId);
            demanda.Prioridad.Should().Be(prioridad);
            demanda.SolicitanteId.Should().Be(solicitanteId);
            demanda.AsignadoAId.Should().Be(asignadoAId);
            demanda.FechaCreacion.Should().Be(fechaCreacion);
            demanda.FechaActualizacion.Should().Be(fechaActualizacion);
            demanda.FechaCierre.Should().Be(fechaCierre);
        }

        [Fact]
        public void Cargar_ConFechaCierreNull_DebePermitir()
        {
            // Act
            var demanda = Demanda.Cargar(
                1, "DEM-2025-000001", "Título", "Desc", 1, 1,
                EnumPrioridad.Media, 1, null, DateTime.Now, DateTime.Now, null);

            // Assert
            demanda.FechaCierre.Should().BeNull();
        }

        #endregion

        #region SetCodigoFromId Tests

        [Fact]
        public void SetCodigoFromId_DebeGenerarCodigoCorrectamente()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var id = 123;
            var anioActual = DateTime.Now.Year;

            // Act
            demanda.SetCodigoFromId(id);

            // Assert
            demanda.Codigo.Should().Be($"DEM-{anioActual}-000123");
        }

        [Fact]
        public void SetCodigoFromId_DebeActualizarFechaActualizacion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var fechaAnterior = demanda.FechaActualizacion;

            // Act
            System.Threading.Thread.Sleep(10); // Pequeña pausa para asegurar diferencia de tiempo
            demanda.SetCodigoFromId(1);

            // Assert
            demanda.FechaActualizacion.Should().BeOnOrAfter(fechaAnterior);
        }

        #endregion

        #region Actualizar Tests

        [Fact]
        public void Actualizar_DebeActualizarTodosLosCampos()
        {
            // Arrange
            var demanda = Demanda.Crear("Título Original", "Desc Original", 1, 1, EnumPrioridad.Baja, 1);

            // Act
            demanda.Actualizar("Nuevo Título", "Nueva Descripción", 2, 3, EnumPrioridad.Critica, 5);

            // Assert
            demanda.Titulo.Should().Be("Nuevo Título");
            demanda.Descripcion.Should().Be("Nueva Descripción");
            demanda.TipoId.Should().Be(2);
            demanda.EstadoId.Should().Be(3);
            demanda.Prioridad.Should().Be(EnumPrioridad.Critica);
            demanda.AsignadoAId.Should().Be(5);
        }

        [Fact]
        public void Actualizar_ConTituloVacio_DebeLanzarExcepcion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Act
            var action = () => demanda.Actualizar("", "Desc", 1, 1, EnumPrioridad.Media, null);

            // Assert
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Actualizar_DebeTrimearValores()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Act
            demanda.Actualizar("  Título Nuevo  ", "  Desc Nueva  ", 1, 1, EnumPrioridad.Media, null);

            // Assert
            demanda.Titulo.Should().Be("Título Nuevo");
            demanda.Descripcion.Should().Be("Desc Nueva");
        }

        [Fact]
        public void Actualizar_DebeActualizarFechaActualizacion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var antes = DateTime.Now;

            // Act
            demanda.Actualizar("Nuevo", "Nueva", 1, 1, EnumPrioridad.Media, null);

            // Assert
            demanda.FechaActualizacion.Should().BeOnOrAfter(antes);
        }

        #endregion

        #region AsignarA Tests

        [Fact]
        public void AsignarA_DebeAsignarUsuario()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var asignadoAId = 10;

            // Act
            demanda.AsignarA(asignadoAId);

            // Assert
            demanda.AsignadoAId.Should().Be(asignadoAId);
        }

        [Fact]
        public void AsignarA_DebeActualizarFechaActualizacion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var antes = DateTime.Now;

            // Act
            demanda.AsignarA(10);

            // Assert
            demanda.FechaActualizacion.Should().BeOnOrAfter(antes);
        }

        #endregion

        #region CambiarEstado Tests

        [Fact]
        public void CambiarEstado_DebeCambiarEstado()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var nuevoEstadoId = 5;

            // Act
            demanda.CambiarEstado(nuevoEstadoId);

            // Assert
            demanda.EstadoId.Should().Be(nuevoEstadoId);
        }

        [Fact]
        public void CambiarEstado_DebeActualizarFechaActualizacion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var antes = DateTime.Now;

            // Act
            demanda.CambiarEstado(2);

            // Assert
            demanda.FechaActualizacion.Should().BeOnOrAfter(antes);
        }

        #endregion

        #region Cerrar Tests

        [Fact]
        public void Cerrar_DebeEstablecerFechaCierre()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);

            // Act
            demanda.Cerrar();

            // Assert
            demanda.FechaCierre.Should().NotBeNull();
        }

        [Fact]
        public void Cerrar_FechaCierreDebeSerCercanaAAhora()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var antes = DateTime.Now;

            // Act
            demanda.Cerrar();

            // Assert
            var despues = DateTime.Now;
            demanda.FechaCierre.Should().BeOnOrAfter(antes);
            demanda.FechaCierre.Should().BeOnOrBefore(despues);
        }

        [Fact]
        public void Cerrar_DebeActualizarFechaActualizacion()
        {
            // Arrange
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, EnumPrioridad.Media, 1);
            var antes = DateTime.Now;

            // Act
            demanda.Cerrar();

            // Assert
            demanda.FechaActualizacion.Should().BeOnOrAfter(antes);
        }

        #endregion

        #region Prioridad Tests

        [Theory]
        [InlineData(EnumPrioridad.Baja)]
        [InlineData(EnumPrioridad.Media)]
        [InlineData(EnumPrioridad.Alta)]
        [InlineData(EnumPrioridad.Critica)]
        public void Crear_ConDiferentesPrioridades_DebeAsignarCorrectamente(EnumPrioridad prioridad)
        {
            // Act
            var demanda = Demanda.Crear("Título", "Desc", 1, 1, prioridad, 1);

            // Assert
            demanda.Prioridad.Should().Be(prioridad);
        }

        #endregion
    }
}
