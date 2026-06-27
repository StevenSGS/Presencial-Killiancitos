using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras
{
    public class ActividadesFinancierasDto
    {
        public int IdActividadFinanciera { get; set; }
        public string NombreActividadFinanciera { get; set; }
        public string DescripcionActividadFinanciera { get; set; }
        public int NivelDeRiesgo { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
    }
}
