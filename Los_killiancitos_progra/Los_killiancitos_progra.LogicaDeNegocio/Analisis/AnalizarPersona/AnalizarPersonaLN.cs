using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.AnalizarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RealizarAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.RealizarAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.AnalizarPersona
{
    public class AnalizarPersonaLN : IAnalizarPersonaLN
    {
        private readonly IObtenerPersonaPorIdLN _obtenerPersonaPorIdLN;
        private readonly IObtenerArchivosAnalisisLN _obtenerArchivosAnalisisLN;
        private readonly IObtenerListaDePalabrasClaveLN _obtenerListaDePalabrasClaveLN;
        private readonly IObtenerActividadesPorPersonaLN _obtenerActividadesPorPersonaLN;
        private readonly IRealizarAnalisisLN _realizarAnalisisLN;
        private readonly IActualizarRiesgoLN _actualizarRiesgoLN;
        private readonly IRegistrarAnalisisLN _registrarAnalisisLN;
        private readonly IRegistrarBitacoraLN _registrarBitacoraLN;

        public AnalizarPersonaLN()
        {
            _obtenerPersonaPorIdLN = new ObtenerPersonaPorIdLN();
            _obtenerArchivosAnalisisLN = new ObtenerArchivosAnalisisLN();
            _obtenerListaDePalabrasClaveLN = new ObtenerListaDePalabrasClaveLN();
            _obtenerActividadesPorPersonaLN = new ObtenerActividadesPorPersonaLN();
            _realizarAnalisisLN = new RealizarAnalisisLN();
            _actualizarRiesgoLN = new ActualizarRiesgoLN();
            _registrarAnalisisLN = new RegistrarAnalisisLN();
            _registrarBitacoraLN = new RegistrarBitacoraLN();
        }

        public ValidacionGeneralDto Analizar(int idPersona)
        {
            try
            {
                //throw new NotImplementedException("El método Analizar aún no ha sido implementado.");
                if (idPersona <= 0)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = "El id de la persona no es válido."
                    };
                }

                PersonaDto persona = _obtenerPersonaPorIdLN.Obtener(idPersona);

                if (persona == null)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = "El id de la persona no existe"
                    };
                }

                if (!persona.estado)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = "La persona se encuentra inactiva por lo que no se puede analizar."
                    };
                }

                List<ArchivosAnalisisDto> archivos = _obtenerArchivosAnalisisLN.ObtenerPorPersona(persona);

                List<PalabraClaveDto> palabrasClave = _obtenerListaDePalabrasClaveLN.Obtener();

                List<ActividadesPersonaDto> actividades = _obtenerActividadesPorPersonaLN.Obtener(idPersona);

                ResultadoRealizarAnalisisDto resultadoAnalisis = _realizarAnalisisLN.Realizar(persona.identificacionPersona, archivos, palabrasClave, actividades);

                if (!resultadoAnalisis.esValido)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = resultadoAnalisis.mensaje
                    };
                }

                AnalisisPersonaDto analisisPersona = resultadoAnalisis.resultado;

                bool registrado = _registrarAnalisisLN.Registrar(analisisPersona);

                if (!registrado)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = "No se pudo registrar el análisis."
                    };
                }

                bool riesgoActualizado = _actualizarRiesgoLN.Actualizar(persona.id, analisisPersona.NivelDeRiesgoGenerado);

                if (!riesgoActualizado)
                {
                    return new ValidacionGeneralDto
                    {
                        esValido = false,
                        mensaje = "El análisis se registró, pero no se pudo actualizar el nivel de riesgo de la persona."
                    };
                }

                _registrarBitacoraLN.RegistrarAccion("Analisis_Persona", "Registrar", null, resultadoAnalisis, null);

                return new ValidacionGeneralDto
                {
                    esValido = true,
                    mensaje = "El analisis se hizo correctamente"
                };
            }
            catch (Exception ex)
            {
                _registrarBitacoraLN.RegistrarAccion("Analisis_Persona", "Error", null, null, ex);
                return new ValidacionGeneralDto
                {
                    esValido = false,
                    mensaje = "No se pudo analizar la persona. Error: " + ex.Message
                };
            }
        }
    }
}