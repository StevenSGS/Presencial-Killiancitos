using Los_killiancitos_progra.Abstracciones.AccesoADatos.BitacoraEventos.ObtenerLaListaDeBitacora;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.BitacoraEventos.ObtenerLaListaDeBitacora
{
    public class ObtenerLaListaDeBitacoraAD : IObtenerLaListaDeBitacoraAD
    {
        private readonly Contexto elContexto;

        public ObtenerLaListaDeBitacoraAD()
        {
            elContexto = new Contexto();
        }

        public List<BitacoraDto> Obtener()
        {
            var laListaDeBitacora = elContexto.BitacoraEventos.ToList();
            var laListaConvertida = (from laBitacora in laListaDeBitacora
                                     select new BitacoraDto
                                     {
                                         IdEvento = laBitacora.IdEvento,
                                         TablaDeEvento = laBitacora.TablaDeEvento,
                                         TipoDeEvento = laBitacora.TipoDeEvento,
                                         FechaDeEvento = laBitacora.FechaDeEvento,
                                         DescripcionDeEvento = laBitacora.DescripcionDeEvento,
                                         StackTrace = laBitacora.StackTrace,
                                         DatosAnteriores = laBitacora.DatosAnteriores,
                                         DatosPosteriores = laBitacora.DatosPosteriores
                                     }).ToList();

            return laListaConvertida;
        }
    }
}