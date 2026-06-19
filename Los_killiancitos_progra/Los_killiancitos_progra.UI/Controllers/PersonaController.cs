using Los_killiancitos_progra.Abstracciones.AccesoADatos.Personas.ObtenerLaListaDePersonasAD;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.AccesoADatos.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    public class PersonaController : Controller
    {
        
   
        private readonly IObtenerLaListaDePersonasLN _obtenerLaListaDePersonasLN;

        public PersonaController()
        {
            _obtenerLaListaDePersonasLN = new ObtenerLaListaDePersonasLN();
        }
        // GET: Persona
        public ActionResult Index()
        {
            List<PersonaDto> laListaDePersonas= _obtenerLaListaDePersonasLN.Obtener();
            return View(laListaDePersonas);
        }

        // GET: Persona/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Persona/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Persona/Create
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

        // GET: Persona/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Persona/Edit/5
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

        // GET: Persona/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Persona/Delete/5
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
