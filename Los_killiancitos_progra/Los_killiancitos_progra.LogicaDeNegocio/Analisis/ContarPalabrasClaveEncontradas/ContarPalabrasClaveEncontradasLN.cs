using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ResultadoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas
{
    public class ContarPalabrasClaveEncontradasLN : IContarPalabrasClaveEncontradasLN
    {
        public ResultadoConteoPalabrasDto Contar(List<ArchivosAnalisisDto> archivos, List<PalabraClaveDto> palabrasClave)
        {
            try
            {
                int totalPalabrasEncontradas = 0;

                if (archivos == null)
                {
                    return new ResultadoConteoPalabrasDto
                    {
                        esValido = false,
                        mensaje = "No hay archivo para analisar",
                        totalPalabrasEncontradas = 0
                    };
                }

                if (palabrasClave == null)
                {
                    return new ResultadoConteoPalabrasDto
                    {
                        esValido = false,
                        mensaje = "No haya palabras para contar",
                        totalPalabrasEncontradas = 0
                    };
                }

                List<string> palabrasNormalizadas = palabrasClave
                    .Where(palabraClave => palabraClave != null && !string.IsNullOrWhiteSpace(palabraClave.Palabra))
                    .Select(palabraClave => NormalizarTexto(palabraClave.Palabra))
                    .Distinct()
                    .ToList();


                foreach (ArchivosAnalisisDto archivo in archivos)
                {
                    if (archivo == null ||
                        string.IsNullOrWhiteSpace(archivo.TextoDelArchivo))
                    {
                        continue;
                    }

                    string textoNormalizado = NormalizarTexto(archivo.TextoDelArchivo);

                    foreach (string palabraClave in palabrasNormalizadas)
                    {
                        bool palabraEncontrada = ContienePalabraClave(textoNormalizado, palabraClave);

                        if (palabraEncontrada)
                        {
                            totalPalabrasEncontradas++;
                        }
                    }
                }

                return new ResultadoConteoPalabrasDto
                {
                    esValido = true,
                    mensaje = "Se contaron las palabras correctamente",
                    totalPalabrasEncontradas = totalPalabrasEncontradas
                };

            }
            catch (Exception ex)
            {
                return new ResultadoConteoPalabrasDto
                {
                    esValido = false,
                    mensaje = "Ocurrio un error al contar las palabras del archivo. Error: " + ex.Message,
                    totalPalabrasEncontradas = 0
                };
            }


        }

        //VALIDAR FUNCIONAMIENTO 
        private bool ContienePalabraClave(string texto, string palabraClave)
        {
            return texto.Contains(palabraClave);
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            return texto.Trim().ToLowerInvariant();
        }

    }
}
