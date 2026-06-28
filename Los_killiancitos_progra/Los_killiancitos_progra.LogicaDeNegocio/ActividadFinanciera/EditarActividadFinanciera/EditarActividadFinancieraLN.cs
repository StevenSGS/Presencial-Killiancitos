using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.EditarEntidadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera
{
    public class EditarActividadFinancieraLN : IEditarActividadFinancieraLN
    {
        private readonly IEditarActividadFinancieraAD _editarActividadFinancieraAD;
        private readonly IObtenerFechaLN _obtenerFecha;
        public EditarActividadFinancieraLN()
        {
            _editarActividadFinancieraAD = new EditarEntidadFinancieraAD();
            _obtenerFecha = new ObtenerFechaLN(); 
        }


        public int Editar(ActividadesFinancierasDto laActividadAEditar)
        {
            laActividadAEditar.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
            int cantidadDeDatosAfectados = _editarActividadFinancieraAD.Editar(laActividadAEditar);
            return cantidadDeDatosAfectados;
        }
    }
}
