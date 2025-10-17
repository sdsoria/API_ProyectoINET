using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("departamentos")]
    public class Departamento
    {
        [Key]
        public long Id { get; set; }
        public string Descripcion { get; set; } = null!;
        [Column("provincia_id")]
        public long Provincia { get; set; }
        [Column("created_at")]
        public DateTime? Created { get; set; }
        [Column("updated_at")]
        public DateTime? Updated { get; set; }
    }
}
