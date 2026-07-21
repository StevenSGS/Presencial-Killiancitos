using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.AccesoADatos.ArchivosAnalisis.ValidarNombreDeArchivo;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;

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

        public ResultadoRegistrarArchivoDto Registrar(ArchivosAnalisisDto archivo)
        {

            try
            {
                bool nombreExiste = _validarNombreDeArchivoAD.ValidaNombre(archivo.Nombre.Trim());

                if (nombreExiste)
                {
                    return new ResultadoRegistrarArchivoDto
                    {
                        esValido = false,
                        mensaje = "El nombre del archivo ya existe y no se puede repetir.",
                        cantidadFilas = 0
                    };
                }

                archivo.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();

                int cantidadFilas = _registrarArchivoDeAnalisisAD.Registrar(archivo);

                if (cantidadFilas <= 0)
                {
                    return new ResultadoRegistrarArchivoDto
                    {
                        esValido = false,
                        mensaje = "No fue posible registrar el archivo de análisis.",
                        cantidadFilas = 0
                    };
                }

                return new ResultadoRegistrarArchivoDto
                {
                    esValido = true,
                    mensaje = "Se registro el archivo de analisis correctamente",
                    cantidadFilas = cantidadFilas
                };

            }
            catch (Exception ex)
            {
                return new ResultadoRegistrarArchivoDto
                {
                    esValido = false,
                    mensaje = "Ocurrio un error al registrar el archivo de analisis, vuelva a intentarlo.",
                    cantidadFilas = 0
                };
            }

        }
    }
}
