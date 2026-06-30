using Los_killiancitos_progra.Abstracciones.AccesoADatos.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.BitacoraEventos
{
    public class RegistrarBitacoraAD : IRegistrarBitacoraAD
    {
        private readonly Contexto elContexto;

        public RegistrarBitacoraAD()
        {
            elContexto = new Contexto();
        }

        public void RegistrarEvento(BitacoraDto laBitacora)
        {
            BitacoraEventosEntidad entidadAGuardar = ConvertirEntidad(laBitacora);

            elContexto.Set<BitacoraEventosEntidad>().Add(entidadAGuardar);
            elContexto.SaveChanges();
        }

     
        private BitacoraEventosEntidad ConvertirEntidad(BitacoraDto laBitacora)
        {
            return new BitacoraEventosEntidad
            {
                TablaDeEvento = laBitacora.TablaDeEvento,
                TipoDeEvento = laBitacora.TipoDeEvento,
                FechaDeEvento = laBitacora.FechaDeEvento,
                DescripcionDeEvento = laBitacora.DescripcionDeEvento,
                StackTrace = laBitacora.StackTrace,
                DatosAnteriores = laBitacora.DatosAnteriores,
                DatosPosteriores = laBitacora.DatosPosteriores
            };
        }
    }

}
