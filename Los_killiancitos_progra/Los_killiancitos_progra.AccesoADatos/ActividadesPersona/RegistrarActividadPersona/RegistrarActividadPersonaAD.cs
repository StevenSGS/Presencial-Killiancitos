using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadesPersona.RegistrarActividadPersona
{
    public class RegistrarActividadPersonaAD : IRegistrarActividadPersonaAD
    {
        private readonly Contexto elContexto;

        public RegistrarActividadPersonaAD()
        {
            elContexto = new Contexto();
        }

        public int Registrar(ActividadesPersonaDto laActividadPersonaARegistrar)
        {
            ActividadesPersonaEntidad entidadAGuardar = ConvertirEntidad(laActividadPersonaARegistrar);
            elContexto.ActividadesPersona.Add(entidadAGuardar);
            int cantidadDeDatosGuardados = elContexto.SaveChanges();
            return cantidadDeDatosGuardados;
        }

        private ActividadesPersonaEntidad ConvertirEntidad(ActividadesPersonaDto laActividadPersona)
        {
            return new ActividadesPersonaEntidad
            {
                IdActividadFinanciera = laActividadPersona.IdActividadFinanciera,
                IdPersona = laActividadPersona.IdPersona,
                FechaDeRegistro = laActividadPersona.FechaDeRegistro,
                FechaDeModificacion = laActividadPersona.FechaDeModificacion,
                Estado = laActividadPersona.Estado
            };
        }
    }
}
