namespace gestion.demanda.haceb.application.DTOs.Usuario
{
    /// <summary>
    /// DTO de entrada para crear o actualizar un usuario.
    /// </summary>
    public class UsuarioRequestDto
    {
        public int UsuarioId { get; set; }
        public string? NombreUsuario { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Correo { get; set; }
        public string? Password { get; set; }
        public int RolId { get; set; }
    }
}
