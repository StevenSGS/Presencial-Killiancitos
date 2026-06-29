using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ObtenerArchivoPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId
{
    public class ObtenerArchivoPorIdLN: IObtenerArchivoPorIdLN
    {
        private readonly IObtenerArchivoPorIdAD _obtenerArchivoPorIdAD;

        public ObtenerArchivoPorIdLN()
        {
            _obtenerArchivoPorIdAD = new ObtenerArchivoPorIdAD();
        }

        public ArchivosAnalisisDto ObtenerPorId(int id)
        {
            return _obtenerArchivoPorIdAD.ObtenerPorId(id);
        }
    }

    
}
