using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis
{
    public interface IRegistrarArchivoDeAnalisisAD
    {
        int Registrar(ArchivosAnalisisDto archivo);
    }
}
