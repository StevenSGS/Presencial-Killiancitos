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

        public ResultadoRealizarAnalisisDto Realizar(string idPersona, List<ArchivosAnalisisDto> archivos, List<PalabraClaveDto> palabrasClave,
            List<ActividadesPersonaDto> actividadesFinancieras)
        {
            try
            {
                AnalisisPersonaDto resultado;

                if (string.IsNullOrWhiteSpace(idPersona))
                {
                    return new ResultadoRealizarAnalisisDto
                    {
                        esValido = false,
                        mensaje = "El id de la persona es nulo o no existe",
                        resultado = null
                    };
                }

                if (archivos == null)
                {
                    return new ResultadoRealizarAnalisisDto
                    {
                        esValido = false,
                        mensaje = "No se encontraron archivos para realizar el análisis.",
                        resultado = null
                    };
                }

                ResultadoConteoPalabrasDto resultadoConteo = _contarPalabrasClaveEncontradasLN.Contar(archivos, palabrasClave);

                if (!resultadoConteo.esValido)
                {
                    return new ResultadoRealizarAnalisisDto
                    {
                        esValido = false,
                        mensaje = resultadoConteo.mensaje,
                        resultado = null
                    };
                }

                int palabrasEncontradas = resultadoConteo.totalPalabrasEncontradas;

                ConteoActividadesPorRiesgoDto conteoActividades = _procesarActividadFinancieraLN.Procesar(actividadesFinancieras);

                int cantidadArchivos = archivos.Count; //VER SI NECESITO LLAMAR OTRO METODO

                int nivelDeRiesgo = _calcularNivelRiesgoLN.Calcular(conteoActividades, cantidadArchivos, palabrasEncontradas);

                string comentario = _obtenerComentarioAnalisisLN.Obtener(nivelDeRiesgo);

                resultado = new AnalisisPersonaDto
                {
                    IdPersona = idPersona,
                    NivelDeRiesgoGenerado = nivelDeRiesgo,
                    TotalDePalabrasClaveEncontradas = palabrasEncontradas,
                    CantidadDeArchivosEmparejados = cantidadArchivos,
                    FechaDeAnalisis = _obtenerFecha.ObtenerFechaActual(),
                    Comentario = comentario
                };

                return new ResultadoRealizarAnalisisDto
                {
                    esValido = true,
                    mensaje = "Se hizo el realizar analisis correctamente",
                    resultado = resultado
                };
            }
            catch (Exception ex)
            {
                return new ResultadoRealizarAnalisisDto
                {
                    esValido = false,
                    mensaje = "Ocurrio un error al Realizar Analisis. Error:" + ex.Message,
                    resultado = null

                };
            }
        }
    }
}
