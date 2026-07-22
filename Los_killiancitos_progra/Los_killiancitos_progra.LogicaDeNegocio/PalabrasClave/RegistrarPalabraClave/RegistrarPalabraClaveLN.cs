using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.ConsultaPalabraClave;
using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.ConsultaPalabraClave;
using Los_killiancitos_progra.AccesoADatos.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.RegistrarPalabraClave
{
    public class RegistrarPalabraClaveLN : IRegistrarPalabraClaveLN
    {
        private readonly IRegistrarPalabraClaveAD _registrarPalabraClaveAD;
        private readonly IConsultaPalabraClaveAD _consultaPalabraClaveAD;
        private readonly IObtenerFechaLN _obtenerFecha;

        public RegistrarPalabraClaveLN()
        {
            _registrarPalabraClaveAD = new RegistrarPalabraClaveAD();
            _consultaPalabraClaveAD = new ConsultaPalabraClaveAD();
            _obtenerFecha = new ObtenerFechaLN();
        }

        public ModeloValidacionAgregarPalabraClaveDto Registrar(PalabraClaveDto laPalabraClaveARegistrar)
        {
            try
            {
                if (_consultaPalabraClaveAD.ExistePalabra(laPalabraClaveARegistrar.Palabra))
                {
                    throw new Exception("Ya existe una palabra clave registrada con ese nombre.");
                }

                laPalabraClaveARegistrar.FechaDeRegistro = _obtenerFecha.ObtenerFechaActual();
                laPalabraClaveARegistrar.FechaDeModificacion = _obtenerFecha.ObtenerFechaActual();
                laPalabraClaveARegistrar.Estado = 1;

                int cantidadFilasAfectadas = _registrarPalabraClaveAD.Registrar(laPalabraClaveARegistrar);

                return new ModeloValidacionAgregarPalabraClaveDto
                {
                    esValido = true,
                    mensaje = "Palabra clave registrada correctamente.",
                    cantidadDeFilasGuardadas = cantidadFilasAfectadas
                };
            }
            catch (Exception ex)
            {
                return new ModeloValidacionAgregarPalabraClaveDto
                {
                    esValido = false,
                    mensaje = ex.Message,
                    cantidadDeFilasGuardadas = 0
                };
            }
        }
    }
}
