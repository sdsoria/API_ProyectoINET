using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("autoridades")]
    public class Autoridad
    {
        [Key]
        public long Id { get; set; }
        public int Anio { get; set; }
        [MaxLength(9)]
        public string Cue { get; set; } = null!;
        public string NombreApellido { get; set; } = null!;
        public long CargoId { get; set; }
        [MaxLength(15)]
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public long UserId { get; set; }
        public bool Activo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
