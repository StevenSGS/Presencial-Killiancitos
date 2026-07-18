using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.ContarPalabrasClaveEncontradas
{
    public class ContarPalabrasClaveEncontradasLN : IContarPalabrasClaveEncontradasLN
    {
        public int Contar(IEnumerable<ArchivosAnalisisDto> archivos, IEnumerable<PalabraClaveDto> palabrasClave)
        {
            int totalPalabrasEncontradas = 0;

            if (archivos == null)
            {
                //CAMBIAR EXCEPCION DESPUES
                throw new ArgumentNullException(nameof(archivos));
            }

            if (palabrasClave == null)
            {
                //CAMBIAR EXCEPCION DESPUES
                throw new ArgumentNullException(nameof(palabrasClave));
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

            return totalPalabrasEncontradas;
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
