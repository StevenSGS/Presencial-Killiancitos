using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Personas.ConsultaPersona
{
    public class ConsultaPersonaAD : IConsultaPersonaAD
    {
        private readonly Contexto elContexto;

        public ConsultaPersonaAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteIdentificacion(string identificacion)
        {
            return elContexto.Personas.Any(persona => persona.identificacionPersona == identificacion);
        }
    }
}
