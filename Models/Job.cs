using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("jobs")]
    public class Job
    {
        [Key]
        public long Id { get; set; }
        public string Queue { get; set; } = null!;
        public string Payload { get; set; } = null!;
        public byte Attempts { get; set; }
        public uint? ReservedAt { get; set; }
        public uint AvailableAt { get; set; }
        public uint CreatedAt { get; set; }
    }
}
