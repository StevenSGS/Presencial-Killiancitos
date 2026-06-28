using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.Abstracciones.AccesoADatos.ActividadFinanciera.RegistrarActividadFinanciera
{
    public interface IRegistrarActividadFinancieraAD
    {
        int Registrar(ActividadesFinancierasDto laActividadAGuardar);
    }
}
