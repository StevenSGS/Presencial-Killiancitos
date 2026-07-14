using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("BITACORA_EVENTOS")]
    public class BitacoraEventosEntidad
    {
        [Key]
        public int IdEvento { get; set; }

        [Required]
      
        public string TablaDeEvento { get; set; }

        [Required]
        
        public string TipoDeEvento { get; set; }

        [Required]
        public DateTime FechaDeEvento { get; set; }

        [Required]
        public string DescripcionDeEvento { get; set; }

        [Required]
        public string StackTrace { get; set; }

        public string DatosAnteriores { get; set; }

        public string DatosPosteriores { get; set; }
    }

}

