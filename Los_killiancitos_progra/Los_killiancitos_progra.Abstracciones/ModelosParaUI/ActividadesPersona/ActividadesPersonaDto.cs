using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona
{
    public class ActividadesPersonaDto
    {
        [Key]
        [DisplayName("Id")]
        public int IdActividadPersona { get; set; }

        [DisplayName("Actividad financiera")]
        public int IdActividadFinanciera { get; set; }

        public int IdPersona { get; set; }

        [DisplayName("Actividad financiera")]
        public string NombreActividadFinanciera { get; set; }

        [DisplayName("Nivel de riesgo")]
        public int NivelDeRiesgo { get; set; }

        [DisplayName("Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }

        [DisplayName("Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }

        public bool Estado { get; set; }
    }
}
