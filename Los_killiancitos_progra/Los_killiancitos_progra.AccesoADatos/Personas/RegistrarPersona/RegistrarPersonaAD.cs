using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.RegistrarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Personas.RegistrarPersona
{
    public class RegistrarPersonaAD : IRegistrarPersonaAD
    {
        private readonly Contexto elContexto;

        public RegistrarPersonaAD()
        {
            elContexto = new Contexto();
        }
        public int Registrar(PersonaDto laPersonaARegistrar)
        {
            PersonaEntidad laPersonaAGuardar = ConvertirEntidad(laPersonaARegistrar);
            elContexto.Personas.Add(laPersonaAGuardar);
            return elContexto.SaveChanges();
        }
        private PersonaEntidad ConvertirEntidad(PersonaDto laPersona)
        {
            return new PersonaEntidad
            {
                identificacionPersona = laPersona.identificacionPersona,
                tipoIdentificacion = laPersona.tipoIdentificacion,
                nombrePersona = laPersona.nombrePersona,
                primerApellido = laPersona.primerApellido,
                segundoApellido = laPersona.segundoApellido,
                telefono = laPersona.telefono,
                correElectronico = laPersona.correElectronico,
                direccion = laPersona.direccion,
                estadoDeRiesgo = laPersona.estadoDeRiesgo,
                fechaDeRegistro = laPersona.fechaDeRegistro,
                fechaDeModificacion = laPersona.fechaDeModificacion,
                estado = laPersona.estado,
            };
        }
    }
}