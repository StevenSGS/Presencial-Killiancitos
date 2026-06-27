using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas
{
    public interface IConsultaPersonaAD
    {
        bool ExisteIdentificacion(string identificacion);
    }
}
