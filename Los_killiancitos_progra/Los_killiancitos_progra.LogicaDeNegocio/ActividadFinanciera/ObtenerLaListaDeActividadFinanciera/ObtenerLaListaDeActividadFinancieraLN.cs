using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera
{
    public class ObtenerLaListaDeActividadFinancieraLN : IObtenerLaListaDeActividadFinancieraLN
    {
        List<ActividadesFinancierasDto> laListaDeActividadFinanciera;

        public ObtenerLaListaDeActividadFinancieraLN()
        {

        }

        public List<ActividadesFinancierasDto> Obtener()
        {
            return laListaDeActividadFinanciera;
        }
    }
}
