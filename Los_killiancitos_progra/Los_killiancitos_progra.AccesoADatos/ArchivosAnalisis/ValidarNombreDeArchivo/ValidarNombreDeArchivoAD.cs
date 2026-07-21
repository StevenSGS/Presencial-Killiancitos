using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Diagnostics;
using System.Linq;

namespace Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo
{
    public class ValidarNombreDeArchivoAD : IValidarNombreDeArchivoAD
    {
        private readonly Contexto contexto;

        public ValidarNombreDeArchivoAD()
        {
            contexto = new Contexto();
        }

        public bool ValidaNombre(string nombre)
        {
            try
            {
                string nombreNormalizado = nombre.Trim().ToLower();

                bool nombreExistente = contexto.ArchivosAnalisis.Any(archivoRegistrado => archivoRegistrado.Nombre
                .Trim()
                .ToLower() == nombreNormalizado);

                return nombreExistente;
            }

            catch (Exception ex)
            {
                Debug.WriteLine("Error al validar el nombre del archivo: " + ex.Message);

                return true;
            }
        }
    }
}
