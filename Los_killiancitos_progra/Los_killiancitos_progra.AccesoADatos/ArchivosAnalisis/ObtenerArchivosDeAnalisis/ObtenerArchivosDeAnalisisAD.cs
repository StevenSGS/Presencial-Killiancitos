using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ObtenerArchivosDeAnalisis
{
    public class ObtenerArchivosDeAnalisisAD: IObtenerArchivosDeAnalisisAD
    {
        private readonly Contexto contexto;

        public ObtenerArchivosDeAnalisisAD()
        {
            contexto = new Contexto();
        }


        public List<ArchivosAnalisisDto> ObtenerArchivos()
        {
            List<ArchivosAnalisisEntidad> archivos = contexto.ArchivosAnalisis.ToList();

            List<ArchivosAnalisisDto> listaConvertida = (from a in archivos
            select new ArchivosAnalisisDto
            {
                IdArchivo = a.IdArchivo,
                Nombre = a.Nombre,
                TextoDelArchivo = a.TextoDelArchivo,
                Fuente = a.Fuente,
                FechaDeRegistro = a.FechaDeRegistro
            }).ToList();

            return listaConvertida;
        }
    }
}
