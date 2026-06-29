using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadesPersona.ObtenerActividadesPorPersona
{
    public class ObtenerActividadesPorPersonaAD : IObtenerActividadesPorPersonaAD
    {
        private readonly Contexto elContexto;

        public ObtenerActividadesPorPersonaAD()
        {
            elContexto = new Contexto();
        }

        public List<ActividadesPersonaDto> Obtener(int idPersona)
        {
            List<ActividadesPersonaDto> laListaObtenida = (from actividadPersona in elContexto.ActividadesPersona
                                                           join actividadFinanciera in elContexto.actividadFinanciera
                                                           on actividadPersona.IdActividadFinanciera equals actividadFinanciera.IdActividadFinanciera
                                                           where actividadPersona.IdPersona == idPersona && actividadPersona.Estado == true
                                                           select new ActividadesPersonaDto
                                                           {
                                                               IdActividadPersona = actividadPersona.IdActividadPersona,
                                                               IdActividadFinanciera = actividadPersona.IdActividadFinanciera,
                                                               IdPersona = actividadPersona.IdPersona,
                                                               NombreActividadFinanciera = actividadFinanciera.NombreActividadFinanciera,
                                                               NivelDeRiesgo = actividadFinanciera.NivelDeRiesgo,
                                                               FechaDeRegistro = actividadPersona.FechaDeRegistro,
                                                               FechaDeModificacion = actividadPersona.FechaDeModificacion,
                                                               Estado = actividadPersona.Estado
                                                           }).ToList();
            return laListaObtenida;
        }
    }
}
