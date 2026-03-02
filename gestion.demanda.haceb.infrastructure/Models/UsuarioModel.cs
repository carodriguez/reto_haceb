using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestion.demanda.haceb.infrastructure.Models
{
    [Table("MT_TblUsuario")]
    public sealed class UsuarioModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UsuarioId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreUsuario { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string NombreCompleto { get; set; } = null!;

        [StringLength(200)]
        public string? Correo { get; set; }

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public int RolId { get; set; }

        [Required]
        public bool Activo { get; set; }

        // Navegación
        [ForeignKey(nameof(RolId))]
        public RolModel? Rol { get; set; }

        // Navegación inversa
        [InverseProperty(nameof(DemandaModel.Solicitante))]
        public ICollection<DemandaModel>? DemandasSolicitadas { get; set; }

        [InverseProperty(nameof(DemandaModel.AsignadoA))]
        public ICollection<DemandaModel>? DemandasAsignadas { get; set; }
    }
}
