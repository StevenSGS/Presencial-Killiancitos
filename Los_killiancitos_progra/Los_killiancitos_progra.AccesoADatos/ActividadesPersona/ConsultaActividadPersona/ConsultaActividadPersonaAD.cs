using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ConsultaActividadPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadesPersona.ConsultaActividadPersona
{
    public class ConsultaActividadPersonaAD : IConsultaActividadPersonaAD
    {
        private readonly Contexto elContexto;

        public ConsultaActividadPersonaAD()
        {
            elContexto = new Contexto();
        }

        public bool ExisteActividad(int idPersona, int idActividadFinanciera)
        {
            return elContexto.ActividadesPersona.Any(
                actividadPersona => actividadPersona.IdPersona == idPersona && actividadPersona.IdActividadFinanciera == idActividadFinanciera
            );
        }

        public ActividadesPersonaDto ObtenerPorPersonaYActividad(int idPersona, int idActividadFinanciera)
        {
            ActividadesPersonaDto laActividadObtenida = (from actividadPersona in elContexto.ActividadesPersona
                                                         where actividadPersona.IdPersona == idPersona
                                                               && actividadPersona.IdActividadFinanciera == idActividadFinanciera
                                                         select new ActividadesPersonaDto
                                                         {
                                                             IdActividadPersona = actividadPersona.IdActividadPersona,
                                                             IdActividadFinanciera = actividadPersona.IdActividadFinanciera,
                                                             IdPersona = actividadPersona.IdPersona,
                                                             FechaDeRegistro = actividadPersona.FechaDeRegistro,
                                                             FechaDeModificacion = actividadPersona.FechaDeModificacion,
                                                             Estado = actividadPersona.Estado
                                                         }).FirstOrDefault();
            return laActividadObtenida;
        }
    }
}
