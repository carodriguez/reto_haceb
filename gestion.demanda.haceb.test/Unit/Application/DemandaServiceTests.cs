using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.application.Services;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Enums;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.test.Unit.Application
{
    /// <summary>
    /// Tests unitarios para DemandaService.
    /// Cubre operaciones CRUD de demandas.
    /// </summary>
    public class DemandaServiceTests
    {
        private readonly Mock<IDemandaRepository> _demandaRepositoryMock;
        private readonly Mock<IDemandaEstadoRepository> _estadoRepositoryMock;
        private readonly Mock<IDemandaTipoRepository> _tipoRepositoryMock;
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly DemandaService _sut;

        public DemandaServiceTests()
        {
            _demandaRepositoryMock = new Mock<IDemandaRepository>();
            _estadoRepositoryMock = new Mock<IDemandaEstadoRepository>();
            _tipoRepositoryMock = new Mock<IDemandaTipoRepository>();
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _sut = new DemandaService(
                _demandaRepositoryMock.Object,
                _estadoRepositoryMock.Object,
                _tipoRepositoryMock.Object,
                _usuarioRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object);
        }

        #region GetDemandaByIdAsync Tests

        [Fact]
        public async Task GetDemandaByIdAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var demandaId = 1;
            var demandaDomain = Demanda.Crear("Título Test", "Descripción", 1, 1, EnumPrioridad.Media, 1);
            var demandaResponse = new DemandaResponse
            {
                DemandaId = demandaId,
                Titulo = "Título Test",
                Descripcion = "Descripción"
            };

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync(demandaDomain);

            _mapperMock
                .Setup(m => m.Map<DemandaResponse>(demandaDomain))
                .Returns(demandaResponse);

            // Act
            var result = await _sut.GetDemandaByIdAsync(demandaId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.Titulo.Should().Be("Título Test");
        }

        [Fact]
        public async Task GetDemandaByIdAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var demandaId = 999;

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync((Demanda?)null);

            // Act
            var result = await _sut.GetDemandaByIdAsync(demandaId);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrada");
        }

        #endregion

        #region GetDemandaByCodigoAsync Tests

        [Fact]
        public async Task GetDemandaByCodigoAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var codigo = "DEM-2025-000001";
            var demandaDomain = Demanda.Crear("Título Test", "Descripción", 1, 1, EnumPrioridad.Media, 1);
            var demandaResponse = new DemandaResponse
            {
                Codigo = codigo,
                Titulo = "Título Test"
            };

            _demandaRepositoryMock
                .Setup(r => r.GetByCodigoAsync(codigo, default))
                .ReturnsAsync(demandaDomain);

            _mapperMock
                .Setup(m => m.Map<DemandaResponse>(demandaDomain))
                .Returns(demandaResponse);

            // Act
            var result = await _sut.GetDemandaByCodigoAsync(codigo);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.Codigo.Should().Be(codigo);
        }

        [Fact]
        public async Task GetDemandaByCodigoAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var codigo = "DEM-9999-000001";

            _demandaRepositoryMock
                .Setup(r => r.GetByCodigoAsync(codigo, default))
                .ReturnsAsync((Demanda?)null);

            // Act
            var result = await _sut.GetDemandaByCodigoAsync(codigo);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrada");
        }

        #endregion

        #region CrearDemandaAsync Tests

        [Fact]
        public async Task CrearDemandaAsync_ConDatosValidos_DebeRetornarSuccess()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                Descripcion = "Descripción de prueba",
                TipoId = 1,
                EstadoId = 1,
                Prioridad = EnumPrioridad.Alta,
                SolicitanteId = 1
            };

            var tipoDomain = DemandaTipo.Cargar(1, "Requerimiento", true);
            var estadoDomain = DemandaEstado.Cargar(1, "Registrada", false, 1);
            var usuarioDomain = Usuario.Cargar(1, "admin", "Administrador", "admin@test.com", "hash", 1, true);

            _tipoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.TipoId, default))
                .ReturnsAsync(tipoDomain);

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync(estadoDomain);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(request.SolicitanteId, default))
                .ReturnsAsync(usuarioDomain);

            _demandaRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Demanda>(), default))
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.CrearDemandaAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("creada exitosamente");
            _demandaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Demanda>(), default), Times.Once);
        }

        [Fact]
        public async Task CrearDemandaAsync_TipoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                TipoId = 999,
                EstadoId = 1,
                SolicitanteId = 1
            };

            _tipoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.TipoId, default))
                .ReturnsAsync((DemandaTipo?)null);

            // Act
            var result = await _sut.CrearDemandaAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("tipo de demanda");
        }

        [Fact]
        public async Task CrearDemandaAsync_EstadoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                TipoId = 1,
                EstadoId = 999,
                SolicitanteId = 1
            };

            var tipoDomain = DemandaTipo.Cargar(1, "Requerimiento", true);

            _tipoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.TipoId, default))
                .ReturnsAsync(tipoDomain);

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync((DemandaEstado?)null);

            // Act
            var result = await _sut.CrearDemandaAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("estado");
        }

        [Fact]
        public async Task CrearDemandaAsync_SolicitanteNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                TipoId = 1,
                EstadoId = 1,
                SolicitanteId = 999
            };

            var tipoDomain = DemandaTipo.Cargar(1, "Requerimiento", true);
            var estadoDomain = DemandaEstado.Cargar(1, "Registrada", false, 1);

            _tipoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.TipoId, default))
                .ReturnsAsync(tipoDomain);

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync(estadoDomain);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(request.SolicitanteId, default))
                .ReturnsAsync((Usuario?)null);

            // Act
            var result = await _sut.CrearDemandaAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("solicitante");
        }

        [Fact]
        public async Task CrearDemandaAsync_ErrorAlGuardar_DebeRetornarError()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                TipoId = 1,
                EstadoId = 1,
                Prioridad = EnumPrioridad.Media,
                SolicitanteId = 1
            };

            var tipoDomain = DemandaTipo.Cargar(1, "Requerimiento", true);
            var estadoDomain = DemandaEstado.Cargar(1, "Registrada", false, 1);
            var usuarioDomain = Usuario.Cargar(1, "admin", "Administrador", "admin@test.com", "hash", 1, true);

            _tipoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.TipoId, default))
                .ReturnsAsync(tipoDomain);

            _estadoRepositoryMock
                .Setup(r => r.GetByIdAsync(request.EstadoId, default))
                .ReturnsAsync(estadoDomain);

            _usuarioRepositoryMock
                .Setup(r => r.GetByIdAsync(request.SolicitanteId, default))
                .ReturnsAsync(usuarioDomain);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(0); // Simula fallo

            // Act
            var result = await _sut.CrearDemandaAsync(request);

            // Assert
            result.IsError.Should().BeTrue();
            result.Message.Should().Contain("Error");
        }

        #endregion

        #region ActualizarDemandaAsync Tests

        [Fact]
        public async Task ActualizarDemandaAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                DemandaId = 1,
                Titulo = "Título Actualizado",
                Descripcion = "Nueva descripción",
                TipoId = 1,
                EstadoId = 2,
                Prioridad = EnumPrioridad.Alta
            };

            var demandaDomain = Demanda.Crear("Título Original", "Descripción Original", 1, 1, EnumPrioridad.Media, 1);

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(request.DemandaId, default))
                .ReturnsAsync(demandaDomain);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.ActualizarDemandaAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("actualizada");
            _demandaRepositoryMock.Verify(r => r.Update(It.IsAny<Demanda>()), Times.Once);
        }

        [Fact]
        public async Task ActualizarDemandaAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                DemandaId = 999,
                Titulo = "Título"
            };

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(request.DemandaId, default))
                .ReturnsAsync((Demanda?)null);

            // Act
            var result = await _sut.ActualizarDemandaAsync(request);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrada");
        }

        #endregion

        #region AsignarDemandaAsync Tests

        [Fact]
        public async Task AsignarDemandaAsync_CuandoExiste_DebeRetornarSuccess()
        {
            // Arrange
            var demandaId = 1;
            var asignadoAId = 2;
            var demandaDomain = Demanda.Crear("Título", "Descripción", 1, 1, EnumPrioridad.Media, 1);

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync(demandaDomain);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.AsignarDemandaAsync(demandaId, asignadoAId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("asignada");
        }

        [Fact]
        public async Task AsignarDemandaAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var demandaId = 999;
            var asignadoAId = 2;

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync((Demanda?)null);

            // Act
            var result = await _sut.AsignarDemandaAsync(demandaId, asignadoAId);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrada");
        }

        #endregion

        #region CerrarDemandaAsync Tests

        [Fact]
        public async Task CerrarDemandaAsync_ConEstadoFinal_DebeRetornarSuccess()
        {
            // Arrange
            var demandaId = 1;
            var demandaDomain = Demanda.Crear("Título", "Descripción", 1, 1, EnumPrioridad.Media, 1);
            var estados = new List<DemandaEstado>
            {
                DemandaEstado.Cargar(1, "Registrada", false, 1),
                DemandaEstado.Cargar(7, "Cerrada", true, 7)
            };

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync(demandaDomain);

            _estadoRepositoryMock
                .Setup(r => r.ListAsync(default))
                .ReturnsAsync(estados);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync(default))
                .ReturnsAsync(1);

            // Act
            var result = await _sut.CerrarDemandaAsync(demandaId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Message.Should().Contain("cerrada");
        }

        [Fact]
        public async Task CerrarDemandaAsync_SinEstadoFinal_DebeRetornarError()
        {
            // Arrange
            var demandaId = 1;
            var demandaDomain = Demanda.Crear("Título", "Descripción", 1, 1, EnumPrioridad.Media, 1);
            var estados = new List<DemandaEstado>
            {
                DemandaEstado.Cargar(1, "Registrada", false, 1),
                DemandaEstado.Cargar(2, "En Proceso", false, 2)
            };

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync(demandaDomain);

            _estadoRepositoryMock
                .Setup(r => r.ListAsync(default))
                .ReturnsAsync(estados);

            // Act
            var result = await _sut.CerrarDemandaAsync(demandaId);

            // Assert
            result.IsError.Should().BeTrue();
            result.Message.Should().Contain("estado final");
        }

        [Fact]
        public async Task CerrarDemandaAsync_CuandoNoExiste_DebeRetornarWarning()
        {
            // Arrange
            var demandaId = 999;

            _demandaRepositoryMock
                .Setup(r => r.GetByIdAsync(demandaId, default))
                .ReturnsAsync((Demanda?)null);

            // Act
            var result = await _sut.CerrarDemandaAsync(demandaId);

            // Assert
            result.IsWarning.Should().BeTrue();
            result.Message.Should().Contain("no encontrada");
        }

        #endregion

        #region GetDemandasAsync Tests

        [Fact]
        public async Task GetDemandasAsync_SinFiltros_DebeRetornarTodas()
        {
            // Arrange
            var demandas = new List<Demanda>
            {
                Demanda.Crear("Demanda 1", "Desc 1", 1, 1, EnumPrioridad.Alta, 1),
                Demanda.Crear("Demanda 2", "Desc 2", 2, 2, EnumPrioridad.Media, 2)
            };

            var demandasResponse = new List<DemandaResponse>
            {
                new DemandaResponse { Titulo = "Demanda 1" },
                new DemandaResponse { Titulo = "Demanda 2" }
            };

            _demandaRepositoryMock
                .Setup(r => r.ListAsync(null, null, null, null, null, default))
                .ReturnsAsync(demandas);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<DemandaResponse>>(demandas))
                .Returns(demandasResponse);

            // Act
            var result = await _sut.GetDemandasAsync();

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetDemandasAsync_ConFiltroSolicitante_DebeAplicarFiltro()
        {
            // Arrange
            var solicitanteId = 1;
            var demandas = new List<Demanda>
            {
                Demanda.Crear("Demanda 1", "Desc 1", 1, 1, EnumPrioridad.Alta, solicitanteId)
            };

            var demandasResponse = new List<DemandaResponse>
            {
                new DemandaResponse { Titulo = "Demanda 1", SolicitanteId = solicitanteId }
            };

            _demandaRepositoryMock
                .Setup(r => r.ListAsync(solicitanteId, null, null, null, null, default))
                .ReturnsAsync(demandas);

            _mapperMock
                .Setup(m => m.Map<IEnumerable<DemandaResponse>>(demandas))
                .Returns(demandasResponse);

            // Act
            var result = await _sut.GetDemandasAsync(solicitanteId: solicitanteId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().HaveCount(1);
            _demandaRepositoryMock.Verify(r => r.ListAsync(solicitanteId, null, null, null, null, default), Times.Once);
        }

        #endregion
    }
}
