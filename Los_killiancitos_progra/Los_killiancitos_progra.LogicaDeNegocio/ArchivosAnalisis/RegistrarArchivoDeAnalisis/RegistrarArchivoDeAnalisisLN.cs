using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;

namespace Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis
{
    public class RegistrarArchivoDeAnalisisLN : IRegistrarArchivoDeAnalisisLN
    {
        private readonly IRegistrarArchivoDeAnalisisAD _registrarArchivoDeAnalisisAD;
        private readonly IObtenerFechaLN _obtenerFecha;
        private readonly IValidarNombreDeArchivoAD _validarNombreDeArchivoAD;


        public RegistrarArchivoDeAnalisisLN()
        {
            _registrarArchivoDeAnalisisAD = new RegistrarArchivoDeAnalisisAD();
            _obtenerFecha = new ObtenerFechaLN();
            _validarNombreDeArchivoAD = new ValidarNombreDeArchivoAD();

        }

        public int Registrar(ArchivosAnalisisDto archivo)
        {

            bool nombreExiste = _validarNombreDeArchivoAD.ValidaNombre(archivo.Nombre.Trim());

            if (nombreExiste)
            {
                return -1;
            }

            archivo.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
            int cantidadFilas = _registrarArchivoDeAnalisisAD.Registrar(archivo);
            return cantidadFilas;
        }
    }
}
