namespace gestion.demanda.haceb.application.DTOs.DemandaTipo
{
    /// <summary>
    /// DTO de entrada para crear o actualizar un tipo de demanda.
    /// </summary>
    public class DemandaTipoRequestDto
    {
        public int TipoId { get; set; }
        public string? Nombre { get; set; }
        public bool Activo { get; set; }
    }
}
