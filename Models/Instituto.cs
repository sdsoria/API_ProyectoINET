using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InstitutoApi.Models
{
    [Table("institutos")]
    public class Instituto
    {
        [Key]
        [MaxLength(9)]
        public string Cue { get; set; } = null!;
        public long TipoInstitutoId { get; set; }
        public string Nombre { get; set; } = null!;
        public string AmbitoGestion { get; set; } = null!;
        public long LocalidadId { get; set; }
        public long DepartamentoId { get; set; }
        public string? Direccion { get; set; }
        [MaxLength(4)]
        public string? CodigoPostal { get; set; }
        [MaxLength(15)]
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public int? AnioIngreso { get; set; }
        public int? AnioEgreso { get; set; }
        public bool Activo { get; set; }
        public long UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
