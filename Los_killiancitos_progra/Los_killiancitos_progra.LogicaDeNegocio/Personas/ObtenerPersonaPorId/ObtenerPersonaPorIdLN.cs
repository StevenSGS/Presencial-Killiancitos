using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerLaListaDePersonasAD;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Personas.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerPersonaPorId
{
    public class ObtenerPersonaPorIdLN : IObtenerPersonaPorIdLN
    {
        private readonly IObtenerPersonaPorIdAD _obtenerPersonaPorId;
        public ObtenerPersonaPorIdLN() {
            _obtenerPersonaPorId = new ObtenerPersonaPorIdAD();
        }

        public PersonaDto Obtener(int id)
        {

            return _obtenerPersonaPorId.Obtener(id);
        }
    }
}
