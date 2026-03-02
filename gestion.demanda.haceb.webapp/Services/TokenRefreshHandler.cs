using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace gestion.demanda.haceb.webapp.Services;

/// <summary>
/// DelegatingHandler que intercepta respuestas 401, intenta refrescar el token usando
/// el refresh token almacenado en sesión y reintenta la petición original.
/// </summary>
public class TokenRefreshHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<TokenRefreshHandler> _logger;
    private static readonly SemaphoreSlim _refreshLock = new(1, 1);

    private const string AccessTokenKey = "JwtToken";
    private const string RefreshTokenKey = "RefreshToken";

    public TokenRefreshHandler(
        IHttpContextAccessor httpContextAccessor,
        IHttpClientFactory httpClientFactory,
        ILogger<TokenRefreshHandler> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;


        string? originalToken = null;
        if (httpContext != null)
        {
            originalToken = httpContext.Session.GetString(AccessTokenKey);
            if (!string.IsNullOrWhiteSpace(originalToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", originalToken);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        // Si no hay contexto o no hay refresh token, devolvemos la respuesta 401
        var ctx = _httpContextAccessor.HttpContext;
        if (ctx == null)
            return response;

        var refreshToken = ctx.Session.GetString(RefreshTokenKey);
        if (string.IsNullOrWhiteSpace(refreshToken))
            return response;

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            // Puede que otro hilo ya haya refrescado el token; reintentar solo si cambió
            var currentToken = ctx.Session.GetString(AccessTokenKey);
            if (!string.IsNullOrWhiteSpace(currentToken) && currentToken != originalToken)
            {
                response.Dispose();
                var retryWithNew = await CloneHttpRequestMessageAsync(request);
                retryWithNew.Headers.Authorization = new AuthenticationHeaderValue("Bearer", currentToken);
                return await base.SendAsync(retryWithNew, cancellationToken);
            }

            // Construir request de refresh relativo al host de la petición original
            Uri refreshUri;
            try
            {
                var baseUri = new Uri(request.RequestUri!.GetLeftPart(UriPartial.Authority));
                // Ruta de refresh; ajuste según su API (ej. /Auth/Refresh o /token/refresh)
                refreshUri = new Uri(baseUri, "/Auth/Refresh");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo construir URI para refresh");
                return response;
            }

            var refreshPayload = new { refreshToken };
            var content = new StringContent(JsonSerializer.Serialize(refreshPayload), Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage refreshResponse;
            try
            {
                refreshResponse = await client.PostAsync(refreshUri, content, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al llamar al endpoint de refresh");
                return response;
            }

            if (!refreshResponse.IsSuccessStatusCode)
            {
                // No se pudo refrescar
                return response;
            }

            // Leer nuevo token
            await using var stream = await refreshResponse.Content.ReadAsStreamAsync(cancellationToken);
            try
            {
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var root = doc.RootElement;
                var newAccess = root.TryGetProperty("token", out var t) ? t.GetString() : null;
                var newRefresh = root.TryGetProperty("refreshToken", out var r) ? r.GetString() : null;

                if (string.IsNullOrWhiteSpace(newAccess))
                    return response;

                // Guardar en sesión
                ctx.Session.SetString(AccessTokenKey, newAccess);
                if (!string.IsNullOrWhiteSpace(newRefresh))
                    ctx.Session.SetString(RefreshTokenKey, newRefresh);

                // Reintentar la petición original con el nuevo token
                response.Dispose();
                var retry = await CloneHttpRequestMessageAsync(request);
                retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newAccess);
                return await base.SendAsync(retry, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al parsear respuesta de refresh");
                return response;
            }
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private static async Task<HttpRequestMessage> CloneHttpRequestMessageAsync(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);

        // Copiar cabeceras
        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        // Copiar contenido (si existe)
        if (request.Content != null)
        {
            var ms = new MemoryStream();
            await request.Content.CopyToAsync(ms);
            ms.Position = 0;
            clone.Content = new StreamContent(ms);

            foreach (var header in request.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        clone.Version = request.Version;
        return clone;
    }
}
