using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.AnalizarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.EditarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.RegistrarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.General.Exepciones;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.AnalizarPersona;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.EditarPersona;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.RegistrarPersona;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    [Authorize(Roles = "Administrador,Analista")]
    public class PersonaController : Controller
    {

        private readonly IObtenerLaListaDePersonasLN _obtenerLaListaDePersonasLN;
        private readonly IRegistrarPersonaLN _registrarPersona;
        private readonly IEditarPersonaLN _editarPersonaLN;
        private readonly IObtenerPersonaPorIdLN _obtenerPersonaPorId;
        private readonly IRegistrarBitacoraLN _bitacoraLN;
        private readonly IAnalizarPersonaLN _analizarPersonaLN;

        public PersonaController()
        {
            _obtenerLaListaDePersonasLN = new ObtenerLaListaDePersonasLN();
            _registrarPersona = new RegistrarPersonaLN();
            _editarPersonaLN = new EditarPersonaLN();
            _obtenerPersonaPorId = new ObtenerPersonaPorIdLN();
            _bitacoraLN = new RegistrarBitacoraLN();
            _analizarPersonaLN = new AnalizarPersonaLN();
        }

        // POST: Persona/Analizar
        [HttpPost]
        public ActionResult Analizar(int idPersona)
        {

            ValidacionGeneralDto resultado = _analizarPersonaLN.Analizar(idPersona);

            if (resultado.esValido)
            {
                ViewBag.Mensaje = resultado.mensaje;
                ViewBag.TipoMensaje = "success";
            }
            else
            {

                ViewBag.Mensaje = resultado.mensaje;
                ViewBag.TipoMensaje = "danger";
            }

            List<PersonaDto> laListaDePersonas = _obtenerLaListaDePersonasLN.Obtener();
            return View("Index", laListaDePersonas);
        }

        // GET: Persona
        public ActionResult Index()
        {
            List<PersonaDto> laListaDePersonas = _obtenerLaListaDePersonasLN.Obtener();
            return View(laListaDePersonas);
        }

        // GET: Persona/Details/5
        public ActionResult Details(int id)
        {
            PersonaDto laPersona = _obtenerPersonaPorId.Obtener(id);
            return View(laPersona);
        }

        // GET: Persona/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Persona/Create
        [HttpPost]
        public ActionResult Create(PersonaDto laPersonaAGuardar)
        {
            ModeloValidacionAgregarPersonaDto modeloDeValidacion = _registrarPersona.Registrar(laPersonaAGuardar);

            if (modeloDeValidacion.esValido)
            {
                _bitacoraLN.RegistrarAccion("Personas", "Registrar", laPersonaAGuardar, null, null);

                TempData["MensajeExito"] = modeloDeValidacion.mensaje;

                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.MensajeDeError = modeloDeValidacion.mensaje;
                _bitacoraLN.RegistrarAccion("Personas", "Error", laPersonaAGuardar, null, null);

                return View(laPersonaAGuardar);
            }
        }

        // GET: Persona/Edit/5
        public ActionResult Edit(int id)
        {
            PersonaDto laPersona = _obtenerPersonaPorId.Obtener(id);
            return View(laPersona);

        }

        // POST: Persona/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PersonaDto laPersonaAEditar)
        {
            try
            {
               
                PersonaDto personaVieja = _obtenerPersonaPorId.Obtener(id);
                ModeloDeValidacionEditarPersonaDto modeloDeValidacion = _editarPersonaLN.Editar(laPersonaAEditar);

                if (modeloDeValidacion.esValido)
                {
                    _bitacoraLN.RegistrarAccion("Personas", "Editar", personaVieja, laPersonaAEditar, null);
                    TempData["MensajeExito"] = modeloDeValidacion.mensaje;
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.MensajeDeError = modeloDeValidacion.mensaje;
                    return View(laPersonaAEditar);
                }
            }
            catch (Exception ex)
            {
                _bitacoraLN.RegistrarAccion("Personas", "Error", null, null, ex);
                ViewBag.MensajeDeError = ex.Message;
                return View(laPersonaAEditar);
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
