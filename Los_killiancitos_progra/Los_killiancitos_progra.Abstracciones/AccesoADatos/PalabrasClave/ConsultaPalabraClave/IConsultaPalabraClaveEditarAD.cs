using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ConsultaPalabraClave
{
    public interface IConsultaPalabraClaveEditarAD
    {
        bool ExistePalabraEditar(int idPalabra, string palabra);
    }
}
