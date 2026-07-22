using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RegistrarAnalisis
{
    public interface IRegistrarAnalisisLN
    {
        bool Registrar(AnalisisPersonaDto elAnalisis);
    }
}
