using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.HistoricoAnalisis
{
    public class HistoricoAnalisisDto
    {
        public string TipoDeIdentificacion { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        // 0 – Sin análisis, 1- Bajo, 2 – Medio, 3 – Alto, 4 - Critico
        public int EstadoDeRiesgoActual { get; set; }
        public DateTime FechaDelUltimoAnalisis { get; set; }
    }
}
