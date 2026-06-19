using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.EditarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Personas.EditarPersona
{
    public class EditarPersonaAD : IEditarPersonaAD
    {
        private readonly Contexto elContexto;

        public EditarPersonaAD()
        {
            elContexto = new Contexto();
        }
        public int Editar(PersonaDto laPersonaAEditar)
        {
            PersonaEntidad personaEnBase = elContexto.Personas.Where(persona => persona.id == laPersonaAEditar.id).FirstOrDefault();
            if (personaEnBase != null)
            {

                personaEnBase.nombrePersona = laPersonaAEditar.nombrePersona;
                personaEnBase.primerApellido = laPersonaAEditar.primerApellido;
                personaEnBase.segundoApellido = laPersonaAEditar.segundoApellido;
                personaEnBase.telefono = laPersonaAEditar.telefono;
                personaEnBase.correElectronico = laPersonaAEditar.correElectronico;
                personaEnBase.direccion = laPersonaAEditar.direccion;
                personaEnBase.fechaDeModificacion = laPersonaAEditar.fechaDeModificacion;
                personaEnBase.estado = laPersonaAEditar.estado;
                return elContexto.SaveChanges();
            }
            else
            {
                return 0;
            }
        }
    }
}