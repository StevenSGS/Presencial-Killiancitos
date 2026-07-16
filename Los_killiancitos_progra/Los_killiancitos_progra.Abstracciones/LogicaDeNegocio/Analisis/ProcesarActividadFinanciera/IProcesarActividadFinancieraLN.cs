using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using System.Collections.Generic;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ProcesarActividadFinanciera
{
    public interface IProcesarActividadFinancieraLN
    {
        ConteoActividadesPorRiesgoDto Procesar(IEnumerable<ActividadesPersonaDto> actividadesFinancieras);
    }
}
