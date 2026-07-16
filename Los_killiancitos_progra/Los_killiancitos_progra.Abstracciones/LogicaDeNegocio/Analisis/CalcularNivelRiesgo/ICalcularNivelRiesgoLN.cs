using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.CalcularNivelRiesgo
{
    public interface ICalcularNivelRiesgoLN
    {
        int Calcular(ConteoActividadesPorRiesgoDto actividades, int cantidadDeArchivos, int totalDePalabrasClave);
    }
}
