using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerLaListaDePersonasAD;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Personas.ObtenerLaListaDePersonas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas
{
    public class ObtenerLaListaDePersonasLN : IObtenerLaListaDePersonasLN
    {
        List<PersonaDto> laListaDePersonas;
        private readonly IObtenerLaListaDePersonasAD _obtenerLaListaDePersonasAD;
        public ObtenerLaListaDePersonasLN() { 
        _obtenerLaListaDePersonasAD = new ObtenerLaListaDePersonasAD();
        }

        public List<PersonaDto> Obtener()
        {
            laListaDePersonas = _obtenerLaListaDePersonasAD.Obtener();
            return laListaDePersonas;

        }
    }
}
