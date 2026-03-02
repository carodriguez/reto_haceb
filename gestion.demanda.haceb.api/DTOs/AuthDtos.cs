namespace gestion.demanda.haceb.api.DTOs
{
    /// <summary>
    /// DTO para solicitud de login.
    /// </summary>
    public class LoginRequestDto
    {
        public string NombreUsuario { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    /// <summary>
    /// DTO de respuesta con el token JWT.
    /// </summary>
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; }
        // Refresh token para renovar accesos
        public string? RefreshToken { get; set; }
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; } = null!;
        public string NombreCompleto { get; set; } = null!;
        public string Rol { get; set; } = null!;
    }

    /// <summary>
    /// DTO para solicitud de refresh token.
    /// </summary>
    public class RefreshRequestDto
    {
        public string RefreshToken { get; set; } = null!;
    }

    /// <summary>
    /// DTO para cambio de contraseña.
    /// </summary>
    public class CambiarPasswordDto
    {
        public string NuevaPassword { get; set; } = null!;
    }

    /// <summary>
    /// DTO para asignar demanda.
    /// </summary>
    public class AsignarDemandaDto
    {
        public int AsignadoAId { get; set; }
    }
}
