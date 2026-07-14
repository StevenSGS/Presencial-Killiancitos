using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Analisis.ObtenerArchivosAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis
{
    public class ObtenerArchivosAnalisisLN : IObtenerArchivosAnalisisLN
    {
        private readonly ObtenerArchivosAnalisisAD _obtenerArchivosAnalisisAD;

        public ObtenerArchivosAnalisisLN()
        {
            _obtenerArchivosAnalisisAD = new ObtenerArchivosAnalisisAD();
        }

        public List<ArchivosAnalisisDto> ObtenerPorPersona(PersonaDto laPersona)
        {
            return _obtenerArchivosAnalisisAD.ObtenerPorPersona(laPersona);
        }
    }
}
