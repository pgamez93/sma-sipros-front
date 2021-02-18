using System;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using System.Collections.Generic;
using LibreriaBaseSma.InstrumentoService;

namespace Sipros.Controllers.Universal
{
    [AnonimoSma]
    public class InstrumentoController : Controller
    {
        #region PartialViewResult
        /// <summary>
        /// Vista parcial que despliega un buscador de instrumentos asociados a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="unidadFiscalizableId">Listado de unidades fiscalizables que se utilizará para filtrar.</param>
        /// <returns></returns>
        public PartialViewResult _Buscar(IList<int> unidadFiscalizableId)
        {
            ViewBag.ddlTipoInstrumento = new SelectList(SmaHelper.FetchAllInstrumentoTipo(LibreriaBaseSma.Servicios.Instrumento.FetchAllInstrumentoTipo()), "InstrumentoTipoId", "Nombre"); // Se genera un dropdownlist con los tipos de instrumentos.
            ViewBag.FiltroUnidadFiscalizable = string.Join(",", unidadFiscalizableId); // se obtienen las unidades fiscalizables a filtrar.
            return PartialView();
        }

        /// <summary>
        /// Vista parcial que despliega un buscador de instrumentos.
        /// </summary>
        /// <returns></returns>
        public PartialViewResult _BuscarSinRestriccion()
        {
            ViewBag.ddlTipoInstrumentoSinRestriccion = new SelectList(FetchAllInstrumentoTipo(LibreriaBaseSma.Servicios.Instrumento.FetchAllInstrumentoTipo()), "InstrumentoTipoId", "Nombre"); // Se genera un dropdownlist con los tipos de instrumentos.
            return PartialView();
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que obtiene un listado de RCA asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetRcaByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoRca = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.ResoluciónCalificaciónAmbiental).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de RCA." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de RCA asociadas a un número y año determinado.
        /// </summary>
        /// <param name="numero">Número del instrumento.</param>
        /// <param name="annio">Año del instrumento.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetRcaByNumeroAño(string numero, int annio)
        {
            try
            {
                var result = new { Success = "True", listadoRca = LibreriaBaseSma.Servicios.Instrumento.GetRcaByNumeroAño(numero, annio) };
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
        /// Función que obtiene una RCA determinada.
        /// </summary>
        /// <param name="id">Identificador del Sea.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetRcaByIdSea(long id)
        {
            try
            {
                var result = new { Success = "True", listadoRca = LibreriaBaseSma.Servicios.Instrumento.GetRcaByIdSea(id) };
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
        /// Función que obtiene un listado de normas de emisión asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetNormaEmisionByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoNormaEmision = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.NormaEmisión).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de norma emisión." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de normas de emisión.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult FetchAllNormaEmision()
        {
            try
            {
                var result = new { Success = "True", listadoNormaEmision = LibreriaBaseSma.Servicios.Instrumento.FetchAllNormaEmision() };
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
        /// Función que obtiene un listado de normas de calidad asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetNormaCalidadByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoNormaCalidad = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.NormaCalidad).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de norma calidad." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de normas de calidad.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult FetchAllNormaCalidad()
        {
            try
            {
                var result = new { Success = "True", listadoNormaCalidad = LibreriaBaseSma.Servicios.Instrumento.FetchAllNormaCalidad() };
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
        /// Función que obtiene un listado de planes asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPpdaByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoPpda = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.PlanPrevenciónDescontaminaciónAmbiental).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de norma emisión." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de planes de prevención y descontaminación ambiental.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult FetchAllPpda()
        {
            try
            {
                var result = new { Success = "True", listadoPpda = LibreriaBaseSma.Servicios.Instrumento.FetchAllPpda() };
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
        /// Función que obtiene un listado de programas de cumplimiento asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPdcByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoPdc = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.ProgramaCumplimiento).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de programa de cumplimiento." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de programas de cumplimiento.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult FetchAllPdc()
        {
            try
            {
                var result = new { Success = "True", listadoPdc = LibreriaBaseSma.Servicios.Instrumento.FetchAllProgramaCumplimiento() };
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
        /// Función que obtiene un listado de resoluciones de la SMA asociadas a un listado de unidades fiscalizables.
        /// </summary>
        /// <param name="id">Listado de identificadores de unidades fiscalizables.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetResolucionByUnidadFiscalizableId(string id)
        {
            try
            {
                var listadoInstrumento = LibreriaBaseSma.Servicios.UnidadFiscalizable.GetInstrumentoByUnidadFiscalizable(id.Split(',').Select(Int32.Parse).ToList()); // Se obtienen los instrumentos asociados a la unidad fiscalizable.
                if (listadoInstrumento != null) // Existen registros.
                {
                    var result = new { Success = "True", listadoResolucion = listadoInstrumento.Where(r => r.InstrumentoTipoId == (int)EnumTipoInstrumento.NormasInstruccionesCarácterGeneral).ToList() };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else // Caso contrario.
                {
                    var result = new { Success = "False", Mensaje = "La(s) unidad(es) fiscalizable(s) no tiene(n) asociado instrumentos de programa de cumplimiento." };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que obtiene un listado de resoluciones de la SMA.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult FetchAllResolucion()
        {
            try
            {
                var result = new { Success = "True", listadoResolucion = LibreriaBaseSma.Servicios.Instrumento.FetchAllResolucionSma() };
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
        /// <summary>
        /// Función que retorna una lista de los tipos de instrumentos disponibles.
        /// </summary>
        /// <returns></returns>
        public static IList<InstrumentoTipo> FetchAllInstrumentoTipo(IList<InstrumentoTipo> listadoInstrumento)
        {
            try
            {
                var instrumentoDisponible = new int[]
                {
                    (int) EnumTipoInstrumento.ResoluciónCalificaciónAmbiental, (int) EnumTipoInstrumento.NormaEmisión,
                    (int) EnumTipoInstrumento.NormaCalidad,
                    (int) EnumTipoInstrumento.PlanPrevenciónDescontaminaciónAmbiental,
                    (int) EnumTipoInstrumento.ProgramaCumplimiento,
                    (int) EnumTipoInstrumento.NormasInstruccionesCarácterGeneral,
                };
                return listadoInstrumento.Where(i => instrumentoDisponible.Contains(i.InstrumentoTipoId)).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}