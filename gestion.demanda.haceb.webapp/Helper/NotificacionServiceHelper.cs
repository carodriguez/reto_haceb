using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace gestion.demanda.haceb.webapp.Helper
{
    /// <summary>
    /// Interfaz para manejar notificaciones mediante TempData (SweetAlert2).
    /// </summary>
    public interface INotificacionServiceHelper
    {
        /// <summary>
        /// Inserta en TempData una notificación tipo toast (SweetAlert2).
        /// </summary>
        /// <param name="Title">Título de la notificación.</param>
        /// <param name="Message">Mensaje de la notificación.</param>
        /// <param name="Position">Posición en la pantalla.</param>
        /// <param name="IconType">Tipo de icono (success, error, ...).</param>
        /// <param name="Timer">Tiempo en milisegundos para autocerrar (0 para deshabilitar).</param>
        ITempDataDictionary ToastNotification(string Title, string Message, NotificationPosition Position, NotificationType IconType, int Timer);

        /// <summary>
        /// Inserta en TempData una notificación personalizada (SweetAlert2) con opciones avanzadas.
        /// </summary>
        /// <param name="msj">Texto del mensaje.</param>
        /// <param name="type">Tipo de notificación (enum).</param>
        /// <param name="position">Posición en la pantalla.</param>
        /// <param name="title">Título opcional.</param>
        /// <param name="showConfirmButton">Indica si se muestra botón de confirmar.</param>
        /// <param name="timer">Tiempo en milisegundos para autocerrar (0 para deshabilitar).</param>
        /// <param name="toast">Indica si la notificación es toast (true) o modal (false).</param>
        ITempDataDictionary CustomNotification(string msj, NotificationType type, NotificationPosition position, string title, bool showConfirmButton, int timer, bool toast);
    }

    /// <summary>
    /// Implementación de <see cref="INotificacionServiceHelper"/> que escribe el script
    /// de SweetAlert2 en TempData bajo la clave "notification".
    /// </summary>
    public class NotificacionServiceHelper : INotificacionServiceHelper
    {
        private const string TempDataKey = "notification";
        private readonly ITempDataDictionary _tempData;

        /// <summary>
        /// Crea una instancia de <see cref="NotificacionServiceHelper"/>.
        /// </summary>
        /// <param name="httpContextAccessor">Acceso al HttpContext.</param>
        /// <param name="tempDataDictionaryFactory">Factory para obtener TempData.</param>
        public NotificacionServiceHelper(IHttpContextAccessor httpContextAccessor, ITempDataDictionaryFactory tempDataDictionaryFactory)
        {
            if (httpContextAccessor == null) throw new ArgumentNullException(nameof(httpContextAccessor));
            if (tempDataDictionaryFactory == null) throw new ArgumentNullException(nameof(tempDataDictionaryFactory));

            var httpContext = httpContextAccessor.HttpContext
                              ?? throw new ArgumentNullException(nameof(httpContextAccessor), "HttpContext no disponible.");

            _tempData = tempDataDictionaryFactory.GetTempData(httpContext)
                        ?? throw new ArgumentNullException(nameof(tempDataDictionaryFactory), "No se pudo obtener ITempDataDictionary.");
        }

        /// <summary>
        /// Crea una notificación básica (invocación simple a Swal.fire).
        /// Mantiene la misma salida que la implementación original.
        /// </summary>
        /// <param name="msj">Mensaje a mostrar.</param>
        /// <param name="type">Tipo de notificación.</param>
        /// <param name="title">Título opcional.</param>
        public void BasicNotification(string msj, NotificationType type, string title = "")
        {
            _tempData[TempDataKey] = $"Swal.fire('{title}','{msj}', '{GetSwalType(type)}')";
        }

        /// <summary>
        /// Inserta en TempData un script para una notificación personalizada de SweetAlert2.
        /// El parámetro <paramref name="timer"/> con valor 0 indica que se deshabilita el auto-close.
        /// </summary>
        /// <param name="msj">Texto del mensaje.</param>
        /// <param name="type">Tipo de notificación (enum).</param>
        /// <param name="position">Posición de la notificación en pantalla.</param>
        /// <param name="title">Título opcional.</param>
        /// <param name="showConfirmButton">Mostrar botón confirmar.</param>
        /// <param name="timer">Tiempo en milisegundos para autocierrre (0 = deshabilitado).</param>
        /// <param name="toast">Indica si la notificación será un toast.</param>
        /// <returns>El ITempDataDictionary usado (mismo que _tempData).</returns>
        public ITempDataDictionary CustomNotification(string msj, NotificationType type, NotificationPosition position, string title = "", bool showConfirmButton = false, int timer = 2000, bool toast = true)
        {
            string pos = GetSwalPosition(position);
            string swalType = GetSwalType(type);

            _tempData[TempDataKey] =
                $"Swal.fire({{ customClass: {{ confirmButton: 'btn btn-primary', cancelButton: 'btn btn-danger' }}," +
                $" position: '{pos}', icon: '{swalType}', title: '{title}', text: '{msj}', showConfirmButton: {showConfirmButton.ToString().ToLower()}" +
                $", confirmButtonColor: '#4F0DA2', toast: {toast.ToString().ToLower()}, timer: {timer} }});";

            return _tempData;
        }

        /// <summary>
        /// Inserta en TempData un script para una notificación tipo toast (estilo compacto).
        /// Mantiene la misma salida que la implementación original.
        /// </summary>
        /// <param name="Title">Título de la notificación.</param>
        /// <param name="Message">Mensaje de la notificación.</param>
        /// <param name="Position">Posición de la notificación.</param>
        /// <param name="IconType">Tipo de icono.</param>
        /// <param name="timer">Tiempo en milisegundos para autocerrar (0 = deshabilitado).</param>
        /// <returns>El ITempDataDictionary usado (mismo que _tempData).</returns>
        public ITempDataDictionary ToastNotification(string Title, string Message, NotificationPosition Position, NotificationType IconType, int timer = 2000)
        {
            string type = GetSwalType(IconType);
            string pos = GetSwalPosition(Position);

            _tempData[TempDataKey] = "Swal.fire({" +
                                    "toast: true," +
                                    $"position: '{pos}'," +
                                    $"icon: '{type}'," +
                                    $"title: '{Title}'," +
                                    $"text: '{Message}'," +
                                    "color: 'white'," +
                                    "background: '#292b2c'," +
                                    "showConfirmButton: false," +
                                    $"timer: '{timer}'," +
                                    "timerProgressBar: true" +
                                    "})";

            return _tempData;
        }

        #region Helpers privados

        /// <summary>
        /// Convierte <see cref="NotificationType"/> a la cadena esperada por SweetAlert2.
        /// </summary>
        private static string GetSwalType(NotificationType type) =>
            type switch
            {
                NotificationType.Success => "success",
                NotificationType.Error => "error",
                NotificationType.Info => "info",
                NotificationType.Warning => "warning",
                NotificationType.Question => "question",
                _ => throw new ArgumentException("Tipo de notificación no válido.", nameof(type)),
            };

        /// <summary>
        /// Convierte <see cref="NotificationPosition"/> a la cadena esperada por SweetAlert2.
        /// </summary>
        private static string GetSwalPosition(NotificationPosition position) =>
            position switch
            {
                NotificationPosition.Top => "top",
                NotificationPosition.TopStart => "top-start",
                NotificationPosition.TopEnd => "top-end",
                NotificationPosition.Center => "center",
                NotificationPosition.CenterStart => "center-start",
                NotificationPosition.CenterEnd => "center-end",
                NotificationPosition.Bottom => "bottom",
                NotificationPosition.BottomStart => "bottom-start",
                NotificationPosition.BottomEnd => "bottom-end",
                _ => throw new ArgumentException("Posición de notificación no válida.", nameof(position)),
            };

        #endregion
    }

    /// <summary>
    /// Tipos de notificación compatibles con SweetAlert2.
    /// </summary>
    public enum NotificationType
    {
        Success,
        Error,
        Info,
        Warning,
        Question
    }

    /// <summary>
    /// Posiciones soportadas por SweetAlert2 para mostrar la notificación.
    /// </summary>
    public enum NotificationPosition
    {
        Top,
        TopStart,
        TopEnd,
        Center,
        CenterStart,
        CenterEnd,
        Bottom,
        BottomStart,
        BottomEnd
    }
}
