using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("cargos")]
    public class Cargo
    {
        [Key]
        public long Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public string InstitutoCarrera { get; set; } = null!;
        public bool Activo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
