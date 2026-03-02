namespace gestion.demanda.haceb.webapp.Services;

/// <summary>
/// Interfaz para el cliente HTTP que consume la API.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Ejecuta una petición GET.
    /// </summary>
    Task<ApiResponse<T>> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición POST.
    /// </summary>
    Task<ApiResponse<T>> PostAsync<T, TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición POST sin esperar respuesta con datos.
    /// </summary>
    Task<ApiResponse> PostAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición PUT.
    /// </summary>
    Task<ApiResponse> PutAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición PATCH.
    /// </summary>
    Task<ApiResponse> PatchAsync<TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición DELETE.
    /// </summary>
    Task<ApiResponse> DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta una petición POST para login (sin token).
    /// </summary>
    Task<ApiResponse<T>> PostAnonymousAsync<T, TRequest>(string relativeUrl, TRequest payload, CancellationToken cancellationToken = default);
}
