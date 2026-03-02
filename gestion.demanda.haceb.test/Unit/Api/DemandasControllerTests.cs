using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gestion.demanda.haceb.test.Unit.Api
{
    /// <summary>
    /// Tests unitarios para DemandasController (API).
    /// SIMPLIFICADO: Casos esenciales para cobertura efectiva.
    /// </summary>
    public class DemandasControllerTests
    {
        private readonly Mock<IDemandaService> _demandaServiceMock;
        private readonly gestion.demanda.haceb.api.Controllers.DemandasController _sut;

        public DemandasControllerTests()
        {
            _demandaServiceMock = new Mock<IDemandaService>();
            _sut = new gestion.demanda.haceb.api.Controllers.DemandasController(_demandaServiceMock.Object);
        }

        #region GetDemandas Tests

        [Fact]
        public async Task GetDemandas_DebeRetornar200ConLista()
        {
            // Arrange
            var demandas = new List<DemandaResponse>
            {
                new DemandaResponse { DemandaId = 1, Titulo = "Demanda 1" },
                new DemandaResponse { DemandaId = 2, Titulo = "Demanda 2" }
            };

            _demandaServiceMock
                .Setup(s => s.GetDemandasAsync(null, null, null, null, null))
                .ReturnsAsync(Result<IEnumerable<DemandaResponse>>.Success(demandas, "OK"));

            // Act
            var actionResult = await _sut.GetDemandas();

            // Assert
            var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeAssignableTo<IEnumerable<DemandaResponse>>().Subject;
            returnValue.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetDemandas_CuandoError_DebeRetornar400()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.GetDemandasAsync(null, null, null, null, null))
                .ReturnsAsync(Result<IEnumerable<DemandaResponse>>.Error("Error"));

            // Act
            var actionResult = await _sut.GetDemandas();

            // Assert
            actionResult.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region GetDemanda Tests

        [Fact]
        public async Task GetDemanda_CuandoExiste_DebeRetornar200()
        {
            // Arrange
            var demandaId = 1;

            _demandaServiceMock
                .Setup(s => s.GetDemandaByIdAsync(demandaId))
                .ReturnsAsync(Result<DemandaResponse>.Success(
                    new DemandaResponse { DemandaId = demandaId, Titulo = "Test" }, "OK"));

            // Act
            var actionResult = await _sut.GetDemanda(demandaId);

            // Assert
            var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
            var returnValue = okResult.Value.Should().BeOfType<DemandaResponse>().Subject;
            returnValue.DemandaId.Should().Be(demandaId);
        }

        [Fact]
        public async Task GetDemanda_CuandoNoExiste_DebeRetornar404()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.GetDemandaByIdAsync(999))
                .ReturnsAsync(Result<DemandaResponse>.Warning("Demanda no encontrada"));

            // Act
            var actionResult = await _sut.GetDemanda(999);

            // Assert
            actionResult.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region CrearDemanda Tests

        [Fact]
        public async Task CrearDemanda_ConDatosValidos_DebeRetornar201()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                TipoId = 1,
                EstadoId = 1,
                SolicitanteId = 1,
                Prioridad = EnumPrioridad.Media
            };

            _demandaServiceMock
                .Setup(s => s.CrearDemandaAsync(request))
                .ReturnsAsync(Result.Success("Demanda creada"));

            // Act
            var actionResult = await _sut.CrearDemanda(request);

            // Assert
            var createdResult = actionResult.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        }

        [Fact]
        public async Task CrearDemanda_ConDatosInvalidos_DebeRetornar400()
        {
            // Arrange
            var request = new DemandaRequestDto { Titulo = "Test", TipoId = 999 };

            _demandaServiceMock
                .Setup(s => s.CrearDemandaAsync(request))
                .ReturnsAsync(Result.Warning("El tipo no existe"));

            // Act
            var actionResult = await _sut.CrearDemanda(request);

            // Assert
            actionResult.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region ActualizarDemanda Tests

        [Fact]
        public async Task ActualizarDemanda_CuandoExiste_DebeRetornar200()
        {
            // Arrange
            var demandaId = 1;
            var request = new DemandaRequestDto { Titulo = "Actualizado" };

            _demandaServiceMock
                .Setup(s => s.ActualizarDemandaAsync(It.Is<DemandaRequestDto>(r => r.DemandaId == demandaId)))
                .ReturnsAsync(Result.Success("OK"));

            // Act
            var actionResult = await _sut.ActualizarDemanda(demandaId, request);

            // Assert
            actionResult.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task ActualizarDemanda_CuandoNoExiste_DebeRetornar404()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.ActualizarDemandaAsync(It.IsAny<DemandaRequestDto>()))
                .ReturnsAsync(Result.Warning("Demanda no encontrada"));

            // Act
            var actionResult = await _sut.ActualizarDemanda(999, new DemandaRequestDto());

            // Assert
            actionResult.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region AsignarDemanda Tests

        [Fact]
        public async Task AsignarDemanda_CuandoExiste_DebeRetornar200()
        {
            // Arrange
            var demandaId = 1;
            var request = new gestion.demanda.haceb.api.DTOs.AsignarDemandaDto { AsignadoAId = 2 };

            _demandaServiceMock
                .Setup(s => s.AsignarDemandaAsync(demandaId, 2))
                .ReturnsAsync(Result.Success("Demanda asignada"));

            // Act
            var actionResult = await _sut.AsignarDemanda(demandaId, request);

            // Assert
            actionResult.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task AsignarDemanda_CuandoNoExiste_DebeRetornar404()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.AsignarDemandaAsync(999, 2))
                .ReturnsAsync(Result.Warning("Demanda no encontrada"));

            // Act
            var actionResult = await _sut.AsignarDemanda(999, new gestion.demanda.haceb.api.DTOs.AsignarDemandaDto { AsignadoAId = 2 });

            // Assert
            actionResult.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region CerrarDemanda Tests

        [Fact]
        public async Task CerrarDemanda_CuandoExiste_DebeRetornar200()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.CerrarDemandaAsync(1))
                .ReturnsAsync(Result.Success("Demanda cerrada"));

            // Act
            var actionResult = await _sut.CerrarDemanda(1);

            // Assert
            actionResult.Should().BeOfType<OkObjectResult>();
        }

        [Fact]
        public async Task CerrarDemanda_CuandoNoExiste_DebeRetornar404()
        {
            // Arrange
            _demandaServiceMock
                .Setup(s => s.CerrarDemandaAsync(999))
                .ReturnsAsync(Result.Warning("Demanda no encontrada"));

            // Act
            var actionResult = await _sut.CerrarDemanda(999);

            // Assert
            actionResult.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion
    }
}
