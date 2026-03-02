using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestion.demanda.haceb.infrastructure.Models
{
    [Table("MT_TblDemandaEstado")]
    public sealed class DemandaEstadoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EstadoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required]
        public bool EsFinal { get; set; }

        [Required]
        public int Orden { get; set; }

        // Navegación inversa
        public ICollection<DemandaModel>? Demandas { get; set; }
    }
}
