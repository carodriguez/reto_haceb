using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.infrastructure.Models
{
    [Table("MT_TblDemanda")]
    public sealed class DemandaModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DemandaId { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = null!;

        [Required]
        [StringLength(250)]
        public string Titulo { get; set; } = null!;

        [StringLength(2000)]
        public string? Descripcion { get; set; }

        [Required]
        public int TipoId { get; set; }

        [Required]
        public int EstadoId { get; set; }

        [Required]
        public EnumPrioridad Prioridad { get; set; }

        [Required]
        public int SolicitanteId { get; set; }

        public int? AsignadoAId { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; }

        [Required]
        public DateTime FechaActualizacion { get; set; }

        public DateTime? FechaCierre { get; set; }

        // Navegación
        [ForeignKey(nameof(TipoId))]
        public DemandaTipoModel? Tipo { get; set; }

        [ForeignKey(nameof(EstadoId))]
        public DemandaEstadoModel? Estado { get; set; }

        [ForeignKey(nameof(SolicitanteId))]
        public UsuarioModel? Solicitante { get; set; }

        [ForeignKey(nameof(AsignadoAId))]
        public UsuarioModel? AsignadoA { get; set; }
    }
}
