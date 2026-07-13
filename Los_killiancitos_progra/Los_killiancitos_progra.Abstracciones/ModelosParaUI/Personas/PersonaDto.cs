using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        [DisplayName("Identificación")]
        public string identificacionPersona { get; set; }
        [Required]
        [DisplayName("Tipo de identificación")]
        public int tipoIdentificacion { get; set; }
        [Required]
        [DisplayName("Nombre")]
        public string nombrePersona { get; set; }
        [Required]
        [DisplayName("Primer apellido")]

        public string primerApellido { get; set; }
        [Required]
        [DisplayName("Segundo apellido")]
        public string segundoApellido{ get; set; }
        [Required]
        [DisplayName("Teléfono")]
        public string telefono { get; set; }
        [Required]
        [DisplayName("Correo electrónico")]
        public string correElectronico { get; set; }
        [Required]
        [DisplayName("Dirección")]
        public string direccion { get; set; }
        [Required]
        [DisplayName("Estado de riesgo")]
        public int estadoDeRiesgo{ get; set; }
        [Required]
        [DisplayName("Fecha de registro")]
        public DateTime fechaDeRegistro { get; set; }
        [DisplayName("Fecha de modificación")]
        public DateTime? fechaDeModificacion { get; set; }
        [DisplayName("Estado")]
        public bool estado { get; set; }
    }
}

