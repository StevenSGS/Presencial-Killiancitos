using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.EditarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.EditarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Personas.EditarPersona;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Personas.EditarPersona
{
    public class EditarPersonaLN : IEditarPersonaLN
    {
        private readonly IEditarPersonaAD _editarPersona;
        private readonly IObtenerFechaLN _obtenerFecha;
        public EditarPersonaLN()
        {
            _editarPersona = new EditarPersonaAD();
            _obtenerFecha = new ObtenerFechaLN();

        }
        public ModeloDeValidacionEditarPersonaDto Editar(PersonaDto laPersonaAEditar)
        {
            try
            {
                laPersonaAEditar.fechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
                int cantidadDeDatosAfectados = _editarPersona.Editar(laPersonaAEditar);
                return new ModeloDeValidacionEditarPersonaDto
                {
                    esValido = true,
                    mensaje = "Persona editada correctamente",
                    cantidadDeDatoAfectados = cantidadDeDatosAfectados
                };
            }

            catch (Exception ex)
            {
                return new ModeloDeValidacionEditarPersonaDto
                {
                    esValido = false,
                    mensaje = "Error al editar la persona.",
                    cantidadDeDatoAfectados = 0
                };
            }
        }
    }
}