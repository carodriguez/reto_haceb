using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.test.Unit.Domain
{
    /// <summary>
    /// Tests unitarios para la entidad Rol.
    /// </summary>
    public class RolTests
    {
        #region Crear Tests

        [Fact]
        public void Crear_ConNombreValido_DebeCrearRolCorrectamente()
        {
            // Arrange
            var nombre = "Administrador";

            // Act
            var rol = Rol.Crear(nombre);

            // Assert
            rol.Should().NotBeNull();
            rol.Nombre.Should().Be("Administrador");
            rol.RolId.Should().Be(0); // no asignado hasta persistir
        }

        [Fact]
        public void Crear_ConNombreConEspacios_DebeTrimear()
        {
            // Arrange & Act
            var rol = Rol.Crear("  Gestor TI  ");

            // Assert
            rol.Nombre.Should().Be("Gestor TI");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Crear_ConNombreInvalido_DebeLanzarArgumentException(string? nombre)
        {
            // Arrange & Act
            var act = () => Rol.Crear(nombre!);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombre");
        }

        #endregion

        #region Cargar Tests

        [Fact]
        public void Cargar_DesdePersistencia_DebeReconstruirEntidadCorrectamente()
        {
            // Arrange
            var rolId = 3;
            var nombre = "Solicitante";

            // Act
            var rol = Rol.Cargar(rolId, nombre);

            // Assert
            rol.RolId.Should().Be(rolId);
            rol.Nombre.Should().Be(nombre);
        }

        #endregion

        #region Actualizar Tests

        [Fact]
        public void Actualizar_ConNombreValido_DebeActualizarNombre()
        {
            // Arrange
            var rol = Rol.Crear("Admin");

            // Act
            rol.Actualizar("Administrador");

            // Assert
            rol.Nombre.Should().Be("Administrador");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Actualizar_ConNombreInvalido_DebeLanzarArgumentException(string? nombre)
        {
            // Arrange
            var rol = Rol.Crear("Admin");

            // Act
            var act = () => rol.Actualizar(nombre!);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombre");
        }

        #endregion
    }
}
