using gestion.demanda.haceb.webapp.DTOs.Demanda;
using gestion.demanda.haceb.webapp.Helper;
using gestion.demanda.haceb.webapp.Services;
using gestion.demanda.haceb.webapp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace gestion.demanda.haceb.webapp.Controllers
{
    public class DemandasController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IUsuarioServiceHelper _usuarioHelper;
        private readonly INotificacionServiceHelper _notificacionServiceHelper;
        private readonly ILogger<DemandasController> _logger;

        public DemandasController(IApiClient apiClient, IUsuarioServiceHelper usuarioHelper, INotificacionServiceHelper notificacionServiceHelper, ILogger<DemandasController> logger)
        {
            _apiClient = apiClient;
            _usuarioHelper = usuarioHelper;
            _notificacionServiceHelper = notificacionServiceHelper;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Endpoint para DataTable: obtiene la lista de demandas desde la API y devuelve un JSON con la estructura esperada.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDemandas()
        {
            var resp = await _apiClient.GetAsync<IEnumerable<object>>("api/Demandas");

            if (resp.IsSuccess)
            {
                return Json(new
                {
                    isSuccess = true,
                    value = resp.Data,
                    message = resp.Message
                });
            }

            if (resp.IsWarning)
            {
                _logger.LogWarning("GetDemandas warning: {Message}", resp.Message);
                return Json(new
                {
                    isWarning = true,
                    message = resp.Message,
                    value = Array.Empty<object>()
                });
            }

            _logger.LogError("GetDemandas error: {Message}", resp.Message);
            return Json(new
            {
                isError = true,
                message = resp.Message,
                value = Array.Empty<object>()
            });
        }

        /// <summary>
        /// Crear demanda: muestra el formulario.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CrearDemanda()
        {
            // Cargar tipos de demanda
            var respDemandaTipos = await _apiClient.GetAsync<IEnumerable<DemandaTipoResponseDto>>("api/DemandaTipos");

            // Cargar estados de demanda
            var respDemandaEstados = await _apiClient.GetAsync<IEnumerable<DemandaEstadoResponseDto>>("api/DemandaEstados");

            CrearDemandaVM crearDemandaVM = new CrearDemandaVM
            {
                Tipos = respDemandaTipos.IsSuccess 
                    ? respDemandaTipos.Data?.ToList() ?? new List<DemandaTipoResponseDto>() 
                    : new List<DemandaTipoResponseDto>(),
                Estados = respDemandaEstados.IsSuccess 
                    ? respDemandaEstados.Data?.Where(e => !e.EsFinal).OrderBy(e => e.Orden).ToList() ?? new List<DemandaEstadoResponseDto>() 
                    : new List<DemandaEstadoResponseDto>(),
                EstadoId = 1 // Estado inicial por defecto: "Registrada"
            };

            return View(crearDemandaVM);
        }

        /// <summary>
        /// Crear demanda: proxy hacia POST /api/Demandas
        /// Recibe formulario tradicional y redirige al Index.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearDemanda(DemandaRequestDto request)
        {
            if (request == null)
            {
                _logger.LogWarning("CrearDemanda: request null");
                _notificacionServiceHelper.ToastNotification("Error", "Datos de la demanda inválidos.",
                    NotificationPosition.Bottom, NotificationType.Error, 3000);
                return RedirectToAction("Index");
            }

            // Normalizaciones mínimas
            request.Titulo = request.Titulo?.Trim();
            request.Descripcion = request.Descripcion?.Trim();
            request.SolicitanteId = _usuarioHelper.GetUsuarioIdAutenticado();

            var resp = await _apiClient.PostAsync("api/Demandas", request);

            if (resp.IsWarning || resp.IsError)

            {
                _logger.LogWarning("CrearDemanda error: {Message}", resp.Message);
                _notificacionServiceHelper.ToastNotification("Error", resp.Message ?? "Error al crear la demanda.",
                    NotificationPosition.Bottom, NotificationType.Error, 3000);
                return RedirectToAction("Index");
            }

            _notificacionServiceHelper.ToastNotification("Éxito", "Demanda creada exitosamente.",
                NotificationPosition.Bottom, NotificationType.Success, 2000);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Cerrar demanda: proxy hacia PATCH /api/Demandas/{id}/cerrar
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CerrarDemanda(int demandaId)
        {
            // La API no requiere body; enviamos objeto vacío
            var resp = await _apiClient.PatchAsync<object>($"api/Demandas/{demandaId}/cerrar", new { });

            if (resp.IsSuccess)
                return Json(new { isSuccess = true, message = resp.Message });

            if (resp.IsWarning)
                return Json(new { isWarning = true, message = resp.Message });

            return Json(new { isError = true, message = resp.Message });
        }

        /// <summary>
        /// Obtiene la vista parcial con el detalle de una demanda para mostrar en modal.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDetallePartial(int demandaId)
        {
            var resp = await _apiClient.GetAsync<DemandaResponseDto>($"api/Demandas/{demandaId}");

            if (!resp.IsSuccess || resp.Data == null)
            {
                return PartialView("_ErrorPartial", resp.Message ?? "No se pudo obtener la demanda.");
            }

            var vm = new DemandaDetalleVM
            {
                DemandaId = resp.Data.DemandaId,
                Codigo = resp.Data.Codigo ?? "",
                Titulo = resp.Data.Titulo ?? "",
                Descripcion = resp.Data.Descripcion,
                TipoNombre = resp.Data.TipoNombre ?? "",
                EstadoNombre = resp.Data.EstadoNombre ?? "",
                PrioridadNombre = resp.Data.PrioridadNombre ?? "",
                SolicitanteNombre = resp.Data.SolicitanteNombre ?? "",
                AsignadoANombre = resp.Data.AsignadoANombre,
                FechaCreacion = resp.Data.FechaCreacion,
                FechaActualizacion = resp.Data.FechaActualizacion,
                FechaCierre = resp.Data.FechaCierre
            };

            return PartialView("_DetallesDemandaPartial", vm);
        }
    }
}
