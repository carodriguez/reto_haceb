using gestion.demanda.haceb.api.Configuration;
using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.api.Services;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using Microsoft.Extensions.Options;

namespace gestion.demanda.haceb.test.Unit.Api
{
    /// <summary>
    /// Tests unitarios para AuthService.
    /// Cubre autenticación y generación de tokens JWT.
    /// </summary>
    public class AuthServiceTests
    {
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly Mock<IRolRepository> _rolRepositoryMock;
        private readonly IOptions<JwtSettings> _jwtSettings;
        private readonly AuthService _sut;

        public AuthServiceTests()
        {
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _rolRepositoryMock = new Mock<IRolRepository>();
            _jwtSettings = Options.Create(new JwtSettings
            {
                SecretKey = "SuperSecretKeyForTestingPurposes1234567890!",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshExpirationDays = 7
            });

            _sut = new AuthService(
                _usuarioRepositoryMock.Object,
                _rolRepositoryMock.Object,
                _jwtSettings);
        }

        #region LoginAsync Tests

        [Fact]
        public async Task LoginAsync_ConCredencialesValidas_DebeRetornarToken()
        {
            // Arrange
            var request = new LoginRequestDto
            {
                NombreUsuario = "admin",
                Password = "password123"
            };

            // Crear usuario con contraseña hasheada
            var passwordHash = gestion.demanda.haceb.domain.Common.PasswordHasher.Hash("password123");
            var usuario = Usuario.Cargar(1, "admin", "Administrador", "admin@test.com", passwordHash, 1, true);
            var rol = Rol.Cargar(1, "Administrador");

            _usuarioRepositoryMock
                .Setup(r => r.GetByNombreUsuarioAsync(request.NombreUsuario, default))
                .ReturnsAsync(usuario);

            _rolRepositoryMock
                .Setup(r => r.GetByIdAsync(1, default))
                .ReturnsAsync(rol);

            // Act
            var result = await _sut.LoginAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.Token.Should().NotBeNullOrEmpty();
            result.Value.RefreshToken.Should().NotBeNullOrEmpty();
            result.Value.NombreUsuario.Should().Be("admin");
            result.Value.Rol.Should().Be("Administrador");
        }

        [Fact]
        public async Task LoginAsync_ConUsuarioInexistente_DebeRetornarWarning()
        {
            // Arrange
            var request = new LoginRequestDto
            {
                NombreUsuario = "noexiste",
                Password = "password"
            };

            _usuarioRepositoryMock
                .Setup(r => r.GetByNombreUsuarioAsync(request.NombreUsuario, default))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _sut.LoginAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("incorrectos");
        }

        [Fact]
        public async Task LoginAsync_ConUsuarioInactivo_DebeRetornarWarning()
        {
            // Arrange
            var request = new LoginRequestDto
            {
                NombreUsuario = "inactivo",
                Password = "password"
            };

            var passwordHash = gestion.demanda.haceb.domain.Common.PasswordHasher.Hash("password");
            var usuario = Usuario.Cargar(1, "inactivo", "Usuario Inactivo", null, passwordHash, 1, false); // Activo = false

            _usuarioRepositoryMock
                .Setup(r => r.GetByNombreUsuarioAsync(request.NombreUsuario, default))
                .ReturnsAsync(usuario);

            // Act
            var result = await _sut.LoginAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("desactivado");
        }

        [Fact]
        public async Task LoginAsync_ConPasswordIncorrecta_DebeRetornarWarning()
        {
            // Arrange
            var request = new LoginRequestDto
            {
                NombreUsuario = "admin",
                Password = "wrongpassword"
            };

            var passwordHash = gestion.demanda.haceb.domain.Common.PasswordHasher.Hash("correctpassword");
            var usuario = Usuario.Cargar(1, "admin", "Admin", null, passwordHash, 1, true);

            _usuarioRepositoryMock
                .Setup(r => r.GetByNombreUsuarioAsync(request.NombreUsuario, default))
                .ReturnsAsync(usuario);

            // Act
            var result = await _sut.LoginAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("incorrectos");
        }

        [Fact]
        public async Task LoginAsync_DebeGenerarTokenConExpiracionCorrecta()
        {
            // Arrange
            var request = new LoginRequestDto { NombreUsuario = "admin", Password = "password123" };
            var passwordHash = gestion.demanda.haceb.domain.Common.PasswordHasher.Hash("password123");
            var usuario = Usuario.Cargar(1, "admin", "Admin", null, passwordHash, 1, true);
            var rol = Rol.Cargar(1, "Administrador");

            _usuarioRepositoryMock
                .Setup(r => r.GetByNombreUsuarioAsync(request.NombreUsuario, default))
                .ReturnsAsync(usuario);

            _rolRepositoryMock
                .Setup(r => r.GetByIdAsync(1, default))
                .ReturnsAsync(rol);

            // Act
            var antes = DateTime.UtcNow;
            var result = await _sut.LoginAsync(request);
            var despues = DateTime.UtcNow;

            // Assert
            result.Value!.Expiration.Should().BeAfter(antes.AddMinutes(59));
            result.Value.Expiration.Should().BeBefore(despues.AddMinutes(61));
        }

        #endregion

        #region RefreshAsync Tests

        [Fact]
        public async Task RefreshAsync_ConTokenVacio_DebeRetornarWarning()
        {
            // Act
            var result = await _sut.RefreshAsync("");

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("inválido");
        }

        [Fact]
        public async Task RefreshAsync_ConTokenNull_DebeRetornarWarning()
        {
            // Act
            var result = await _sut.RefreshAsync(null!);

            // Assert
            result.IsWarning.Should().BeTrue();
        }

        [Fact]
        public async Task RefreshAsync_ConTokenMalformado_DebeRetornarWarningOError()
        {
            // Act
            var result = await _sut.RefreshAsync("token_invalido_123");

            // Assert - Puede ser Warning (SecurityTokenException) o Error (Exception)
            (result.IsWarning || result.IsError).Should().BeTrue();
        }

        #endregion
    }
}
