using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.ObtenerListaDePalabrasClave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave
{
    public class ObtenerListaDePalabrasClaveLN : IObtenerListaDePalabrasClaveLN
    {
        private readonly IObtenerListaDePalabrasClaveAD _obtenerListaDePalabrasClaveAD;

        public ObtenerListaDePalabrasClaveLN()
        {
            _obtenerListaDePalabrasClaveAD = new ObtenerListaDePalabrasClaveAD();
        }

        public List<PalabraClaveDto> Obtener()
        {
            List<PalabraClaveDto> laListaDePalabras = _obtenerListaDePalabrasClaveAD.Obtener();
            return laListaDePalabras;
        }
    }
}
