namespace gestion.demanda.haceb.application.DTOs.DemandaTipo
{
    /// <summary>
    /// DTO de salida con información del tipo de demanda.
    /// </summary>
    public class DemandaTipoResponse
    {
        public int TipoId { get; set; }
        public string? Nombre { get; set; }
        public bool Activo { get; set; }
    }
}
