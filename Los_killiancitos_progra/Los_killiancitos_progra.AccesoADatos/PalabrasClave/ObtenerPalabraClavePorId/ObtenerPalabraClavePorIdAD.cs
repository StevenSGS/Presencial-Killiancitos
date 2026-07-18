using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ObtenerPalabraClavePorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.PalabrasClave.ObtenerPalabraClavePorId
{
    public class ObtenerPalabraClavePorIdAD : IObtenerPalabraClavePorIdAD
    {
        private readonly Contexto elContexto;

        public ObtenerPalabraClavePorIdAD()
        {
            elContexto = new Contexto();
        }

        public PalabraClaveDto Obtener(int id)
        {
            PalabraClaveDto laPalabraObtenida = (from palabraClave in elContexto.PalabrasClave
                                                  where palabraClave.IdPalabra == id
                                                  select new PalabraClaveDto
                                                  {
                                                      IdPalabra = palabraClave.IdPalabra,
                                                      Palabra = palabraClave.Palabra,
                                                      Orden = palabraClave.Orden,
                                                      FechaDeRegistro = palabraClave.FechaDeRegistro,
                                                      FechaDeModificacion = palabraClave.FechaDeModificacion,
                                                      Estado = palabraClave.Estado
                                                  }).FirstOrDefault();
            return laPalabraObtenida;
        }
    }
}
