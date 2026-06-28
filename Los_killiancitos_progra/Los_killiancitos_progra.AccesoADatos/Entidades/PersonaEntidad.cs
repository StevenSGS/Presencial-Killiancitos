using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("Personas")]
    public class PersonaEntidad
    {
        [Column("IdPersona")]
        public int id { get; set; }
        [Required]
        [Column("IdentificacionPersona")]
        public string identificacionPersona { get; set; }
        [Required]
        [Column("TipoIdentificacion")]
        public int tipoIdentificacion { get; set; }
        [Required]
        [Column("NombrePersona")]
        public string nombrePersona { get; set; }
        [Column("PrimerApellidoPersona")]
        public string primerApellido { get; set; }
        [Column("SegundoApellidoPersona")]
        public string segundoApellido { get; set; }
        [Required]
        [Column("Telefono")]
        public string telefono { get; set; }
        [Required]
        [Column("CorreoElectronico")]
        public string correElectronico { get; set; }
        [Required]
        [Column("Direccion")]
        public string direccion { get; set; }
        [Required]
        [Column("EstadoDeRiesgo")]
        public int estadoDeRiesgo { get; set; }
        [Required]
        [Column("FechaDeRegistro")]
        public DateTime fechaDeRegistro { get; set; }
        [Column("FechaDeModificacion")]
        public DateTime? fechaDeModificacion { get; set; }
        [Column("Estado")]
        public bool estado { get; set; }
    }

}

