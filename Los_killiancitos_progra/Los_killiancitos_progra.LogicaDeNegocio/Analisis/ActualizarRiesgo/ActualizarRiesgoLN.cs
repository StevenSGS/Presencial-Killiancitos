using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.AccesoADatos.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ActualizarRiesgo
{
    public class ActualizarRiesgoLN : IActualizarRiesgoLN
    {
        private readonly IActualizarRiesgoAD _actualizarRiesgoAD;
        private readonly IObtenerFechaLN _obtenerFechaLN;

        public ActualizarRiesgoLN()
        {
            _actualizarRiesgoAD = new ActualizarRiesgoAD();
            _obtenerFechaLN = new ObtenerFechaLN();
        }

        public bool Actualizar(int idPersona, int nivelDeRiesgo)
        {
            if (idPersona <= 0)
            {
                return false;
            }

            if (nivelDeRiesgo < 1)
            {
                return false;
            }

            DateTime fechaActual = _obtenerFechaLN.ObtenerFechaActual();

            return _actualizarRiesgoAD.Actualizar(idPersona, nivelDeRiesgo, fechaActual);
        }
    }
}
