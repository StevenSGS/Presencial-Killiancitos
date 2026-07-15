using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("PalabrasClave")]
    public class PalabraClaveEntidad
    {
        [Key]
        [Required]
        [Column("IdPalabra")]
        public int IdPalabra { get; set; }

        [Required]
        [Column("Palabra")]
        public string Palabra { get; set; }

        [Required]
        [Column("Orden")]
        public int Orden { get; set; }

        [Required]
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }

        [Required]
        [Column("FechaDeModificacion")]
        public DateTime FechaDeModificacion { get; set; }

        [Required]
        [Column("Estado")]
        public int Estado { get; set; }
    }
}
