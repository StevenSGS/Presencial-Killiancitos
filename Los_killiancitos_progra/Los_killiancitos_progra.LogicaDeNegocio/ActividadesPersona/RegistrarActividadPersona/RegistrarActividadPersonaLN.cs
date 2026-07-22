using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ConsultaActividadPersona;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.EditarActividadPersona;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.ActividadesPersona.ConsultaActividadPersona;
using Los_killiancitos_progra.AccesoADatos.ActividadesPersona.EditarActividadPersona;
using Los_killiancitos_progra.AccesoADatos.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.RegistrarActividadPersona
{
    public class RegistrarActividadPersonaLN : IRegistrarActividadPersonaLN
    {
        private readonly IRegistrarActividadPersonaAD _registrarActividadPersonaAD;
        private readonly IEditarActividadPersonaAD _editarActividadPersonaAD;
        private readonly IConsultaActividadPersonaAD _consultaActividadPersonaAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public RegistrarActividadPersonaLN()
        {
            _registrarActividadPersonaAD = new RegistrarActividadPersonaAD();
            _editarActividadPersonaAD = new EditarActividadPersonaAD();
            _consultaActividadPersonaAD = new ConsultaActividadPersonaAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public ModeloValidacionAgregarActividadPersonaDto Registrar(ActividadesPersonaDto laActividadPersonaARegistrar)
        {
            try
            {
                ActividadesPersonaDto registroExistente = _consultaActividadPersonaAD
                    .ObtenerPorPersonaYActividad(laActividadPersonaARegistrar.IdPersona, laActividadPersonaARegistrar.IdActividadFinanciera);

                if (registroExistente != null)
                {
                    if (registroExistente.Estado)
                    {
                        return new ModeloValidacionAgregarActividadPersonaDto
                        {
                            esValido = false,
                            mensaje = "La actividad financiera ya se encuentra registrada para esta persona.",
                            cantidadDeFilasGuardadas = 0
                        };
                    }

                    registroExistente.Estado = true;
                    registroExistente.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
                    int filas = _editarActividadPersonaAD.Editar(registroExistente);
                    return new ModeloValidacionAgregarActividadPersonaDto
                    {
                        esValido = true,
                        mensaje = "Actividad financiera registrada para la persona correctamente.",
                        cantidadDeFilasGuardadas = filas
                    };
                }

                laActividadPersonaARegistrar.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
                laActividadPersonaARegistrar.FechaDeModificacion = null;
                laActividadPersonaARegistrar.Estado = true;
                int cantidadFilasAfectadas = _registrarActividadPersonaAD.Registrar(laActividadPersonaARegistrar);
                return new ModeloValidacionAgregarActividadPersonaDto
                {
                    esValido = true,
                    mensaje = "Actividad financiera registrada para la persona correctamente.",
                    cantidadDeFilasGuardadas = cantidadFilasAfectadas
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionAgregarActividadPersonaDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeFilasGuardadas = 0
                };
            }
        }
    }
}
