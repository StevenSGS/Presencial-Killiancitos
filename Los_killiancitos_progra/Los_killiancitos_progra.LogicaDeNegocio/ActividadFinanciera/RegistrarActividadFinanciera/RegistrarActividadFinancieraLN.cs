using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ConsultaActividadFinanciera;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera
{
    public class RegistrarActividadFinancieraLN : IRegistrarActividadFinancieraLN
    {
        private readonly IObtenerFechaLN _obtenerFecha;
        private readonly IRegistrarActividadFinancieraAD _registrarActividadFinancieraAD;
        private readonly IConsultaActividadFinancieraAD _consultaActividadAD;

        public RegistrarActividadFinancieraLN()
        {
            _obtenerFecha = new ObtenerFechaLN();
            _registrarActividadFinancieraAD = new RegistrarActividadFinancieraAD();
            _consultaActividadAD = new ConsultaActividadFinancieraAD();
        }

        public ModeloValidacionAgregarActividadFinancieraDto Registrar(ActividadesFinancierasDto laActividadAGuardar)
        {
            try
            {
                if (_consultaActividadAD.ExisteNombreActividad(laActividadAGuardar.NombreActividadFinanciera))
                {
                    throw new Exception("Ya existe una actividad financiera registrada con ese nombre.");
                }

                laActividadAGuardar.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
                laActividadAGuardar.FechaDeModificacion = null;

                int filas = _registrarActividadFinancieraAD.Registrar(laActividadAGuardar);

                return new ModeloValidacionAgregarActividadFinancieraDto
                {
                    esValido = true,
                    mensaje = "Actividad financiera registrada correctamente.",
                    cantidadDeFilasGuardadas = filas
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionAgregarActividadFinancieraDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeFilasGuardadas = 0
                };
            }
        }
    }
}
