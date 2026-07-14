using Los_killiancitos_progra.Abstracciones.ModelosParaUI.HistoricoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ObtenerHistoricoAnalisis
{
    public interface IObtenerHistoricoAnalisisAD
    {
        List<HistoricoAnalisisDto> Obtener();
    }
}
