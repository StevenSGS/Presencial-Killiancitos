using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras
{
    public class ActividadesFinancierasDto
    {
        [Required]
        [DisplayName("Id")]
        public int IdActividadFinanciera { get; set; }
        [Required]
        [DisplayName("Actividad financiera ")]
        public string NombreActividadFinanciera { get; set; }
        [Required]
        [DisplayName("Descripción")]
        public string DescripcionActividadFinanciera { get; set; }
        [Required]
        [DisplayName("Nivel de riesgo")]
        public int NivelDeRiesgo { get; set; }
        [Required]
        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        [DisplayName("Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
    }
}
