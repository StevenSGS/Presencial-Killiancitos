using Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera
{
    public class RegistrarActividadFinancieraAD : IRegistrarActividadFinancieraAD
    {
        private readonly Contexto elContexto;

        public RegistrarActividadFinancieraAD() 
        {
            elContexto = new Contexto();
        }

        public int Registrar(ActividadesFinancierasDto laActividadAGuardar)
        {
            ActividadFinancieraEntidad entidadAGuardar = ConvertirEntidad(laActividadAGuardar);
            elContexto.actividadFinanciera.Add(entidadAGuardar);
            int cantidadDeDatosGuardados = elContexto.SaveChanges();
            return cantidadDeDatosGuardados;
        }


        private ActividadFinancieraEntidad ConvertirEntidad(ActividadesFinancierasDto laActividadAGuardar)
        {
            return new ActividadFinancieraEntidad
            {
                IdActividadFinanciera = laActividadAGuardar.IdActividadFinanciera,
                NombreActividadFinanciera = laActividadAGuardar.NombreActividadFinanciera,
                DescripcionActividadFinanciera = laActividadAGuardar.DescripcionActividadFinanciera,
                NivelDeRiesgo = laActividadAGuardar.NivelDeRiesgo,
                FechaDeRegistro = laActividadAGuardar.FechaDeRegistro,
                FechaDeModificacion = laActividadAGuardar.FechaDeModificacion,
                Estado = laActividadAGuardar.Estado
            };
        }
    }
}