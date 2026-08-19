using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ActividadesFinancieras;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.ObtenerLaListaDeActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.ActividadFinanciera.RegistrarActividadFinanciera;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ActividadesFinancierasController : Controller
    {
        private readonly IObtenerLaListaDeActividadFinancieraLN _obtenerLaListaDeActividadFinancieraLN;
        private readonly IRegistrarActividadFinancieraLN _registrarActividadFinancieraLN;
        private readonly IEditarActividadFinancieraLN _editarActividadFinancieraLN;
        private readonly IRegistrarBitacoraLN _bitacoraLN;

        public ActividadesFinancierasController()
        {
            _obtenerLaListaDeActividadFinancieraLN = new ObtenerLaListaDeActividadFinancieraLN();
            _registrarActividadFinancieraLN = new RegistrarActividadFinancieraLN();
            _editarActividadFinancieraLN = new EditarActividadFinancieraLN();
            _bitacoraLN = new RegistrarBitacoraLN();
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
            try
            {
                if (ModelState.IsValid)
                {
                    ModeloValidacionAgregarActividadFinancieraDto modeloDeValidacion =
                        _registrarActividadFinancieraLN.Registrar(nuevaActividad);

                    if (modeloDeValidacion.esValido)
                    {
                        _bitacoraLN.RegistrarAccion("ActividadesFinancieras", "Registrar", nuevaActividad, null, null);

                        TempData["MensajeExito"] = modeloDeValidacion.mensaje;

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.MensajeDeError = modeloDeValidacion.mensaje;

                        _bitacoraLN.RegistrarAccion("ActividadesFinancieras", "Error", nuevaActividad, null, null);

                        return View(nuevaActividad);
                    }
                }

                return View(nuevaActividad);
            }
            catch (Exception ex)
            {
                _bitacoraLN.RegistrarAccion("ActividadesFinancieras", "Error", null, null, ex);
                ViewBag.MensajeDeError = ex.Message;
                return View(nuevaActividad);
            }
        }
        // GET: ActividadesFinancieras/Edit/5
        public ActionResult Edit(int id)
        {
            List<ActividadesFinancierasDto> actividad = _obtenerLaListaDeActividadFinancieraLN.Obtener()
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
                    ActividadesFinancierasDto actividadVieja = _obtenerLaListaDeActividadFinancieraLN.Obtener()
                        .FirstOrDefault(a => a.IdActividadFinanciera == laActividadAEditar.IdActividadFinanciera);

                    ModeloValidacionEditarActividadFinancieraDto modeloDeValidacion =
                        _editarActividadFinancieraLN.Editar(laActividadAEditar);

                    if (modeloDeValidacion.esValido)
                    {
                        _bitacoraLN.RegistrarAccion("ActividadesFinancieras", "Editar", actividadVieja, laActividadAEditar, null);

                        TempData["MensajeExito"] = modeloDeValidacion.mensaje;

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.MensajeDeError = modeloDeValidacion.mensaje;
                        return View(laActividadAEditar);
                    }
                }

                return View(laActividadAEditar);
            }
            catch (Exception ex)
            {
                _bitacoraLN.RegistrarAccion("ActividadesFinancieras", "Error", null, null, ex);

                ViewBag.MensajeDeError = ex.Message;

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
