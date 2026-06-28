using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerLaListaDePersonasAD;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Personas.ObtenerLaListaDePersonas
{
    public class ObtenerLaListaDePersonasAD : IObtenerLaListaDePersonasAD
    {
        Contexto elContexto;
        public ObtenerLaListaDePersonasAD()
        {
            elContexto = new Contexto();
        }
        public List<PersonaDto> Obtener()
        {
            List<PersonaDto> laPersonaConvertida = (from laPersona in elContexto.Personas
                                                    select new PersonaDto {
                                                    id= laPersona.id,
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
                                                    }).ToList();

            return laPersonaConvertida;
        }
    }
}
