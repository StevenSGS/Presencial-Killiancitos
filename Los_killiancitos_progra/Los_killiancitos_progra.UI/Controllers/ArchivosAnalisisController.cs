using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    public class ArchivosAnalisisController : Controller
    {
        private readonly IObtenerArchivosDeAnalisisLN _obtenerArchivosDeAnalisisLN;
        private readonly IRegistrarArchivoDeAnalisisLN _registrarArchivoDeAnalisisLN;
        private readonly IObtenerArchivoPorIdLN _obtenerArchivosPorIdLN;
        private readonly IRegistrarBitacoraLN _bitacoraLN;
        public ArchivosAnalisisController()
        {
            _obtenerArchivosDeAnalisisLN = new ObtenerArchivosDeAnalisisLN();
            _registrarArchivoDeAnalisisLN = new RegistrarArchivoDeAnalisisLN();
            _obtenerArchivosPorIdLN = new ObtenerArchivoPorIdLN();
            _bitacoraLN = new RegistrarBitacoraLN();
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

                int resultado = _registrarArchivoDeAnalisisLN.Registrar(archivo);

                if (resultado == -1)
                {
                    ModelState.AddModelError("Nombre", "Ya existe un archivo registrado con ese nombre.");

                    return View(archivo);
                }

                _bitacoraLN.RegistrarAccion("ArchivosAnalisis", "Registrar", archivo, null, null);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {

                _bitacoraLN.RegistrarAccion("ArchivosAnalisis", "Error", null, null, ex);


                return View(archivo);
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
