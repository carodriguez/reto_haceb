using System.Net;

namespace gestion.demanda.haceb.webapp.Services;

/// <summary>
/// Representa la respuesta de una llamada a la API (sin datos).
/// </summary>
public class ApiResponse
{
    public bool IsSuccess { get; init; }
    public bool IsWarning { get; init; }
    public bool IsError { get; init; }
    public string Message { get; init; } = string.Empty;
    public HttpStatusCode StatusCode { get; init; }

    public static ApiResponse Success(string message = "Operación completada exitosamente.") => new()
    {
        IsSuccess = true,
        Message = message,
        StatusCode = HttpStatusCode.OK
    };

    public static ApiResponse Error(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.InternalServerError
    };

    public static ApiResponse BadRequest(string message) => new()
    {
        IsWarning = true,
        Message = message,
        StatusCode = HttpStatusCode.BadRequest
    };

    public static ApiResponse NotFound(string message) => new()
    {
        IsWarning = true,
        Message = message,
        StatusCode = HttpStatusCode.NotFound
    };

    public static ApiResponse Unauthorized(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.Unauthorized
    };

    public static ApiResponse Forbidden(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.Forbidden
    };
}

/// <summary>
/// Representa la respuesta de una llamada a la API (con datos).
/// </summary>
/// <typeparam name="T">Tipo de datos retornados.</typeparam>
public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }

    public static ApiResponse<T> Success(T data, string message = "Operación completada exitosamente.") => new()
    {
        IsSuccess = true,
        Data = data,
        Message = message,
        StatusCode = HttpStatusCode.OK
    };

    public new static ApiResponse<T> Error(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.InternalServerError
    };

    public new static ApiResponse<T> BadRequest(string message) => new()
    {
        IsWarning = true,
        Message = message,
        StatusCode = HttpStatusCode.BadRequest
    };

    public new static ApiResponse<T> NotFound(string message) => new()
    {
        IsWarning = true,
        Message = message,
        StatusCode = HttpStatusCode.NotFound
    };

    public new static ApiResponse<T> Unauthorized(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.Unauthorized
    };

    public new static ApiResponse<T> Forbidden(string message) => new()
    {
        IsError = true,
        Message = message,
        StatusCode = HttpStatusCode.Forbidden
    };
}
