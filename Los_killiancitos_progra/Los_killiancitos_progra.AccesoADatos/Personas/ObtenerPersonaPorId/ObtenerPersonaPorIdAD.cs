using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Personas.ObtenerPersonaPorId
{
    public class ObtenerPersonaPorIdAD : IObtenerPersonaPorIdAD
    {
        Contexto elContexto;

        public ObtenerPersonaPorIdAD()
        {
            elContexto = new Contexto();
        }
        public PersonaDto Obtener(int id)
        {
            PersonaDto laPersonaObtenida = (from laPersona in elContexto.Personas
                                            where laPersona.id == id
                                            select new PersonaDto
                                            {
                                                id = laPersona.id,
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
                                            }).FirstOrDefault();
            return laPersonaObtenida;
        }
    }
}
