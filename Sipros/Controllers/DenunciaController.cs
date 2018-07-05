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
    [AccesoSma]
    public class DenunciaController : Controller
    {
        #region Propiedades
        private IAntecedenteDenuncia antecedenteDenunciaRepository = new RAntecedenteDenuncia();
        #endregion

        #region ActionResult
        /// <summary>
        /// Función que retorna el buscador de denuncias derivadas.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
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
        /// Acción que retorna un listado de denuncias que coincidan con los filtros de búsqueda enviadas en el formulario.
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
                var buscadorExpediente = !string.IsNullOrEmpty(formCollection["txtExpediente"]) ? formCollection["txtExpediente"].Trim() : null; // Se obtiene el expediente de la denuncia descrita en el buscador.
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre", buscadorRegion); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.TxtNombre = buscadorUnidadFiscalizable; // Se asocia el nombre de la unidad fiscalizable.
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.FechaInicio = (buscadorFechaInicio != null) ? buscadorFechaInicio.Value.ToShortDateString() : null; // Se asocia la fecha de inicio filtrada en el buscador.
                ViewBag.FechaTermino = (buscadorFechaTermino != null) ? buscadorFechaTermino.Value.ToShortDateString() : null; // Se asocia la fecha de término filtrada en el buscador.
                ViewBag.txtExpediente = buscadorExpediente; // Se asocia el expediente de fiscalización.
                return View(antecedenteDenunciaRepository.BuscarDenuncia(buscadorUnidadFiscalizable, buscadorRegion, buscadorComuna, buscadorFechaInicio, buscadorFechaTermino, buscadorExpediente));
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
        /// Función que se encarga de retorna una o más denuncias coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="txtBuscador">Texto del buscador.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarDenuncia(string txtBuscador)
        {
            try
            {
                var result = new { Success = "True", listadoDenuncia = antecedenteDenunciaRepository.ListarDenunciaDisponible(txtBuscador.Trim()) };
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
        /// Función que retorna un listado de denuncias derivadas a DSC filtradas por una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult GetDenunciaByUnidadFiscalizableId(string unidadFiscalizableId)
        {
            try
            {
                ISiden sidenRepository = new RSiden(); // Se crea una instancia al repositorio del servicio de Denuncia.
                var denunciaId = antecedenteDenunciaRepository.GetDenunciaByUnidadFiscalizableId(Convert.ToInt32(unidadFiscalizableId));
                var result = new { Success = "True", listadoDenuncia = ((denunciaId != null) ? sidenRepository.GetDenunciaById(denunciaId.Cast<int>().ToList()) : null) };
                return Json(result, JsonRequestBehavior.AllowGet);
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
        public PartialViewResult _Buscar()
        {
            return PartialView();
        }
        #endregion

        #region Métodos
        #endregion
    }
}