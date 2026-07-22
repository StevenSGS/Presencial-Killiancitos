using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.EditarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.EliminarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.ActividadesPersona.EditarActividadPersona;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.EliminarActividadPersona
{
    public class EliminarActividadPersonaLN : IEliminarActividadPersonaLN
    {
        private readonly IEditarActividadPersonaAD _editarActividadPersonaAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public EliminarActividadPersonaLN()
        {
            _editarActividadPersonaAD = new EditarActividadPersonaAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public ModeloValidacionEliminarActividadPersonaDto Eliminar(int idActividadPersona)
        {
            try
            {
                ActividadesPersonaDto laActividadAEliminar = new ActividadesPersonaDto
                {
                    IdActividadPersona = idActividadPersona,
                    Estado = false,
                    FechaDeModificacion = _obtenerFecha.ObtenerFechaActual()
                };

                int cantidadDeDatosAfectados = _editarActividadPersonaAD.Editar(laActividadAEliminar);
                return new ModeloValidacionEliminarActividadPersonaDto
                {
                    esValido = true,
                    mensaje = "Actividad financiera eliminada de la persona correctamente.",
                    cantidadDeDatoAfectados = cantidadDeDatosAfectados
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionEliminarActividadPersonaDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeDatoAfectados = 0
                };
            }
        }
    }
}
