using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona
{
    public class AnalisisPersonaDto
    {
        [Key]
        [Required]
        
        public int IdAnalisis { get; set; }
        [Required]
        public string IdPersona { get; set; }
        [Required]
        public int NivelDeRiesgoGenerado { get; set; }
        [Required]
        public int TotalDePalabrasClaveEncontradas { get; set; }
        [Required]
        public int CantidadDeArchivosEmparejados { get; set; }
        [Required]
        public DateTime FechaDeAnalisis { get; set; }
        [Required]
        public string Comentario { get; set; }
    }
}

