namespace gestion.demanda.haceb.webapp.DTOs.Demanda
{
    /// <summary>
    /// DTO para recibir la respuesta completa de una demanda desde la API.
    /// </summary>
    public class DemandaResponseDto
    {
        public int DemandaId { get; set; }
        public string? Codigo { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public int TipoId { get; set; }
        public string? TipoNombre { get; set; }
        public int EstadoId { get; set; }
        public string? EstadoNombre { get; set; }
        public int Prioridad { get; set; }
        public string? PrioridadNombre { get; set; }
        public int SolicitanteId { get; set; }
        public string? SolicitanteNombre { get; set; }
        public int? AsignadoAId { get; set; }
        public string? AsignadoANombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime? FechaCierre { get; set; }
    }
}
