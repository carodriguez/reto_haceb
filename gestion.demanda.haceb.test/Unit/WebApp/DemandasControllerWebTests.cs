using gestion.demanda.haceb.webapp.Controllers;
using gestion.demanda.haceb.webapp.DTOs.Demanda;
using gestion.demanda.haceb.webapp.Helper;
using gestion.demanda.haceb.webapp.Services;
using gestion.demanda.haceb.webapp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;

namespace gestion.demanda.haceb.test.Unit.WebApp
{
    /// <summary>
    /// Tests unitarios para DemandasController (WebApp MVC).
    /// Se MOCKEAN: IApiClient, IUsuarioServiceHelper, INotificacionServiceHelper.
    /// Se TESTEA el comportamiento del controlador MVC.
    /// </summary>
    public class DemandasControllerWebTests
    {
        private readonly Mock<IApiClient> _apiClientMock;
        private readonly Mock<IUsuarioServiceHelper> _usuarioHelperMock;
        private readonly Mock<INotificacionServiceHelper> _notificacionMock;
        private readonly Mock<ILogger<DemandasController>> _loggerMock;
        private readonly DemandasController _sut;

        public DemandasControllerWebTests()
        {
            _apiClientMock = new Mock<IApiClient>();
            _usuarioHelperMock = new Mock<IUsuarioServiceHelper>();
            _notificacionMock = new Mock<INotificacionServiceHelper>();
            _loggerMock = new Mock<ILogger<DemandasController>>();

            _sut = new DemandasController(
                _apiClientMock.Object,
                _usuarioHelperMock.Object,
                _notificacionMock.Object,
                _loggerMock.Object);
        }

        #region Index Tests

        [Fact]
        public void Index_DebeRetornarView()
        {
            // Act
            var result = _sut.Index();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        #endregion

        #region GetDemandas Tests

        [Fact]
        public async Task GetDemandas_CuandoApiRespondeOk_DebeRetornarJsonConDatos()
        {
            // Arrange
            var demandas = new List<object>
            {
                new { DemandaId = 1, Titulo = "Demanda 1" },
                new { DemandaId = 2, Titulo = "Demanda 2" }
            };

            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<object>>("api/Demandas", default))
                .ReturnsAsync(ApiResponse<IEnumerable<object>>.Success(demandas, "OK"));

            // Act
            var result = await _sut.GetDemandas();

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            value.Should().NotBeNull();
            
            // Verificar estructura del JSON
            var isSuccess = value!.GetType().GetProperty("isSuccess")?.GetValue(value);
            isSuccess.Should().Be(true);
        }

        [Fact]
        public async Task GetDemandas_CuandoApiRespondeWarning_DebeRetornarJsonConWarning()
        {
            // Arrange
            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<object>>("api/Demandas", default))
                .ReturnsAsync(ApiResponse<IEnumerable<object>>.NotFound("No hay demandas"));

            // Act
            var result = await _sut.GetDemandas();

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            var isWarning = value!.GetType().GetProperty("isWarning")?.GetValue(value);
            isWarning.Should().Be(true);
        }

        [Fact]
        public async Task GetDemandas_CuandoApiRespondeError_DebeRetornarJsonConError()
        {
            // Arrange
            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<object>>("api/Demandas", default))
                .ReturnsAsync(ApiResponse<IEnumerable<object>>.Error("Error de conexión"));

