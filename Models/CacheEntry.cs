using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("cache")]
    public class CacheEntry
    {
        [Key]
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
        public int Expiration { get; set; }
    }
}
