using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ObtenerArchivoPorId
{
    public class ObtenerArchivoPorIdAD: IObtenerArchivoPorIdAD
    {
        private readonly Contexto contexto;

        public ObtenerArchivoPorIdAD()
        {
            contexto = new Contexto();
        }

        public ArchivosAnalisisDto ObtenerPorId(int id)
        {
            ArchivosAnalisisDto archivo = (from a in contexto.ArchivosAnalisis where a.IdArchivo == id
                                           select new ArchivosAnalisisDto
                                           {
                                               IdArchivo = a.IdArchivo,
                                               Nombre = a.Nombre,
                                               TextoDelArchivo = a.TextoDelArchivo,
                                               Fuente = a.Fuente,
                                               FechaDeRegistro = a.FechaDeRegistro

                                           }).FirstOrDefault();

            return archivo;
        }
    }
}
