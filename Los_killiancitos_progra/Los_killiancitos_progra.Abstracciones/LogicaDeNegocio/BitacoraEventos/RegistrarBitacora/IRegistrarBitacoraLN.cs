using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos
{
    public interface IRegistrarBitacoraLN
    {
        void RegistrarAccion(string tablaDeEvento, string tipoDeEvento, object datosAnteriores, object datosPosteriores, Exception error);
        
        }
}
