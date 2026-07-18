using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ExisteActividadPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadesPersona.ExisteActividadPersona
{
    public class ExisteActividadPersonaAD : IExisteActividadPersonaAD
    {
        private readonly Contexto elContexto;

        public ExisteActividadPersonaAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteActividad(int idPersona, int idActividadFinanciera)
        {
            return elContexto.ActividadesPersona.Any(
                actividadPersona => actividadPersona.IdPersona == idPersona && actividadPersona.IdActividadFinanciera == idActividadFinanciera
            );
        }
    }
}
