using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas
{
    public class PersonaDto
    {
        public int id { get; set; }
        [Required]
        public string identificacionPersona { get; set; }
        [Required]
        public int tipoIdentificacion { get; set; }
        [Required]
        public string nombrePersona { get; set; }

        public string primerApellido { get; set; }

        public string segundoApellido{ get; set; }
        [Required]
        public string telefono { get; set; }
        [Required]
        public string correElectronico { get; set; }
        [Required]
        public string direccion { get; set; }
        [Required]
        public int estadoDeRiesgo{ get; set; }
        [Required]
        public DateTime fechaDeRegistro { get; set; }
        public DateTime? fechaDeModificacion { get; set; }

        public bool estado { get; set; }
    }
}

