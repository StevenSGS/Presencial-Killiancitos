using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Analisis.AnalizarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.EditarPersona;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.Personas.RegistrarPersona;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.Personas;
using Los_killiancitos_progra.LogicaDeNegocio.Analisis.AnalizarPersona;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.EditarPersona;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerLaListaDePersonas;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.ObtenerPersonaPorId;
using Los_killiancitos_progra.LogicaDeNegocio.Personas.RegistrarPersona;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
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
            try
            {
                bool resultado = _analizarPersonaLN.Analizar(idPersona);

                if (resultado)
                {
                    TempData["Mensaje"] = "La persona fue analizada correctamente.";

                    TempData["TipoMensaje"] = "success";
                }
                else
                {
                    TempData["Mensaje"] = "No fue posible realizar el análisis. Verifique que la persona esté activa.";

                    TempData["TipoMensaje"] = "error";
                }
            }

            catch (Exception ex)
            {
                Debug.WriteLine("Error en la acción del controller Analizar: " + ex.Message
                );

                TempData["Mensaje"] = "Ocurrió un error al analizar la persona.";

                TempData["TipoMensaje"] = "error";
            }

            return RedirectToAction("Index");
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
            try
            {
                _registrarPersona.Registrar(laPersonaAGuardar);

                _bitacoraLN.RegistrarAccion("Personas", "Registrar", laPersonaAGuardar, null, null);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                {
                    _bitacoraLN.RegistrarAccion("Personas", "Error", null, null, ex);
                    ViewBag.MensajeDeError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;


                    return View(laPersonaAGuardar);
                }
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

                _editarPersonaLN.Editar(laPersonaAEditar);


                _bitacoraLN.RegistrarAccion("Personas", "Editar", personaVieja, laPersonaAEditar, null);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {

                _bitacoraLN.RegistrarAccion("Personas", "Error", null, null, ex);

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
