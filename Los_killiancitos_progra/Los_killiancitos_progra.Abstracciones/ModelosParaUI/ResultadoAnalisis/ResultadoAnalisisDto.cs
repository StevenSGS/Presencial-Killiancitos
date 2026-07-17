using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis
{
    public class ResultadoAnalisisDto
    {
        public int NivelDeRiesgoGenerado { get; set; }

        public int TotalDePalabrasClaveEncontradas { get; set; }

        public int CantidadDeArchivosEmparejados { get; set; }

        public string Comentario { get; set; }
    }
}
