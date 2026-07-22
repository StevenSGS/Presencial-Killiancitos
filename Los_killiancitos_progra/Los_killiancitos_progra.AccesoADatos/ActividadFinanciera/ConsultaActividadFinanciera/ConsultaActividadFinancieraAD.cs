using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera
{
    public class ConsultaActividadFinancieraAD : IConsultaActividadFinancieraAD
    {
        private readonly Contexto elContexto;

        public ConsultaActividadFinancieraAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteNombreActividad(string nombreActividad)
        {
            return elContexto.actividadFinanciera
                .Any(a => a.NombreActividadFinanciera == nombreActividad);
        }

        public bool ExisteNombreActividadEditar(int idActividad, string nombreActividad)
        {
            return elContexto.actividadFinanciera
                .Any(a => a.NombreActividadFinanciera == nombreActividad &&
                          a.IdActividadFinanciera != idActividad);
        }
    }
}