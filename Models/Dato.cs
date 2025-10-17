using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InstitutoApi.Models
{
    [Table("datos")]
    public class Dato
    {
        [Key]
        public long Id { get; set; }
        public int Anio { get; set; }
        [MaxLength(9)]
        public string Cue { get; set; } = null!;
        public int? CantidadDocentesCarrera { get; set; }
        public int? CantidadDocentesPractica { get; set; }
        public int? CantidadAnio1 { get; set; }
        public int? CantidadAnio2 { get; set; }
        public int? CantidadAnio3 { get; set; }
        public int? CantidadEgresados { get; set; }
        public decimal? MontoAnual { get; set; }
        public decimal? MontoMensual { get; set; }
        public decimal? MontoExtracurricular { get; set; }
        public int? CantidadCuota { get; set; }
        public string? Observaciones { get; set; }
        public long EstadoId { get; set; }
        public string? MotivoRechazo { get; set; }
        public long UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
