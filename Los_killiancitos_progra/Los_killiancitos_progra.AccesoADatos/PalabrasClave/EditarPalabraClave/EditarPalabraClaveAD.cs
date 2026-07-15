using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.PalabrasClave.EditarPalabraClave
{
    public class EditarPalabraClaveAD : IEditarPalabraClaveAD
    {
        private readonly Contexto elContexto;

        public EditarPalabraClaveAD()
        {
            elContexto = new Contexto();
        }

        public int Editar(PalabraClaveDto laPalabraClaveAEditar)
        {
            PalabraClaveEntidad entidadEnBase = elContexto.PalabrasClave.Where(palabraClave => palabraClave.IdPalabra == laPalabraClaveAEditar.IdPalabra).FirstOrDefault();

            if (entidadEnBase != null)
            {
                entidadEnBase.Palabra = laPalabraClaveAEditar.Palabra;
                entidadEnBase.Orden = laPalabraClaveAEditar.Orden;
                entidadEnBase.Estado = laPalabraClaveAEditar.Estado;
                entidadEnBase.FechaDeModificacion = laPalabraClaveAEditar.FechaDeModificacion;
                return elContexto.SaveChanges();
            }
            return 0;
        }
    }
}
