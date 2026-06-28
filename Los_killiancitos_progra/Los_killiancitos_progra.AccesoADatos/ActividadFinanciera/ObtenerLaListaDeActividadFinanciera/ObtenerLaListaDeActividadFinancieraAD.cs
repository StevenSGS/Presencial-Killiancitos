using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera
{
    public class ObtenerLaListaDeActividadFinancieraAD : IObtenerLaListaDeActividadFinancieraAD
    {
        Contexto elContexto;

        public ObtenerLaListaDeActividadFinancieraAD()
        {
            elContexto = new Contexto();
        }

        public List<ActividadesFinancierasDto> Obtener()
        {
            List<ActividadFinancieraEntidad> laListaDeActividad = elContexto.actividadFinanciera.ToList();
            List<ActividadesFinancierasDto> laListaConvertida = (from laActividad in elContexto.actividadFinanciera
                                                                 select new ActividadesFinancierasDto
                                                                 {
                                                                     IdActividadFinanciera = laActividad.IdActividadFinanciera,
                                                                     NombreActividadFinanciera = laActividad.NombreActividadFinanciera,
                                                                     NivelDeRiesgo = laActividad.NivelDeRiesgo,
                                                                     DescripcionActividadFinanciera = laActividad.DescripcionActividadFinanciera,
                                                                     FechaDeRegistro = laActividad.FechaDeRegistro,
                                                                     FechaDeModificacion = laActividad.FechaDeModificacion,
                                                                     Estado = laActividad.Estado

                                                                 }).ToList();
            return laListaConvertida;
        }
    }
    
}
