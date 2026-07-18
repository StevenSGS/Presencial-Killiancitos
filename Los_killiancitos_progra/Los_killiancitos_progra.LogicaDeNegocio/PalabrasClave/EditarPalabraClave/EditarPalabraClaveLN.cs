using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.EditarPalabraClave
{
    public class EditarPalabraClaveLN : IEditarPalabraClaveLN
    {
        private readonly IEditarPalabraClaveAD _editarPalabraClaveAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public EditarPalabraClaveLN()
        {
            _editarPalabraClaveAD = new EditarPalabraClaveAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public int Editar(PalabraClaveDto laPalabraClaveAEditar)
        {
            laPalabraClaveAEditar.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
            int cantidadDeDatosAfectados = _editarPalabraClaveAD.Editar(laPalabraClaveAEditar);
            return cantidadDeDatosAfectados;
        }
    }
}
