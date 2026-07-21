using System;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.ActualizarRiesgo
{
    public interface IActualizarRiesgoAD
    {
        bool Actualizar(int idPersona, int nivelRiesgo, DateTime fechaDeModificacion);
    }
}
