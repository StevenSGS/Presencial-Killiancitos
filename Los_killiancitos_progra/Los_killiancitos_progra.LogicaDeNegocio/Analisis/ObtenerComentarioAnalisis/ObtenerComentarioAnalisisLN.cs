using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ObtenerComentarioAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerComentarioAnalisis
{
    public class ObtenerComentarioAnalisisLN : IObtenerComentarioAnalisisLN
    {
        public string Obtener(int nivelDeRiesgo)
        {
            NivelRiesgo nivel = (NivelRiesgo)nivelDeRiesgo;

            switch (nivel)
            {
                case NivelRiesgo.Bajo:
                    return "La persona no es un riesgo crediticio para el banco.";

                case NivelRiesgo.Medio:
                    return "La persona se le puede brindar créditos con tope y tasa media.";

                case NivelRiesgo.Alto:
                    return "La persona no es apta para brindar créditos.";

                case NivelRiesgo.Critico:
                    return "La persona queda bloqueada del sistema financiero.";

                default:
                    return "No fue posible determinar el comentario del análisis.";
            }
        }
    }
}
