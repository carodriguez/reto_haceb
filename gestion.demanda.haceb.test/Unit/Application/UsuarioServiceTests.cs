using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Usuario;
using gestion.demanda.haceb.application.Services;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.test.Unit.Application
{
    /// <summary>
    /// Tests unitarios para UsuarioService.
    /// Cubre operaciones CRUD de usuarios.
    /// </summary>
    public class UsuarioServiceTests
    {
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UsuarioService _sut;

        public UsuarioServiceTests()
        {
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _sut = new UsuarioService(
                _usuarioRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object);
        }

        #region GetUsuarioByIdAsync Tests

        [Fact]
        public async Task GetUsuarioByIdAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var usuarioId = 1;
            var usuario = Usuario.Cargar(usuarioId, "admin", "Administrador", "admin@test.com", "hash", 1, true);
            var response = new UsuarioResponse { UsuarioId = usuarioId, NombreUsuario = "admin" };

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(usuarioId, default))
                .ReturnsAsync(usuario);

            _mapperMock
                .Setup(m => m.Map<UsuarioResponse>(usuario))
                .Returns(response);

            // Act
            var result = await _sut.GetUsuarioByIdAsync(usuarioId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.NombreUsuario.Should().Be("admin");
        }

        [Fact]
        public async Task GetUsuarioByIdAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(999, default))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _sut.GetUsuarioByIdAsync(999);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrado");
        }

        #endregion

        #region GetUsuariosAsync Tests

        [Fact]
        public async Task GetUsuariosAsync_DebeRetornarListaDeUsuarios()
        {
            // Arrange
            var usuarios = new List<Usuario>
            {
                Usuario.Cargar(1, "admin", "Admin", "admin@test.com", "hash", 1, true),
                Usuario.Cargar(2, "user", "User", "user@test.com", "hash", 2, true)
            };

            var response = new List<UsuarioResponse>
            {
                new UsuarioResponse { UsuarioId = 1, NombreUsuario = "admin" },
                new UsuarioResponse { UsuarioId = 2, NombreUsuario = "user" }
            };

            _usuarioRepositoryMock
                .Setup(r => r.ListAsync(null, default))
                .ReturnsAsync(usuarios);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<UsuarioResponse>>(usuarios))
                .Returns(response);

            // Act
            var result = await _sut.GetUsuariosAsync();

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetUsuariosAsync_ConFiltroActivos_DebeAplicarFiltro()
        {
            // Arrange
            _usuarioRepositoryMock
                .Setup(r => r.ListAsync(true, default))
                .ReturnsAsync(new List<Usuario>());

            _mapperMock
                .Setup(m => m.Map<IEnumerable<UsuarioResponse>>(It.IsAny<IEnumerable<Usuario>>()))
                .Returns(new List<UsuarioResponse>());

            // Act
            await _sut.GetUsuariosAsync(soloActivos: true);

            // Assert
            _usuarioRepositoryMock.Verify(r => r.ListAsync(true, default), Times.Once);
        }

        #endregion

        #region CrearUsuarioAsync Tests

        [Fact]
        public async Task CrearUsuarioAsync_ConDatosValidos_DebeRetornarSuccess()
        {
            // Arrange
            var request = new UsuarioRequestDto
            {
                NombreUsuario = "nuevo_user",
                NombreCompleto = "Nuevo Usuario",
                Correo = "nuevo@test.com",
                Password = "password123",
                RolId = 1
            };

            _usuarioRepositoryMock
                .Setup(r => r.ExisteNombreUsuarioAsync(request.NombreUsuario, null, default))
                .ReturnsAsync(false);

            _usuarioRepositoryMock
                .Setup(r => r.ExisteCorreoAsync(request.Correo, null, default))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.CrearUsuarioAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("creado");
            _usuarioRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Usuario>(), default), Times.Once);
        }

        [Fact]
        public async Task CrearUsuarioAsync_ConNombreUsuarioDuplicado_DebeRetornarWarning()
        {
            // Arrange
            var request = new UsuarioRequestDto
            {
                NombreUsuario = "admin",
                NombreCompleto = "Admin",
                Password = "pass"
            };

            _usuarioRepositoryMock
                .Setup(r => r.ExisteNombreUsuarioAsync(request.NombreUsuario, null, default))
                .ReturnsAsync(true);

            // Act
            var result = await _sut.CrearUsuarioAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("nombre de usuario");
        }

        [Fact]
        public async Task CrearUsuarioAsync_ConCorreoDuplicado_DebeRetornarWarning()
        {
            // Arrange
            var request = new UsuarioRequestDto
            {
                NombreUsuario = "nuevo",
                NombreCompleto = "Nuevo",
                Correo = "existente@test.com",
                Password = "pass"
            };

            _usuarioRepositoryMock
                .Setup(r => r.ExisteNombreUsuarioAsync(request.NombreUsuario, null, default))
                .ReturnsAsync(false);

            _usuarioRepositoryMock
                .Setup(r => r.ExisteCorreoAsync(request.Correo, null, default))
                .ReturnsAsync(true);

            // Act
            var result = await _sut.CrearUsuarioAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("correo");
        }

        #endregion

        #region ActualizarUsuarioAsync Tests

        [Fact]
        public async Task ActualizarUsuarioAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var request = new UsuarioRequestDto
            {
                UsuarioId = 1,
                NombreCompleto = "Usuario Actualizado",
                RolId = 2
            };

            var usuario = Usuario.Cargar(1, "admin", "Admin", "admin@test.com", "hash", 1, true);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(request.UsuarioId, default))
                .ReturnsAsync(usuario);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.ActualizarUsuarioAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            _usuarioRepositoryMock.Verify(r => r.Update(It.IsAny<Usuario>()), Times.Once);
        }

        [Fact]
        public async Task ActualizarUsuarioAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new UsuarioRequestDto { UsuarioId = 999 };

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(999, default))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _sut.ActualizarUsuarioAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrado");
        }

        #endregion

        #region CambiarPasswordAsync Tests

        [Fact]
        public async Task CambiarPasswordAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var usuarioId = 1;
            var usuario = Usuario.Cargar(usuarioId, "admin", "Admin", null, "hash", 1, true);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(usuarioId, default))
                .ReturnsAsync(usuario);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.CambiarPasswordAsync(usuarioId, "newPassword123");

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("Contraseña");
        }

        [Fact]
        public async Task CambiarPasswordAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(999, default))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _sut.CambiarPasswordAsync(999, "newPassword");

            // Assert
            result.IsWarning.Should().BeTrue();
        }

        #endregion

        #region ActivarUsuarioAsync Tests

        [Fact]
        public async Task ActivarUsuarioAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var usuario = Usuario.Cargar(1, "user", "User", null, "hash", 1, false);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(1, default))
                .ReturnsAsync(usuario);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.ActivarUsuarioAsync(1);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("activado");
        }

        #endregion

        #region DesactivarUsuarioAsync Tests

        [Fact]
        public async Task DesactivarUsuarioAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var usuario = Usuario.Cargar(1, "user", "User", null, "hash", 1, true);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(1, default))
                .ReturnsAsync(usuario);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.DesactivarUsuarioAsync(1);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("desactivado");
        }

        #endregion
    }
}
