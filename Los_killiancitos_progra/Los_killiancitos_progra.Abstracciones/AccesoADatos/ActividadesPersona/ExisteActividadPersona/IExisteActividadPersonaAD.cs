using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ExisteActividadPersona
{
    public interface IExisteActividadPersonaAD
    {
        bool ExisteActividad(int idPersona, int idActividadFinanciera);
    }
}
