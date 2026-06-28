using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha
{
    public class ObtenerFechaLN : IObtenerFechaLN
    { 
        public ObtenerFechaLN()
        {

        }
        public DateTime ObtenerFechaActual()
        {
            int zonaHoraria = int.Parse(ConfigurationManager.AppSettings["ZonaHoraria"]);
            return DateTime.UtcNow.AddHours(zonaHoraria);
        }
    }
}
