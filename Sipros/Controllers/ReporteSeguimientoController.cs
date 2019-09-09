using System;
using System.IO;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using DataTransferObject.General;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de las Medidas Provisionales.
    /// </summary>
    [AccesoSma]
    public class ReporteSeguimientoController : Controller
    {
        #region Propiedades
        private IAntecedenteReporteSeguimiento antecedenteReporteSeguimientoRepository = new RAntecedenteReporteSeguimiento();
        #endregion

        #region ActionResult
     

        #endregion

        #region PartialViewResult
        [AnonimoSma]
        public PartialViewResult _Buscar()
        {
            return PartialView();
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de retorna una o más reporte de seguimiento ambiental coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="txtBuscador">Texto del buscador.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarReporteSeguimiento(string txtBuscador)
        {
            try
            {
                var result = new { Success = "True", listadoReporteSeguimiento = antecedenteReporteSeguimientoRepository.ListarReporteSeguimientoDisponible(txtBuscador.Trim()) };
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

        #region Métodos
       
        #endregion
    }
}