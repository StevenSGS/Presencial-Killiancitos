using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis
{
    public class ArchivosAnalisisDto
    {
        [Key]
        [DisplayName("Id de Archivo")]
        public int IdArchivo { get; set; }

        [Required]
        [StringLength(10, ErrorMessage = "El nombre no puede tener más de 10 caracteres.")]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [Required]
        [DisplayName("Texto del Archivo")]
        public string TextoDelArchivo { get; set; }

        [Required]
        [StringLength(2000, ErrorMessage = "La fuente no puede tener más de 2000 caracteres.")]
        [DisplayName("Fuente")]
        public string Fuente { get; set; }

        [Required]
        [DisplayName("Fecha de Registro")]
        public DateTime FechaDeRegistro { get; set; }
    }
}
