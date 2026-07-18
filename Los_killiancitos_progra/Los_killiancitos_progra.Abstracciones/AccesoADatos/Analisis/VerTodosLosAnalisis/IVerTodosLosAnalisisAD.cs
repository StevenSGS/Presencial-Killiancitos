using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.VerTodosLosAnalisis
{
    public interface IVerTodosLosAnalisisAD
    {
        List<AnalisisPersonaDto> ObtenerTodosLosAnalisis(string idPersona);
    }
}
