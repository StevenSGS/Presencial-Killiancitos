using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ObtenerListaDePalabrasClave
{
    public interface IObtenerListaDePalabrasClaveAD
    {
        List<PalabraClaveDto> Obtener();
    }
}
