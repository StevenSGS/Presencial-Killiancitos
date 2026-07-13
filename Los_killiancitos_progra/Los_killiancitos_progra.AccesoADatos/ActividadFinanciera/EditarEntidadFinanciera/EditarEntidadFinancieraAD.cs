using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.EditarEntidadFinanciera
{
    public class EditarEntidadFinancieraAD : IEditarActividadFinancieraAD
    {
        private readonly Contexto elContexto;

        public EditarEntidadFinancieraAD()
        {
            elContexto = new Contexto();
        }

        public int Editar(ActividadesFinancierasDto laActividadAEditar)
        {
            ActividadFinancieraEntidad entidad = elContexto.actividadFinanciera.Find(laActividadAEditar.IdActividadFinanciera);
            if (entidad != null)
            {
                entidad.NombreActividadFinanciera = laActividadAEditar.NombreActividadFinanciera;
                entidad.DescripcionActividadFinanciera = laActividadAEditar.DescripcionActividadFinanciera;
                entidad.NivelDeRiesgo = laActividadAEditar.NivelDeRiesgo;
                entidad.Estado = laActividadAEditar.Estado;
                entidad.FechaDeModificacion = laActividadAEditar.FechaDeModificacion;
                return elContexto.SaveChanges();
            }
            return 0; 
        }
    }
}
