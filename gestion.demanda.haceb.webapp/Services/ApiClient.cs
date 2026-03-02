using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace gestion.demanda.haceb.webapp.Services;

/// <summary>
/// Implementación del cliente HTTP para consumir la API.
/// Utiliza IHttpClientFactory para gestión eficiente de conexiones.

/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JsonSerializerOptions _jsonOptions;

    public const string TokenSessionKey = "JwtToken";

    public ApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    /// <summary>
    /// Configura el header Authorization con el token JWT almacenado en sesión.
    /// </summary>
    private void ConfigureAuthorizationHeader()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString(TokenSessionKey);

        if (!string.IsNullOrWhiteSpace(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<ApiResponse<T>> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            using var response = await _http.GetAsync(relativeUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse<T>(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<T>.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse<T>.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse<T>> PostAsync<T, TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            using var request = new HttpRequestMessage(HttpMethod.Post, relativeUrl)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse<T>(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<T>.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse<T>.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse> PostAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            using var request = new HttpRequestMessage(HttpMethod.Post, relativeUrl)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };

            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse> PutAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            using var request = new HttpRequestMessage(HttpMethod.Put, relativeUrl)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse> PatchAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            using var request = new HttpRequestMessage(HttpMethod.Patch, relativeUrl)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse> DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default)
    {
        ConfigureAuthorizationHeader();

        try
        {
            using var response = await _http.DeleteAsync(relativeUrl, cancellationToken);
            return await ProcessResponse(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse.Error("La solicitud ha expirado (timeout).");
        }
    }

    public async Task<ApiResponse<T>> PostAnonymousAsync<T, TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default)
    {
        // Sin configurar Authorization header (para login)
        _http.DefaultRequestHeaders.Authorization = null;

        try
        {
            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            using var request = new HttpRequestMessage(HttpMethod.Post, relativeUrl)
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return await ProcessResponse<T>(response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return ApiResponse<T>.Error($"Error de conexión: {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            return ApiResponse<T>.Error("La solicitud ha expirado (timeout).");
        }
    }

    /// <summary>
    /// Procesa la respuesta HTTP y la convierte a ApiResponse con datos.
    /// Usa deserialización desde stream para mejor rendimiento de memoria.
    /// </summary>
    private async Task<ApiResponse<T>> ProcessResponse<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            try
            {
                await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var data = await JsonSerializer.DeserializeAsync<T>(responseStream, _jsonOptions, cancellationToken);
                return ApiResponse<T>.Success(data!);
            }
            catch (JsonException)
            {
                return ApiResponse<T>.Error("Error al deserializar la respuesta.");
            }
        }

        // Para errores, leemos como string para extraer mensaje
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return ProcessErrorResponse<T>(response.StatusCode, content);
    }

    /// <summary>
    /// Procesa la respuesta HTTP sin datos.
    /// Usa deserialización desde stream para mejor rendimiento de memoria.
    /// </summary>
    private async Task<ApiResponse> ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            // Intentar extraer mensaje del body si existe
            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var message = await ExtractMessageFromStreamAsync(responseStream, cancellationToken) ?? "Operación completada exitosamente.";
            return ApiResponse.Success(message);
        }

        // Para errores, leemos como string para extraer mensaje
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return ProcessErrorResponse(response.StatusCode, content);
    }

    private ApiResponse<T> ProcessErrorResponse<T>(HttpStatusCode statusCode, string content)
    {
        var message = ExtractMessage(content) ?? GetDefaultErrorMessage(statusCode);

        return statusCode switch
        {
            HttpStatusCode.Unauthorized => ApiResponse<T>.Unauthorized(message),
            HttpStatusCode.Forbidden => ApiResponse<T>.Forbidden(message),
            HttpStatusCode.NotFound => ApiResponse<T>.NotFound(message),
            HttpStatusCode.BadRequest => ApiResponse<T>.BadRequest(message),
            _ => ApiResponse<T>.Error(message)
        };
    }

    private ApiResponse ProcessErrorResponse(HttpStatusCode statusCode, string content)
    {
        var message = ExtractMessage(content) ?? GetDefaultErrorMessage(statusCode);

        return statusCode switch
        {
            HttpStatusCode.Unauthorized => ApiResponse.Unauthorized(message),
            HttpStatusCode.Forbidden => ApiResponse.Forbidden(message),
            HttpStatusCode.NotFound => ApiResponse.NotFound(message),
            HttpStatusCode.BadRequest => ApiResponse.BadRequest(message),
            _ => ApiResponse.Error(message)
        };
    }

    /// <summary>
    /// Extrae el mensaje desde un stream JSON.
    /// </summary>
    private async Task<string?> ExtractMessageFromStreamAsync(Stream stream, CancellationToken cancellationToken)
    {
     
        try
        {
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (doc.RootElement.TryGetProperty("message", out var messageProp))
                return messageProp.GetString();
        }
        catch (JsonException)
        {
            // Stream vacío o JSON inválido
        }

        return null;
    }

    private string? ExtractMessage(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("message", out var messageProp))
                return messageProp.GetString();
        }
        catch
        {
            // No es JSON válido
        }

        return null;
    }

    private static string GetDefaultErrorMessage(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.Unauthorized => "No autorizado. Por favor inicie sesión.",
        HttpStatusCode.Forbidden => "No tiene permisos para realizar esta acción.",
        HttpStatusCode.NotFound => "Recurso no encontrado.",
        HttpStatusCode.BadRequest => "Solicitud inválida.",
        HttpStatusCode.InternalServerError => "Error interno del servidor.",
        _ => $"Error: {statusCode}"
    };
}