            // Act
            var result = await _sut.GetDemandas();

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            var isError = value!.GetType().GetProperty("isError")?.GetValue(value);
            isError.Should().Be(true);
        }

        #endregion

        #region CrearDemanda (GET) Tests

        [Fact]
        public async Task CrearDemanda_Get_DebeRetornarViewConViewModel()
        {
            // Arrange
            var tipos = new List<DemandaTipoResponseDto>
            {
                new DemandaTipoResponseDto { TipoId = 1, Nombre = "Requerimiento" }
            };
            var estados = new List<DemandaEstadoResponseDto>
            {
                new DemandaEstadoResponseDto { EstadoId = 1, Nombre = "Registrada", EsFinal = false, Orden = 1 }
            };

            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<DemandaTipoResponseDto>>("api/DemandaTipos", default))
                .ReturnsAsync(ApiResponse<IEnumerable<DemandaTipoResponseDto>>.Success(tipos, "OK"));

            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<DemandaEstadoResponseDto>>("api/DemandaEstados", default))
                .ReturnsAsync(ApiResponse<IEnumerable<DemandaEstadoResponseDto>>.Success(estados, "OK"));

            // Act
            var result = await _sut.CrearDemanda();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeOfType<CrearDemandaVM>().Subject;
            model.Tipos.Should().HaveCount(1);
            model.Estados.Should().HaveCount(1);
            model.EstadoId.Should().Be(1);
        }

        [Fact]
        public async Task CrearDemanda_Get_CuandoApisFallan_DebeRetornarViewConListasVacias()
        {
            // Arrange
            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<DemandaTipoResponseDto>>("api/DemandaTipos", default))
                .ReturnsAsync(ApiResponse<IEnumerable<DemandaTipoResponseDto>>.Error("Error"));

            _apiClientMock
                .Setup(c => c.GetAsync<IEnumerable<DemandaEstadoResponseDto>>("api/DemandaEstados", default))
                .ReturnsAsync(ApiResponse<IEnumerable<DemandaEstadoResponseDto>>.Error("Error"));

            // Act
            var result = await _sut.CrearDemanda();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeOfType<CrearDemandaVM>().Subject;
            model.Tipos.Should().BeEmpty();
            model.Estados.Should().BeEmpty();
        }

        #endregion

        #region CrearDemanda (POST) Tests

        [Fact]
        public async Task CrearDemanda_Post_ConDatosValidos_DebeRedirigrAIndex()
        {
            // Arrange
            var request = new DemandaRequestDto
            {
                Titulo = "Nueva Demanda",
                Descripcion = "Descripción",
                TipoId = 1,
                EstadoId = 1,
                Prioridad = gestion.demanda.haceb.webapp.Enums.EnumPrioridad.Media
            };

            _usuarioHelperMock
                .Setup(u => u.GetUsuarioIdAutenticado())
                .Returns(1);

            _apiClientMock
                .Setup(c => c.PostAsync("api/Demandas", It.IsAny<DemandaRequestDto>(), default))
                .ReturnsAsync(ApiResponse.Success("Demanda creada"));

            _notificacionMock
                .Setup(n => n.ToastNotification(
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<NotificationPosition>(), It.IsAny<NotificationType>(), It.IsAny<int>()))
                .Returns((ITempDataDictionary)null!);

            // Act
            var result = await _sut.CrearDemanda(request);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be("Index");
        }

        [Fact]
        public async Task CrearDemanda_Post_ConRequestNull_DebeRedirigrAIndexConError()
        {
            // Arrange
            _notificacionMock
                .Setup(n => n.ToastNotification(
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<NotificationPosition>(), It.IsAny<NotificationType>(), It.IsAny<int>()))
                .Returns((ITempDataDictionary)null!);

            // Act
            var result = await _sut.CrearDemanda(null!);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be("Index");
            
            _notificacionMock.Verify(n => n.ToastNotification(
                "Error", It.IsAny<string>(),
                NotificationPosition.Bottom, NotificationType.Error, 3000), Times.Once);
        }

        [Fact]
        public async Task CrearDemanda_Post_CuandoApiFalla_DebeRedirigrAIndexConError()
        {
            // Arrange
            var request = new DemandaRequestDto { Titulo = "Test", TipoId = 1, EstadoId = 1 };

            _usuarioHelperMock
                .Setup(u => u.GetUsuarioIdAutenticado())
                .Returns(1);

            _apiClientMock
                .Setup(c => c.PostAsync("api/Demandas", It.IsAny<DemandaRequestDto>(), default))
                .ReturnsAsync(ApiResponse.Error("Error al crear la demanda"));

            _notificacionMock
                .Setup(n => n.ToastNotification(
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<NotificationPosition>(), It.IsAny<NotificationType>(), It.IsAny<int>()))
                .Returns((ITempDataDictionary)null!);

            // Act
            var result = await _sut.CrearDemanda(request);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be("Index");
            
            _notificacionMock.Verify(n => n.ToastNotification(
                "Error", It.IsAny<string>(),
                NotificationPosition.Bottom, NotificationType.Error, 3000), Times.Once);
        }

        [Fact]
        public async Task CrearDemanda_Post_DebeAsignarSolicitanteIdDesdeUsuarioAutenticado()
        {
            // Arrange
            var request = new DemandaRequestDto { Titulo = "Test", TipoId = 1, EstadoId = 1 };
            DemandaRequestDto? capturedRequest = null;

            _usuarioHelperMock
                .Setup(u => u.GetUsuarioIdAutenticado())
                .Returns(42);

            _apiClientMock
                .Setup(c => c.PostAsync("api/Demandas", It.IsAny<DemandaRequestDto>(), default))
                .Callback<string, DemandaRequestDto, CancellationToken>((_, r, _) => capturedRequest = r)
                .ReturnsAsync(ApiResponse.Success("OK"));

            _notificacionMock
                .Setup(n => n.ToastNotification(
                    It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<NotificationPosition>(), It.IsAny<NotificationType>(), It.IsAny<int>()))
                .Returns((ITempDataDictionary)null!);

            // Act
            await _sut.CrearDemanda(request);

            // Assert
            capturedRequest.Should().NotBeNull();
            capturedRequest!.SolicitanteId.Should().Be(42);
        }

        #endregion

        #region CerrarDemanda Tests

        [Fact]
        public async Task CerrarDemanda_CuandoApiRespondeOk_DebeRetornarJsonSuccess()
        {
            // Arrange
            var demandaId = 1;

            _apiClientMock
                .Setup(c => c.PatchAsync<object>($"api/Demandas/{demandaId}/cerrar", It.IsAny<object>(), default))
                .ReturnsAsync(ApiResponse.Success("Demanda cerrada"));

            // Act
            var result = await _sut.CerrarDemanda(demandaId);

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            var isSuccess = value!.GetType().GetProperty("isSuccess")?.GetValue(value);
            isSuccess.Should().Be(true);
        }

        [Fact]
        public async Task CerrarDemanda_CuandoApiRespondeWarning_DebeRetornarJsonWarning()
        {
            // Arrange
            var demandaId = 999;

            _apiClientMock
                .Setup(c => c.PatchAsync<object>($"api/Demandas/{demandaId}/cerrar", It.IsAny<object>(), default))
                .ReturnsAsync(ApiResponse.NotFound("Demanda no encontrada"));

            // Act
            var result = await _sut.CerrarDemanda(demandaId);

            // Assert
            var jsonResult = result.Should().BeOfType<JsonResult>().Subject;
            var value = jsonResult.Value;
            var isWarning = value!.GetType().GetProperty("isWarning")?.GetValue(value);
            isWarning.Should().Be(true);
        }

        #endregion

        #region GetDetallePartial Tests

        [Fact]
        public async Task GetDetallePartial_CuandoExiste_DebeRetornarPartialViewConModelo()
        {
            // Arrange
            var demandaId = 1;
            var demanda = new DemandaResponseDto
            {
                DemandaId = demandaId,
                Codigo = "DEM-2025-000001",
                Titulo = "Test Demanda",
                Descripcion = "Descripción test",
                TipoNombre = "Requerimiento",
                EstadoNombre = "Registrada",
                PrioridadNombre = "Media",
                SolicitanteNombre = "Usuario Test",
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            };

            _apiClientMock
                .Setup(c => c.GetAsync<DemandaResponseDto>($"api/Demandas/{demandaId}", default))
                .ReturnsAsync(ApiResponse<DemandaResponseDto>.Success(demanda, "OK"));

            // Act
            var result = await _sut.GetDetallePartial(demandaId);

            // Assert
            var partialResult = result.Should().BeOfType<PartialViewResult>().Subject;
            partialResult.ViewName.Should().Be("_DetallesDemandaPartial");
            
            var model = partialResult.Model.Should().BeOfType<DemandaDetalleVM>().Subject;
            model.DemandaId.Should().Be(demandaId);
            model.Codigo.Should().Be("DEM-2025-000001");
            model.Titulo.Should().Be("Test Demanda");
        }

        [Fact]
        public async Task GetDetallePartial_CuandoNoExiste_DebeRetornarErrorPartial()
        {
            // Arrange
            var demandaId = 999;

            _apiClientMock
                .Setup(c => c.GetAsync<DemandaResponseDto>($"api/Demandas/{demandaId}", default))
                .ReturnsAsync(ApiResponse<DemandaResponseDto>.NotFound("Demanda no encontrada"));

            // Act
            var result = await _sut.GetDetallePartial(demandaId);

            // Assert
            var partialResult = result.Should().BeOfType<PartialViewResult>().Subject;
            partialResult.ViewName.Should().Be("_ErrorPartial");
        }

        #endregion
    }
}
