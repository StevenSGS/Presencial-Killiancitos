using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    public class ArchivosAnalisisController : Controller
    {
        private readonly IObtenerArchivosDeAnalisisLN _obtenerArchivosDeAnalisisLN;
        private readonly IRegistrarArchivoDeAnalisisLN _registrarArchivoDeAnalisisLN;
        private readonly IObtenerArchivoPorIdLN _obtenerArchivosPorIdLN;
        public ArchivosAnalisisController()
        {
            _obtenerArchivosDeAnalisisLN = new ObtenerArchivosDeAnalisisLN();
            _registrarArchivoDeAnalisisLN = new RegistrarArchivoDeAnalisisLN();
            _obtenerArchivosPorIdLN = new ObtenerArchivoPorIdLN();
        }
        // GET: ArchivosAnalisis
        public ActionResult Index()
        {
            List<ArchivosAnalisisDto> archivos = _obtenerArchivosDeAnalisisLN.ObtenerArchivos();
            return View(archivos);
        }

        // GET: ArchivosAnalisis/Details/5
        public ActionResult Details(int id)
        {
            ArchivosAnalisisDto archivo = _obtenerArchivosPorIdLN.ObtenerPorId(id);
            return View(archivo);
        }

        // GET: ArchivosAnalisis/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ArchivosAnalisis/Create
        [HttpPost]
        public ActionResult Create(ArchivosAnalisisDto archivo)
        {
            try
            {
                // TODO: Add insert logic here
                _registrarArchivoDeAnalisisLN.Registrar(archivo);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ArchivosAnalisis/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ArchivosAnalisis/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ArchivosAnalisis/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ArchivosAnalisis/Delete/5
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
