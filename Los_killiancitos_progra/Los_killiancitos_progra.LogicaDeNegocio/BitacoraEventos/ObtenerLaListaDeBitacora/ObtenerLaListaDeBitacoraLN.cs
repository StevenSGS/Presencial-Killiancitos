using Los_killiancitos_progra.Abstracciones.AccesoADatos.BitacoraEventos.ObtenerLaListaDeBitacora;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos.ObtenerLaListaDeBitacora;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using Los_killiancitos_progra.AccesoADatos.BitacoraEventos.ObtenerLaListaDeBitacora;
using System.Collections.Generic;
using System.Linq;

namespace Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos.ObtenerLaListaDeBitacora
{
    public class ObtenerLaListaDeBitacoraLN : IObtenerLaListaDeBitacoraLN
    {
        private readonly IObtenerLaListaDeBitacoraAD _obtenerLaListaDeBitacoraAD;

        public ObtenerLaListaDeBitacoraLN()
        {
            _obtenerLaListaDeBitacoraAD = new ObtenerLaListaDeBitacoraAD();
        }

        public List<BitacoraDto> Obtener()
        {
            List<BitacoraDto> laListaDeBitacora = _obtenerLaListaDeBitacoraAD.Obtener();

            return laListaDeBitacora
                .OrderByDescending(b => b.FechaDeEvento)
                .ToList();
        }
    }
}