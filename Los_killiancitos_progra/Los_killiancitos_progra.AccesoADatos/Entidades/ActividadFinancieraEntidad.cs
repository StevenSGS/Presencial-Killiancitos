using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("ActividadFinanciera")]
    public class ActividadFinancieraEntidad 
    {
        [Key]
        [Required]
        [Column("IdActividadFinanciera")]
        public int IdActividadFinanciera { get; set; }

        [Required]
        [Column("NombreActividadFinanciera")]
        public string NombreActividadFinanciera { get; set; }

        [Required]
        [Column("DescripcionActividadFinanciera")]
        public string DescripcionActividadFinanciera { get; set; }

        [Required]
        [Column("NivelDeRiesgo")]
        public int NivelDeRiesgo { get; set; }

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