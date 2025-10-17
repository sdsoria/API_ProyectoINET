using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("localidades")]
    public class Localidad
    {
        [Key]
        public long Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public long ProvinciaId { get; set; }
        public long? DepartamentoId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
