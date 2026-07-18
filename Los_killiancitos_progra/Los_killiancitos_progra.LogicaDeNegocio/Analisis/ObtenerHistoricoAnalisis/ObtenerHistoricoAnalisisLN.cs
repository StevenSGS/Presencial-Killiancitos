using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ObtenerHistoricoAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.HistoricoAnalisis;
using Los_killiancitos_progra.AccesoADatos.Analisis.ObtenerHistoricoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerHistoricoAnalisis
{
    public class ObtenerHistoricoAnalisisLN : IObtenerHistoricoAnalisisLN
    {
            private readonly IObtenerHistoricoAnalisisAD _obtenerHistoricoAD;

            public ObtenerHistoricoAnalisisLN()
            {
                _obtenerHistoricoAD = new ObtenerHistoricoAnalisisAD();
            }

            public List<HistoricoAnalisisDto> Obtener()
            {
                return _obtenerHistoricoAD.Obtener();
            }
        }
}
