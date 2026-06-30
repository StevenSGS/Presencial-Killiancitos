using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos
{
    public class BitacoraDto
    {
       
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "La tabla del evento es obligatoria.")]
        [Display(Name = "Tabla del Evento")]
        public string TablaDeEvento { get; set; }

        [Required(ErrorMessage = "El tipo de evento es obligatorio.")]
        [Display(Name = "Tipo de Evento")]
        public string TipoDeEvento { get; set; }

        [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
        [Display(Name = "Fecha del Evento")]
        public DateTime FechaDeEvento { get; set; }

        [Required(ErrorMessage = "La descripción del evento es obligatoria.")]
        [Display(Name = "Descripción del Evento")]
        public string DescripcionDeEvento { get; set; }

        [Required(ErrorMessage = "El Stack Trace es obligatorio.")]
        [Display(Name = "Stack Trace")]
        public string StackTrace { get; set; }

        [Display(Name = "Datos Anteriores")]
        public string DatosAnteriores { get; set; }

        [Display(Name = "Datos Posteriores")]
        public string DatosPosteriores { get; set; }
    }
}
