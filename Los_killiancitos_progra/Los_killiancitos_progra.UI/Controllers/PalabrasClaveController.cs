using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.PalabrasClave.ObtenerPalabraClavePorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.PalabrasClave;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;
using Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.ObtenerListaDePalabrasClave;
using Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.RegistrarPalabraClave;
using Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.EditarPalabraClave;
using Los_killiancitos_progra.LogicaDeNegocio.PalabrasClave.ObtenerPalabraClavePorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    [Authorize(Roles = "Administrador,Analista")]
    public class PalabrasClaveController : Controller
    {
        private readonly IObtenerListaDePalabrasClaveLN _obtenerListaDePalabrasClaveLN;
        private readonly IRegistrarPalabraClaveLN _registrarPalabraClaveLN;
        private readonly IEditarPalabraClaveLN _editarPalabraClaveLN;
        private readonly IObtenerPalabraClavePorIdLN _obtenerPalabraClavePorIdLN;
        private readonly IRegistrarBitacoraLN _bitacoraLN;

        public PalabrasClaveController()
        {
            _obtenerListaDePalabrasClaveLN = new ObtenerListaDePalabrasClaveLN();
            _registrarPalabraClaveLN = new RegistrarPalabraClaveLN();
            _editarPalabraClaveLN = new EditarPalabraClaveLN();
            _obtenerPalabraClavePorIdLN = new ObtenerPalabraClavePorIdLN();
            _bitacoraLN = new RegistrarBitacoraLN();
        }

        // GET: PalabrasClave
        public ActionResult Index()
        {
            List<PalabraClaveDto> laListaDePalabras = _obtenerListaDePalabrasClaveLN.Obtener();
            return View(laListaDePalabras);
        }

        // GET: PalabrasClave/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PalabrasClave/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PalabrasClave/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PalabraClaveDto laPalabraClaveAGuardar)
        {
            try
            {
                ModeloValidacionAgregarPalabraClaveDto modeloDeValidacion = _registrarPalabraClaveLN.Registrar(laPalabraClaveAGuardar);

                if (modeloDeValidacion.esValido)
                {
                    _bitacoraLN.RegistrarAccion("PalabrasClave", "Registrar", laPalabraClaveAGuardar, null, null);

                    TempData["MensajeExito"] = modeloDeValidacion.mensaje;

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.MensajeDeError = modeloDeValidacion.mensaje;

                    _bitacoraLN.RegistrarAccion("PalabrasClave", "Error", laPalabraClaveAGuardar, null, null);

                    return View(laPalabraClaveAGuardar);
                }
            }
            catch (Exception ex)
            {
                _bitacoraLN.RegistrarAccion("PalabrasClave", "Error", null, null, ex);

                ViewBag.MensajeDeError = ex.Message;

                return View(laPalabraClaveAGuardar);
            }
        }

        // GET: PalabrasClave/Edit/5
        public ActionResult Edit(int id)
        {
            PalabraClaveDto laPalabraClave = _obtenerPalabraClavePorIdLN.Obtener(id);
            return View(laPalabraClave);
        }

        // POST: PalabrasClave/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PalabraClaveDto laPalabraClaveAEditar)
        {
            try
            {
                PalabraClaveDto palabraVieja = _obtenerPalabraClavePorIdLN.Obtener(id);

                ModeloValidacionEditarPalabraClaveDto modeloDeValidacion = _editarPalabraClaveLN.Editar(laPalabraClaveAEditar);

                if (modeloDeValidacion.esValido)
                {
                    _bitacoraLN.RegistrarAccion("PalabrasClave", "Editar", palabraVieja, laPalabraClaveAEditar, null);

                    TempData["MensajeExito"] = modeloDeValidacion.mensaje;

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.MensajeDeError = modeloDeValidacion.mensaje;

                    return View(laPalabraClaveAEditar);
                }
            }
            catch (Exception ex)
            {
                _bitacoraLN.RegistrarAccion("PalabrasClave", "Error", null, null, ex);

                ViewBag.MensajeDeError = ex.Message;

                return View(laPalabraClaveAEditar);
            }
        }

        // GET: PalabrasClave/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PalabrasClave/Delete/5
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
