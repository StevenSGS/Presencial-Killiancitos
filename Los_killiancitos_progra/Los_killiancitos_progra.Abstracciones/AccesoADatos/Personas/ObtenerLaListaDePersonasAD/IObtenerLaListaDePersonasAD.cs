using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerLaListaDePersonasAD
{
    public interface IObtenerLaListaDePersonasAD
    {
        List<PersonaDto> Obtener();
    }
}
