using System;
using Sipros.Models;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using Sipros.Models.ApiRest.Sipros;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de Ruidos
    /// </summary>
    [AccesoSma]
    public class RuidosController : Controller
    {
        #region ActionResult
        public ActionResult Index()
        {
            try
            {
                var listadoInstructor = SmaHelper.ObtenerInstructores();
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto");
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }
        #endregion

        #region JsonResult
        [HttpPost]
        public async Task<JsonResult> CustomServerSideSearchAction(DataTableAjaxPostModel model)
        {
            var page = (model.start / model.length) + 1;
            var url = Functions.ObtenerValorAppSettings("ProcesoFiscalizacionNoAsignadosRuido");
            url = url.Replace("{page}", page.ToString()).Replace("{pageSize}", model.length.ToString());

            var resultRest = await SmaHelper.ConsumeGetRestService<PagedResult<ProcesoFiscalizacionRuidoNoAsignado>>(url);

            return Json(new
            {
                draw = model.draw,
                recordsTotal = resultRest.RowCount,
                recordsFiltered = resultRest.RowCount,
                data = resultRest.Results
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}