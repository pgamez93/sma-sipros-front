using System;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de los Procesos de Fiscalización.
    /// </summary>
    [AccesoSma]
    public class ProcesoFiscalizacionController : Controller
    {
        #region Propiedades
        private IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion();
        #endregion

        #region ActionResult
        /// <summary>
        /// Función que retorna el buscador de informes derivados.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlEstado = new MultiSelectList(ListarEstadoBuscador(), "Value", "Text"); // Se genera un dropdownlist de las categorías disponibles del buscador.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre"); // Se genera un dropdownlist con las regiones de Chile.
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Acción que retorna un listado de pre-instrucciones que coincidan con los filtros de búsqueda enviados en el formulario.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        public ActionResult Resultado(FormCollection formCollection)
        {
            try
            {
                var buscadorUnidadFiscalizable = !string.IsNullOrEmpty(formCollection["txtNombre"]) ? formCollection["txtNombre"].Trim() : null; // Se obtiene el nombre de la unidad fiscalizable descrita en el buscador.
                var buscadorRegion = !string.IsNullOrEmpty(formCollection["ddlRegion"]) ? (int[])formCollection.GetValue("ddlRegion").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las regiones filtradas en el buscador.
                var buscadorComuna = !string.IsNullOrEmpty(formCollection["ddlComuna"]) ? (int[])formCollection.GetValue("ddlComuna").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las comunas filtradas en el buscador.
                var buscadorFechaInicio = !string.IsNullOrEmpty(formCollection["txtFechaInicio"]) ? Convert.ToDateTime(formCollection["txtFechaInicio"].Trim()) : (DateTime?)null; // Se obtiene la fecha de inicio descrita en el buscador.
                var buscadorFechaTermino = !string.IsNullOrEmpty(formCollection["txtFechaTermino"]) ? Convert.ToDateTime(formCollection["txtFechaTermino"].Trim()) : (DateTime?)null; // Se obtiene la fecha de término descrita en el buscador.
                var buscadorEstado = !string.IsNullOrEmpty(formCollection["ddlEstado"]) ? (int[])formCollection.GetValue("ddlEstado").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de los estados filtrados en el buscador.
                var buscadorFiscalizacion = !string.IsNullOrEmpty(formCollection["txtFiscalizacion"]) ? formCollection["txtFiscalizacion"].Trim() : null; // Se obtiene el nombre de la unidad fiscalizable descrita en el buscador.
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre", buscadorRegion); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.TxtNombre = buscadorUnidadFiscalizable; // Se asocia el nombre de la unidad fiscalizable.
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.FechaInicio = (buscadorFechaInicio != null) ? buscadorFechaInicio.Value.ToShortDateString() : null; // Se asocia la fecha de inicio filtrada en el buscador.
                ViewBag.FechaTermino = (buscadorFechaTermino != null) ? buscadorFechaTermino.Value.ToShortDateString() : null; // Se asocia la fecha de término filtrada en el buscador.
                ViewBag.ddlEstado = new MultiSelectList(ListarEstadoBuscador(), "Value", "Text", buscadorEstado); // Se genera un dropdownlist de los estados disponibles del buscador.
                ViewBag.txtFiscalizacion = buscadorFiscalizacion; // Se asocia el expediente de fiscalización.
                return View(antecedenteProcesoFiscalizacionRepository.BuscarProcesoFiscalizacion(buscadorUnidadFiscalizable, buscadorRegion, buscadorComuna, buscadorFechaInicio, buscadorFechaTermino, buscadorEstado, buscadorFiscalizacion));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de retorna uno o más procesos de fiscalización coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="txtBuscador">Texto del buscador.</param>
        /// <returns></returns>
        [AccesoSma, HttpPost]
        public JsonResult BuscarProcesoFiscalizacion(string txtBuscador)
        {
            try
            {
                var result = new { Success = "True", listadoProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.ListarProcesoFiscalizacionDisponible(txtBuscador.Trim()) };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de retorna uno o más procesos de fiscalización filtradas por una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        [AccesoSma, HttpPost]
        public JsonResult GetProcesoFiscalizacionByUnidadFiscalizableId(int unidadFiscalizableId)
        {
            try
            {
                var result = new { Success = "True", listadoProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.ListarProcesoFiscalizacionByUnidadFiscalizableId(unidadFiscalizableId) };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de publicar un proceso de fiscalización asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoFiscalizacionId">Identificador del proceso de fiscalización.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public JsonResult Publicar(int procesoFiscalizacionId)
        {
            try
            {
                ISisfa sisfaRepository = new RSisfa(); // Se crea una instancia al repositorio del servicio Sisfa.
                var proceso = sisfaRepository.PublicarProcesoFiscalizacion(procesoFiscalizacionId, SmaSeguridad.UserId); // Se publica el proceso de fiscalización.
                if (!proceso.Respuesta) // Ocurrió un error.
                {
                    TempData["Error"] = proceso.Mensaje; // Se asocia el mensaje de error del servicio.
                    throw new Exception(proceso.Mensaje); // Se levanta la excepción.
                }
                return Json(new { Success = "True" }, JsonRequestBehavior.AllowGet); // Se envía el acuso recibo de la acción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region PartialViewResult
        [AnonimoSma]
        public PartialViewResult _Buscar()
        {
            return PartialView();
        }
        #endregion
        
        #region Métodos
        /// <summary>
        /// Función que retorna un listado de los estados disponibles del buscador de procesos de fiscalización.
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> ListarEstadoBuscador()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() {Text = "Nuevo", Value = "1"},
                new SelectListItem() {Text = "Pre-Instrucción", Value = "2"},
                new SelectListItem() {Text = "Proceso Sancionatorio", Value = "3"},
                new SelectListItem() {Text = "Devolución Definitiva", Value = "4"},

            };
        }
        #endregion
    }
}