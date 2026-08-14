using Los_killiancitos_progra.Abstracciones.AccesoADatos.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.AnalisisPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.HistoricoAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerArchivosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.ObtenerHistoricoAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.VerTodosLosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    [Authorize(Roles = "Administrador,Analista")]
    public class AnalisisController : Controller
    {
        private readonly IObtenerHistoricoAnalisisLN _obtenerHistoricoAnalisisLN;
        private readonly IVerTodosLosAnalisisLN _verTodosLosAnalisis;

        public AnalisisController() { 
        _obtenerHistoricoAnalisisLN = new ObtenerHistoricoAnalisisLN();
        _verTodosLosAnalisis = new VerTodosLosAnalisisLN();
        }
        // GET: Analisis
        public ActionResult Index()
        {
            List<HistoricoAnalisisDto> elHistorico = _obtenerHistoricoAnalisisLN.Obtener();
            return View(elHistorico);
        }

        // GET: Analisis/Details/5
        public ActionResult VerTodos(string idPersona)
        {
            
            List<AnalisisPersonaDto> historialDeLaPersona = _verTodosLosAnalisis.ObtenerTodosLosAnalisis(idPersona);

            
            return View(historialDeLaPersona);
        }

        // GET: Analisis/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Analisis/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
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

        // GET: Analisis/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Analisis/Edit/5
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

        // GET: Analisis/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Analisis/Delete/5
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
