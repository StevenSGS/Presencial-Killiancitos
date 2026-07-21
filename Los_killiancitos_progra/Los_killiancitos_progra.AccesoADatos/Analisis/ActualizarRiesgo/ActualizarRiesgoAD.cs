using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ActualizarRiesgo;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Diagnostics;
using System.Linq;

namespace Los_killiancitos_progra.AccesoADatos.Analisis.ActualizarRiesgo
{
    public class ActualizarRiesgoAD : IActualizarRiesgoAD
    {

        private readonly Contexto contexto;

        public ActualizarRiesgoAD()
        {
            contexto = new Contexto();


        }

        public bool Actualizar(int idPersona, int nivelRiesgo, DateTime fecha)
        {
            try
            {
                PersonaEntidad persona = contexto.Personas.FirstOrDefault(personaRegistrada => personaRegistrada.id == idPersona);

                if (persona == null)
                {
                    return false;
                }

                persona.estadoDeRiesgo = nivelRiesgo;
                persona.fechaDeModificacion = fecha;

                contexto.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error al actualizar el nivel de riesgo de la persona: " + ex.Message);

                return false;
            }
        }
    }
}
