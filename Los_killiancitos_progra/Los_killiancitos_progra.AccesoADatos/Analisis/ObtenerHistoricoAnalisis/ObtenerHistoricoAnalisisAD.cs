using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ObtenerHistoricoAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.HistoricoAnalisis;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Analisis.ObtenerHistoricoAnalisis
{
    public class ObtenerHistoricoAnalisisAD : IObtenerHistoricoAnalisisAD
    {
        private readonly Contexto elContexto;

        public ObtenerHistoricoAnalisisAD()
        {
            elContexto = new Contexto();
        }
        public List<HistoricoAnalisisDto> Obtener()
        {
            List<HistoricoAnalisisDto> elHistorico = (from laPersona in elContexto.Personas                    
                                                      where elContexto.AnalisisPersonas.Any(analisis => analisis.idPersona == laPersona.identificacionPersona)
                                                      select new HistoricoAnalisisDto
                                                      {
                                                          TipoDeIdentificacion = laPersona.tipoIdentificacion.ToString(),
                                                          Identificacion = laPersona.identificacionPersona,
                                                          Nombre = laPersona.nombrePersona,
                                                          PrimerApellido = laPersona.primerApellido,
                                                          SegundoApellido = laPersona.segundoApellido,
                                                          EstadoDeRiesgoActual = laPersona.estadoDeRiesgo,
                                                          FechaDelUltimoAnalisis = elContexto.AnalisisPersonas
                                                                                      .Where(analisis => analisis.idPersona == laPersona.identificacionPersona)
                                                                                      .Max(analisis => analisis.fechaDeAnalisis)
                                                      }).ToList();

            return elHistorico;
        }
    }
}
