using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using System.Collections.Generic;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas
{
    public interface IContarPalabrasClaveEncontradasLN
    {
        int Contar(IEnumerable<ArchivosAnalisisDto> archivos, IEnumerable<PalabraClaveDto> palabrasClave);
    }
}
