using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.EliminarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.EliminarActividadPersona;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.ObtenerActividadesPorPersona;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadesPersona.RegistrarActividadPersona;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    public class ActividadesPersonaController : Controller
    {
        private readonly IObtenerActividadesPorPersonaLN _obtenerActividadesPorPersonaLN;
        private readonly IRegistrarActividadPersonaLN _registrarActividadPersonaLN;
        private readonly IEliminarActividadPersonaLN _eliminarActividadPersonaLN;
        private readonly IObtenerLaListaDeActividadFinancieraLN _obtenerListaActividadFinancieraLN;

        public ActividadesPersonaController()
        {
            _obtenerActividadesPorPersonaLN = new ObtenerActividadesPorPersonaLN();
            _registrarActividadPersonaLN = new RegistrarActividadPersonaLN();
            _eliminarActividadPersonaLN = new EliminarActividadPersonaLN();
            _obtenerListaActividadFinancieraLN = new ObtenerLaListaDeActividadFinancieraLN();
        }

        public ActionResult Index(int id)
        {
            ViewBag.IdPersona = id;

            List<ActividadesPersonaDto> laListaDeActividades = _obtenerActividadesPorPersonaLN.Obtener(id);

            List<int> idsRegistradas = laListaDeActividades.Where(actividadPersona => actividadPersona.Estado).Select(actividadPersona => actividadPersona.IdActividadFinanciera).ToList();

            List<ActividadesFinancierasDto> todasLasActividades = _obtenerListaActividadFinancieraLN.Obtener();

            ViewBag.ActividadesFinancieras = todasLasActividades.Where(actividadFinanciera => actividadFinanciera.Estado && !idsRegistradas.Contains(actividadFinanciera.IdActividadFinanciera)).Select(actividadFinanciera => new SelectListItem {Value = actividadFinanciera.IdActividadFinanciera.ToString(), Text = actividadFinanciera.NombreActividadFinanciera}).ToList();

            return View(laListaDeActividades);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registrar(int idPersona, int idActividadFinanciera)
        {
            if (idActividadFinanciera <= 0)
            {
                return RedirectToAction("Index", new { id = idPersona });
            }

            ActividadesPersonaDto laActividadARegistrar = new ActividadesPersonaDto
            {
                IdPersona = idPersona,
                IdActividadFinanciera = idActividadFinanciera
            };

            _registrarActividadPersonaLN.Registrar(laActividadARegistrar);

            return RedirectToAction("Index", new { id = idPersona });
        }

        public ActionResult Delete(int id, int? idPersona)
        {
            if (idPersona == null)
            {
                return RedirectToAction("Index", "Persona");
            }

            ViewBag.IdPersona = idPersona.Value;

            List<ActividadesPersonaDto> laListaDeActividades = _obtenerActividadesPorPersonaLN.Obtener(idPersona.Value);
            ActividadesPersonaDto laActividad = laListaDeActividades.FirstOrDefault(actividadPersona => actividadPersona.IdActividadPersona == id);

            return View(laActividad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, int idPersona)
        {
            _eliminarActividadPersonaLN.Eliminar(id);
            return RedirectToAction("Index", new { id = idPersona });
        }
    }
}
