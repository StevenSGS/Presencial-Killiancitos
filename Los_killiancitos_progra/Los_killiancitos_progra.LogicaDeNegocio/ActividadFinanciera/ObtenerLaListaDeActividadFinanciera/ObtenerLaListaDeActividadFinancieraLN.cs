using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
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
        private readonly IObtenerLaListaDeActividadFinancieraAD _obtenerLaListaDeActividadFinancieraAD;
        public ObtenerLaListaDeActividadFinancieraLN()
        {
            _obtenerLaListaDeActividadFinancieraAD = new ObtenerLaListaDeActividadFinancieraAD();
        }

        public List<ActividadesFinancierasDto> Obtener()
        {
            laListaDeActividadFinanciera = _obtenerLaListaDeActividadFinancieraAD.Obtener();
            return laListaDeActividadFinanciera;
        }
    }
}
