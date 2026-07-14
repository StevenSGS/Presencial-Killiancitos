using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("Archivo")]

    public class ArchivosAnalisisEntidad
    {
        [Key]
        [Column("IdArchivo")]
        public int IdArchivo { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("TextoDelArchivo")]
        public string TextoDelArchivo { get; set; }  

        [Column("Fuente")]
        public string Fuente { get; set; }

        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }

    }
}
