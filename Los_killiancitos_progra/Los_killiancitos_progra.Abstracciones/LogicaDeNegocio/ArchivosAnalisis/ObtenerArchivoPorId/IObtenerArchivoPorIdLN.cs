using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId
{
    public interface IObtenerArchivoPorIdLN
    {
        ArchivosAnalisisDto ObtenerPorId(int id);
    }
}
