using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    public class ActividadesFinancierasController : Controller
    {
        private readonly IObtenerLaListaDeActividadFinancieraLN _obtenerLaListaDeActividadFinancieraLN;
        private readonly IRegistrarActividadFinancieraLN _registrarActividadFinancieraLN;
        private readonly IEditarActividadFinancieraLN _editarActividadFinancieraLN;

        public ActividadesFinancierasController()
        {
            _obtenerLaListaDeActividadFinancieraLN = new ObtenerLaListaDeActividadFinancieraLN();
            _registrarActividadFinancieraLN = new RegistrarActividadFinancieraLN();
            _editarActividadFinancieraLN = new EditarActividadFinancieraLN();
        }

        // GET: ActividadesFinancieras
        public ActionResult Index()
        {
            List<ActividadesFinancierasDto> laListaDeActividades = _obtenerLaListaDeActividadFinancieraLN.Obtener();
            return View(laListaDeActividades);
        }

        // GET: ActividadesFinancieras/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ActividadesFinancieras/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ActividadesFinancieras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ActividadesFinancierasDto nuevaActividad)
        {
            if (ModelState.IsValid)
            {
                _registrarActividadFinancieraLN.Registrar(nuevaActividad);
                return RedirectToAction("Index");
            }

            return View(nuevaActividad);
        }
        // GET: ActividadesFinancieras/Edit/5
        public ActionResult Edit(int id)
        {
            var actividad = _obtenerLaListaDeActividadFinancieraLN.Obtener()
                                .FirstOrDefault(a => a.IdActividadFinanciera == id);

            if (actividad == null)
            {
                return HttpNotFound();
            }

            return View(actividad);
        }

        // POST: ActividadesFinancieras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ActividadesFinancierasDto laActividadAEditar)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    laActividadAEditar.FechaDeModificacion = DateTime.Now;
                    _editarActividadFinancieraLN.Editar(laActividadAEditar);

                    return RedirectToAction("Index");
                }
                return View(laActividadAEditar);
            }
            catch
            {
                return View(laActividadAEditar);
            }
        }


        // GET: ActividadesFinancieras/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ActividadesFinancieras/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
