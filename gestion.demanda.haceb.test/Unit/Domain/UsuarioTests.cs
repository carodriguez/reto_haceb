using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.test.Unit.Domain
{
    /// <summary>
    /// Tests unitarios para la entidad Usuario.
    /// Los tests de Domain NO requieren mocks - prueban lógica pura.
    /// </summary>
    public class UsuarioTests
    {
        #region Crear Tests

        [Fact]
        public void Crear_ConDatosValidos_DebeCrearUsuarioCorrectamente()
        {
            // Arrange
            var nombreUsuario = "jperez";
            var nombreCompleto = "Juan Pérez";
            var correo = "jperez@haceb.com";
            var password = "Password123!";
            var rolId = 1;

            // Act
            var usuario = Usuario.Crear(nombreUsuario, nombreCompleto, correo, password, rolId);

            // Assert
            usuario.Should().NotBeNull();
            usuario.NombreUsuario.Should().Be("jperez"); // lowercase
            usuario.NombreCompleto.Should().Be("Juan Pérez");
            usuario.Correo.Should().Be("jperez@haceb.com");
            usuario.PasswordHash.Should().NotBeNullOrEmpty();
            usuario.PasswordHash.Should().NotBe(password); // debe estar hasheado
            usuario.RolId.Should().Be(rolId);
            usuario.Activo.Should().BeTrue();
        }

        [Fact]
        public void Crear_ConNombreUsuarioConEspacios_DebeTrimearYConvertirAMinusculas()
        {
            // Arrange & Act
            var usuario = Usuario.Crear("  JPEREZ  ", "Juan Pérez", null, "Password123!", 1);

            // Assert
            usuario.NombreUsuario.Should().Be("jperez");
        }

        [Fact]
        public void Crear_ConCorreoVacio_DebeAsignarNull()
        {
            // Arrange & Act
            var usuario = Usuario.Crear("jperez", "Juan Pérez", "   ", "Password123!", 1);

            // Assert
            usuario.Correo.Should().BeNull();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Crear_ConNombreUsuarioInvalido_DebeLanzarArgumentException(string? nombreUsuario)
        {
            // Arrange & Act
            var act = () => Usuario.Crear(nombreUsuario!, "Juan Pérez", null, "Password123!", 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombreUsuario");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Crear_ConNombreCompletoInvalido_DebeLanzarArgumentException(string? nombreCompleto)
        {
            // Arrange & Act
            var act = () => Usuario.Crear("jperez", nombreCompleto!, null, "Password123!", 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombreCompleto");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Crear_ConPasswordInvalido_DebeLanzarArgumentException(string? password)
        {
            // Arrange & Act
            var act = () => Usuario.Crear("jperez", "Juan Pérez", null, password!, 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("password");
        }

        #endregion

        #region Cargar Tests

        [Fact]
        public void Cargar_DesdePerisistencia_DebeReconstruirEntidadCorrectamente()
        {
            // Arrange
            var usuarioId = 1;
            var nombreUsuario = "jperez";
            var nombreCompleto = "Juan Pérez";
            var correo = "jperez@haceb.com";
            var passwordHash = "hash_existente";
            var rolId = 2;
            var activo = false;

            // Act
            var usuario = Usuario.Cargar(usuarioId, nombreUsuario, nombreCompleto, correo, passwordHash, rolId, activo);

            // Assert
            usuario.UsuarioId.Should().Be(usuarioId);
            usuario.NombreUsuario.Should().Be(nombreUsuario);
            usuario.NombreCompleto.Should().Be(nombreCompleto);
            usuario.Correo.Should().Be(correo);
            usuario.PasswordHash.Should().Be(passwordHash); // no debe hashear
            usuario.RolId.Should().Be(rolId);
            usuario.Activo.Should().Be(activo);
        }

        #endregion

        #region Actualizar Tests

        [Fact]
        public void Actualizar_ConDatosValidos_DebeActualizarPropiedades()
        {
            // Arrange
            var usuario = Usuario.Crear("jperez", "Juan Pérez", "old@haceb.com", "Password123!", 1);
            var nuevoNombre = "Juan Antonio Pérez";
            var nuevoCorreo = "nuevo@haceb.com";
            var nuevoRolId = 2;

            // Act
            usuario.Actualizar(nuevoNombre, nuevoCorreo, nuevoRolId);

            // Assert
            usuario.NombreCompleto.Should().Be(nuevoNombre);
            usuario.Correo.Should().Be(nuevoCorreo);
            usuario.RolId.Should().Be(nuevoRolId);
        }

        [Fact]
        public void Actualizar_ConNombreInvalido_DebeLanzarArgumentException()
        {
            // Arrange
            var usuario = Usuario.Crear("jperez", "Juan Pérez", null, "Password123!", 1);

            // Act
            var act = () => usuario.Actualizar("", "correo@test.com", 1);

            // Assert
            act.Should().Throw<ArgumentException>()
                .WithParameterName("nombreCompleto");
        }

        #endregion

        #region CambiarPassword Tests

        [Fact]
        public void CambiarPassword_ConPasswordValido_DebeActualizarHash()
        {
            // Arrange
            var usuario = Usuario.Crear("jperez", "Juan Pérez", null, "Password123!", 1);
            var hashOriginal = usuario.PasswordHash;

            // Act
            usuario.CambiarPassword("NuevoPassword456!");

            // Assert
            usuario.PasswordHash.Should().NotBe(hashOriginal);
            usuario.PasswordHash.Should().NotBe("NuevoPassword456!");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CambiarPassword_ConPasswordInvalido_DebeLanzarArgumentException(string? password)
        {
            // Arrange
            var usuario = Usuario.Crear("jperez", "Juan Pérez", null, "Password123!", 1);

            // Act
            var act = () => usuario.CambiarPassword(password!);

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        #endregion

        #region Activar/Desactivar Tests

        [Fact]
        public void Activar_DebeEstablecerActivoEnTrue()
        {
            // Arrange
            var usuario = Usuario.Cargar(1, "jperez", "Juan", null, "hash", 1, false);

            // Act
            usuario.Activar();

            // Assert
            usuario.Activo.Should().BeTrue();
        }

        [Fact]
        public void Desactivar_DebeEstablecerActivoEnFalse()
        {
            // Arrange
            var usuario = Usuario.Crear("jperez", "Juan", null, "pass", 1);

            // Act
            usuario.Desactivar();

            // Assert
            usuario.Activo.Should().BeFalse();
        }

        #endregion
    }
}
