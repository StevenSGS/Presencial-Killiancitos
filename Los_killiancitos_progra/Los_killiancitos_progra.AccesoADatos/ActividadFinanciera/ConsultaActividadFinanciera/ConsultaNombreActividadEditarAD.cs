using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera
{
    public class ConsultaNombreActividadEditarAD : IConsultaNombreActividadEditarAD
    {
        private readonly Contexto elContexto;

        public ConsultaNombreActividadEditarAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteNombreActividadEditar(int idActividad, string nombreActividad)
        {
            return elContexto.actividadFinanciera
                .Any(a => a.NombreActividadFinanciera == nombreActividad &&
                          a.IdActividadFinanciera != idActividad);
        }
    }
}