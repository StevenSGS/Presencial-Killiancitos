using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using System.Collections.Generic;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RealizarAnalisis
{
    public interface IRealizarAnalisisLN
    {
        AnalisisPersonaDto Realizar(string idPersona, IEnumerable<ArchivosAnalisisDto> archivos,
        IEnumerable<PalabraClaveDto> palabrasClave, IEnumerable<ActividadesPersonaDto> actividadesFinancieras);
    }
}
