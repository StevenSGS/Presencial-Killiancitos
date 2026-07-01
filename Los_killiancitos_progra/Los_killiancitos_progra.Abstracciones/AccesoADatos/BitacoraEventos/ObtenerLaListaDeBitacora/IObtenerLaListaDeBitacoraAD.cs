using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.BitacoraEventos.ObtenerLaListaDeBitacora
{
    public interface IObtenerLaListaDeBitacoraAD
    {
        List<BitacoraDto> Obtener();
    }
}
