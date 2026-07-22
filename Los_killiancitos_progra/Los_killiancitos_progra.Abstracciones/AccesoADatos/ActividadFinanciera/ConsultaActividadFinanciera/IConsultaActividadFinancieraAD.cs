using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera
{
    public interface IConsultaActividadFinancieraAD
    {
        bool ExisteNombreActividad(string nombreActividad);

        bool ExisteNombreActividadEditar(int idActividad, string nombreActividad);
    }
}