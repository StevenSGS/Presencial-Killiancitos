using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave
{
    public class PalabraClaveDto
    {
        [Key]
        [DisplayName("Id")]
        public int IdPalabra { get; set; }

        [Required]
        [StringLength(30)]
        [DisplayName("Palabra")]
        public string Palabra { get; set; }

        [Required]
        [DisplayName("Orden")]
        public int Orden { get; set; }

        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [DisplayName("Fecha de modificación")]
        public DateTime FechaDeModificacion { get; set; }

        [DisplayName("Estado")]
        public int Estado { get; set; }
    }
}
