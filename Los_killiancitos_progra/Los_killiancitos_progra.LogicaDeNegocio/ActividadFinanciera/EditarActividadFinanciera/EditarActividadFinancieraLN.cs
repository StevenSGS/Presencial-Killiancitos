using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.EditarEntidadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera
{
    public class EditarActividadFinancieraLN : IEditarActividadFinancieraLN
    {
        private readonly IEditarActividadFinancieraAD _editarActividadFinancieraAD;
        private readonly IConsultaNombreActividadEditarAD _consultaActividadAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public EditarActividadFinancieraLN()
        {
            _editarActividadFinancieraAD = new EditarEntidadFinancieraAD();
            _consultaActividadAD = new ConsultaNombreActividadEditarAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public ModeloValidacionEditarActividadFinancieraDto Editar(ActividadesFinancierasDto laActividadAEditar)
        {
            try
            {
                if (_consultaActividadAD.ExisteNombreActividadEditar(
                    laActividadAEditar.IdActividadFinanciera,
                    laActividadAEditar.NombreActividadFinanciera))
                {
                    throw new Exception("Ya existe una actividad financiera registrada con ese nombre.");
                }

                laActividadAEditar.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();

                int filas = _editarActividadFinancieraAD.Editar(laActividadAEditar);

                return new ModeloValidacionEditarActividadFinancieraDto
                {
                    esValido = true,
                    mensaje = "Actividad financiera editada correctamente.",
                    cantidadDeDatoAfectados = filas
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionEditarActividadFinancieraDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeDatoAfectados = 0
                };
            }
        }
    }
}