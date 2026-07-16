using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.CalcularNivelRiesgo;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.CalcularNivelRiesgo
{
    public class CalcularNivelRiesgoLN : ICalcularNivelRiesgoLN
    {
        public int Calcular(ConteoActividadesPorRiesgoDto actividades, int cantidadDeArchivos, int totalDePalabrasClave)
        {
            if (actividades == null)
            {
                return (int)NivelRiesgo.SinAnalisis;
            }

            if (cantidadDeArchivos < 0 || totalDePalabrasClave < 0)
            {
                return (int)NivelRiesgo.SinAnalisis;
            }

            if (CumpleRiesgoCritico(actividades, cantidadDeArchivos, totalDePalabrasClave))
            {
                return (int)NivelRiesgo.Critico;
            }

            if (CumpleRiesgoAlto(actividades, cantidadDeArchivos, totalDePalabrasClave))
            {
                return (int)NivelRiesgo.Alto;
            }

            if (CumpleRiesgoMedio(actividades, cantidadDeArchivos, totalDePalabrasClave))
            {
                return (int)NivelRiesgo.Medio;
            }

            return (int)NivelRiesgo.Bajo;
        }

        private bool CumpleRiesgoCritico(ConteoActividadesPorRiesgoDto actividades, int cantidadDeArchivos, int totalDePalabrasClave)
        {
            bool cumpleActividades = actividades.CantidadRiesgoAlto > 1;

            bool cumpleArchivos = cantidadDeArchivos > 10;

            bool cumplePalabrasClave = totalDePalabrasClave > 10;

            return cumpleActividades && cumpleArchivos && cumplePalabrasClave;
        }

        private bool CumpleRiesgoAlto(ConteoActividadesPorRiesgoDto actividades, int cantidadDeArchivos, int totalDePalabrasClave)
        {
            bool cumpleActividades = actividades.CantidadRiesgoMedio > 4 || actividades.CantidadRiesgoAlto == 1;

            bool cumpleArchivos = cantidadDeArchivos >= 5 && cantidadDeArchivos <= 9;

            bool cumplePalabrasClave = totalDePalabrasClave >= 5 && totalDePalabrasClave <= 10;

            return cumpleActividades && cumpleArchivos && cumplePalabrasClave;
        }

        private bool CumpleRiesgoMedio(ConteoActividadesPorRiesgoDto actividades, int cantidadDeArchivos, int totalDePalabrasClave)
        {
            bool cumpleActividades = actividades.CantidadRiesgoBajo > 5 || (actividades.CantidadRiesgoMedio >= 1 && actividades.CantidadRiesgoMedio <= 3);

            bool cumpleArchivos = cantidadDeArchivos > 4;

            bool cumplePalabrasClave = totalDePalabrasClave >= 1 && totalDePalabrasClave <= 5;

            return cumpleActividades && cumpleArchivos && cumplePalabrasClave;
        }
    }
}
