using System;
using System.Xml;
using System.Text;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;
using AutenticacionSma;
using Sipros.Models.Enum;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using LibreriaBaseSma.SidenService;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de las propuestas.
    /// </summary>
    [AccesoSma]
    public class PropuestaController : Controller
    {
        #region Propiedades
        private ISiden sidenRepository = new RSiden();
        private INotificacion notificacionRepository = new RNotificacion();
        private IPreInstruccion preInstruccionRepository = new RPreInstruccion();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        private IPreInstruccionPropuesta preInstruccionPropuestaRepository = new RPreInstruccionPropuesta();
        private IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion();
        private IPreInstruccionInstructor preInstruccionInstructorRepository = new RPreInstruccionInstructor();
        private IRelPropuestaPreInstruccion relPropuestaPreInstruccionRepository = new RRelPropuestaPreInstruccion();
        private IRelPreInstruccionAgrupacion relPreInstruccionAgrupacionRepository = new RRelPreInstruccionAgrupacion();
        private IPreInstruccionPropuestaAgrupacion preInstruccionPropuestaAgrupacionRepository = new RPreInstruccionPropuestaAgrupacion();
        private IPreInstruccionPropuestaDevolucion preInstruccionPropuestaDevolucionRepository = new RPreInstruccionPropuestaDevolucion();
        private IPreInstruccionPropuestaAntecedente preInstruccionPropuestaAntecedenteRepository = new RPreInstruccionPropuestaAntecedente();
        #endregion

        #region ActionResult
        /// <summary>
        /// Función que retorna un formulario para filtrar las propuestas respondidas por año.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                ViewBag.ddlAño = new SelectList(SmaHelper.ObtenerFechaHistoricoDropDownList().OrderByDescending(r => r)); // Se genera un dropdownlist con los años de existencia de la SMA.
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que retorna un listado de propuestas respondidas de un año determinado.
        /// </summary>
        /// <param name="ddlAño">Año utilizado como filtro para listar las propuestas respondidas.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Index(int ddlAño)
        {
            try
            {
                ViewBag.ddlAño = new SelectList(SmaHelper.ObtenerFechaHistoricoDropDownList().OrderByDescending(r => r)); // Se genera un dropdownlist con los años de existencia de la SMA.
                ViewBag.AgrupacionRespondida = preInstruccionPropuestaRepository.ObtenerPropuestasAgrupacionRespondidas(ddlAño); // Se obtiene un listado de propuestas de agrupación de pre-instrucción respondidas por año.
                ViewBag.DenunciaRespondida = sidenRepository.ListarPropuestaPreInstruccion(ddlAño); // Se obtiene un listado de propuestas respondidas de denuncias derivadas a pre-instrucción.
                return View(preInstruccionPropuestaRepository.ObtenerPropuestasRespondidas(ddlAño));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna todas las propuestas pendientes de resolución asociadas a pre-instrucciones.
        /// </summary>
        /// <returns></returns>
        public ActionResult Pendiente()
        {
            try
            {
                ViewBag.AgrupacionPendiente = preInstruccionPropuestaRepository.ObtenerPropuestasAgrupacionPendientes(); // Se obtiene un listado de propuestas de agrupación de pre-instrucción pendientes.
                ViewBag.DenunciaPendiente = sidenRepository.ListarPropuestaPendientePreInstruccion(); // Se obtiene un listado de propuestas pendientes de denuncias derivadas a pre-instrucción.
                return View(preInstruccionPropuestaRepository.ObtenerPropuestasPendientes());
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna la información de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult Detalle(int id = 0)
        {
            try
            {
                if (!preInstruccionPropuestaRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.Resumen(id); // Se obtiene un resumen de la tabla PreInstruccionPropuesta.
                switch (preInstruccionPropuesta.TipoPropuestaId) // Se valida el tipo de propuesta.
                {
                    case (byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción:
                        var preInstruccionPropuestaAgrupacion = preInstruccionPropuestaAgrupacionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAgrupacion.
                        ViewBag.Encargado = ObtenerEncargoPropuestaAgrupacion(preInstruccionPropuestaAgrupacion.EncargadoXml); // Se obtienen los encargados de la propuesta de agrupación.
                        ViewBag.Antecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAgrupacion.PropuestaXml); // Se obtienen los antecedentes de la propuesta de agrupación.
                        break;
                    case (byte)EnumPreInstruccionTipoPropuesta.AgregarAntecedente:
                        var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAntecedente.
                        ViewBag.Antecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAntecedente.PropuestaXml); // Se obtienen los antecedentes de la propuesta de antecedentes.
                        break;
                    case (byte)EnumPreInstruccionTipoPropuesta.DevoluciónDefinitiva:
                        var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                        if (preInstruccionPropuestaDevolucion != null) // Existe registro.
                        {
                            ViewBag.Encabezado = ObtenerEncabezadoPropuestaDevolucion(preInstruccionPropuestaDevolucion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                            ViewBag.Parrafo = ObtenerParrafoPropuestaDevolucion(preInstruccionPropuestaDevolucion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
                        }
                        break;
                    default:
                        break;
                }
                ViewBag.PreInstruccion = preInstruccionRepository.Resumen(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(id)); // Se obtiene un resumen de la pre-instrucción asociada a la propuesta.
                return View(preInstruccionPropuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna la información de una propuesta de denuncia determinada.
        /// </summary>
        /// <param name="id">Identificador de la propuesta de la denuncia.</param>
        /// <returns></returns>
        public ActionResult DetallePropuestaDenuncia(int id)
        {
            try
            {
                var denunciaPropuesta = sidenRepository.GetPropuestaById(id); // Se obtiene un registro de la tabla DenunciaPropuesta.
                if (denunciaPropuesta == null) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                return View(denunciaPropuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario con la información de una propuesta para darle respuesta.
        /// </summary>
        /// <param name="id">Identificador de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult Respuesta(int id = 0)
        {
            try
            {
                if (!preInstruccionPropuestaRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.Resumen(id); // Se obtiene un resumen de la tabla PreInstruccionPropuesta.
                if (preInstruccionPropuesta.Resolucion != null) // La propuesta ya tiene una respuesta.
                {
                    TempData["Error"] = "La propuesta ya ha sido respondida. Favor de ver el detalle en el sistema.";
                    return View("Error");
                }
                if (preInstruccionPropuesta.ResponsableId == SmaSeguridad.UserId) // La propuesta la está aprobando el mismo usuario que la realizó.
                {
                    TempData["Error"] = "La propuesta no puede ser aprobada o rechazada por el mismo usuario que la generó.";
                    return View("Error");
                }
                switch (preInstruccionPropuesta.TipoPropuestaId) // Se valida el tipo de propuesta.
                {
                    case (byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción:
                        var preInstruccionPropuestaAgrupacion = preInstruccionPropuestaAgrupacionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAgrupacion.
                        ViewBag.Encargado = ObtenerEncargoPropuestaAgrupacion(preInstruccionPropuestaAgrupacion.EncargadoXml); // Se obtienen los encargados de la propuesta de agrupación.
                        ViewBag.Antecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAgrupacion.PropuestaXml); // Se obtienen los antecedentes de la propuesta de agrupación.
                        break;
                    case (byte)EnumPreInstruccionTipoPropuesta.AgregarAntecedente:
                        var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAntecedente.
                        ViewBag.Antecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAntecedente.PropuestaXml); // Se obtienen los antecedentes de la propuesta de antecedentes.
                        break;
                    case (byte)EnumPreInstruccionTipoPropuesta.DevoluciónDefinitiva:
                        var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                        if (preInstruccionPropuestaDevolucion != null) // Existe registro.
                        {
                            ViewBag.Encabezado = ObtenerEncabezadoPropuestaDevolucion(preInstruccionPropuestaDevolucion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                            ViewBag.Parrafo = ObtenerParrafoPropuestaDevolucion(preInstruccionPropuestaDevolucion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
                        }
                        break;
                    default:
                        break;
                }
                ViewBag.PreInstruccion = preInstruccionRepository.Resumen(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(id)); // Se obtiene un resumen de la pre-instrucción asociada a la propuesta.
                return View(preInstruccionPropuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de aprobar o rechazar una propuesta determinada.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de pre-instrucción.</param>
        /// <param name="rdoResolucion">Flag que indica si se aprobo o rechazó la propuesta.</param>
        /// <param name="txtDetalle">Detalle de la resolución de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Respuesta(int hdnPropuesta, bool rdoResolucion, string txtDetalle)
        {
            try
            {
                var proceso = ValidarFormularioRespuesta(hdnPropuesta, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(hdnPropuesta); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                preInstruccionPropuesta.DetalleResolucion = txtDetalle.Trim(); // Se asocia el detalle de la resolución.
                preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                preInstruccionPropuesta.Resolucion = rdoResolucion; // Se asocia el flag de la resolución de la propuesta.
                preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                GenerarNotificacionPropuestaRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, true); // Se genera notificación de la respuesta de la propuesta.
                EnviarEmailPropuestaRespuesta(preInstruccionPropuesta); // Se envía un correo electrónico informando lo realizado.
                return RedirectToAction("Ficha", "PreInstruccion", new { id = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId) }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de aprobar o rechazar una propuesta de agrupación de pre-instrucción.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de pre-instrucción.</param>
        /// <param name="rdoResolucion">Flag que indica si se aprobo o rechazó la propuesta.</param>
        /// <param name="txtDetalle">Detalle de la resolución de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RespuestaAgrupacionPreInstruccion(int hdnPropuesta, bool rdoResolucion, string txtDetalle)
        {
            try
            {
                var proceso = ValidarFormularioRespuesta(hdnPropuesta, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(hdnPropuesta); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                preInstruccionPropuesta.DetalleResolucion = txtDetalle.Trim(); // Se asocia el detalle de la resolución.
                preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                preInstruccionPropuesta.Resolucion = rdoResolucion; // Se asocia el flag de la resolución de la propuesta.
                preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                var preInstruccionPropuestaAgrupacion = preInstruccionPropuestaAgrupacionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAgrupacion.
                var agrupacionEncargado = ObtenerEncargoPropuestaAgrupacion(preInstruccionPropuestaAgrupacion.EncargadoXml); // Se obtienen los encargados de la propuesta de agrupación.
                var listadoAntecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAgrupacion.PropuestaXml); // Se obtienen los antecedentes de la propuesta de agrupación.
                if (rdoResolucion) // Se ha aprobado la propuesta de agrupación de pre-instrucción.
                {
                    AgruparPreInstruccion(listadoAntecedente, agrupacionEncargado); // Se agrupan las pre-instrucciones aprobadas.
                    GenerarNotificacionPropuestaAgrupacionRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, true); // Se genera notificación de la respuesta de la propuesta.
                }
                EnviarEmailPropuestaAgrupacionRespuesta(preInstruccionPropuesta, listadoAntecedente); // Se envía un correo electrónico comunicando la respuesta de la propuesta.
                return RedirectToAction("Ficha", "PreInstruccion", new { id = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId) }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de aprobar o rechazar una propuesta de añadir nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de pre-instrucción.</param>
        /// <param name="rdoResolucion">Flag que indica si se aprobo o rechazó la propuesta.</param>
        /// <param name="txtDetalle">Detalle de la resolución de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RespuestaAntecedentePreInstruccion(int hdnPropuesta, bool rdoResolucion, string txtDetalle)
        {
            try
            {
                var proceso = ValidarFormularioRespuesta(hdnPropuesta, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(hdnPropuesta); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                preInstruccionPropuesta.DetalleResolucion = txtDetalle.Trim(); // Se asocia el detalle de la resolución.
                preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                preInstruccionPropuesta.Resolucion = rdoResolucion; // Se asocia el flag de la resolución de la propuesta.
                preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAntecedente.
                var listadoAntecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAntecedente.PropuestaXml); // Se obtienen los antecedentes de la propuesta de añadir nuevos antecedentes.
                if (rdoResolucion) // Se ha aprobado la propuesta.
                {
                    if (preInstruccionPropuestaAntecedente.Asociar) // Se asocian nuevos antecedentes.
                        IngresarPreInstruccionAntecedente(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId), listadoAntecedente); // Se añaden nuevos antecedentes a la pre-instrucción.
                    else // Se eliminan antecedentes.
                        EliminarPreInstruccionAntecedente(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId), listadoAntecedente); // Se eliminan antecedentes asociados a la pre-instrucción.
                }
                GenerarNotificacionPropuestaAntecedenteRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, preInstruccionPropuestaAntecedente.Asociar, rdoResolucion); // Se genera notificación de la respuesta de la propuesta.
                EnviarEmailPropuestaAntecedenteRespuesta(preInstruccionPropuesta, listadoAntecedente, true); // Se envía un correo electrónico comunicando la respuesta de la propuesta.
                return RedirectToAction("Ficha", "PreInstruccion", new { id = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId) }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario con la información de una propuesta para darle respuesta.
        /// </summary>
        /// <param name="id">Identificador de la propuesta de la denuncia.</param>
        /// <returns></returns>
        public ActionResult RespuestaPropuestaDenuncia(int id = 0)
        {
            try
            {
                var denunciaPropuesta = sidenRepository.GetPropuestaById(id); // Se obtiene un registro de la tabla DenunciaPropuesta.
                if (denunciaPropuesta == null) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                if (denunciaPropuesta.Resolucion != null) // La propuesta ya tiene una respuesta.
                {
                    TempData["Error"] = "La propuesta ya ha sido respondida. Favor de ver el detalle en el sistema.";
                    return View("Error");
                }
                if (denunciaPropuesta.ResponsableId == SmaSeguridad.UserId) // La propuesta la está aprobando el mismo usuario que la realizó.
                {
                    TempData["Error"] = "La propuesta no puede ser aprobada o rechazada por el mismo usuario que la generó.";
                    return View("Error");
                }
                return View(denunciaPropuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de aprobar o rechazar una propuesta determinada.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de la denuncia.</param>
        /// <param name="rdoResolucion">Flag que indica si se aprobo o rechazó la propuesta.</param>
        /// <param name="txtDetalle">Detalle de la resolución de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RespuestaPropuestaDenuncia(int hdnPropuesta, bool rdoResolucion, string txtDetalle)
        {
            try
            {
                var proceso = ValidarFormularioRespuestaDenuncia(hdnPropuesta, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var respuesta = sidenRepository.RespuestaPropuestaPreInstruccion(hdnPropuesta, rdoResolucion, txtDetalle, SmaSeguridad.UserId); // Se responde la propuesta de pre-instrucción.
                if (!respuesta.Respuesta) // Ocurrió un error al consumir el webservice.
                {
                    TempData["Error"] = respuesta.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                EnviarEmailDenunciaPropuestaRespuesta(sidenRepository.GetPropuestaById(hdnPropuesta)); // Se envía un correo electrónico a la jefatura comunicando la respuesta.
                return View("Success"); // Redirecciona a una página que muestra la ejecución satisfactoria de la acción.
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
        /// Función JsonResult que aprobará/rechazará propuestas de acción de pre-instrucción según corresponda.
        /// </summary>
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult RespuestaMasiva(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
        {
            IList<int> usuarioAprobado = new List<int>();
            IList<int> usuarioRechazado = new List<int>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Count > 0) // Existen propuestas que se aprobaron.
                {
                    foreach (int item in propuestaAprobada) // Se recorre el listado de las propuestas aprobadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Aprobado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = true; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            GenerarNotificacionPropuestaRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, true); // Se genera notificación de la respuesta de la propuesta.
                            usuarioAprobado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailPropuestaRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioAprobado.Distinct()), propuestaAprobada, true); // Se envía un correo masivo informando lo realizado.
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0) // Existen propuestas que se rechazaron.
                {
                    foreach (int item in propuestaRechazada) // Se recorre el listado de las propuestas rechazadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Rechazado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = false; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            GenerarNotificacionPropuestaRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, false); // Se genera notificación de la respuesta de la propuesta.
                            usuarioRechazado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailPropuestaRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioRechazado.Distinct()), propuestaRechazada, false); // Se envía un correo masivo informando lo realizado.
                }
                var result = new { Success = "True" };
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
        /// Función JsonResult que aprobará/rechazará propuestas de agregar/eliminar antecedentes de pre-instrucción según corresponda.
        /// </summary>
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AntecedenteRespuestaMasiva(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
        {
            IList<int> usuarioAprobado = new List<int>();
            IList<int> usuarioRechazado = new List<int>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Count > 0) // Existen propuestas que se aprobaron.
                {
                    foreach (int item in propuestaAprobada) // Se recorre el listado de las propuestas aprobadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Aprobado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = true; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAntecedente.
                            if (preInstruccionPropuestaAntecedente.Asociar) // Se asocian nuevos antecedentes.
                                IngresarPreInstruccionAntecedente(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId), ObtenerAntecedentePropuesta(preInstruccionPropuestaAntecedente.PropuestaXml)); // Se añaden nuevos antecedentes a la pre-instrucción.
                            else // Se eliminan antecedentes.
                                EliminarPreInstruccionAntecedente(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId), ObtenerAntecedentePropuesta(preInstruccionPropuestaAntecedente.PropuestaXml)); // Se eliminan antecedentes asociados a la pre-instrucción.
                            GenerarNotificacionPropuestaAntecedenteRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, preInstruccionPropuestaAntecedente.Asociar, true); // Se genera notificación de la respuesta de la propuesta.
                            usuarioAprobado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailPropuestaAntecedenteRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioAprobado.Distinct()), propuestaAprobada, true); // Se envía un correo masivo informando lo realizado.
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0) // Existen propuestas que se rechazaron.
                {
                    foreach (int item in propuestaRechazada) // Se recorre el listado de las propuestas rechazadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Rechazado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = false; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            var preInstruccionPropuestaAntecedente = preInstruccionPropuestaAntecedenteRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAntecedente.
                            GenerarNotificacionPropuestaAntecedenteRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, preInstruccionPropuestaAntecedente.Asociar, false); // Se genera notificación de la respuesta de la propuesta.
                            usuarioRechazado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailPropuestaAntecedenteRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioRechazado.Distinct()), propuestaRechazada, false); // Se envía un correo masivo informando lo realizado.
                }
                var result = new { Success = "True" };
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
        /// Función JsonResult que aprobará/rechazará propuestas de agrupaciones de pre-instrucción.
        /// </summary>
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AgrupacionRespuestaMasiva(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
        {
            IList<int> usuarioAprobado = new List<int>();
            IList<int> usuarioRechazado = new List<int>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Count > 0) // Existen denuncias que se aprobaron.
                {
                    foreach (int item in propuestaAprobada) // Se recorre el listado de las propuestas aprobadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Aprobado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = true; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            AgruparPreInstruccion(preInstruccionPropuesta); // Se agrupan las pre-instrucciones aprobadas.
                            GenerarNotificacionPropuestaAgrupacionRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, true); // Se genera notificación de la respuesta de la propuesta.
                            usuarioAprobado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailAgrupacionRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioAprobado.Distinct()), propuestaAprobada, true); // Se envía un correo masivo informando lo realizado.
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0) // Existen denuncias que se rechazaron.
                {
                    foreach (int item in propuestaRechazada) // Se recorre el listado de las propuestas rechazadas.
                    {
                        var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                        if (preInstruccionPropuesta != null) // Existe el registro.
                        {
                            preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                            preInstruccionPropuesta.DetalleResolucion = "Rechazado masivamente."; // Se asocia el detalle de la resolución.
                            preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                            preInstruccionPropuesta.Resolucion = false; // Se asocia el flag de la resolución de la propuesta.
                            preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                            GenerarNotificacionPropuestaAgrupacionRespuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, false); // Se genera notificación de la respuesta de la propuesta.
                            usuarioRechazado.Add(preInstruccionPropuesta.ResponsableUsuarioId); // Se ingresa el correo al listado.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailAgrupacionRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioRechazado.Distinct()), propuestaRechazada, false); // Se envía un correo masivo informando lo realizado.
                }
                var result = new { Success = "True" };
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
        /// Función JsonResult que aprobará/rechazará propuestas de derivación de denuncias a pre-instrucción.
        /// </summary>
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult DenunciaRespuestaMasiva(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
        {
            var usuarioAprobado = new List<int>();
            var usuarioRechazado = new List<int>();
            var listadoDenunciaPropuesta = new List<DenunciaPropuesta>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Count > 0) // Existen denuncias que se aprobaron.
                {
                    foreach (int item in propuestaAprobada) // Se recorre el listado de las propuestas aprobadas.
                    {
                        var denunciaPropuesta = sidenRepository.GetPropuestaById(item); // Se obtiene un registro de la tabla DenunciaPropuesta.
                        if (denunciaPropuesta != null) // Existe el registro.
                        {
                            var respuesta = sidenRepository.RespuestaPropuestaPreInstruccion(item, true, "Aprobado masivamente.", SmaSeguridad.UserId); // Se responde la propuesta de la denuncia.
                            if (!respuesta.Respuesta) // Ocurrió un error al consumir el webservice.
                                throw new Exception(respuesta.Mensaje);
                            listadoDenunciaPropuesta.Add(denunciaPropuesta); // Se ingresa la propuesta al listado.
                            usuarioAprobado.Add(denunciaPropuesta.ResponsableId); // Se ingresa el identificador del usuario solicitante.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailDenunciaPropuestaRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioAprobado.Distinct()), listadoDenunciaPropuesta.Where(l => propuestaAprobada.Contains(l.DenunciaPropuestaId)), true); // Se envía un correo masivo informando lo realizado.
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0) // Existen denuncias que se rechazaron.
                {
                    foreach (int item in propuestaRechazada) // Se recorre el listado de las propuestas rechazadas.
                    {
                        var denunciaPropuesta = sidenRepository.GetPropuestaById(item); // Se obtiene un registro de la tabla DenunciaPropuesta.
                        if (denunciaPropuesta != null) // Existe el registro.
                        {
                            var respuesta = sidenRepository.RespuestaPropuestaPreInstruccion(item, false, "Rechazado masivamente.", SmaSeguridad.UserId); // Se responde la propuesta de la denuncia.
                            if (!respuesta.Respuesta) // Ocurrió un error al consumir el webservice.
                                throw new Exception(respuesta.Mensaje);
                            listadoDenunciaPropuesta.Add(denunciaPropuesta); // Se ingresa la propuesta al listado.
                            usuarioRechazado.Add(denunciaPropuesta.ResponsableId); // Se ingresa el identificador del usuario solicitante.
                        }
                        else // No existe el registro.
                            throw new Exception("La Propuesta no existe en el sistema.");
                    }
                    EnviarEmailDenunciaPropuestaRespuestaMasiva(ObtenerUsuarioPropuesta(usuarioRechazado.Distinct()), listadoDenunciaPropuesta.Where(l => propuestaRechazada.Contains(l.DenunciaPropuestaId)), false); // Se envía un correo masivo informando lo realizado.
                }
                var result = new { Success = "True" };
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
        /// Función que válida las condiciones mínimos para realizar subir un requerimiento de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de pre-instrucción.</param>
        /// <param name="txtDetalle">Detalle de la propuesta.</param>
        /// <returns></returns>
        private DataTransferObject.General.Proceso ValidarFormularioRespuesta(int hdnPropuesta, string txtDetalle)
        {
            try
            {
                var proceso = new DataTransferObject.General.Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionPropuestaRepository.Exists(hdnPropuesta)) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la propuesta en el sistema.";
                    return proceso;
                }
                var preInstruccionPropuesta = preInstruccionPropuestaRepository.GetById(hdnPropuesta); // Se obtiene un registro de la tabla PreInstruccionPropuesta.
                if (preInstruccionPropuesta.Resolucion != null) // La propuesta ya tiene una respuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "La propuesta ya ha sido respondida. Favor de ver el detalle en el sistema.";
                    return proceso;
                }
                if (preInstruccionPropuesta.ResponsableUsuarioId == SmaSeguridad.UserId) // La propuesta la está aprobando el mismo usuario que la realizó.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "La propuesta no puede ser aprobada o rechazada por el mismo usuario que la generó.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(txtDetalle)) // Se valida el detalle del requerimiento de información.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la resolución.";
                    return proceso;
                }
                if (txtDetalle.Trim().Length > 2500) // Se valida el largo de la cadena de texto 'Detalle'.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El detalle de la resolución ha superado los caracteres máximos permitidos (2500 caracteres).";
                    return proceso;
                }
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al responder una propuesta de acción de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de la pre-instrucción.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void GenerarNotificacionPropuestaRespuesta(int preInstruccionPropuestaId, bool aprobacionPropuesta)
        {
            const string titulo = "Pre-Instrucción - Respuesta de Propuesta de Acción"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionId = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuestaId); // Se obtiene el identificador de pre-instrucción.
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha " + (aprobacionPropuesta ? "aprobado" : "rechazado") + " una propuesta de acción de pre-instrucción asociada a la pre-instrucción #" + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "'>clic aquí</a>.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PropuestaRespuesta, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de enteros de los encargados de una pre-instrucción.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <returns></returns>
        private IEnumerable<Int32> ObtenerListaEncargado(int? instructorId, int? suplenteId, int? tecnicoId)
        {
            var lista = new List<Int32>();
            try
            {
                if (instructorId != null)
                    lista.Add((int)instructorId);
                if (suplenteId != null)
                    lista.Add((int)suplenteId);
                if (tecnicoId != null)
                    lista.Add((int)tecnicoId);
                return lista;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de pre-instrucción.
        /// </summary>
        /// <param name="preInstruccionPropuesta">Objeto PreInstruccionPropuestaDto.</param>
        private void EnviarEmailPropuestaRespuesta(PreInstruccionPropuestaDto preInstruccionPropuesta)
        {
            const string subject = "Respuesta a Propuesta de acción de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                var preInstruccion = preInstruccionRepository.Resumen(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId)); // Se obtiene el resumen de una pre-instrucción.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una propuesta de acción de la siguiente pre-instrucción:</p>");
                sb.Append(String.Format("<b>Pre-Instrucción Id: {0}</b><ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                {
                    sb.Append("<li>Titular(es)<ul>");
                    foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                        sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                {
                    sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                    foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                        sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                {
                    sb.Append("<li>Antecedente(s)<ul>");
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                    {
                        sb.Append("<li>Informes de Fiscalización<ul>");
                        foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                            sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                    {
                        sb.Append("<li>Denuncias<ul>");
                        foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                            sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                    {
                        sb.Append("<li>Medidas Provisionales<ul>");
                        foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                            sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                    {
                        sb.Append("<li>Reportes de Seguimiento<ul>");
                        foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                            sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul>");
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { Convert.ToInt32(preInstruccionPropuesta.ResolucionUsuarioId) })).FirstOrDefault().NombreUsuario + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((Convert.ToBoolean(preInstruccionPropuesta.Resolucion)) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + Convert.ToDateTime(preInstruccionPropuesta.FechaResolucion).ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + preInstruccionPropuesta.DetalleResolucion + "</b></p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccion.Encargado.TitularId, preInstruccion.Encargado.SuplenteId, preInstruccion.Encargado.TecnicoId)).ToList(); // Se obtienen un listado de los encargados de la pre-instrucción.
                var to = string.Join(", ", listadoUsuario.Select(u => u.Email).Distinct()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de las propuestas de pre-instrucción.
        /// </summary>
        /// <param name="usuarioDictionary">Listado que contiene los correo electrónicos de los usuarios.</param>
        /// <param name="listadoPropuesta">Listado que contiene los identificadores de las propuestas.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void EnviarEmailPropuestaRespuestaMasiva(IDictionary<int, string> usuarioDictionary, IEnumerable<int> listadoPropuesta, bool aprobacionPropuesta)
        {
            const string subject = "Respuesta Masiva a Propuesta de acción de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de acción para pre-instrucción:</p>");
                foreach (var item in usuarioDictionary) // Se recorre el listado de los usuarios.
                {
                    var nombreUsuario = @"SMA\" + item.Value.Split('@')[0]; // Se obtiene el nombre de usuario.
                    var listadoPreInstruccionUsuario = preInstruccionRepository.Resumen(preInstruccionPropuestaRepository.ObtenerPreInstruccionId(item.Key, listadoPropuesta)); // Se obtiene el listado de las pre-instrucciones asociadas al usuario.
                    sb.Append(String.Format("<p><b>- {0}</b></p>", nombreUsuario));
                    sb.Append("<ol>");
                    foreach (var preInstruccion in listadoPreInstruccionUsuario) // Se recorre el listado.
                    {
                        sb.Append(String.Format("<li>Pre-Instrucción Id: {0} <ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                        if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                        {
                            sb.Append("<li>Titular(es)<ul>");
                            foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                                sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                        {
                            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                            foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                        {
                            sb.Append("<li>Antecedente(s)<ul>");
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                            {
                                sb.Append("<li>Informes de Fiscalización<ul>");
                                foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                            {
                                sb.Append("<li>Denuncias<ul>");
                                foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                            {
                                sb.Append("<li>Medidas Provisionales<ul>");
                                foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                            {
                                sb.Append("<li>Reportes de Seguimiento<ul>");
                                foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                                sb.Append("</ul></li>");
                            }
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ol>");
                }
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
                sb.Append("<p>Para visualizar los detalles de las " + ((aprobacionPropuesta) ? "pre-instrucciones" : "propuestas") + ", visitar el SIPROS.</p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = string.Join(", ", usuarioDictionary.Values.ToList()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        /// <summary>
        /// Función que retorna un objeto con el identificador y correo de un usuario determinado.
        /// </summary>
        /// <param name="usuarioId">Listado de identificadores de usuario.</param>
        /// <returns></returns>
        private IDictionary<int, string> ObtenerUsuarioPropuesta(IEnumerable<int> usuarioId)
        {
            try
            {
                IDictionary<int, string> usuarioDictionary = new Dictionary<int, string>(); // Se declara variable de tipo Dictionary.
                foreach (var item in usuarioId) // Se recorre el listado.
                    usuarioDictionary.Add(item, Functions.ObtenerInformacionUsuario(item).Email); // Se añade el identificador del usuario y el correo electrónico de éste.
                return usuarioDictionary;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de las pre-instrucciones asociadas a la propuesta.
        /// </summary>
        /// <param name="encargadoXml">String que contiene el xml de los encargados de la propuesta de agrupación de pre-instrucción.</param>
        /// <returns></returns>
        public Models.Xml.Encargado ObtenerEncargoPropuestaAgrupacion(string encargadoXml)
        {
            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(encargadoXml); // Se lee el xml de los encargados de la propuesta de agrupación de pre-instrucción.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("Encargado")
                        select
                            new Models.Xml.Encargado
                            {
                                TitularId = Functions.GetValorString(Xml.GetValorElemento(x, "TitularId")), // Se obtiene el identificador del instructor titular.
                                Titular = Functions.GetValorString(Xml.GetValorElemento(x, "Titular")), // Se obtiene el nombre del intructor titular.
                                SuplenteId = Functions.GetValorString(Xml.GetValorElemento(x, "SuplenteId")), // Se obtiene el identificador del instructor suplente.
                                Suplente = Functions.GetValorString(Xml.GetValorElemento(x, "Suplente")), // Se obtiene el nombre del instructor suplente.
                                TecnicoId = Functions.GetValorString(Xml.GetValorElemento(x, "TecnicoId")), // Se obtiene el identificador del técnico.
                                Tecnico = Functions.GetValorString(Xml.GetValorElemento(x, "Tecnico")) // Se obtiene el nombre del técnico.
                            }).SingleOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los antecedentes asociados a la propuesta de pre-instrucción.
        /// </summary>
        /// <param name="antecedenteXml">String que contiene el xml de los antecedentes de la propuesta de pre-instrucción.</param>
        /// <returns></returns>
        public static IList<Models.Xml.Antecedente> ObtenerAntecedentePropuesta(string antecedenteXml)
        {
            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(antecedenteXml); // Se lee el xml de los antecedentes de la propuesta de agrupación de pre-instrucción.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("AntecedenteCollection").Elements("Antecedente")
                        select
                            new Models.Xml.Antecedente
                            {
                                AntecedenteId = Functions.GetValorString(Xml.GetValorElemento(x, "AntecedenteId")), // Se obtiene el identificador del antecedente.
                                Tipo = Functions.GetValorString(Xml.GetValorElemento(x, "Tipo")), // Se obtiene el tipo de antecedente.
                                Expediente = Functions.GetValorString(Xml.GetValorElemento(x, "Expediente")), // Se obtiene el expediente de antecedente.
                                Nombre = Functions.GetValorString(Xml.GetValorElemento(x, "Nombre")), // Se obtiene el nombre de antecedente.
                                FechaRegistro = Functions.GetValorString(Xml.GetValorElemento(x, "FechaRegistro")), // Se obtiene la fecha de registro del antecedente.
                                Estado = Functions.GetValorString(Xml.GetValorElemento(x, "Estado")), // Se obtiene el estado de antecedente.
                                PreInstruccionId = Functions.GetValorString(Xml.GetValorElemento(x, "PreInstruccionId")), // Se obtiene el identificador de la pre-instrucción que pertenece.
                                Agrupada = Functions.GetValorString(Xml.GetValorElemento(x, "Agrupada")), // Se obtiene el flag que indica si la pre-instrucción se encuentra agrupada.
                            }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al responder una propuesta de acción de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de la pre-instrucción.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void GenerarNotificacionPropuestaAgrupacionRespuesta(int preInstruccionPropuestaId, bool aprobacionPropuesta)
        {
            const string titulo = "Pre-Instrucción - Respuesta de Propuesta de Agrupación"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionId = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuestaId); // Se obtiene el identificador de pre-instrucción.
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha " + (aprobacionPropuesta ? "aprobado" : "rechazado") + " una propuesta de agrupación de pre-instrucción asociada a la pre-instrucción #" + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href='" + Functions.ObtenerUrlSistema() + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaId }) + "'>clic aquí</a>.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PropuestaAgrupación, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que valida el tipo de agrupación de pre-instrucción y la realiza.
        /// </summary>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        /// <param name="agrupacionEncargado">Listado de encargados de las pre-instrucciones que se agruparán.</param>
        private void AgruparPreInstruccion(IList<Models.Xml.Antecedente> listadoAntecedente, Models.Xml.Encargado agrupacionEncargado)
        {
            try
            {
                var listadoPreInstruccionId = listadoAntecedente.Select(a => a.PreInstruccionId).Distinct().ToList(); // Se obtiene un listado de identificadores de pre-instrucción asociada a la propuesta.
                switch ((from x in listadoAntecedente select new { x.PreInstruccionId, x.Agrupada }).Distinct().Count(r => r.Agrupada.Equals("True"))) // Se verifica si existen pre-instrucciones agrupadas.
                {
                    case 0: // No existe agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionNormal(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado); // Se agrupan las preinstrucciones aprobadas.
                        break;
                    case 1: // Existe una agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionAgrupada(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado, listadoAntecedente); // Se agrupan las preinstrucciones aprobadas.
                        break;
                    default: // Existe más de una agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionesAgrupadas(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado, listadoAntecedente); // Se agrupan las preinstrucciones aprobadas.
                        break;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que valida el tipo de agrupación de pre-instrucción y la realiza.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Identificador de la propuesta de pre-instrucción.</param>
        private void AgruparPreInstruccion(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            try
            {
                var preInstruccionPropuestaAgrupacion = preInstruccionPropuestaAgrupacionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuestaDto.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaAgrupacion.
                var agrupacionEncargado = ObtenerEncargoPropuestaAgrupacion(preInstruccionPropuestaAgrupacion.EncargadoXml); // Se obtienen los encargados de la propuesta de agrupación.
                var listadoAntecedente = ObtenerAntecedentePropuesta(preInstruccionPropuestaAgrupacion.PropuestaXml); // Se obtienen los antecedentes de la propuesta de agrupación.
                var listadoPreInstruccionId = listadoAntecedente.Select(a => a.PreInstruccionId).Distinct().ToList(); // Se obtiene un listado de identificadores de pre-instrucción asociada a la propuesta.
                switch ((from x in listadoAntecedente select new { x.PreInstruccionId, x.Agrupada }).Distinct().Count(r => r.Agrupada.Equals("True"))) // Se verifica si existen pre-instrucciones agrupadas.
                {
                    case 0: // No existe agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionNormal(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado); // Se agrupan las preinstrucciones aprobadas.
                        break;
                    case 1: // Existe una agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionAgrupada(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado, listadoAntecedente); // Se agrupan las preinstrucciones aprobadas.
                        break;
                    default: // Existe más de una agrupación en la lista de pre-instrucciones.
                        AgruparPreInstruccionesAgrupadas(listadoPreInstruccionId.Select(int.Parse).ToList(), agrupacionEncargado, listadoAntecedente); // Se agrupan las preinstrucciones aprobadas.
                        break;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que realiza una agrupación de pre-instrucciones que no se encuentran agrupadas.
        /// </summary>
        /// <param name="preInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <param name="agrupacionEncargado">Listado de encargados de las pre-instrucciones que se agruparán.</param>
        private void AgruparPreInstruccionNormal(IEnumerable<int> preInstruccionId, Models.Xml.Encargado agrupacionEncargado)
        {
            try
            {
                var preInstruccionAgrupacion = new PreInstruccionAgrupacionDto // Se crea una instancia del objeto PreInstruccionAgrupacion.
                {
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                preInstruccionAgrupacion = preInstruccionAgrupacionRepository.Add(preInstruccionAgrupacion); // Se ingresa un registro en la tabla PreInstruccionAgrupacion.
                foreach (var item in preInstruccionId) // Se recorre el listado.
                {
                    var relPreInstruccionAgrupacion = new RelPreInstruccionAgrupacionDto // Se crea una instancia del objeto RelPreInstruccionAgrupacion.
                    {
                        PreInstruccionAgrupacionId = preInstruccionAgrupacion.PreInstruccionAgrupacionId, // Se asocia el identificador de la agrupación de la pre-instrucción.
                        PreInstruccionId = item, // Se asocia el identificador de la pre-instrucción.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    relPreInstruccionAgrupacionRepository.Add(relPreInstruccionAgrupacion); // Se ingresa un nuevo registro en la tabla ProcedimientoEquivalencia.
                    var preInstruccion = preInstruccionRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccion.
                    preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                    preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                    IngresarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                    IngresarPreInstruccionInstructor(item, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionFecha.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionTipoFechaId">Identificador del tipo de fecha de la pre-instrucción.</param>
        /// <param name="fecha">Fecha a registrar.</param>
        private void IngresarPreInstruccionFecha(int preInstruccionId, byte preInstruccionTipoFechaId, DateTime fecha)
        {
            try
            {
                IPreInstruccionFecha preInstruccionFechaRepository = new RPreInstruccionFecha(); // Se crea una instancia al repositorio de la tabla PreInstruccionFecha.
                var preInstruccionFecha = new PreInstruccionFechaDto // Se crea un nuevo objeto PreInstruccionFechaDto.
                {
                    PreInstruccionTipoFechaId = preInstruccionTipoFechaId, // Se asocia el tipo de fecha.
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    Fecha = fecha, // Se asocia la fecha a registrar.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                preInstruccionFechaRepository.Add(preInstruccionFecha); // Se ingresa un registro en la tabla PreInstruccionFecha.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que asocia los nuevos instructores de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        private void IngresarPreInstruccionInstructor(int preInstruccionId, int? instructorId, int? suplenteId, int? tecnicoId)
        {
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                if (preInstruccionInstructor != null) // Existe el registro.
                {
                    preInstruccionInstructor.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    preInstruccionInstructorRepository.Update(preInstruccionInstructor); // Se actualiza un registro de la tabla PreInstruccionInstructor.
                    var preInstruccionInstructorNuevo = new PreInstruccionInstructorDto // Se crea una instancia del objeto PreInstruccionInstructorDto.
                    {
                        PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                        InstructorId = instructorId, // Se asocia el instructor de la pre-instrucción.
                        InstructorSuplenteId = suplenteId, // Se asocia el instructor suplente de la pre-instrucción.
                        TecnicoId = tecnicoId, // Se asocia el técnico de la pre-instrucción.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la creación.
                    };
                    preInstruccionInstructorRepository.Add(preInstruccionInstructorNuevo); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
                else // No existe el registro.
                {
                    preInstruccionInstructor = new PreInstruccionInstructorDto // Se crea una instancia del objeto PreInstruccionInstructorDto.
                    {
                        PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                        InstructorId = instructorId, // Se asocia el instructor de la pre-instrucción.
                        InstructorSuplenteId = suplenteId, // Se asocia el instructor suplente de la pre-instrucción.
                        TecnicoId = tecnicoId, // Se asocia el técnico de la pre-instrucción.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la creación.
                    };
                    preInstruccionInstructorRepository.Add(preInstruccionInstructor); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que realiza una agrupación de pre-instrucciones con una agrupación ya existente.
        /// </summary>
        /// <param name="preInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <param name="agrupacionEncargado">Listado de encargados de las pre-instrucciones que se agruparán.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        private void AgruparPreInstruccionAgrupada(IEnumerable<int> preInstruccionId, Models.Xml.Encargado agrupacionEncargado, IList<Models.Xml.Antecedente> listadoAntecedente)
        {
            try
            {
                var preInstruccionAgrupadaId = Convert.ToInt32(listadoAntecedente.Where(a => a.Agrupada.Equals("True")).Select(a => a.PreInstruccionId).FirstOrDefault());// Se obtiene el identificador de la pre-instrucción que se encuentra agrupada.
                var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionAgrupadaId); // Se obtiene el identificador de la cabecera de la agrupación.
                foreach (var item in preInstruccionId) // Se recorre el listado.
                {
                    if (item != preInstruccionAgrupadaId) // Pre-Instrucción no agrupada.
                    {
                        var relPreInstruccionAgrupacion = new RelPreInstruccionAgrupacionDto // Se crea una instancia del objeto RelPreInstruccionAgrupacionDto.
                        {
                            PreInstruccionAgrupacionId = preInstruccionAgrupacion.PreInstruccionAgrupacionId, // Se asocia el identificador de la agrupación de la pre-instrucción.
                            PreInstruccionId = item, // Se asocia el identificador de la pre-instrucción.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        relPreInstruccionAgrupacionRepository.Add(relPreInstruccionAgrupacion); // Se ingresa un nuevo registro en la tabla ProcedimientoEquivalencia.
                        var preInstruccion = preInstruccionRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        IngresarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                        IngresarPreInstruccionInstructor(item, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                    }
                    else // Caso contrario.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        IngresarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                        IngresarPreInstruccionInstructor(item, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que realiza una agrupación de pre-instrucciones con más de una agrupación existente.
        /// </summary>
        /// <param name="preInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <param name="agrupacionEncargado">Listado de encargados de las pre-instrucciones que se agruparán.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        private void AgruparPreInstruccionesAgrupadas(IEnumerable<int> preInstruccionId, Models.Xml.Encargado agrupacionEncargado, IList<Models.Xml.Antecedente> listadoAntecedente)
        {
            try
            {
                var preInstruccionAgrupadaIdArray = Array.ConvertAll(listadoAntecedente.Where(r => r.Agrupada.Equals("True")).Select(r => r.PreInstruccionId).Distinct().ToArray(), int.Parse); // Se obtienen los identificadores de las pre-instrucciones agrupadas.
                var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionAgrupadaIdArray[0]); // Se obtiene el identificador de la cabecera de la agrupación.
                var listadoRelPreInstruccionAgrupacion = relPreInstruccionAgrupacionRepository.FetchAllByPreInstruccionAgrupacionId(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de registros de la tabla RelPreInstruccionAgrupacion.
                foreach (var item in listadoRelPreInstruccionAgrupacion) // Se recorre el listado.
                {
                    var preInstruccion = preInstruccionRepository.GetById(item.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                    preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                    preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                    IngresarPreInstruccionFecha(item.PreInstruccionId, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                    IngresarPreInstruccionInstructor(item.PreInstruccionId, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
                for (var i = 1; i < preInstruccionAgrupadaIdArray.Length; i++) // Se recorren las agrupaciones que se eliminaran.
                {
                    var preInstruccionAgrupacionActual = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionAgrupadaIdArray[i]); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    CambiarPreInstruccionAgrupacion(preInstruccionAgrupacionActual.PreInstruccionAgrupacionId, preInstruccionAgrupacion.PreInstruccionAgrupacionId, agrupacionEncargado); // Se cambian de agrupación las pre-instrucciones asociadas a la cabecera actual.
                    preInstruccionAgrupacionActual.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    preInstruccionAgrupacionActual.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                    preInstruccionAgrupacionRepository.Update(preInstruccionAgrupacionActual); // Se actualiza un registro de la tabla PreInstruccionAgrupacion.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que cambia de agrupación las pre-instrucciones asociadas a una nueva agrupación.
        /// </summary>
        /// <param name="agrupacionActualId">Identificador de la agrupación actual.</param>
        /// <param name="agrupacionNuevaId">Identificador de la neuva agrupación.</param>
        /// <param name="agrupacionEncargado">Listado de encargados de las pre-instrucciones que se agruparán.</param>
        public void CambiarPreInstruccionAgrupacion(int agrupacionActualId, int agrupacionNuevaId, Models.Xml.Encargado agrupacionEncargado)
        {
            try
            {
                var listadoRelPreInstruccionAgrupacion = relPreInstruccionAgrupacionRepository.FetchAllByPreInstruccionAgrupacionId(agrupacionActualId); // Se obtiene un listado de registros de la tabla RelPreInstruccionAgrupacion.
                if (listadoRelPreInstruccionAgrupacion != null && listadoRelPreInstruccionAgrupacion.Count > 0) // Existen registros.
                {
                    foreach (var item in listadoRelPreInstruccionAgrupacion) // Se recorre el listado.
                    {
                        var relPreInstruccionAgrupacion = new RelPreInstruccionAgrupacionDto // Se crea una instancia del objeto RelPreInstruccionAgrupacionDto.
                        {
                            PreInstruccionAgrupacionId = agrupacionNuevaId, // Se asocia el identificador de la agrupación de la pre-instrucción.
                            PreInstruccionId = item.PreInstruccionId, // Se asocia el identificador de la pre-instrucción.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        relPreInstruccionAgrupacionRepository.Add(relPreInstruccionAgrupacion); // Se ingresa un nuevo registro en la tabla RelPreInstruccionAgrupacion.
                        var preInstruccion = preInstruccionRepository.GetById(item.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        IngresarPreInstruccionFecha(item.PreInstruccionId, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                        IngresarPreInstruccionInstructor(item.PreInstruccionId, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de agrupación de dos o más pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        private void EnviarEmailPropuestaAgrupacionRespuesta(PreInstruccionPropuestaDto preInstruccionPropuestaDto, IList<Models.Xml.Antecedente> listadoAntecedente)
        {
            const string subject = "Respuesta de Propuesta de Agrupación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                var listadoPreInstruccionId = listadoAntecedente.Select(a => a.PreInstruccionId).Distinct().ToList().Select(int.Parse).ToList(); // Se obtiene un listado de identificadores de pre-instrucción asociada a la propuesta.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una propuesta de agrupación de las siguientes pre-instrucciones:</p>");
                sb.Append("<ol>");
                foreach (var item in listadoPreInstruccionId) // Se recorre el listado
                {
                    var preInstruccion = preInstruccionRepository.Resumen(item); // Se obtiene el resumen de una pre-instrucción determinada.
                    sb.Append(String.Format("<li>Pre-Instrucción Id: {0} <ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                    if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                    {
                        sb.Append("<li>Titular(es)<ul>");
                        foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                            sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                    {
                        sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                        foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                            sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                    {
                        sb.Append("<li>Antecedente(s)<ul>");
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                        {
                            sb.Append("<li>Informes de Fiscalización<ul>");
                            foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                                sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                        {
                            sb.Append("<li>Denuncias<ul>");
                            foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                                sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                        {
                            sb.Append("<li>Medidas Provisionales<ul>");
                            foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                                sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                        {
                            sb.Append("<li>Reportes de Seguimiento<ul>");
                            foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                                sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ul></li>");
                }
                sb.Append("</ol>");
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + (Convert.ToBoolean(preInstruccionPropuestaDto.Resolucion) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + Convert.ToDateTime(preInstruccionPropuestaDto.FechaResolucion).ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + preInstruccionPropuestaDto.DetalleResolucion + "</b></p>");
                sb.Append("<p>Para visualizar los detalles de la propuesta y/o dar una respuesta, ir al SIPROS.");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = Functions.ObtenerInformacionUsuario(preInstruccionPropuestaDto.ResponsableUsuarioId).Email; // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de agrupación de pre-instrucción.
        /// </summary>
        /// <param name="usuarioDictionary">Listado que contiene los correo electrónicos de los usuarios.</param>
        /// <param name="listadoPropuesta">Listado que contiene los identificadores de las propuestas.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void EnviarEmailAgrupacionRespuestaMasiva(IDictionary<int, string> usuarioDictionary, IEnumerable<int> listadoPropuesta, bool aprobacionPropuesta)
        {
            const string subject = "Respuesta Masiva de Propuesta de Agrupación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de agrupación de las siguientes pre-instrucciones:</p>");
                foreach (var item in usuarioDictionary) // Se recorre el listado de los usuarios.
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", @"SMA\" + item.Value.Split('@')[0])); // Se añade el nombre de usuario.
                    sb.Append("<ol>");
                    var listadoPropuestaId = preInstruccionPropuestaRepository.ObtenerPreInstruccionPropuestaId(item.Key, listadoPropuesta); // Se obtiene el listado de las propuestas de agrupación de pre-instrucción del usuario.
                    foreach (var propuestaId in listadoPropuestaId) // Se recorre el listado.
                    {
                        var preInstruccion = preInstruccionRepository.Resumen(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(propuestaId)); // Se obtiene el resumen de una pre-instrucción.
                        sb.Append(String.Format("<li>Pre-Instrucción Id: {0} <ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                        if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                        {
                            sb.Append("<li>Titular(es)<ul>");
                            foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                                sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                        {
                            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                            foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                        {
                            sb.Append("<li>Antecedente(s)<ul>");
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                            {
                                sb.Append("<li>Informes de Fiscalización<ul>");
                                foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                            {
                                sb.Append("<li>Denuncias<ul>");
                                foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                            {
                                sb.Append("<li>Medidas Provisionales<ul>");
                                foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                            {
                                sb.Append("<li>Reportes de Seguimiento<ul>");
                                foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                                sb.Append("</ul></li>");
                            }
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ol>");
                }
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
                sb.Append("<p>Para visualizar los detalles de la propuesta y/o dar una respuesta, ir al SIPROS.");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = string.Join(", ", usuarioDictionary.Values.ToList()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de añadir nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        private void IngresarPreInstruccionAntecedente(int preInstruccionId, IList<Models.Xml.Antecedente> listadoAntecedente)
        {
            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                foreach (var antecedente in listadoAntecedente) // Se recorre el listado.
                {
                    var preInstruccionAntecedenteTipoId = ObtenerAntecedenteTipologiaId(antecedente.Tipo); // Se obtiene el identificador del tipo de antecente.
                    if (!preInstruccionAntecedenteRepository.Exists(preInstruccionId, preInstruccionAntecedenteTipoId, Convert.ToInt32(antecedente.AntecedenteId))) // No existe el registro.
                    {
                        var preInstruccionAntecedente = new PreInstruccionAntecedenteDto // Se crea una instancia del objeto PreInstruccionAntecedenteDto.
                        {
                            PreInstruccionAntecedenteTipoId = preInstruccionAntecedenteTipoId, // Se asocia el identificador del tipo de antecente.
                            PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                            AntecedenteId = Convert.ToInt32(antecedente.AntecedenteId), // Se asocia el identificador del antecedente.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        preInstruccionAntecedenteRepository.Add(preInstruccionAntecedente); // Se ingresa un nuevo registro en la tabla PreInstruccionAntecedente.
                        if (preInstruccionAntecedenteTipoId == (byte) EnumPreInstruccionAntecedenteTipo.MedidaProvisional) // Es una medida provisional.
                        {
                            IAntecedenteMedidaProvisional antecedenteMedidaProvisionalRepository = new RAntecedenteMedidaProvisional(); // Se crea una instancia al repositorio de la tabla AntecedenteMedidaProvisional.
                            antecedenteMedidaProvisionalRepository.Delete(Convert.ToInt32(antecedente.AntecedenteId), SmaSeguridad.UserId); // Se desactiva la medida provisional como antecedente, para que no pueda ser utilizado en otra pre-instrucción y/o proceso sancionatorio.
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de eliminar antecedentes de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes de las pre-instrucciones que se agruparán.</param>
        private void EliminarPreInstruccionAntecedente(int preInstruccionId, IList<Models.Xml.Antecedente> listadoAntecedente)
        {
            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                foreach (var antecedente in listadoAntecedente) // Se recorre el listado.
                {
                    var preInstruccionAntecedenteTipoId = ObtenerAntecedenteTipologiaId(antecedente.Tipo); // Se obtiene el identificador del tipo de antecente.
                    if (preInstruccionAntecedenteRepository.Exists(preInstruccionId, preInstruccionAntecedenteTipoId, Convert.ToInt32(antecedente.AntecedenteId))) // No existe el registro.
                    {
                        var preInstruccionAntecedente = preInstruccionAntecedenteRepository.Get(preInstruccionId, preInstruccionAntecedenteTipoId, Convert.ToInt32(antecedente.AntecedenteId)); // Se obtiene un registro de la tabla PreInstruccionAntecedente.
                        preInstruccionAntecedente.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionAntecedente.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                        preInstruccionAntecedente.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        preInstruccionAntecedenteRepository.Update(preInstruccionAntecedente); // Se actualiza un registro de la tabla PreInstruccionAntecedente.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el identificador de la tipología del antecedente de una pre-instrucción.
        /// </summary>
        /// <param name="siglaTipo">Sigla de la tiplogía del antecedente.</param>
        /// <returns></returns>
        public Byte ObtenerAntecedenteTipologiaId(string siglaTipo)
        {
            try
            {
                switch (siglaTipo)
                {
                    case "DEN":
                        return (byte)EnumPreInstruccionAntecedenteTipo.Denuncia;
                    case "MP":
                        return (byte)EnumPreInstruccionAntecedenteTipo.MedidaProvisional;
                    case "DFZ":
                        return (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización;
                    case "RSA":
                        return (byte)EnumPreInstruccionAntecedenteTipo.ReporteSeguimiento;
                    default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al responder una propuesta de acción de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta de la pre-instrucción.</param>
        /// <param name="accionPropuesta">Flag que indica si se asocian o eliminan los antecedentes.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void GenerarNotificacionPropuestaAntecedenteRespuesta(int preInstruccionPropuestaId, bool accionPropuesta, bool aprobacionPropuesta)
        {
            const string titulo = "Pre-Instrucción - Respuesta de Propuesta de Agrupación"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionId = relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuestaId); // Se obtiene el identificador de pre-instrucción.
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha " + (aprobacionPropuesta ? "aprobado" : "rechazado") + " una propuesta para " + (accionPropuesta ? "añadir nuevos" : "eliminar") + " antecedentes a la pre-instrucción #" + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href='" + Functions.ObtenerUrlSistema() + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaId }) + "'>clic aquí</a>.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PropuestaAgrupación, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de pre-instrucción.
        /// </summary>
        /// <param name="preInstruccionPropuesta">Objeto PreInstruccionPropuestaDto.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes que se añadiran a la pre-instrucción.</param>
        /// <param name="asociarAntecedente">Flag que indica si se asocian o eliminan los antecedentes de la propuesta.</param>
        private void EnviarEmailPropuestaAntecedenteRespuesta(PreInstruccionPropuestaDto preInstruccionPropuesta, IList<Models.Xml.Antecedente> listadoAntecedente, bool asociarAntecedente)
        {
            const string subject = "Respuesta a Propuesta de Nuevos Antecedentes de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                var preInstruccion = preInstruccionRepository.Resumen(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuesta.PreInstruccionPropuestaId)); // Se obtiene el resumen de una pre-instrucción.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una propuesta de nuevos antecedentes de la siguiente pre-instrucción:</p>");
                sb.Append(String.Format("<b>Pre-Instrucción Id: {0}</b><ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                {
                    sb.Append("<li>Titular(es)<ul>");
                    foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                        sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                {
                    sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                    foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                        sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                    sb.Append("</ul></li>");
                }
                if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                {
                    sb.Append("<li>Antecedente(s)<ul>");
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                    {
                        sb.Append("<li>Informes de Fiscalización<ul>");
                        foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                            sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                    {
                        sb.Append("<li>Denuncias<ul>");
                        foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                            sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                    {
                        sb.Append("<li>Medidas Provisionales<ul>");
                        foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                            sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                    {
                        sb.Append("<li>Reportes de Seguimiento<ul>");
                        foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                            sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul>");
                sb.Append("<p>Los antecedentes propuestos a " + ((asociarAntecedente) ? "agregar" : "eliminar") + " son los siguientes:</p>");
                sb.Append("<ul>");
                if (listadoAntecedente.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in listadoAntecedente.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (listadoAntecedente.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in listadoAntecedente.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (listadoAntecedente.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in listadoAntecedente.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (listadoAntecedente.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in listadoAntecedente.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul>");
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { Convert.ToInt32(preInstruccionPropuesta.ResolucionUsuarioId) })).FirstOrDefault().NombreUsuario + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((Convert.ToBoolean(preInstruccionPropuesta.Resolucion)) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + Convert.ToDateTime(preInstruccionPropuesta.FechaResolucion).ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + preInstruccionPropuesta.DetalleResolucion + "</b></p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccion.Encargado.TitularId, preInstruccion.Encargado.SuplenteId, preInstruccion.Encargado.TecnicoId)).ToList(); // Se obtienen un listado de los encargados de la pre-instrucción.
                var to = string.Join(", ", listadoUsuario.Select(u => u.Email).Distinct()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de las propuestas de pre-instrucción.
        /// </summary>
        /// <param name="usuarioDictionary">Listado que contiene los correo electrónicos de los usuarios.</param>
        /// <param name="listadoPropuesta">Listado que contiene los identificadores de las propuestas.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void EnviarEmailPropuestaAntecedenteRespuestaMasiva(IDictionary<int, string> usuarioDictionary, IEnumerable<int> listadoPropuesta, bool aprobacionPropuesta)
        {
            const string subject = "Respuesta Masiva a Propuesta de Antecedentes de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de antecedentes de las siguientes pre-instruccines:</p>");
                foreach (var item in usuarioDictionary) // Se recorre el listado de los usuarios.
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", @"SMA\" + item.Value.Split('@')[0])); // Se añade el nombre de usuario.
                    var listadoPreInstruccionUsuario = preInstruccionRepository.Resumen(preInstruccionPropuestaRepository.ObtenerPreInstruccionId(item.Key, listadoPropuesta)); // Se obtiene el listado de las pre-instrucciones asociadas al usuario.
                    sb.Append("<ol>");
                    foreach (var preInstruccion in listadoPreInstruccionUsuario) // Se recorre el listado.
                    {
                        sb.Append(String.Format("<li>Pre-Instrucción Id: {0} <ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                        if (preInstruccion.Personas.Any()) // Existen personas asociadas.
                        {
                            sb.Append("<li>Titular(es)<ul>");
                            foreach (var persona in preInstruccion.Personas) // Se recorre el listado de titulares.
                                sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
                        {
                            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                            foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any()) // Existen antecedentes asociados.
                        {
                            sb.Append("<li>Antecedente(s)<ul>");
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                            {
                                sb.Append("<li>Informes de Fiscalización<ul>");
                                foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                            {
                                sb.Append("<li>Denuncias<ul>");
                                foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                            {
                                sb.Append("<li>Medidas Provisionales<ul>");
                                foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("RSA"))) // Existen reportes de seguimiento asociados.
                            {
                                sb.Append("<li>Reportes de Seguimiento<ul>");
                                foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("RSA"))) // Se recorre el listado de reportes de seguimiento.
                                    sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                                sb.Append("</ul></li>");
                            }
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ol>");
                }
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
                sb.Append("<p>Para visualizar los detalles de las " + ((aprobacionPropuesta) ? "pre-instrucciones" : "propuestas") + ", visitar el SIPROS.</p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = string.Join(", ", usuarioDictionary.Values.ToList()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para responder una propuesta determinada.
        /// </summary>
        /// <param name="hdnPropuesta">Identificador de la propuesta de la denuncia.</param>
        /// <param name="txtDetalle">Detalle de la propuesta.</param>
        /// <returns></returns>
        private DataTransferObject.General.Proceso ValidarFormularioRespuestaDenuncia(int hdnPropuesta, string txtDetalle)
        {
            try
            {
                var proceso = new DataTransferObject.General.Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                var denunciaPropuesta = sidenRepository.GetPropuestaById(hdnPropuesta); // Se obtiene un registro de la tabla DenunciaPropuesta.
                if (denunciaPropuesta == null) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la propuesta en el sistema.";
                    return proceso;
                }
                if (denunciaPropuesta.Resolucion != null) // La propuesta ya tiene una respuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "La propuesta ya ha sido respondida. Favor de ver el detalle en el sistema.";
                    return proceso;
                }
                if (denunciaPropuesta.ResponsableId == SmaSeguridad.UserId) // La propuesta la está aprobando el mismo usuario que la realizó.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "La propuesta no puede ser aprobada o rechazada por el mismo usuario que la generó.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(txtDetalle)) // Se valida el detalle de la propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la resolución.";
                    return proceso;
                }
                if (txtDetalle.Trim().Length > 2500) // Se valida el largo de la cadena de texto 'Detalle'.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El detalle de la resolución ha superado los caracteres máximos permitidos (2500 caracteres).";
                    return proceso;
                }
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico a la jefatura, informando la respuesta de la propuesta de la(s) denuncia(s) a pre-instrucción.
        /// </summary>
        /// <param name="denunciaPropuesta">Objeto DenunciaPropuesta.</param>
        private void EnviarEmailDenunciaPropuestaRespuesta(DenunciaPropuesta denunciaPropuesta)
        {
            const string subject = "Respuesta a Propuesta de Denuncia derivada a Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una propuesta de derivación de las siguientes denuncias a pre-instrucción:</p>");
                sb.Append("<ol>");
                foreach (var denuncia in denunciaPropuesta.Denuncia) // Se recorre el listado.
                    sb.Append("<li>" + denuncia.Expediente + " | " + denuncia.Nombre  + "</li>");
                sb.Append("</ol>");
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { Convert.ToInt32(denunciaPropuesta.ResponsableResolucionId) })).FirstOrDefault().NombreUsuario + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + (Convert.ToBoolean(denunciaPropuesta.Resolucion) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + Convert.ToDateTime(denunciaPropuesta.FechaResolucion).ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + denunciaPropuesta.DetalleResolucion + "</b></p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = SmaSeguridad.ObtenerUsuario(new List<int>(new int[] { Convert.ToInt32(denunciaPropuesta.ResponsableId) })).FirstOrDefault().Email; // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de las propuestas de derivación de denuncias a pre-instrucción.
        /// </summary>
        /// <param name="usuarioDictionary">Listado que contiene los correo electrónicos de los usuarios.</param>
        /// <param name="listadoPropuesta">Listado de propuestas de denuncias.</param>
        /// <param name="aprobacionPropuesta">Flag que indica la respuesta.</param>
        private void EnviarEmailDenunciaPropuestaRespuestaMasiva(IDictionary<int, string> usuarioDictionary, IEnumerable<DenunciaPropuesta> listadoPropuesta, bool aprobacionPropuesta)
        {
            const string subject = "Respuesta Masiva a Propuesta de Denuncias Derivadas a Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            var contador = 1;
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de derivación de las siguientes denuncias a pre-instrucción:</p>");
                foreach (var item in usuarioDictionary) // Se recorre el listado de los usuarios.
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", @"SMA\" + item.Value.Split('@')[0])); // Se añade el nombre de usuario.
                    var listadoPropuestaUsuario = listadoPropuesta.Where(l => l.ResponsableId == item.Key); // Se obtiene el listado de las propuestas asociadas al usuario.
                    sb.Append("<ol>");
                    foreach (var propuesta in listadoPropuestaUsuario) // Se recorre el listado.
                    {
                        sb.Append(String.Format("<li>Propuesta N°{0}: <ul>", contador));
                        foreach (var denuncia in propuesta.Denuncia) // Se recorre el listado.
                            sb.Append("<li>" + denuncia.Expediente + " | " + denuncia.Nombre + "</li>"); // Se describe la denuncia.
                        sb.Append("</ul></li>");
                        contador++;
                    }
                    sb.Append("</ol>");
                }
                sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
                sb.Append("<p>Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada" : "Rechazada") + "</b><br />");
                sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
                sb.Append("Detalle Respuesta: <b>" + ((aprobacionPropuesta) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = string.Join(", ", usuarioDictionary.Values.ToList()); // Se obtienen los destinatarios del correo electrónico.
                var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el encabezado del memorandum de la propuesta masiva de devolución.
        /// </summary>
        /// <param name="encabezadoXml">String que contiene el xml del encabezado de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public Models.Xml.EncabezadoMemorandum ObtenerEncabezadoPropuestaDevolucion(string encabezadoXml)
        {
            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(encabezadoXml); // Se lee el xml del encabezado de la propuesta masiva de devolución.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("EncabezadoMemorandum")
                        select
                            new Models.Xml.EncabezadoMemorandum
                            {
                                Materia = Functions.GetValorString(Xml.GetValorElemento(x, "Materia")), // Se obtiene la materia del memorándum.
                                Destinatario = Functions.GetValorString(Xml.GetValorElemento(x, "Destinatario")), // Se obtiene el nombre del destinatario.
                                CargoDestinatario = Functions.GetValorString(Xml.GetValorElemento(x, "CargoDestinatario")), // Se obtiene el cargo del destinatario.
                                Remitente = Functions.GetValorString(Xml.GetValorElemento(x, "Remitente")), // Se obtiene el nombre del remitente.
                                CargoRemitente = Functions.GetValorString(Xml.GetValorElemento(x, "CargoRemitente")) // Se obtiene el cargo del remitente.
                            }).SingleOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de los parrafos asociados a la propuesta masiva de devolución.
        /// </summary>
        /// <param name="antecedenteXml">String que contiene el xml de los parrafos de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public static IList<Models.Xml.ParrafoMemorandum> ObtenerParrafoPropuestaDevolucion(string antecedenteXml)
        {
            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(antecedenteXml); // Se lee el xml de los parrafos de la propuesta masiva de devolución.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("ParrafoMemorandumCollection").Elements("ParrafoMemorandum")
                        select
                            new Models.Xml.ParrafoMemorandum
                            {
                                Tipo = Functions.GetValorString(Xml.GetValorElemento(x, "Tipo")), // Se obtiene el tipo de de parrafo.
                                Texto = Functions.GetValorString(Xml.GetValorElemento(x, "Texto")), // Se obtiene el texto del parrafo.
                                Numero = Functions.GetValorString(Xml.GetValorElemento(x, "Numero")), // Se obtiene el número del parrafo.
                            }).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}