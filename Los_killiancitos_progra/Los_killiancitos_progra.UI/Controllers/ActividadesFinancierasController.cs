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
        {
            try
            {
                // TODO: Add insert logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ActividadesFinancieras/Edit/5
        public ActionResult Edit(int id)
        {
        }

        // POST: ActividadesFinancieras/Edit/5
        [HttpPost]
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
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
