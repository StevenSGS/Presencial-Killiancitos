using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ConsultaPalabraClave;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.ConsultaPalabraClave;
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
        private readonly IConsultaPalabraClaveEditarAD _consultaPalabraClaveAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public EditarPalabraClaveLN()
        {
            _editarPalabraClaveAD = new EditarPalabraClaveAD();
            _consultaPalabraClaveAD = new ConsultaPalabraClaveEditarAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public ModeloValidacionEditarPalabraClaveDto Editar(PalabraClaveDto laPalabraClaveAEditar)
        {
            try
            {
                if (_consultaPalabraClaveAD.ExistePalabraEditar(
                    laPalabraClaveAEditar.IdPalabra,
                    laPalabraClaveAEditar.Palabra))
                {
                    throw new Exception("Ya existe una palabra clave registrada con ese nombre.");
                }

                laPalabraClaveAEditar.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
                int cantidadDeDatosAfectados = _editarPalabraClaveAD.Editar(laPalabraClaveAEditar);

                return new ModeloValidacionEditarPalabraClaveDto
                {
                    esValido = true,
                    mensaje = "Palabra clave editada correctamente.",
                    cantidadDeDatoAfectados = cantidadDeDatosAfectados
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionEditarPalabraClaveDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeDatoAfectados = 0
                };
            }
        }
    }
}
