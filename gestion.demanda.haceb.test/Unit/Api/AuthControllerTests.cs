using gestion.demanda.haceb.api.Controllers;
using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.api.Services;
using gestion.demanda.haceb.domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.test.Unit.Api
{
    /// <summary>
    /// Tests unitarios para AuthController (API).
    /// SIMPLIFICADO: Solo casos esenciales para cobertura efectiva.
    /// </summary>
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _sut;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _sut = new AuthController(_authServiceMock.Object);
        }

        #region Login Tests

        [Fact]
        public async Task Login_ConCredencialesValidas_DebeRetornar200ConToken()
        {
            // Arrange
            var request = new LoginRequestDto { NombreUsuario = "admin", Password = "password123" };
            var loginResponse = new LoginResponseDto
            {
                Token = "jwt_token_here",
                Expiration = DateTime.UtcNow.AddHours(1),
                RefreshToken = "refresh_token_here",
                UsuarioId = 1,
                NombreUsuario = "admin",
                NombreCompleto = "Administrador",
                Rol = "Administrador"
            };

            _authServiceMock
                .Setup(s => s.LoginAsync(request))
                .ReturnsAsync(Result<LoginResponseDto>.Success(loginResponse, "Login exitoso"));

            // Act
            var actionResult = await _sut.Login(request);

            // Assert
            var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeOfType<LoginResponseDto>().Subject;
            returnValue.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_ConCredencialesInvalidas_DebeRetornar401()
        {
            // Arrange
            var request = new LoginRequestDto { NombreUsuario = "admin", Password = "wrong" };

            _authServiceMock
                .Setup(s => s.LoginAsync(request))
                .ReturnsAsync(Result<LoginResponseDto>.Warning("Usuario o contraseña incorrectos."));

            // Act
            var actionResult = await _sut.Login(request);

            // Assert
            actionResult.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Theory]
        [InlineData("", "password123")]
        [InlineData("admin", "")]
        [InlineData("", "")]
        public async Task Login_ConCamposVacios_DebeRetornar400(string usuario, string password)
        {
            // Arrange
            var request = new LoginRequestDto { NombreUsuario = usuario, Password = password };

            // Act
            var actionResult = await _sut.Login(request);

            // Assert
            actionResult.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Refresh Tests

        [Fact]
        public async Task Refresh_ConTokenValido_DebeRetornar200ConNuevoToken()
        {
            // Arrange
            var request = new RefreshRequestDto { RefreshToken = "valid_refresh_token" };
            var loginResponse = new LoginResponseDto
            {
                Token = "new_jwt_token",
                Expiration = DateTime.UtcNow.AddHours(1),
                RefreshToken = "new_refresh_token",
                UsuarioId = 1,
                NombreUsuario = "admin",
                NombreCompleto = "Administrador",
                Rol = "Administrador"
            };

            _authServiceMock
                .Setup(s => s.RefreshAsync(request.RefreshToken))
                .ReturnsAsync(Result<LoginResponseDto>.Success(loginResponse, "Token refrescado"));

            // Act
            var actionResult = await _sut.Refresh(request);

            // Assert
            var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeOfType<LoginResponseDto>().Subject;
            returnValue.Token.Should().Be("new_jwt_token");
        }

        [Fact]
        public async Task Refresh_ConTokenInvalido_DebeRetornar401()
        {
            // Arrange
            var request = new RefreshRequestDto { RefreshToken = "invalid_token" };

            _authServiceMock
                .Setup(s => s.RefreshAsync(request.RefreshToken))
                .ReturnsAsync(Result<LoginResponseDto>.Warning("Refresh token inválido."));

            // Act
            var actionResult = await _sut.Refresh(request);

            // Assert
            actionResult.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task Refresh_ConTokenVacioONull_DebeRetornar400(string? refreshToken)
        {
            // Arrange
            var request = refreshToken == null ? null : new RefreshRequestDto { RefreshToken = refreshToken };

            // Act
            var actionResult = await _sut.Refresh(request!);

            // Assert
            actionResult.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion
    }
}
