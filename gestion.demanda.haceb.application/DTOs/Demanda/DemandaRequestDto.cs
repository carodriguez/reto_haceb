using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.application.DTOs.Demanda
{
    /// <summary>
    /// DTO de entrada para crear o actualizar una demanda.
    /// </summary>
    public class DemandaRequestDto
    {
        public int DemandaId { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public int TipoId { get; set; }
        public int EstadoId { get; set; }
        public EnumPrioridad Prioridad { get; set; }
        public int SolicitanteId { get; set; }
        public int? AsignadoAId { get; set; }
    }
}
