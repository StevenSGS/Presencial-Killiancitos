using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.AccesoADatos.Analisis.VerTodosLosAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.VerTodosLosAnalisis
{
    public class VerTodosLosAnalisisLN : IVerTodosLosAnalisisLN
    {
        private readonly IVerTodosLosAnalisisAD _verTodosLosAnalisisAD;
        public VerTodosLosAnalisisLN()
        {
            _verTodosLosAnalisisAD = new VerTodosLosAnalisisAD();
        }
        public List<AnalisisPersonaDto> ObtenerTodosLosAnalisis(string idPersona)
        {
            return _verTodosLosAnalisisAD.ObtenerTodosLosAnalisis(idPersona);
        }
    }
}
