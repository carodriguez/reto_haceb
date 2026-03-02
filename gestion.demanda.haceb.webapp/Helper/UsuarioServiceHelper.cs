using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace gestion.demanda.haceb.webapp.Helper
{
    /// <summary>
    /// Proporciona utilidades para obtener información del usuario autenticado
    /// a partir del <see cref="HttpContext"/> (claims).
    /// </summary>
    public interface IUsuarioServiceHelper
    {
        /// <summary>
        /// Obtiene el identificador del usuario autenticado.
        /// </summary>
        /// <returns>
        /// El valor del claim <see cref="ClaimTypes.NameIdentifier"/> convertido a <see cref="int"/>.
        /// Devuelve 0 si el usuario no está autenticado o el claim no existe / no es un entero válido.
        /// </returns>
        int GetUsuarioIdAutenticado();

        /// <summary>
        /// Obtiene el identificador del rol asociado al usuario autenticado.
        /// </summary>
        /// <returns>
        /// El valor del claim con tipo "RolModelId" convertido a <see cref="int"/>.
        /// Devuelve 0 si el usuario no está autenticado o el claim no existe / no es un entero válido.
        /// </returns>
        int GetRolIdAutenticado();
    }

    /// <summary>
    /// Implementación de <see cref="IUsuarioServiceHelper"/> que lee claims desde
    /// el <see cref="HttpContext"/> expuesto por <see cref="IHttpContextAccessor"/>.
    /// </summary>
    /// <remarks>
    /// - Clase sellada y sin estado entre llamadas; segura para su uso en DI de ASP.NET Core.
    /// - No lanza excepciones por ausencia de HttpContext, usuario no autenticado o claims faltantes;
    ///   en esos casos los métodos públicos retornan 0.
    /// </remarks>
    public sealed class UsuarioServiceHelper : IUsuarioServiceHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Crea una nueva instancia que usa <paramref name="httpContextAccessor"/> para acceder a los claims.
        /// </summary>
        /// <param name="httpContextAccessor">Proveedor del <see cref="HttpContext"/> actual.</param>
        /// <exception cref="ArgumentNullException">Si <paramref name="httpContextAccessor"/> es null.</exception>
        public UsuarioServiceHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        /// <summary>
        /// Obtiene la identidad de claims del usuario actual, o null si no está disponible.
        /// </summary>
        private ClaimsIdentity? GetIdentity()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity as ClaimsIdentity;
        }

        /// <summary>
        /// Busca y devuelve el valor del claim indicado.
        /// </summary>
        /// <param name="claimType">Tipo del claim a buscar (p. ej. <see cref="ClaimTypes.NameIdentifier"/>).</param>
        /// <returns>El valor del claim si existe y el usuario está autenticado; en otro caso null.</returns>
        private string? GetClaimValue(string claimType)
        {
            var identity = GetIdentity();
            if (identity is null || !identity.IsAuthenticated)
                return null;

            // Preferir FindFirst; si no existe, buscar ignorando mayúsculas/minúsculas para mayor tolerancia.
            return identity.FindFirst(claimType)?.Value
                ?? identity.Claims.FirstOrDefault(c => string.Equals(c.Type, claimType, StringComparison.OrdinalIgnoreCase))?.Value;
        }

        /// <summary>
        /// Devuelve el Id del usuario autenticado (claim <see cref="ClaimTypes.NameIdentifier"/>).
        /// </summary>
        /// <returns>Id como entero, o 0 si no está autenticado o el claim no es válido.</returns>
        public int GetUsuarioIdAutenticado()
        {
            var value = GetClaimValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : 0;
        }

        /// <summary>
        /// Devuelve el Id del rol del usuario autenticado (claim "RolModelId").
        /// </summary>
        /// <returns>Id del rol como entero, o 0 si no está autenticado o el claim no es válido.</returns>
        public int GetRolIdAutenticado()
        {
            var value = GetClaimValue("RolModelId");
            return int.TryParse(value, out var rolId) ? rolId : 0;
        }
    }
}

