using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadInvierno.Models
{
    [Table("Programa")]
    public class Programa
    {
        [Key]
        public int id { get; set; }

        public int idCanal { get; set; }

        [Required]
        [StringLength(100)]
        public string titulo { get; set; }

        [StringLength(500)]
        public string descripcion { get; set; }

        public int duracion { get; set; }

        [Required]
        [StringLength(100)]
        public string productor { get; set; }

        public DateTime fechaEstreno { get; set; }

        public short estado { get; set; }

        [ForeignKey("idCanal")]
        public virtual Canal Canal { get; set; }
    }
}
