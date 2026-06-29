using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ObtenerActividadesPorPersona
{
    public interface IObtenerActividadesPorPersonaAD
    {
        List<ActividadesPersonaDto> Obtener(int idPersona);
    }
}
