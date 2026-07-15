using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ObtenerPalabraClavePorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.ObtenerPalabraClavePorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.ObtenerPalabraClavePorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.ObtenerPalabraClavePorId
{
    public class ObtenerPalabraClavePorIdLN : IObtenerPalabraClavePorIdLN
    {
        private readonly IObtenerPalabraClavePorIdAD _obtenerPalabraClavePorIdAD;

        public ObtenerPalabraClavePorIdLN()
        {
            _obtenerPalabraClavePorIdAD = new ObtenerPalabraClavePorIdAD();
        }

        public PalabraClaveDto Obtener(int id)
        {
            return _obtenerPalabraClavePorIdAD.Obtener(id);
        }
    }
}
