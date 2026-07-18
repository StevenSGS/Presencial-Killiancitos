using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.EditarPalabraClave
{
    public interface IEditarPalabraClaveLN
    {
        int Editar(PalabraClaveDto laPalabraClaveAEditar);
    }
}
