using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.ActividadesPersona.ObtenerActividadesPorPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona
{
    public class ObtenerActividadesPorPersonaLN : IObtenerActividadesPorPersonaLN
    {
        private readonly IObtenerActividadesPorPersonaAD _obtenerActividadesPorPersonaAD;

        public ObtenerActividadesPorPersonaLN()
        {
            _obtenerActividadesPorPersonaAD = new ObtenerActividadesPorPersonaAD();
        }

        public List<ActividadesPersonaDto> Obtener(int idPersona)
        {
            List<ActividadesPersonaDto> laListaDeActividades = _obtenerActividadesPorPersonaAD.Obtener(idPersona);
            return laListaDeActividades;
        }
    }
}
