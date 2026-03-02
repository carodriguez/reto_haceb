namespace gestion.demanda.haceb.application.DTOs.DemandaEstado
{
    /// <summary>
    /// DTO de salida con información del estado de demanda.
    /// </summary>
    public class DemandaEstadoResponse
    {
        public int EstadoId { get; set; }
        public string? Nombre { get; set; }
        public bool EsFinal { get; set; }
        public int Orden { get; set; }
    }
}
