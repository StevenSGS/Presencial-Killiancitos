using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.AnalizarPersona
{
    public interface IAnalizarPersonaLN
    {
        ValidacionGeneralDto Analizar(int idPersona);
    }
}
