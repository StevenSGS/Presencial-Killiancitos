using Los_killiancitos_progra.Abstracciones.AccesoADatos.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.PalabrasClave.RegistrarPalabraClave
{
    public class RegistrarPalabraClaveAD : IRegistrarPalabraClaveAD
    {
        private readonly Contexto elContexto;

        public RegistrarPalabraClaveAD()
        {
            elContexto = new Contexto();
        }

        public int Registrar(PalabraClaveDto laPalabraClaveARegistrar)
        {
            bool existePalabra = elContexto.PalabrasClave.Any(
                palabraClave => palabraClave.Palabra == laPalabraClaveARegistrar.Palabra
            );

            if (existePalabra)
            {
                throw new ApplicationException("Ya existe una palabra registrada con el mismo nombre.");
            }

            PalabraClaveEntidad entidadAGuardar = ConvertirEntidad(laPalabraClaveARegistrar);
            elContexto.PalabrasClave.Add(entidadAGuardar);
            int cantidadDeDatosGuardados = elContexto.SaveChanges();
            return cantidadDeDatosGuardados;
        }

        private PalabraClaveEntidad ConvertirEntidad(PalabraClaveDto laPalabraClave)
        {
            return new PalabraClaveEntidad
            {
                Palabra = laPalabraClave.Palabra,
                Orden = laPalabraClave.Orden,
                FechaDeRegistro = laPalabraClave.FechaDeRegistro,
                FechaDeModificacion = laPalabraClave.FechaDeModificacion,
                Estado = laPalabraClave.Estado
            };
        }
    }
}
