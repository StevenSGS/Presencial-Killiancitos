using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.Abstracciones.LogicaDeNegocio.BitacoraEventos;
using Los_killiancitos_progra.Abstracciones.ModelosParaUI.ArchivosAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoPorId;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.ArchivosAnalisis.RegistrarArchivoDeAnalisis;
using Los_killiancitos_progra.LogicaDeNegocio.BitacoraEventos;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Los_killiancitos_progra.UI.Controllers
{
    [Authorize(Roles = "Administrador,Analista")]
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


            ResultadoRegistrarArchivoDto resultado = _registrarArchivoDeAnalisisLN.Registrar(archivo);

            if (resultado.esValido)
            {
                ViewBag.Mensaje = resultado.mensaje;
                ViewBag.TipoMensaje = "success";
                _bitacoraLN.RegistrarAccion("ArchivosAnalisis", "Registrar", archivo, null, null);
            }
            else
            {
                ViewBag.Mensaje = resultado.mensaje;
                ViewBag.TipoMensaje = "danger";
                _bitacoraLN.RegistrarAccion("ArchivosAnalisis", "Error", null, null, null);
            }


            List<ArchivosAnalisisDto> archivos = _obtenerArchivosDeAnalisisLN.ObtenerArchivos();

            return View("Index", archivos);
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
