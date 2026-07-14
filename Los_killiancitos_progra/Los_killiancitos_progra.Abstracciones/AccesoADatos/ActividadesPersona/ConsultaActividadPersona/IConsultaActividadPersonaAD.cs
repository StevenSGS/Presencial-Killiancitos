using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ConsultaActividadPersona
{
    public interface IConsultaActividadPersonaAD
    {
        ActividadesPersonaDto ObtenerPorPersonaYActividad(int idPersona, int idActividadFinanciera);
    }
}
