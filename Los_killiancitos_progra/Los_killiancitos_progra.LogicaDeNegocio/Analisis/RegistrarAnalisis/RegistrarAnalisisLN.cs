using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.RegistrarAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.AccesoADatos.Analisis.RegistrarAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.LogicaDeNegocio.Analisis.RegistrarAnalisis
{
    public class RegistrarAnalisisLN : IRegistrarAnalisisLN
    {
        private readonly IRegistrarAnalisisAD _registrarAnalisisAD;

        public RegistrarAnalisisLN()
        {
            _registrarAnalisisAD = new RegistrarAnalisisAD();
        }

        public bool Registrar(AnalisisPersonaDto elAnalisis)
        {
            return _registrarAnalisisAD.Registrar(elAnalisis);
        }
    }
}