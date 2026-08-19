using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ProcesarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using System.Collections.Generic;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ProcesarActividadFinanciera
{
    public class ProcesarActividadFinancieraLN : IProcesarActividadFinancieraLN
    {
        
        
        public ConteoActividadesPorRiesgoDto Procesar(List<ActividadesPersonaDto> actividadesFinancieras)
        {
            ConteoActividadesPorRiesgoDto conteo = new ConteoActividadesPorRiesgoDto();

            if (actividadesFinancieras == null)
            {
                return conteo;
            }

            foreach (ActividadesPersonaDto actividad in actividadesFinancieras)
            {
                if (actividad == null)
                {
                    continue;
                }

                NivelRiesgo nivelDeRiesgo = (NivelRiesgo)actividad.NivelDeRiesgo;

                switch (nivelDeRiesgo)
                {
                    case NivelRiesgo.Bajo:
                        conteo.CantidadRiesgoBajo++;
                        break;

                    case NivelRiesgo.Medio:
                        conteo.CantidadRiesgoMedio++;
                        break;

                    case NivelRiesgo.Alto:
                        conteo.CantidadRiesgoAlto++;
                        break;
                }
            }

            return conteo;
        }
    }
}
