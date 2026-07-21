using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using System.Collections.Generic;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RealizarAnalisis
{
    public interface IRealizarAnalisisLN
    {
        ResultadoRealizarAnalisisDto Realizar(string idPersona, List<ArchivosAnalisisDto> archivos,
        List<PalabraClaveDto> palabrasClave, List<ActividadesPersonaDto> actividadesFinancieras);
    }
}
