using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using System.Collections.Generic;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas
{
    public interface IContarPalabrasClaveEncontradasLN
    {
        ResultadoConteoPalabrasDto Contar(List<ArchivosAnalisisDto> archivos, List<PalabraClaveDto> palabrasClave);
    }
}
