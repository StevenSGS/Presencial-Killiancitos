using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{
    [Table("Analisis_Persona")]
    public class AnalisisPersonaEntidad
    {
        [Key]
            [Column("IdAnalisis")]
            public int idAnalisis { get; set; }

            [Required]
            [Column("IdPersona")]
            public string idPersona { get; set; }

            [Required]
            [Column("NivelDeRiesgoGenerado")]
            public int nivelDeRiesgoGenerado { get; set; }

            [Required]
            [Column("TotalDePalabrasClaveEncontradas")]
            public int totalDePalabrasClaveEncontradas { get; set; }

            [Required]
            [Column("CantidadDeArchivosEmparejados")]
            public int cantidadDeArchivosEmparejados { get; set; }

            [Required]
            [Column("FechaDeAnalisis")]
            public DateTime fechaDeAnalisis { get; set; }

            [Required]
            [Column("Comentario")]
            public string comentario { get; set; }
        }
    }

