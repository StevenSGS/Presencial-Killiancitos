using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.AccesoADatos.Analisis.ActualizarRiesgo;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ActualizarRiesgo
{
    public class ActualizarRiesgoLN : IActualizarRiesgoLN
    {
        private readonly IActualizarRiesgoAD _actualizarRiesgoAD;

        public ActualizarRiesgoLN()
        {
            _actualizarRiesgoAD = new ActualizarRiesgoAD();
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

            return _actualizarRiesgoAD.Actualizar(idPersona, nivelDeRiesgo);
        }
    }
}
