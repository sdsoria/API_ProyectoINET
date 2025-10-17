using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("actualizaciones")]
    public class Actualizacion
    {
        [Key]
        public int Anio { get; set; }
        public DateTime FechaMatriculados { get; set; }
        public DateTime Fecha1Egresados { get; set; }
        public DateTime Fecha2Egresados { get; set; }
        public DateTime FechaTope { get; set; }
        public long UserId { get; set; }
        public bool Activo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
