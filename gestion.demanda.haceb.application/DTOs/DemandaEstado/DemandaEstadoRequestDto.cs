namespace gestion.demanda.haceb.application.DTOs.DemandaEstado
{
    /// <summary>
    /// DTO de entrada para crear o actualizar un estado de demanda.
    /// </summary>
    public class DemandaEstadoRequestDto
    {
        public int EstadoId { get; set; }
        public string? Nombre { get; set; }
        public bool EsFinal { get; set; }
        public int Orden { get; set; }
    }
}
