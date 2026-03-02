using gestion.demanda.haceb.webapp.Enums;

namespace gestion.demanda.haceb.webapp.DTOs.Demanda
{
    public class DemandaRequestDto
    {
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public int TipoId { get; set; }
        public int EstadoId { get; set; }
        public EnumPrioridad Prioridad { get; set; }
        public int SolicitanteId { get; set; }
        public int? AsignadoAId { get; set; }
    }
}
