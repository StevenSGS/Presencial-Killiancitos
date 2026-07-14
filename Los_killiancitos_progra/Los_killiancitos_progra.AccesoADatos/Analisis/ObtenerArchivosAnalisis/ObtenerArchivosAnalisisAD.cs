using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Analisis.ObtenerArchivosAnalisis
{
    public  class ObtenerArchivosAnalisisAD : IObtenerArchivosAnalisisAD
    {
        private readonly Contexto elContexto;

        public ObtenerArchivosAnalisisAD()
        {
            elContexto = new Contexto();
        }
        public List<ArchivosAnalisisDto> ObtenerPorPersona(PersonaDto laPersona)
        {
            List<ArchivosAnalisisDto> archivosEmparejados = new List<ArchivosAnalisisDto>();

            
            if (laPersona.tipoIdentificacion == 1)
            {
                archivosEmparejados = (from archivo in elContexto.ArchivosAnalisis 
                                       where archivo.TextoDelArchivo.Contains(laPersona.nombrePersona) ||
                                             archivo.TextoDelArchivo.Contains(laPersona.primerApellido) ||
                                             archivo.TextoDelArchivo.Contains(laPersona.segundoApellido) ||
                                             archivo.TextoDelArchivo.Contains(laPersona.identificacionPersona)
                                       select new ArchivosAnalisisDto
                                       {
                                           IdArchivo = archivo.IdArchivo,
                                           Nombre = archivo.Nombre,
                                           TextoDelArchivo = archivo.TextoDelArchivo,
                                           Fuente = archivo.Fuente,
                                           FechaDeRegistro = archivo.FechaDeRegistro
                                       }).ToList();
            }
            else
            {
                
                archivosEmparejados = (from archivo in elContexto.ArchivosAnalisis
                                           
                                       where archivo.TextoDelArchivo.Contains(laPersona.nombrePersona) ||
                                             archivo.TextoDelArchivo.Contains(laPersona.identificacionPersona)
                                       select new ArchivosAnalisisDto
                                       {
                                           IdArchivo = archivo.IdArchivo,
                                           Nombre = archivo.Nombre,
                                           TextoDelArchivo = archivo.TextoDelArchivo,
                                           Fuente = archivo.Fuente,
                                           FechaDeRegistro = archivo.FechaDeRegistro
                                       }).ToList();
            }

            return archivosEmparejados;
        }
    }
}
