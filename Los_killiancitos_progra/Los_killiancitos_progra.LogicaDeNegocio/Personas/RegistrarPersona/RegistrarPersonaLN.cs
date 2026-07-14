using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.RegistrarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.RegistrarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Personas.RegistrarPersona;
using Los_killiancitos_progra.AccesoADatos.Personas.ConsultaPersona;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas;

namespace Los_killiancitos_progra.LogicaDeNegocio.Personas.RegistrarPersona
{
    public class RegistrarPersonaLN : IRegistrarPersonaLN
    {
        private readonly IRegistrarPersonaAD _registrarPersona;
        private readonly IConsultaPersonaAD _consultaPersonaAD;
        private readonly IObtenerFechaLN _obtenerFecha;
        public RegistrarPersonaLN() {
            _registrarPersona = new RegistrarPersonaAD();
            _consultaPersonaAD = new ConsultaPersonaAD();
            _obtenerFecha = new ObtenerFechaLN();
        
        }

        public int Registrar(PersonaDto laPersonaARegistrar)
        {
            try
            {
                // Verificar duplicado por identificación
                if (_consultaPersonaAD.ExisteIdentificacion(laPersonaARegistrar.identificacionPersona))
                {
                    
                    throw new Exception("Ya existe una persona registrada con esta misma identificación.");
                }

                laPersonaARegistrar.fechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
                laPersonaARegistrar.fechaDeModificacion = null;
                laPersonaARegistrar.estadoDeRiesgo = 0;
                laPersonaARegistrar.estado = true;
                int cantidadDeFilasGuardadas = _registrarPersona.Registrar(laPersonaARegistrar);
                return cantidadDeFilasGuardadas;
            }
            catch (Exception ex)
            {
                // Aquí se puede registrar el error en un log; por simplicidad relanzamos la excepción
                throw new ApplicationException("Error al registrar la persona.", ex);
            }

        }
    }
}
