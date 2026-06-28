using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras
{
    public class ActividadesFinancierasDto
    {
        [DisplayName("Id")]
        public int IdActividadFinanciera { get; set; }
        [DisplayName("Nombre")]
        public string NombreActividadFinanciera { get; set; }
        [DisplayName("Descripción")]
        public string DescripcionActividadFinanciera { get; set; }
        [DisplayName("Nivel de Riesgo")]
        public int NivelDeRiesgo { get; set; }
        [DisplayName("Fecha de Registro")]
        public DateTime FechaDeRegistro { get; set; }
        [DisplayName("Fecha de Modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
    }
}
