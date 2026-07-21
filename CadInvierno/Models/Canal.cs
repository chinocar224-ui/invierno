using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CadInvierno.Models
{
    [Table("Canal")]
    public class Canal
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string nombre { get; set; }

        [Required]
        [StringLength(20)]
        public string frecuencia { get; set; }

        public short estado { get; set; }

        public virtual ICollection<Programa> Programas { get; set; } = new List<Programa>();
    }
}
