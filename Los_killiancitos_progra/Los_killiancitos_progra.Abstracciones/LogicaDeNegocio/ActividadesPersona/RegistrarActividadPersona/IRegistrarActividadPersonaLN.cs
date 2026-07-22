using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.RegistrarActividadPersona
{
    public interface IRegistrarActividadPersonaLN
    {
        ModeloValidacionAgregarActividadPersonaDto Registrar(ActividadesPersonaDto laActividadPersonaARegistrar);
    }
}
