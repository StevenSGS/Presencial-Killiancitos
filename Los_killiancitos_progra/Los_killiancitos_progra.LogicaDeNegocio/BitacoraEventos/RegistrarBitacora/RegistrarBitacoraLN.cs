using Los_killiancitos_progra.Abstracciones.AccesoADatos.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.BitacoraEventos;
using Los_killiancitos_progra.AccesoADatos.BitacoraEventos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos
{
    public class RegistrarBitacoraLN : IRegistrarBitacoraLN
    {
        private readonly IRegistrarBitacoraAD _registrarBitacoraAD;

        public RegistrarBitacoraLN()
        {
           
            _registrarBitacoraAD = new RegistrarBitacoraAD();
        }

        public void RegistrarAccion(string tablaDeEvento, string tipoDeEvento, object datosAnteriores, object datosPosteriores, Exception error)
        {
            // 1. Instanciamos el Dto
            BitacoraDto laBitacora = new BitacoraDto();
            laBitacora.TablaDeEvento = tablaDeEvento;
            laBitacora.TipoDeEvento = tipoDeEvento;
            laBitacora.FechaDeEvento = DateTime.Now;

            // 2. Evaluamos la lógica y convertimos a JSON
            if (tipoDeEvento == "Registrar")
            {
                laBitacora.DatosAnteriores = JsonConvert.SerializeObject(datosAnteriores);
                laBitacora.DatosPosteriores = null;
                laBitacora.DescripcionDeEvento = "Se insertó un nuevo registro en la tabla " + tablaDeEvento;
                laBitacora.StackTrace = "N/A";
            }
            else if (tipoDeEvento == "Editar" || tipoDeEvento == "Eliminar")
            {
                laBitacora.DatosAnteriores = JsonConvert.SerializeObject(datosAnteriores);
                laBitacora.DatosPosteriores = JsonConvert.SerializeObject(datosPosteriores);
                laBitacora.DescripcionDeEvento = "Se ejecutó una acción de " + tipoDeEvento + " en la tabla " + tablaDeEvento;
                laBitacora.StackTrace = "N/A";
            }
            else if (tipoDeEvento == "Error")
            {
                laBitacora.DatosAnteriores = null;
                laBitacora.DatosPosteriores = null;

                if (error != null)
                {
                    laBitacora.DescripcionDeEvento = error.Message;
                    laBitacora.StackTrace = error.StackTrace;
                }
                else
                {
                    laBitacora.DescripcionDeEvento = "Error desconocido";
                    laBitacora.StackTrace = "No hay detalles";
                }
            }

            // 3. Pasamos el Dto terminado a la capa de datos
            _registrarBitacoraAD.RegistrarEvento(laBitacora);
        }
    }

}
