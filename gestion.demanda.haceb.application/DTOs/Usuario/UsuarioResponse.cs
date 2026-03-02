namespace gestion.demanda.haceb.application.DTOs.Usuario
{
    /// <summary>
    /// DTO de salida con información del usuario.
    /// </summary>
    public class UsuarioResponse
    {
        public int UsuarioId { get; set; }
        public string? NombreUsuario { get; set; }
        public string? NombreCompleto { get; set; }
        public string? Correo { get; set; }
        public int RolId { get; set; }
        public string? RolNombre { get; set; }
        public bool Activo { get; set; }
    }
}
