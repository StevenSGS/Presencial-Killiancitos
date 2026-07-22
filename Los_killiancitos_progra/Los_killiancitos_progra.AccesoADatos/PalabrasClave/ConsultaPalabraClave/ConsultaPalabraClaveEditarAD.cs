using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ConsultaPalabraClave;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.PalabrasClave.ConsultaPalabraClave
{
    public class ConsultaPalabraClaveEditarAD : IConsultaPalabraClaveEditarAD
    {
        private readonly Contexto elContexto;

        public ConsultaPalabraClaveEditarAD()
        {
            elContexto = new Contexto();
        }

        public bool ExistePalabraEditar(int idPalabra, string palabra)
        {
            return elContexto.PalabrasClave
                .Any(p => p.Palabra == palabra &&
                          p.IdPalabra != idPalabra);
        }
    }
}
