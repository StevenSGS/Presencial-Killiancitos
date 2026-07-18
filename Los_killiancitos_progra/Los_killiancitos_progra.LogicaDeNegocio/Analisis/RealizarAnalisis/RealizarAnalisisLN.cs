using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.CalcularNivelRiesgo;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ObtenerComentarioAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ProcesarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RealizarAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.General.ObtenerFecha;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.CalcularNivelRiesgo;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerComentarioAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ProcesarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.General.ObtenerFecha;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.RealizarAnalisis
{
    public class RealizarAnalisisLN : IRealizarAnalisisLN
    {
        private readonly IContarPalabrasClaveEncontradasLN _contarPalabrasClaveEncontradasLN;

        private readonly IProcesarActividadFinancieraLN _procesarActividadFinancieraLN;

        private readonly ICalcularNivelRiesgoLN _calcularNivelRiesgoLN;

        private readonly IObtenerComentarioAnalisisLN _obtenerComentarioAnalisisLN;

        private readonly IObtenerFechaLN _obtenerFecha;


        public RealizarAnalisisLN()
        {
            _contarPalabrasClaveEncontradasLN = new ContarPalabrasClaveEncontradasLN();

            _procesarActividadFinancieraLN = new ProcesarActividadFinancieraLN();

            _calcularNivelRiesgoLN = new CalcularNivelRiesgoLN();

            _obtenerComentarioAnalisisLN = new ObtenerComentarioAnalisisLN();

            _obtenerFecha = new ObtenerFechaLN();

        }

        public AnalisisPersonaDto Realizar(string idPersona, IEnumerable<ArchivosAnalisisDto> archivos, IEnumerable<PalabraClaveDto> palabrasClave,
            IEnumerable<ActividadesPersonaDto> actividadesFinancieras)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idPersona))
                {
                    return null;
                }

                List<ArchivosAnalisisDto> listaArchivos = archivos?.ToList() ?? new List<ArchivosAnalisisDto>();

                List<PalabraClaveDto> listaPalabrasClave = palabrasClave?.ToList() ?? new List<PalabraClaveDto>();

                List<ActividadesPersonaDto> listaActividades = actividadesFinancieras?.ToList() ?? new List<ActividadesPersonaDto>();

                int palabrasEncontradas = _contarPalabrasClaveEncontradasLN.Contar(listaArchivos, listaPalabrasClave);

                ConteoActividadesPorRiesgoDto conteoActividades = _procesarActividadFinancieraLN.Procesar(listaActividades);

                int cantidadArchivos = listaArchivos.Count; //VER SI NECESITO LLAMAR OTRO METODO

                int nivelDeRiesgo = _calcularNivelRiesgoLN.Calcular(conteoActividades, cantidadArchivos, palabrasEncontradas);

                string comentario = _obtenerComentarioAnalisisLN.Obtener(nivelDeRiesgo);

                AnalisisPersonaDto resultado = new AnalisisPersonaDto
                {
                    IdPersona = idPersona,
                    NivelDeRiesgoGenerado = nivelDeRiesgo,
                    TotalDePalabrasClaveEncontradas = palabrasEncontradas,
                    CantidadDeArchivosEmparejados = cantidadArchivos,
                    FechaDeAnalisis = _obtenerFecha.ObtenerFechaActual(),
                    Comentario = comentario
                };

                return resultado;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error al realizar el análisis: " + ex.Message);

                return null;
            }
        }
    }
}
