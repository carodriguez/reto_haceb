using AutoMapper;
using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.application.Services;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.test.Unit.Application
{
    /// <summary>
    /// Tests unitarios para DemandaEstadoService.
    /// Se MOCKEAN las interfaces Driven (repositorios, UnitOfWork).
    /// Se TESTEA la lógica del servicio de aplicación.
    /// </summary>
    public class DemandaEstadoServiceTests
    {
        // Mocks de interfaces Driven (lo que mockeamos)
        private readonly Mock<IDemandaEstadoRepository> _estadoRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;

        // System Under Test (lo que testeamos)
        private readonly DemandaEstadoService _sut;

        public DemandaEstadoServiceTests()
        {
            _estadoRepositoryMock = new Mock<IDemandaEstadoRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _sut = new DemandaEstadoService(
                _estadoRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object);
        }

        #region GetEstadoByIdAsync Tests

        [Fact]
        public async Task GetEstadoByIdAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var estadoId = 1;
            var estadoDomain = DemandaEstado.Cargar(estadoId, "Pendiente", false, 1);
            var estadoResponse = new DemandaEstadoResponse
            {
                EstadoId = estadoId,
                Nombre = "Pendiente",
                EsFinal = false,
                Orden = 1
            };

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(estadoId, default))
                .ReturnsAsync(estadoDomain);

            _mapperMock
                .Setup(m => m.Map<DemandaEstadoResponse>(estadoDomain))
                .Returns(estadoResponse);

            // Act
            var result = await _sut.GetEstadoByIdAsync(estadoId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.EstadoId.Should().Be(estadoId);
            result.Value.Nombre.Should().Be("Pendiente");
        }

        [Fact]
        public async Task GetEstadoByIdAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var estadoId = 999;

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(estadoId, default))
                .ReturnsAsync((DemandaEstado?)null);

            // Act
            var result = await _sut.GetEstadoByIdAsync(estadoId);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrado");
        }

        #endregion

        #region GetEstadosAsync Tests

        [Fact]
        public async Task GetEstadosAsync_DebeRetornarListaDeEstados()
        {
            // Arrange
            var estadosDomain = new List<DemandaEstado>
            {
                DemandaEstado.Cargar(1, "Pendiente", false, 1),
                DemandaEstado.Cargar(2, "En Proceso", false, 2),
                DemandaEstado.Cargar(3, "Cerrado", true, 3)
            };

            var estadosResponse = new List<DemandaEstadoResponse>
            {
                new() { EstadoId = 1, Nombre = "Pendiente", EsFinal = false, Orden = 1 },
                new() { EstadoId = 2, Nombre = "En Proceso", EsFinal = false, Orden = 2 },
                new() { EstadoId = 3, Nombre = "Cerrado", EsFinal = true, Orden = 3 }
            };

            _estadoRepositoryMock
                .Setup(r => r.ListAsync(default))
                .ReturnsAsync(estadosDomain);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<DemandaEstadoResponse>>(estadosDomain))
                .Returns(estadosResponse);

            // Act
            var result = await _sut.GetEstadosAsync();

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().HaveCount(3);
        }

        #endregion

        #region CrearEstadoAsync Tests

        [Fact]
        public async Task CrearEstadoAsync_ConDatosValidos_DebeRetornarSuccess()
        {
            // Arrange
            var request = new DemandaEstadoRequestDto
            {
                Nombre = "Nuevo Estado",
                EsFinal = false,
                Orden = 5
            };

            _estadoRepositoryMock
                .Setup(r => r.ExisteNombreAsync(request.Nombre, null, default))
                .ReturnsAsync(false);

            _estadoRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<DemandaEstado>(), default))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.CrearEstadoAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("creado exitosamente");

            // Verificar que se llamaron los métodos
            _estadoRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DemandaEstado>(), default), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task CrearEstadoAsync_ConNombreDuplicado_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaEstadoRequestDto
            {
                Nombre = "Estado Existente",
                EsFinal = false,
                Orden = 1
            };

            _estadoRepositoryMock
                .Setup(r => r.ExisteNombreAsync(request.Nombre, null, default))
                .ReturnsAsync(true);

            // Act
            var result = await _sut.CrearEstadoAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("Ya existe");

            // Verificar que NO se intentó guardar
            _estadoRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DemandaEstado>(), default), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Never);
        }

        [Fact]
        public async Task CrearEstadoAsync_CuandoFallaGuardado_DebeRetornarError()
        {
            // Arrange
            var request = new DemandaEstadoRequestDto
            {
                Nombre = "Nuevo Estado",
                EsFinal = false,
                Orden = 1
            };

            _estadoRepositoryMock
                .Setup(r => r.ExisteNombreAsync(request.Nombre, null, default))
                .ReturnsAsync(false);

            _estadoRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<DemandaEstado>(), default))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(0); // Simula fallo al guardar

            // Act
            var result = await _sut.CrearEstadoAsync(request);

            // Assert
            result.IsError.Should().BeTrue();
            result.Message.Should().Contain("Error al guardar");
        }

        #endregion

        #region ActualizarEstadoAsync Tests

        [Fact]
        public async Task ActualizarEstadoAsync_ConDatosValidos_DebeRetornarSuccess()
        {
            // Arrange
            var estadoExistente = DemandaEstado.Cargar(1, "Pendiente", false, 1);
            var request = new DemandaEstadoRequestDto
            {
                EstadoId = 1,
                Nombre = "Pendiente Actualizado",
                EsFinal = true,
                Orden = 2
            };

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync(estadoExistente);

            _estadoRepositoryMock
                .Setup(r => r.ExisteNombreAsync(request.Nombre, request.EstadoId, default))
                .ReturnsAsync(false);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.ActualizarEstadoAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("actualizado exitosamente");

            _estadoRepositoryMock.Verify(r => r.Update(It.IsAny<DemandaEstado>()), Times.Once);
        }

        [Fact]
        public async Task ActualizarEstadoAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaEstadoRequestDto
            {
                EstadoId = 999,
                Nombre = "No Importa",
                EsFinal = false,
                Orden = 1
            };

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync((DemandaEstado?)null);

            // Act
            var result = await _sut.ActualizarEstadoAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrado");
        }

        [Fact]
        public async Task ActualizarEstadoAsync_ConNombreDuplicado_DebeRetornarWarning()
        {
            // Arrange
            var estadoExistente = DemandaEstado.Cargar(1, "Pendiente", false, 1);
            var request = new DemandaEstadoRequestDto
            {
                EstadoId = 1,
                Nombre = "Nombre Duplicado",
                EsFinal = false,
                Orden = 1
            };

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync(estadoExistente);

            _estadoRepositoryMock
                .Setup(r => r.ExisteNombreAsync(request.Nombre, request.EstadoId, default))
                .ReturnsAsync(true);

            // Act
            var result = await _sut.ActualizarEstadoAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("Ya existe otro");
        }

        #endregion
    }
}
