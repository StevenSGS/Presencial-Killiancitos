using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis
{
    public class RegistrarArchivoDeAnalisisAD: IRegistrarArchivoDeAnalisisAD
    {
        private readonly Contexto contexto;

        public RegistrarArchivoDeAnalisisAD()
        {
            contexto = new Contexto();
        }

        public int Registrar(ArchivosAnalisisDto archivo)
        {
            ArchivosAnalisisEntidad archivosEntidad = ConvertirEntidad(archivo);
            contexto.ArchivosAnalisis.Add(archivosEntidad);
            int cantidadFilas = contexto.SaveChanges();
            return cantidadFilas;
        }

        private ArchivosAnalisisEntidad ConvertirEntidad(ArchivosAnalisisDto elArchivo)
        {
            return new ArchivosAnalisisEntidad
            {
                IdArchivo = elArchivo.IdArchivo,
                Nombre = elArchivo.Nombre,
                TextoDelArchivo = elArchivo.TextoDelArchivo,
                Fuente = elArchivo.Fuente,
                FechaDeRegistro = elArchivo.FechaDeRegistro
            };
        }
    }
}
