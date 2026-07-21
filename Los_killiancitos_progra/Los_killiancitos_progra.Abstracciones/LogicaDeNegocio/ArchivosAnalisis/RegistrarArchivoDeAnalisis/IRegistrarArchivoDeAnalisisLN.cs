using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis
{
    public interface IRegistrarArchivoDeAnalisisLN
    {
        ResultadoRegistrarArchivoDto Registrar(ArchivosAnalisisDto archivo);
    }
}
