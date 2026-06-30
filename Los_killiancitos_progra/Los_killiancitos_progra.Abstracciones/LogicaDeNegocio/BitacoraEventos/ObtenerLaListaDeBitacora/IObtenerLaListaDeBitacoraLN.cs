using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos.ObtenerLaListaDeBitacora
{
    public interface IObtenerLaListaDeBitacoraLN
    {
        List<BitacoraDto> Obtener();
    }
}
