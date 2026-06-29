using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis
{
    public class RegistrarArchivoDeAnalisisLN: IRegistrarArchivoDeAnalisisLN
    {
        private readonly IRegistrarArchivoDeAnalisisAD _registrarArchivoDeAnalisisAD;
        private readonly IObtenerFechaLN _obtenerFecha;


        public RegistrarArchivoDeAnalisisLN()
        {
            _registrarArchivoDeAnalisisAD = new RegistrarArchivoDeAnalisisAD();
            _obtenerFecha = new ObtenerFechaLN();

        }

        public int Registrar(ArchivosAnalisisDto archivo)
        {

            archivo.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
            int cantidadFilas = _registrarArchivoDeAnalisisAD.Registrar(archivo);
            return cantidadFilas;
        }
    }
}
