using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;

namespace Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis
{
    public class ResultadoRealizarAnalisisDto : ValidacionGeneralDto
    {
        public AnalisisPersonaDto resultado { get; set; }
    }
}
