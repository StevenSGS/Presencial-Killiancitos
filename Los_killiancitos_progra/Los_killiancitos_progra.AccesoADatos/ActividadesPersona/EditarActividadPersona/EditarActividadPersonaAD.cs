using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.EditarActividadPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadesPersona.EditarActividadPersona
{
    public class EditarActividadPersonaAD : IEditarActividadPersonaAD
    {
        private readonly Contexto elContexto;

        public EditarActividadPersonaAD()
        {
            elContexto = new Contexto();
        }

        public int Editar(ActividadesPersonaDto laActividadPersonaAEditar)
        {
            ActividadesPersonaEntidad entidadEnBase = elContexto.ActividadesPersona
                .Where(actividadPersona => actividadPersona.IdActividadPersona == laActividadPersonaAEditar.IdActividadPersona)
                .FirstOrDefault();

            if (entidadEnBase != null)
            {
                entidadEnBase.Estado = laActividadPersonaAEditar.Estado;
                entidadEnBase.FechaDeModificacion = laActividadPersonaAEditar.FechaDeModificacion;
                return elContexto.SaveChanges();
            }

            return 0;
        }
    }
}
