using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Analisis.VerTodosLosAnalisis
{
    public class VerTodosLosAnalisisAD : IVerTodosLosAnalisisAD
    {
        Contexto elContexto;

        public VerTodosLosAnalisisAD()
        {
            elContexto = new Contexto();
        }
        public List<AnalisisPersonaDto> ObtenerTodosLosAnalisis(string idPersona)
        {
            List<AnalisisPersonaDto> listaAnalisis = (from analisis in elContexto.AnalisisPersonas 
                                                      where analisis.idPersona == idPersona
                                                      select new AnalisisPersonaDto
                                                      {
                                                          
                                                          IdAnalisis = analisis.idAnalisis,
                                                          IdPersona = analisis.idPersona,
                                                          NivelDeRiesgoGenerado = analisis.nivelDeRiesgoGenerado,
                                                          TotalDePalabrasClaveEncontradas = analisis.totalDePalabrasClaveEncontradas,
                                                          CantidadDeArchivosEmparejados = analisis.cantidadDeArchivosEmparejados,
                                                          FechaDeAnalisis = analisis.fechaDeAnalisis,
                                                          Comentario = analisis.comentario
                                                      }).ToList();
            return listaAnalisis;
        }
    }
}
