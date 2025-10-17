using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("migrations")]
    public class MigrationEntry
    {
        [Key]
        public int Id { get; set; }
        public string Migration { get; set; } = null!;
        public int Batch { get; set; }
    }
}
