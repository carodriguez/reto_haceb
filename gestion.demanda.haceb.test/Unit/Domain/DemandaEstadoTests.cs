using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.test.Unit.Domain
{
    /// <summary>
    /// Tests unitarios para la entidad DemandaEstado.
    /// </summary>
    public class DemandaEstadoTests
    {
        #region Crear Tests

        [Fact]
        public void Crear_ConDatosValidos_DebeCrearEstadoCorrectamente()
        {
            // Arrange
            var nombre = "En Revisión";
            var esFinal = false;
            var orden = 2;

            // Act
            var estado = DemandaEstado.Crear(nombre, esFinal, orden);

            // Assert
            estado.Should().NotBeNull();
            estado.Nombre.Should().Be("En Revisión");
            estado.EsFinal.Should().BeFalse();
            estado.Orden.Should().Be(2);
            estado.EstadoId.Should().Be(0); // no asignado hasta persistir
        }

        [Fact]
        public void Crear_ConNombreConEspacios_DebeTrimear()
        {
            // Arrange & Act
            var estado = DemandaEstado.Crear("  Pendiente  ", false, 1);

            // Assert
            estado.Nombre.Should().Be("Pendiente");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Crear_ConNombreInvalido_DebeLanzarArgumentException(string? nombre)
        {
            // Arrange & Act
            var act = () => DemandaEstado.Crear(nombre!, false, 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombre");
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Crear_ConOrdenNegativo_DebeLanzarArgumentOutOfRangeException(int orden)
        {
            // Arrange & Act
            var act = () => DemandaEstado.Crear("Pendiente", false, orden);

            // Assert
            act.Should().Throw<ArgumentOutOfRangeException>()
                .WithParameterName("orden");
        }

        [Fact]
        public void Crear_ConOrdenCero_DebeCrearCorrectamente()
        {
            // Arrange & Act
            var estado = DemandaEstado.Crear("Inicial", false, 0);

            // Assert
            estado.Orden.Should().Be(0);
        }

        #endregion

        #region Cargar Tests

        [Fact]
        public void Cargar_DesdePersistencia_DebeReconstruirEntidadCorrectamente()
        {
            // Arrange
            var estadoId = 5;
            var nombre = "Cerrado";
            var esFinal = true;
            var orden = 10;

            // Act
            var estado = DemandaEstado.Cargar(estadoId, nombre, esFinal, orden);

            // Assert
            estado.EstadoId.Should().Be(estadoId);
            estado.Nombre.Should().Be(nombre);
            estado.EsFinal.Should().Be(esFinal);
            estado.Orden.Should().Be(orden);
        }

        #endregion

        #region Actualizar Tests

        [Fact]
        public void Actualizar_ConDatosValidos_DebeActualizarPropiedades()
        {
            // Arrange
            var estado = DemandaEstado.Crear("Pendiente", false, 1);

            // Act
            estado.Actualizar("Completado", true, 5);

            // Assert
            estado.Nombre.Should().Be("Completado");
            estado.EsFinal.Should().BeTrue();
            estado.Orden.Should().Be(5);
        }

        [Fact]
        public void Actualizar_ConNombreInvalido_DebeLanzarArgumentException()
        {
            // Arrange
            var estado = DemandaEstado.Crear("Pendiente", false, 1);

            // Act
            var act = () => estado.Actualizar("", false, 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombre");
        }

        [Fact]
        public void Actualizar_ConOrdenNegativo_DebeLanzarArgumentOutOfRangeException()
        {
            // Arrange
            var estado = DemandaEstado.Crear("Pendiente", false, 1);

            // Act
            var act = () => estado.Actualizar("Nuevo", false, -1);

            // Assert
            act.Should().Throw<ArgumentOutOfRangeException>()
                .WithParameterName("orden");
        }

        #endregion
    }
}
