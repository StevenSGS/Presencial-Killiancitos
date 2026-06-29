using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis
{
    public class ObtenerArchivosDeAnalisisLN: IObtenerArchivosDeAnalisisLN
    {
        private readonly IObtenerArchivosDeAnalisisAD _obtenerArchivosDeAnalisisAD;

        public ObtenerArchivosDeAnalisisLN()
        {
            _obtenerArchivosDeAnalisisAD = new ObtenerArchivosDeAnalisisAD();
        }

        public List<ArchivosAnalisisDto> ObtenerArchivos()
        {
            return _obtenerArchivosDeAnalisisAD.ObtenerArchivos();
        }

    }
}
