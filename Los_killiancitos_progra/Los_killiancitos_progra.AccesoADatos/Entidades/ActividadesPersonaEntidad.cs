using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("ActividadesPersona")]
    public class ActividadesPersonaEntidad
    {
        [Key]
        [Column("IdActividadPersona")]
        public int IdActividadPersona { get; set; }

        [Required]
        [Column("IdActividadFinanciera")]
        public int IdActividadFinanciera { get; set; }

        [Required]
        [Column("IdPersona")]
        public int IdPersona { get; set; }

        [Required]
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }

        [Column("FechaDeModificacion")]
        public DateTime? FechaDeModificacion { get; set; }

        [Required]
        [Column("Estado")]
        public bool Estado { get; set; }
    }
}
