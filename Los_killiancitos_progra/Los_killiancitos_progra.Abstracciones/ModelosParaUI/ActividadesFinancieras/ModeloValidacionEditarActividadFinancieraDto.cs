using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras
{
    public class ModeloValidacionEditarActividadFinancieraDto : ValidacionGeneralDto
    {
        public int cantidadDeDatoAfectados { get; set; }
    }
}