namespace gestion.demanda.haceb.application.DTOs.Rol
{
    /// <summary>
    /// DTO de entrada para crear o actualizar un rol.
    /// </summary>
    public class RolRequestDto
    {
        public int RolId { get; set; }
        public string? Nombre { get; set; }
    }
}
