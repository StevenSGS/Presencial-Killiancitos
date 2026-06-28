using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera
{
    public interface IObtenerLaListaDeActividadFinancieraLN
    {
        List<ActividadesFinancierasDto> Obtener();
    }
}
