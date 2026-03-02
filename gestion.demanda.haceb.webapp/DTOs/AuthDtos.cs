using System.ComponentModel.DataAnnotations;

namespace gestion.demanda.haceb.webapp.DTOs;

/// <summary>
/// DTO para solicitud de login.
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "Campo requerido.")]
    public string NombreUsuario { get; set; } = null!;

    [Required(ErrorMessage = "Campo requerido.")]
    public string Password { get; set; } = null!;
}

/// <summary>
/// DTO de respuesta de login con token JWT.
/// </summary>
public class LoginResponse
{
    public string Token { get; set; } = null!;
    public DateTime Expiration { get; set; }
    // Refresh token opcional devuelto por la API
    public string? RefreshToken { get; set; }
    public int UsuarioId { get; set; }
    public string NombreUsuario { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public string Rol { get; set; } = null!;
}
