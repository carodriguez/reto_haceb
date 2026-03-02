using gestion.demanda.haceb.domain.Enums;
using gestion.demanda.haceb.application.DTOs.DemandaTipo;
using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.application.DTOs.Usuario;

namespace gestion.demanda.haceb.application.DTOs.Demanda
{
    /// <summary>
    /// DTO de salida con información de la demanda.
    /// </summary>
    public class DemandaResponse
    {
        public int DemandaId { get; set; }
        public string? Codigo { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }

        public int TipoId { get; set; }
        public string? TipoNombre { get; set; }

        // Navegación/DTO para el tipo (si se incluye desde persistencia)
        public DemandaTipoResponse? Tipo { get; set; }

        public int EstadoId { get; set; }
        public string? EstadoNombre { get; set; }

        // Navegación/DTO para el estado (si se incluye desde persistencia)
        public DemandaEstadoResponse? Estado { get; set; }

        public EnumPrioridad Prioridad { get; set; }
        public string? PrioridadNombre { get; set; }

        public int SolicitanteId { get; set; }
        public string? SolicitanteNombre { get; set; }

        // Navegación/DTO para solicitante (si se incluye desde persistencia)
        public UsuarioResponse? Solicitante { get; set; }

        public int? AsignadoAId { get; set; }
        public string? AsignadoANombre { get; set; }

        // Navegación/DTO para usuario asignado (si se incluye desde persistencia)
        public UsuarioResponse? AsignadoA { get; set; }

        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime? FechaCierre { get; set; }
    }
}
