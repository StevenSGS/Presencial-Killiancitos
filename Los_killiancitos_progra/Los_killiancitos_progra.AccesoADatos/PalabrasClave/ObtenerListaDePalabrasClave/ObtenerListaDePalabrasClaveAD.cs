using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.PalabrasClave.ObtenerListaDePalabrasClave
{
    public class ObtenerListaDePalabrasClaveAD : IObtenerListaDePalabrasClaveAD
    {
        private readonly Contexto elContexto;

        public ObtenerListaDePalabrasClaveAD()
        {
            elContexto = new Contexto();
        }

        public List<PalabraClaveDto> Obtener()
        {
            List<PalabraClaveDto> laListaConvertida = (from laPalabra in elContexto.PalabrasClave
                                                        select new PalabraClaveDto
                                                        {
                                                            IdPalabra = laPalabra.IdPalabra,
                                                            Palabra = laPalabra.Palabra,
                                                            Orden = laPalabra.Orden,
                                                            FechaDeRegistro = laPalabra.FechaDeRegistro,
                                                            FechaDeModificacion = laPalabra.FechaDeModificacion,
                                                            Estado = laPalabra.Estado
                                                        }).ToList();
            return laListaConvertida;
        }
    }
}
