using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestion.demanda.haceb.infrastructure.Models
{
    [Table("MT_TblDemandaTipo")]
    public sealed class DemandaTipoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TipoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        [Required]
        public bool Activo { get; set; }

        // Navegación inversa
        public ICollection<DemandaModel>? Demandas { get; set; }
    }
}
