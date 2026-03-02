namespace gestion.demanda.haceb.webapp.DTOs.Demanda
{
    public class DemandaEstadoResponseDto
    {
        public int EstadoId { get; set; }
        public string? Nombre { get; set; }
        public bool EsFinal { get; set; }
        public int Orden { get; set; }
    }
}
