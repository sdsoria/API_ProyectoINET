using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("roles")]
    public class Role
    {
        [Key]
        public long Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
