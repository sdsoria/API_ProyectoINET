using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("sessions")]
    public class Session
    {
        [Key]
        public string Id { get; set; } = null!;
        public long? UserId { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string Payload { get; set; } = null!;
        public int LastActivity { get; set; }
    }
}
