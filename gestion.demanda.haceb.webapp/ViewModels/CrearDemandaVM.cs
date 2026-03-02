using gestion.demanda.haceb.webapp.DTOs.Demanda;
using gestion.demanda.haceb.webapp.Enums;

namespace gestion.demanda.haceb.webapp.ViewModels
{
    public class CrearDemandaVM
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public int TipoId { get; set; }
        public List<DemandaTipoResponseDto> Tipos { get; set; } = new List<DemandaTipoResponseDto>();

        public int EstadoId { get; set; }
        public List<DemandaEstadoResponseDto> Estados { get; set; } = new List<DemandaEstadoResponseDto>();

        public EnumPrioridad Prioridad { get; set; }
        public int SolicitanteId { get; set; }
        public int? AsignadoAId { get; set; }
    }
}
