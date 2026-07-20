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
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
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
using System.Diagnostics;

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

        public bool Analizar(int idPersona)
        {
            try
            {
                if (idPersona <= 0)
                {
                    return false;
                }

                PersonaDto persona = _obtenerPersonaPorIdLN.Obtener(idPersona);

                if (persona == null)
                {
                    return false;
                }

                if (!persona.estado)
                {
                    return false;
                }

                IEnumerable<ArchivosAnalisisDto> archivos = _obtenerArchivosAnalisisLN.ObtenerPorPersona(persona);

                IEnumerable<PalabraClaveDto> palabrasClave = _obtenerListaDePalabrasClaveLN.Obtener();

                IEnumerable<ActividadesPersonaDto> actividades = _obtenerActividadesPorPersonaLN.Obtener(idPersona);

                AnalisisPersonaDto resultadoAnalisis = _realizarAnalisisLN.Realizar(
                    persona.identificacionPersona,
                    archivos,
                    palabrasClave,
                    actividades);

                if (resultadoAnalisis == null)
                {
                    return false;
                }

                resultadoAnalisis.FechaDeAnalisis = DateTime.Now;

                bool registrado = _registrarAnalisisLN.Registrar(resultadoAnalisis);

                if (!registrado)
                {
                    return false;
                }

                // Registrar en la bitácora
                _registrarBitacoraLN.RegistrarAccion(
                    "Analisis_Persona",
                    "Registrar",
                    null,
                    resultadoAnalisis,
                    null);

                bool riesgoActualizado = _actualizarRiesgoLN.Actualizar(
                    persona.id,
                    resultadoAnalisis.NivelDeRiesgoGenerado);

                return riesgoActualizado;
            }
            catch (Exception ex)
            {
                // Registrar error en la bitácora
                _registrarBitacoraLN.RegistrarAccion(
                    "Analisis_Persona",
                    "Error",
                    null,
                    null,
                    ex);

                Debug.WriteLine("Error al analizar la persona: " + ex.Message);

                return false;
            }
        }
    }
}