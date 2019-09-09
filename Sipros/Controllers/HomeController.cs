using System;
using System.Linq;
using System.Web.Mvc;
using DataAccessLayer;
using AutenticacionSma;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using DataTransferObject.Dto;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones básicas del sistema.
    /// </summary>
    [AccesoSma]
    public class HomeController : Controller
    {
        #region Propiedades
        private IPreInstruccion preInstruccionRepository = new RPreInstruccion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        #endregion

        #region ActionResult
        /// <summary>
        /// Acción que retorna el panel de control del usuario con todos los casos en que se encuentra asignado.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                ViewBag.ListadoPreInstruccion = preInstruccionRepository.ListadoPreInstruccionAsignado(SmaSeguridad.UserId);
                ViewBag.ListadoSancionatorio = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 1);
                ViewBag.ListadoSancionatorioTerminado = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 2);
                ViewBag.ListadoSancionatorioPdcAprobado = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 3);
                ViewBag.Notificacion = notificacionPersonaRepository.ListarNotificacionPendiente(SmaSeguridad.UserId);
                if (SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador })))
                {

                    IList<SPS_PanelControlSancionatorio_ResultDto> listControlPlazos = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 4);
                    ViewBag.ListadoControlPlazos = listControlPlazos;
                    //calendario(listControlPlazos);
                }
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

      /*  private void calendario(IList<SPS_PanelControlSancionatorio_ResultDto> listControlPlazos)
        {

            Debug.WriteLine("COUNT : " + listControlPlazos.Count);
            if (listControlPlazos.Any()){
                var data = new object[listControlPlazos.Count];
                var count = 0;
                foreach (SPS_PanelControlSancionatorio_ResultDto obj in listControlPlazos)
                {
                    Debug.WriteLine("COUNT ITERA: " + count);
                    var values = new object();
                    if (obj.FechaLimitePDC != null)
                    {
                        values = new
                        {
                            fecha = obj.FechaLimitePDC,
                            id = obj.ProcesoSancionId,
                            titulo = "Formulacion de Cargos"
                            detalle = "";
                        };

                    }else if(obj.FechaLimiteDictamen != null)
                    {
                        values = new
                        {
                            fecha = obj.FechaLimitePDC,
                            id = obj.ProcesoSancionId,
                            titulo = "Formulacion de Cargos"
                        };
                    }
                    Debug.WriteLine("OBJETO: " + values.ToString());
                    data[count] = values;
                    count++;
                }

                Debug.WriteLine("TEST PRINT OBJECT");
                Debug.WriteLine(data.ToString());
                   
            }
        } */

        /// <summary>
        /// Acción que retorna el glosario del sistema.
        /// </summary>
        /// <returns></returns>
        public ActionResult Glosario()
        {
            return View();
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de marcar la lectura o cierre de una notificación determinada.
        /// </summary>
        /// <param name="id">Identificador de la notificación asociada a la persona.</param>
        /// <param name="accion">Tipo de acción a realizar.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult MarcarLecturaNotificacion(int id, byte accion)
        {
            try
            {
                INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona(); // Se crea una instancia al repositorio de la tabla NotificacionPersona.
                var notificacionPersona = notificacionPersonaRepository.GetById(id); // Se obtiene un registro de la tabla NotificacionPersona.
                if (notificacionPersona != null) // Existe el registro.
                {
                    switch (accion) // Acción a realizar.
                    {
                        case 1: // Lectura.
                            notificacionPersona.FechaLectura = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                            break;
                        case 2: // Cierre.
                            notificacionPersona.FechaCierre = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                            if (notificacionPersona.FechaLectura == null) // No existe fecha de lectura.
                                notificacionPersona.FechaLectura = notificacionPersona.FechaCierre; // Se añade la fecha de cierre.
                            break;
                    }
                    notificacionPersonaRepository.Update(notificacionPersona); // Se actualiza un registro de la tabla NotificacionPersona.
                    return Json(new { Success = "True" });
                }
                else
                    return Json(new { Success = "False", Mensaje = "No existe la notificación en el sistema." });
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return Json(new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." });
            }
        }

        /// <summary>
        /// Función que se encarga de retornar una lista de comunas de una región determinada.
        /// </summary>
        /// <param name="regionId">Identificador de la región.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerComunasPorRegion(int regionId)
        {
            try
            {
                var result = new { Success = "True", listadoComuna = Diccionario.FetchAllComuna(regionId).OrderBy(f => f.Nombre).ToList() };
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
        /// Función que se encarga de retornar una lista de comunas.
        /// </summary>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerComunas()
        {
            try
            {
                var result = new { Success = "True", listadoComuna = Diccionario.FetchAllComuna().OrderBy(f => f.Region.RegionId).ThenBy(f => f.Nombre).ToList() };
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
        /// Función que retorna las unidades fiscalizables cercanas a un punto y radio determinado.
        /// </summary>
        /// <param name="lat">Latitud de la unidad fiscalizable.</param>
        /// <param name="lng">Longitud de la unidad fiscalizable.</param>
        /// <param name="radio">Radio de búsqueda.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarUnidadesFiscalizablesCercanas(double lat, double lng, int radio)
        {
            UnidadFiscalizableDal unidadFiscalizableRepository = new UnidadFiscalizableDal();
            var ufs = unidadFiscalizableRepository.BuscarUnidadesFiscalizablesCercanas(lat, lng, radio);
            return Json(ufs);
        }

        /// <summary>
        /// Función que retorna un listado de registros de la tabla MateriaAmbientalReceptor de un tipo de receptor afectado determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla TipoReceptorAfectado.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult GetMateriaAmbientalReceptorByTipoReceptorId(byte id)
        {
            try
            {
                var result = new { Success = "True", listadoMateriaReceptor = Diccionario.GetMateriaAmbientalReceptorByTipoReceptorId(id).ToList() };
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
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerFechaCalendario()
        {
            try
            {
                IList<SPS_PanelControlSancionatorio_ResultDto> listControlPlazos = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 4);
                var data = new object[listControlPlazos.Count];
                if (listControlPlazos.Any())
                {
                    var count = 0;
                    foreach (SPS_PanelControlSancionatorio_ResultDto obj in listControlPlazos)
                    {
                        var values = new object();
                        if (obj.FechaLimitePDC != null)
                        {
                            if (obj.FechaLimitePDC > DateTime.Now)
                            {
                                values = new
                                {
                                    FechaRegistro = obj.FechaLimitePDC,
                                    id = obj.ProcesoSancionId,
                                    Titulo = "Fecha Límite PDC (Aprobación o Rechazo)",
                                    Detalle = "La fecha limite para proceso sancionatorio con expediente : " + obj.Expediente,
                                    Color = "green"
                                };
                                data[count] = values;
                                count++;
                            }
                        }
                        else if (obj.FechaLimiteDictamen != null)
                        {
                            if (obj.FechaLimiteDictamen > DateTime.Now)
                            {
                                values = new
                                {
                                    FechaRegistro = obj.FechaLimiteDictamen,
                                    id = obj.ProcesoSancionId,
                                    Titulo = "Fecha Límite Dictamen",
                                    Detalle = "La fecha limite para proceso sancionatorio con expediente : " + obj.Expediente,
                                    Color = "red"
                                };
                                data[count] = values;
                                count++;
                            }
                        }
                    }
                }

                var result = new { Success = "True", sancionFechas = data, dateNow = DateTime.Now.AddDays(-1) };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
           
        }
        //}
        #endregion
    }
}