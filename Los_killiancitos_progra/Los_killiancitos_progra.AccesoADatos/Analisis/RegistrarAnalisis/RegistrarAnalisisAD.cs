using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Analisis.RegistrarAnalisis
{
    public class RegistrarAnalisisAD : IRegistrarAnalisisAD
    {
        private readonly Contexto elContexto;

        public RegistrarAnalisisAD()
        {
            elContexto = new Contexto();
        }

        public bool Registrar(AnalisisPersonaDto elAnalisis)
        {
            AnalisisPersonaEntidad laEntidad = new AnalisisPersonaEntidad()
            {
                idPersona = elAnalisis.IdPersona,
                nivelDeRiesgoGenerado = elAnalisis.NivelDeRiesgoGenerado,
                totalDePalabrasClaveEncontradas = elAnalisis.TotalDePalabrasClaveEncontradas,
                cantidadDeArchivosEmparejados = elAnalisis.CantidadDeArchivosEmparejados,
                fechaDeAnalisis = elAnalisis.FechaDeAnalisis,
                comentario = elAnalisis.Comentario
            };

            elContexto.AnalisisPersonas.Add(laEntidad);

            return elContexto.SaveChanges() > 0;
        }
    }
}