using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera
{
    public class RegistrarActividadFinancieraLN : IRegistrarActividadFinancieraLN
    {
        private readonly IObtenerFechaLN _obtenerFecha;
        private readonly IRegistrarActividadFinancieraAD _registrarActividadFinancieraAD;
        public  RegistrarActividadFinancieraLN()
        {
            _obtenerFecha = new ObtenerFechaLN();
            _registrarActividadFinancieraAD = new RegistrarActividadFinancieraAD();
        }

        public int Registrar(ActividadesFinancierasDto laActividadAGuardar)
        {
            laActividadAGuardar.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
            laActividadAGuardar.FechaDeModificacion = null;

            int cantidadFilasAfectadas = _registrarActividadFinancieraAD.Registrar(laActividadAGuardar);
            return cantidadFilasAfectadas;
        }
    }
}
