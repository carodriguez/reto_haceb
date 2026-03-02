using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestion.demanda.haceb.infrastructure.Models
{
    [Table("MT_TblRol")]
    public sealed class RolModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RolId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        // Navegación inversa
        public ICollection<UsuarioModel>? Usuarios { get; set; }
    }
}
