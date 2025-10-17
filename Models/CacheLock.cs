using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("cache_locks")]
    public class CacheLock
    {
        [Key]
        public string Key { get; set; } = null!;
        public string Owner { get; set; } = null!;
        public int Expiration { get; set; }
    }
}
