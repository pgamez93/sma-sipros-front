using System;
using System.IO;
using System.Xml;
using System.Text;
using System.Linq;
using System.Web.Mvc;
using iTextSharp.text;
using System.Xml.Linq;
using Sipros.Services;
using AutenticacionSma;
using Sipros.Models.Xml;
using Sipros.Models.Enum;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Enum;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using Sipros.Models.Repository;
using LibreriaBaseSma.Servicios;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using AutenticacionSma.Models.ViewModel;
using Organigrama = LibreriaBaseSma.Servicios.Organigrama;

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
        private IPropuesta propuestaRepository = new RPropuesta();
        private IAntecedente antecedenteRepository = new RAntecedente();
        private INotificacion notificacionRepository = new RNotificacion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private IPreInstruccion preInstruccionRepository = new RPreInstruccion();
        private IPropuestaDetalle propuestaDetalleRepository = new RPropuestaDetalle();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        private IPropuestaAntecedente propuestaAntecedenteRepository = new RPropuestaAntecedente();
        private IPreInstruccionAccion preInstruccionAccionRepository = new RPreInstruccionAccion();
        private IPlanificacionProducto planificacionProductoRepository = new RPlanificaiconProducto();
        private IPreInstruccionPropuesta preInstruccionPropuestaRepository = new RPreInstruccionPropuesta();
        private IPreInstruccionDocumento preInstruccionDocumentoRepository = new RPreInstruccionDocumento();
        private IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion();
        private IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion();
        private IPreInstruccionInstructor preInstruccionInstructorRepository = new RPreInstruccionInstructor();
        private IRelPropuestaPreInstruccion relPropuestaPreInstruccionRepository = new RRelPropuestaPreInstruccion();
        private IRelPreInstruccionAgrupacion relPreInstruccionAgrupacionRepository = new RRelPreInstruccionAgrupacion();
        private IPreInstruccionPropuestaAgrupacion preInstruccionPropuestaAgrupacionRepository = new RPreInstruccionPropuestaAgrupacion();
        private IPreInstruccionPropuestaDevolucion preInstruccionPropuestaDevolucionRepository = new RPreInstruccionPropuestaDevolucion();
        private IPreInstruccionPropuestaAntecedente preInstruccionPropuestaAntecedenteRepository = new RPreInstruccionPropuestaAntecedente();
        #endregion
        private readonly ICommonService _commonService;
        private readonly IPreInstruccionService _preInstruccionService;

        public PropuestaController(IPreInstruccionService preInstruccionService, ICommonService commonService)
        {
            _commonService = commonService;
            _preInstruccionService = preInstruccionService;
        }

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
                ViewBag.AgrupacionRespondida = preInstruccionPropuestaRepository.ObtenerPropuestasRespondidas((byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción, ddlAño); // Se obtiene un listado de propuestas de agrupación de pre-instrucción respondidas por año.
                ViewBag.DevolucionRespondida = preInstruccionPropuestaRepository.ObtenerPropuestasRespondidas((byte)EnumPreInstruccionTipoPropuesta.Publicacion, ddlAño); // Se obtiene un listado de propuestas de devolución de pre-instrucción respondidas por año.
                ViewBag.PropuestasCreacionPreInstruccion = propuestaRepository.ObtenerPropuestasByPropuestaTipoId((int)EnumPropuestaTipo.CreacionPreIntruccion, true);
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
                ViewBag.AgrupacionPendiente = preInstruccionPropuestaRepository.ObtenerPropuestasPendientes((byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción); // Se obtiene un listado de propuestas de agrupación de pre-instrucción pendientes.
                ViewBag.PropuestasPendientes = propuestaRepository.ObtenerPropuestasPendientes();
                ViewBag.PropuestasCreacionPreInstruccion = propuestaRepository.ObtenerPropuestasByPropuestaTipoId((int)EnumPropuestaTipo.CreacionPreIntruccion, false);
                var planificacionesPendientes = propuestaRepository.ObtenerPropuestasByPropuestaTipoId((int)EnumPropuestaTipo.PropuestaPlanificacion, false);
                ViewBag.PlanificacionesPendientes = planificacionesPendientes;
                var antecedentesIds = planificacionesPendientes
                                     .SelectMany(p => p.PropuestaAntecedente)
                                     .Where(pa => pa.AntecedenteTipoId == (byte)EnumAntecedenteTipo.ProcesoSancion)
                                     .Select(pa => pa.AntecedenteId)
                                     .Distinct();

                ViewBag.Antecedentes = antecedentesIds
                                .Select(id => procesoSancionRepository.GetById(id))
                                .ToList();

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
                    case (byte)EnumPreInstruccionTipoPropuesta.Derivacion:
                        var preInstruccionPropuestaPublicacion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                        if (preInstruccionPropuestaPublicacion != null) // Existe registro.
                        {
                            ViewBag.Encabezado = ObtenerEncabezadoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaPublicacion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                            ViewBag.Parrafo = ObtenerParrafoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaPublicacion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
                        }
                        break;
                    case (byte)EnumPreInstruccionTipoPropuesta.DevoluciónDefinitiva:
                        var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                        if (preInstruccionPropuestaDevolucion != null) // Existe registro.
                        {
                            ViewBag.Encabezado = ObtenerEncabezadoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                            ViewBag.Parrafo = ObtenerParrafoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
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
        /// Función que retorna la información de una propuesta de creación de pre-instrucción.
        /// </summary>
        /// <param name="id">Identificador de la propuesta.</param>
        /// <returns></returns>
        public ActionResult DetallePropuestaCreacion(int id)
        {
            try
            {
                var propuestaCreacion = propuestaRepository.GetById(id);
                if (propuestaCreacion == null)
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                propuestaCreacion.PropuestaTipo = propuestaRepository.ObtenerPropuestasTipoById(propuestaCreacion.PropuestaTipoId);
                var propuestaDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(id);
                PropuestaDetalle detallePropuestaXml = SmaHelper.DeserializeXmlStringToObject<PropuestaDetalle>(propuestaDetalle.DetalleXml, "PropuestaDetalle");
                ViewBag.PropuestaDetalle = detallePropuestaXml;
                var unidadesFiscalizables = new List<LibreriaBaseSma.UnidadFiscalizableService.UnidadFiscalizable>();
                foreach (var item in detallePropuestaXml.UnidadesFiscalizables)
                {
                    LibreriaBaseSma.UnidadFiscalizableService.UnidadFiscalizable uf = UnidadFiscalizable.GetUnidadFiscalizableById(item.Id);
                    if (uf != null)
                        unidadesFiscalizables.Add(uf);
                }
                ViewBag.UnidadesFiscalizables = unidadesFiscalizables;
                if (propuestaDetalle == null)
                {
                    TempData["Error"] = "No existen registros del detalle de propuesta en el sistema.";
                    return View("Error");
                }
                ViewBag.OtrosAntecedentes = _commonService.ObtenerOtrosAntecedentes(unidadesFiscalizables.Select(u => u.UnidadFiscalizableId).ToList(), detallePropuestaXml.Antecedentes.ToList());
                return View(propuestaCreacion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// ActionResult que obtiene una Propuesta y su detalle xml desde PropuestaDetalle.
        /// </summary>
        /// <param name="id">Identificador de la propuesta.</param>
        /// <returns></returns
        public ActionResult DetallePropuesta(int id = 0)
        {
            try
            {
                var tituloVista = "Detalle Propuesta ";
                var propuesta = propuestaRepository.GetById(id);
                if (propuesta == null)
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                propuesta.PropuestaTipo = propuestaRepository.ObtenerPropuestasTipoById(propuesta.PropuestaTipoId);
                var propuestaDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(id);
                if (propuestaDetalle == null)
                {
                    TempData["Error"] = "No existen registros del detalle de propuesta en el sistema.";
                    return View("Error");
                }

                if (propuesta.PropuestaTipo.PropuestaTipoId == (byte)EnumPropuestaTipo.PropuestaPlanificacion)
                {
                    var propuestaAntecedente = propuestaAntecedenteRepository.GetByPropuestaId(id);
                    if (propuestaAntecedente.AntecedenteTipoId == (byte)EnumAntecedenteTipo.ProcesoSancion)
                    {
                        ViewBag.ExpedienteAntecedente = procesoSancionRepository.GetById(propuestaAntecedente.AntecedenteId).Expediente;
                    }
                    ViewBag.ListProductoTipo = planificacionProductoRepository.FetchAllPlanificacionProductoTipo();
                    Planificacion detallePropuestaXml = SmaHelper.DeserializeXmlStringToObject<Planificacion>(propuestaDetalle.DetalleXml, "Planificacion");
                    ViewBag.PropuestaDetalle = detallePropuestaXml;
                    tituloVista += "Planificación";
                }
                ViewBag.Title = tituloVista;
                return View(propuesta);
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
        public ActionResult PreInstruccionRespuesta(int id = 0)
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
                    case (byte)EnumPreInstruccionTipoPropuesta.Derivacion:
                        var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuesta.PropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                        if (preInstruccionPropuestaDevolucion != null) // Existe registro.
                        {
                            ViewBag.Encabezado = ObtenerEncabezadoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                            ViewBag.Parrafo = ObtenerParrafoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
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
        public async Task<ActionResult> PreInstruccionRespuesta(int hdnPropuesta, bool rdoResolucion, string txtDetalle)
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
                ActualizarPreInstruccionPropuesta(preInstruccionPropuesta, txtDetalle, rdoResolucion); // Se actualiza la propuesta con su respectiva resolución.
                if (rdoResolucion) // Se ha aprobado la propuesta de agrupación de pre-instrucción.
                    await EjecutarAccionPropuestaPreInstruccion(preInstruccionPropuesta); // Se ejecuta la acción de propuesta de pre-instrucción.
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
        /// Función que obtiene las propuestas pendientes del usuario actual.
        /// </summary>
        /// <returns></returns>
        public ActionResult MisPropuestasPendientes()
        {
            try
            {
                List<Tuple<DataTransferObject.Model.Propuesta, List<DataTransferObject.Model.Base>>> lstModel = new List<Tuple<DataTransferObject.Model.Propuesta, List<DataTransferObject.Model.Base>>>();
                var propuestas = propuestaRepository.ObtenerPropuestasByPropuestaTipoId((int)EnumPropuestaTipo.CreacionPreIntruccion, false, SmaSeguridad.UserId);
                foreach (var item in propuestas)
                {
                    var propuestaDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(item.PropuestaId);
                    if(propuestaDetalle != null)
                    {
                        PropuestaDetalle detallePropuestaXml = SmaHelper.DeserializeXmlStringToObject<PropuestaDetalle>(propuestaDetalle.DetalleXml, "PropuestaDetalle");
                        var unidadesFiscalizables = new List<DataTransferObject.Model.Base>();
                        foreach (var uf in detallePropuestaXml.UnidadesFiscalizables)
                            unidadesFiscalizables.Add(uf);
                        lstModel.Add(new Tuple<DataTransferObject.Model.Propuesta, List<DataTransferObject.Model.Base>>(item, unidadesFiscalizables));
                    }
                }
                return View(lstModel);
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
        public async Task<JsonResult> RespuestaMasivaPreInstruccion(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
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
                            ActualizarPreInstruccionPropuesta(preInstruccionPropuesta, "Aprobado masivamente.", true); // Se actualiza la propuesta con su respectiva resolución.
                            await EjecutarAccionPropuestaPreInstruccion(preInstruccionPropuesta); // Se ejecuta la acción de propuesta de pre-instrucción.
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
                            ActualizarPreInstruccionPropuesta(preInstruccionPropuesta, "Rechazado masivamente.", false); // Se actualiza la propuesta con su respectiva resolución.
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
        /// Función JsonResult que aprobará/rechazará propuestas de creación de pre-instrucción.
        /// </summary>
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PropuestaCreacionRespuestaMasivaAsync(IList<int> propuestaAprobada, IList<int> propuestaRechazada)
        {
            Dictionary<int, Dictionary<int, int>> usuariosPropuestas = new Dictionary<int, Dictionary<int, int>>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Count > 0)
                {
                    foreach (int propuestaId in propuestaAprobada)
                    {
                        var propuesta = propuestaRepository.GetById(propuestaId);
                        if (propuesta != null)
                        {
                            var respCrearPreinstruccion = await EjecutarAccionPropuestaAsync(propuesta);
                            if (respCrearPreinstruccion.Respuesta)
                            {
                                int preInstruccionId = Convert.ToInt32(respCrearPreinstruccion.Mensaje);
                                if (usuariosPropuestas.ContainsKey(propuesta.ResponsableUsuarioId))
                                    usuariosPropuestas.FirstOrDefault(i => i.Key == propuesta.ResponsableUsuarioId).Value.Add(propuesta.PropuestaId, preInstruccionId);
                                else
                                    usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, preInstruccionId } });
                                var propuestaUpdated = ActualizarResolucionPropuesta(propuesta.PropuestaId, true, "Aprobado masivamente.");
                            }
                            else
                                throw new Exception(respCrearPreinstruccion.Mensaje);
                        }
                        else
                            throw new Exception("La Propuesta #" + propuestaId + " no existe en el sistema.");
                    }
                    EnviarEmailPropuestaCreacionRespuesta(usuariosPropuestas, true, true);
                    usuariosPropuestas.Clear();
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0)
                {
                    foreach (int propuestaId in propuestaRechazada)
                    {
                        var propuesta = propuestaRepository.GetById(propuestaId);
                        if (propuesta != null)
                        {
                            if (usuariosPropuestas.ContainsKey(propuesta.ResponsableUsuarioId))
                                usuariosPropuestas.FirstOrDefault(i => i.Key == propuesta.ResponsableUsuarioId).Value.Add(propuesta.PropuestaId, 0);
                            else
                                usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, 0 } });
                            var propuestaUpdated = ActualizarResolucionPropuesta(propuestaId, false, "Rechazado masivamente.");
                        }
                        else
                            throw new Exception("La Propuesta #" + propuestaId + " no existe en el sistema.");
                    }
                    EnviarEmailPropuestaCreacionRespuesta(usuariosPropuestas, false, true);
                    usuariosPropuestas.Clear();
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
        /// Función JsonResult que aprobará/rechazará propuestas de creación de planificacion de productos del proceso sancionatorio
        /// <param name="propuestaAprobada">Lista que contiene las propuestas que se aprobaran.</param>
        /// <param name="propuestaRechazada">Lista que contiene las propuestas que se rechazaran.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PropuestaPlanificacionRespuestaAsync(IList<int> propuestaAprobada, IList<int> propuestaRechazada, bool esRespuestaMasiva, string observacion)
        {
            Dictionary<int, Dictionary<int, int>> usuariosPropuestas = new Dictionary<int, Dictionary<int, int>>();
            try
            {
                if (propuestaAprobada != null && propuestaAprobada.Any())
                {
                    foreach (int propuestaId in propuestaAprobada)
                    {
                        var propuesta = propuestaRepository.GetById(propuestaId);
                        if (propuesta != null)
                        {
                            var procesoSancionId = propuestaRepository.GetProcesoSancionByPropuestaPlanificacion(propuesta.PropuestaId, (byte)EnumAntecedenteTipo.ProcesoSancion);
                            var response = await EjecutarAccionPropuestaAsync(propuesta);
                            if (response.Respuesta)
                            {
                                if (usuariosPropuestas.ContainsKey(propuesta.ResponsableUsuarioId))
                                    usuariosPropuestas.FirstOrDefault(i => i.Key == propuesta.ResponsableUsuarioId).Value.Add(propuesta.PropuestaId, procesoSancionId);
                                else
                                    usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, procesoSancionId } });
                                ActualizarResolucionPropuesta(propuesta.PropuestaId, true, esRespuestaMasiva? "Aprobado Masivamente" : observacion);
                            }
                            else
                                throw new Exception(response.Mensaje);
                        }
                        else
                            throw new Exception("La Propuesta de Planificación #"+ propuestaId + " no existe en el sistema.");
                    }
                    EnviarEmailPropuestaPlanificacionRespuesta(usuariosPropuestas, true, esRespuestaMasiva); // enviar email al usuario que creo la propuesta
                    usuariosPropuestas.Clear();
                }
                if (propuestaRechazada != null && propuestaRechazada.Count > 0)
                {
                    foreach (int propuestaId in propuestaRechazada)
                    {
                        var propuesta = propuestaRepository.GetById(propuestaId);
                        if (propuesta != null)
                        {
                            var procesoSancionId = propuestaRepository.GetProcesoSancionByPropuestaPlanificacion(propuesta.PropuestaId, (byte)EnumAntecedenteTipo.ProcesoSancion);
                            if (usuariosPropuestas.ContainsKey(propuesta.ResponsableUsuarioId))
                                usuariosPropuestas.FirstOrDefault(i => i.Key == propuesta.ResponsableUsuarioId).Value.Add(propuesta.PropuestaId, procesoSancionId);
                            else
                                usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, procesoSancionId } });
                            ActualizarResolucionPropuesta(propuestaId, false, esRespuestaMasiva? "Rechazado Masivamente" : observacion);
                        }
                        else
                            throw new Exception("La Propuesta de planificación #"+ propuestaId + " no existe en el sistema.");
                    }
                    EnviarEmailPropuestaPlanificacionRespuesta(usuariosPropuestas, true, esRespuestaMasiva);
                    usuariosPropuestas.Clear();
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
        /// Función JsonResult que aprobará/rechazará una propuesta de creación de pre-instrucción.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta</param>
        /// <param name="resolucion">Estado de la resolución de la propuesta</param>
        /// <param name="detalle">Detalle de la resolución de la propuesta</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PropuestaCreacionRespuestaAsync(int propuestaId, bool resolucion, string detalle)
        {
            try
            {
                var response = true;
                var propuesta = propuestaRepository.GetById(propuestaId);
                if (propuesta != null)
                {
                    Dictionary<int, Dictionary<int, int>> usuariosPropuestas = new Dictionary<int, Dictionary<int, int>>();
                    if (resolucion)
                    {
                        var respCrearPreinstruccion = await EjecutarAccionPropuestaAsync(propuesta);
                        if (respCrearPreinstruccion.Respuesta)
                        {
                            int preInstruccionId = Convert.ToInt32(respCrearPreinstruccion.Mensaje);
                            usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, preInstruccionId } });
                            var propuestaUpdated = ActualizarResolucionPropuesta(propuesta.PropuestaId, resolucion, detalle);
                            if (propuestaUpdated == null) response = false;
                        }
                        else
                            response = false;
                    }
                    else
                    {
                        usuariosPropuestas.Add(propuesta.ResponsableUsuarioId, new Dictionary<int, int> { { propuesta.PropuestaId, 0 } });
                        var propuestaUpdated = ActualizarResolucionPropuesta(propuesta.PropuestaId, resolucion, detalle);
                        if (propuestaUpdated == null) response = false;
                    }
                    if (response)
                        EnviarEmailPropuestaCreacionRespuesta(usuariosPropuestas, resolucion, false);
                }
                else
                {
                    response = false;
                }
                var result = new { Success = response ? "True" : "False"};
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
        /// Función que actualiza el estado de la resolución de una propuesta.
        /// </summary>
        /// <param name="propuestaId">Identificador de Propuesta</param>
        /// <param name="resolucion">Estado de la resolución</param>
        /// <param name="detalle">Detalle de la resolución</param>
        /// <returns></returns>
        public PropuestaDto ActualizarResolucionPropuesta(int propuestaId, bool resolucion, string detalle)
        {
            try
            {
                var propuestaUpdate = propuestaRepository.GetById(propuestaId);
                if (propuestaUpdate != null)
                {
                    propuestaUpdate.ResolucionUsuarioId = SmaSeguridad.UserId;
                    propuestaUpdate.DetalleResolucion = detalle;
                    propuestaUpdate.FechaResolucion = DateTime.Now;
                    propuestaUpdate.Resolucion = resolucion;
                    propuestaRepository.Update(propuestaUpdate);
                }
                return propuestaUpdate;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Función que ejecuta una acción de propuesta.
        /// </summary>
        /// <param name="propuestaDto">Objeto PropuestaDto</param>
        /// <returns></returns>
        public async Task<DataTransferObject.General.Proceso> EjecutarAccionPropuestaAsync(PropuestaDto propuestaDto)
        {
            try
            {
                var result = new DataTransferObject.General.Proceso() { Respuesta = false, Mensaje = "" };
                switch (propuestaDto.PropuestaTipoId)
                {
                    case (int)EnumPropuestaTipo.CreacionPreIntruccion:
                        var propuestaDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(propuestaDto.PropuestaId);
                        if (propuestaDetalle == null)
                        {
                            result.Mensaje = "No existe registro del detalle de la propuesta en el sistema";
                            return result;
                        }
                        else
                        {
                            var propuestaXml = SmaHelper.DeserializeXmlStringToObject<PropuestaDetalle>(propuestaDetalle.DetalleXml, "PropuestaDetalle");
                            var denuncias = propuestaXml.Antecedentes.Any(a => a.Tipo == "DEN") ? propuestaXml.Antecedentes.Where(a => a.Tipo == "DEN").Select(x => x.AntecedenteId).ToArray() : null;
                            var procesosFiscalizacion = propuestaXml.Antecedentes.Any(a => a.Tipo == "DFZ") ? propuestaXml.Antecedentes.Where(a => a.Tipo == "DFZ").Select(x => x.AntecedenteId).ToArray() : null;
                            var medidasProvisionales = propuestaXml.Antecedentes.Any(a => a.Tipo == "MP") ? propuestaXml.Antecedentes.Where(a => a.Tipo == "MP").Select(x => x.AntecedenteId).ToArray() : null;
                            var requerimientosIngreso = propuestaXml.Antecedentes.Any(a => a.Tipo == "REQ") ? propuestaXml.Antecedentes.Where(a => a.Tipo == "REQ").Select(x => x.AntecedenteId).ToArray() : null;
                            var reporteSeguimientp = propuestaXml.Antecedentes.Any(a => a.Tipo == "SSA") ? propuestaXml.Antecedentes.Where(a => a.Tipo == "SSA").Select(x => x.AntecedenteId).ToArray() : null;
                            var respCrearPreInstruccion = preInstruccionRepository.CrearPreInstruccion(propuestaXml.TitularId, propuestaXml.SuplenteId, propuestaXml.TecnicoId, denuncias, procesosFiscalizacion, medidasProvisionales, requerimientosIngreso, reporteSeguimientp, SmaSeguridad.UserId);
                            if (respCrearPreInstruccion.Respuesta)
                                return new DataTransferObject.General.Proceso() { Respuesta = true, Mensaje = respCrearPreInstruccion.Mensaje.Split(';')[1] };
                        }
                        break;
                    case (int)EnumPropuestaTipo.PropuestaPlanificacion:
                        var procesoSancionId = propuestaRepository.GetProcesoSancionByPropuestaPlanificacion(propuestaDto.PropuestaId, (byte)EnumAntecedenteTipo.ProcesoSancion);
                        var planificacionDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(propuestaDto.PropuestaId);

                        if (planificacionDetalle == null)
                        {
                            result.Mensaje = "No existe registro del detalle de la propuesta en el sistema";
                            return result;
                        }

                        Planificacion planificacion = SmaHelper.DeserializeXmlStringToObject<Planificacion>(planificacionDetalle.DetalleXml, "Planificacion");
                        var respuesta = await IngresarPlanificacionesProcesoSancion(planificacion, procesoSancionId);
                        if (respuesta)
                            return new DataTransferObject.General.Proceso() { Respuesta = true };
                        break;
                    default:
                        break;
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> IngresarPlanificacionesProcesoSancion(Planificacion planificacion, int procesoSancionId)
        {
            try
            {
                var planificacionesIngresadas = new List<bool>();
                var resp = await DeletePlanificacionProcesoSancion(procesoSancionId);
                if (!resp)
                    return false;

                foreach (var item in planificacion.Productos)
                {
                    var model = new { tipoId = Convert.ToByte(item.ProductoTipoId), fecha = Convert.ToDateTime(item.FechaLimite) };
                    planificacionesIngresadas.Add(await PostPlanificacionProcesoSancion(procesoSancionId, model));
                }

                return planificacionesIngresadas.All(p => p);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false; // Retorna false si ocurre una excepción
            }
        }


        public async Task<bool> PostPlanificacionProcesoSancion(int procesoSancionId, dynamic planificacionDto)
        {
            try
            {
                var headers = new Dictionary<string, string>();
                headers.Add("X-UsuarioId", SmaSeguridad.UserId.ToString());
                headers.Add("X-API-Key", Functions.ObtenerValorAppSettings("ApiKeySiprosBackend"));
                var uri = Functions.ObtenerValorAppSettings("PostPlanificacionProcesoSancion").Replace("{id}", procesoSancionId.ToString());
                var resp = await SmaHelper.ConsumePostRestService<dynamic>(uri, planificacionDto, null, headers);
                return resp != null;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<bool> DeletePlanificacionProcesoSancion(int procesoSancionId)
        {
            try
            {
                var headers = new Dictionary<string, string>();
                headers.Add("X-UsuarioId", SmaSeguridad.UserId.ToString());
                headers.Add("X-API-Key", Functions.ObtenerValorAppSettings("ApiKeySiprosBackend"));
                var uri = Functions.ObtenerValorAppSettings("DeletePlanificacionProcesoSancion").Replace("{id}", procesoSancionId.ToString());
                await SmaHelper.ConsumeDeleteRestService<dynamic>(uri, headers);
                return true;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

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
        /// Método que se encarga de generar la propuesta de acción de pre-instrucción al momento de aprobarse una propuesta determinada.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        private async Task EjecutarAccionPropuestaPreInstruccion(PreInstruccionPropuestaDto preInstruccionPropuestaDto)
        {
            IRelPropuestaPreInstruccionTipo relPropuestaPreInstruccionTipoRepository = new RRelPropuestaPreInstruccionTipo(); // Se crea una instancia al repositorio de la tabla RelPropuestaPreInstruccionTipo.
            var relPropuestaPreInstruccionTipo = relPropuestaPreInstruccionTipoRepository.GetByPropuestaId(preInstruccionPropuestaDto.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla RelPropuestaPreInstruccionTipo.
            switch (relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionTipoPropuestaId).FirstOrDefault()) // Se valida el tipo de propuesta.
            {
                case (byte)EnumPreInstruccionTipoPropuesta.Derivacion:
                    var preInstruccionPropuestaDevolucion = preInstruccionPropuestaDevolucionRepository.GetByPreInstruccionPropuestaId(preInstruccionPropuestaDto.PreInstruccionPropuestaId); // Se obtiene un registro de la tabla PreInstruccionPropuestaDevolucion.
                    if (preInstruccionPropuestaDevolucion != null) // Existe registro.
                    {
                        var tipoDevolucionId = SmaHelper.GetTipoDevolucionByPreInstruccionTipoPropuestaId(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionTipoPropuestaId).FirstOrDefault()); // Se obtiene el identificador del tipo de devolución.
                        var devolucionMotivoId = SmaHelper.GetDevolucionMotivoByPreInstruccionTipoPropuestaId(Convert.ToByte(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionSubTipoPropuestaId).FirstOrDefault())); // Se obtiene el identificador del tipo de devolución.
                        var tipoDevolucionMotivo = LibreriaBaseSma.Servicios.Diccionario.GetTipoDevolucionMotivo(tipoDevolucionId, devolucionMotivoId); // Se obtiene consume el servicio de diccionario y se obtiene el motivo de la devolución.
                        var encabezadoDocumento = ObtenerEncabezadoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.EncabezadoXml); // Se obtienen el encabezado de la propuesta.
                        var parrafoDocumento = ObtenerParrafoPreInstruccionPropuestaDevolucion(preInstruccionPropuestaDevolucion.ParrafoXml); // Se obtienen los parrafos de la propuesta.
                        var motivoDevolucion = parrafoDocumento.Where(p => p.Tipo.Equals("M")).Select(p => p.Texto).FirstOrDefault(); // Se obtiene el motivo de la devolución.
                        var listadoPreInstruccionId = relPropuestaPreInstruccionRepository.ObtenerListadoPreInstruccionId(preInstruccionPropuestaDto.PreInstruccionPropuestaId); // Se obtiene el listado de pre-instruccciones asociadas a la propuesta.
                        var procesoFiscalizacion = preInstruccionRepository.ListadoProcesoFiscalizacionUnidadFiscalizable(listadoPreInstruccionId); // Se obtiene un listado de procesos de fiscalización asociadas a las pre-instrucciones.
                        foreach (var unidadFiscalizableId in procesoFiscalizacion.Select(p => p.UnidadFiscalizableId).Distinct().ToList()) // Se recorre el listado de unidades fiscalizables.
                        {
                            var listadoProcesoFiscalizacion = procesoFiscalizacion.Where(p => p.UnidadFiscalizableId == unidadFiscalizableId).ToList(); // Se obtiene el listado de procesos de fiscalización asociados a la unidad fiscalizable.
                            var fechaDocumento = DateTime.Today; // Se obtiene la fecha del sistema.
                            var numeroMemorandum = preInstruccionDocumentoRepository.ObtenerProximoNumeroDocumento(fechaDocumento.Year, (byte)EnumPreInstruccionTipoDocumento.DevoluciónInforme); // Se obtiene el número del memo.
                            var nombreInternoDocumento = Functions.ObtenerGuid(); // Se asocia el nombre interno que tendrá el archivo.
                            GenerarMemorandumDevolucion(encabezadoDocumento, parrafoDocumento, listadoProcesoFiscalizacion, fechaDocumento, numeroMemorandum, nombreInternoDocumento); // Se genera el documento de devolución.
                            foreach (var preInstruccionId in listadoProcesoFiscalizacion.Select(p => p.PreInstruccionId).Distinct()) // Se recorre el listado de pre-instrucción.
                            {
                                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                                {
                                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                                        IngresarDevolucionDefinitiva(item.PreInstruccionId, tipoDevolucionMotivo, fechaDocumento, motivoDevolucion, numeroMemorandum, nombreInternoDocumento); // Se ingresa la devolución definitiva.
                                }
                                else // Caso contrario.
                                    IngresarDevolucionDefinitiva(preInstruccionId, tipoDevolucionMotivo, fechaDocumento, motivoDevolucion, numeroMemorandum, nombreInternoDocumento); // Se ingresa la devolución definitiva.
                            }
                        }
                        foreach (var preInstruccionId in listadoPreInstruccionId) // Se recorre el listado.
                        {
                            PreInstruccionDerivacionTotal(preInstruccionId, motivoDevolucion, tipoDevolucionMotivo); // Se realiza la devolución total de los procesos de fiscalización a SISFA.
                            GenerarNotificacionDevolucionDefinitiva(preInstruccionId); // Se genera la notificación de la devolución definitiva de informe.
                        }
                    }
                    break;
                case (byte)EnumPreInstruccionTipoPropuesta.FormulaciónCargos:
                    var preInstruccion = preInstruccionRepository.GetById(relPropuestaPreInstruccionRepository.ObtenerPreInstruccionId(preInstruccionPropuestaDto.PreInstruccionPropuestaId));
                    await GuardarMemoDesignaFiscalInstructorRuidoAsync(preInstruccion, (DateTime)preInstruccionPropuestaDto.FechaResolucion);
                    if (preInstruccion.PreInstruccionEstadoId == (byte)EnumPreInstruccionEstado.CorrecciónPreProcedimental)
                    {
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso;
                        preInstruccionRepository.Update(preInstruccion);
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Función que permite generar un documento memorándum de devolución.
        /// </summary>
        /// <param name="encabezadoMemorandum">Ojeto EncabezadoMemorandum que contiene la información del encabezado del documento.</param>
        /// <param name="listadoParrafoMemorandum">Listado del objeto ParrafoMemorandum que contiene los párrafos del documento.</param>
        /// <param name="listadoProcesoFiscalizacion">Listado de procesos de fiscalización que se devolverán en el documento.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="numeroMemorandum">Número del memorándum.</param>
        /// <param name="nombreInternoDocumento">Nombre interno del documento.</param>
        /// <returns></returns>
        private DocumentoConfiguracion GenerarMemorandumDevolucion(EncabezadoMemorandum encabezadoMemorandum, IList<ParrafoMemorandum> listadoParrafoMemorandum, IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> listadoProcesoFiscalizacion, DateTime fechaDocumento, int numeroMemorandum, string nombreInternoDocumento)
        {
            try
            {
                List<KeyValuePair<DocumentoTipoParrafo, object>> texto = new List<KeyValuePair<DocumentoTipoParrafo, object>>(); // Se genera un listado donde se irá añadiendo el contenido del documento.
                var fontCuerpoMemo = new Font(Font.FontFamily.HELVETICA, 11, Font.NORMAL, BaseColor.BLACK); // Se declara el objeto Font, que contiene el estilo de letra a utilizar en el documento.
                var documentoConfiguracion = ConfigurarDocumentoMemorandumDevolucion(); // Se define la configuración del documento de devolución.
                var memorandumDocumento = GenerarEncabezadoMemorandumDevolucion(encabezadoMemorandum, numeroMemorandum, fechaDocumento); // Se genera el encabezado del documento.
                memorandumDocumento.Firma = GenerarFirmaMemorandumDevolucion(encabezadoMemorandum); // Se genera la firma del documento.
                memorandumDocumento.Distribucion = GenerarFirmaDistribucionMemorandumDevolucion(listadoProcesoFiscalizacion.Select(p => p.PreInstruccionId).Distinct().ToList()); // Se genera la firma de distribución del documento.
                AñadirParrafoMemorandumDevolucion(texto, listadoParrafoMemorandum, fontCuerpoMemo); // Se añaden los párrafos del documento.
                AñadirUnidadFiscalizablePersonaMemorandumDevolucion(texto, listadoProcesoFiscalizacion, fontCuerpoMemo); // Se añade el párrafo con información de la unidad fiscalizale y su titular.
                AñadirListadoExpedienteMemorandumDevolucion(texto, listadoProcesoFiscalizacion, fontCuerpoMemo); // Se añade el listado de expedientes de procesos de fiscalización.
                AñadirMotivoDevolucionMemorandum(texto, listadoParrafoMemorandum.Where(p => p.Tipo.Equals("M")).Select(p => p.Texto).FirstOrDefault(), fontCuerpoMemo); // Se añade el motivo de la devolución al documento.
                AñadirTextoFinalDocumentoDevolucion(texto, fontCuerpoMemo); // Se añade texto final del documento.
                memorandumDocumento.Parrafos = texto; // Se asocia el parrafo del documento.
                return DocumentoSharp.GenerarMemorandum(documentoConfiguracion, memorandumDocumento, nombreInternoDocumento); // Se genera el memorándum de devolución.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que define la configuración del documento de deovolución.
        /// </summary>
        /// <returns></returns>
        private DocumentoConfiguracion ConfigurarDocumentoMemorandumDevolucion()
        {
            try
            {
                var documentoConfiguracion = new DocumentoConfiguracion("Comprobante", string.Empty, "PDF"); // Se crea una instancia del objeto DocumentoConfiguracion.
                documentoConfiguracion.RutaArchivoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                documentoConfiguracion.EsComprimido = false; // No comprimir el archivo.
                documentoConfiguracion.HeadSMA = new DocumentoImagen("logoComprobante.png", 273, 80); // Se define el logo de la SMA.
                documentoConfiguracion.HeadGob = new DocumentoImagen("LogoGobierno.jpg", 80, 80); // Se define el logo del gobierno.
                documentoConfiguracion.FootSMA = null; // Se define como nulo el footer del documento.
                documentoConfiguracion.FootTimbre = new DocumentoImagen("sello-enviado-dsc.png", 100, 100); // Se define el timbre del documento.
                return documentoConfiguracion; // Retorna el objeto DocumentoConfiguracion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera el encabezado del memorándum de devolución.
        /// </summary>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <param name="numeroMemorandum">Número del memorándum.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <returns></returns>
        private MemorandumDocumento GenerarEncabezadoMemorandumDevolucion(EncabezadoMemorandum encabezadoMemorandum, int numeroMemorandum, DateTime fechaDocumento)
        {
            try
            {
                var memorandumDocumento = new MemorandumDocumento(); // Se crea una instancia del objeto MemorandumDocumento.
                memorandumDocumento.Encabezado.Titulo = String.Format("MEMORANDUM D.S.C. - DEVOLUCIÓN N° {0}/{1}", numeroMemorandum, fechaDocumento.Year); // Se asocia el titulo del documento.
                memorandumDocumento.Encabezado.Materia = encabezadoMemorandum.Materia; // Se asocia la materia del documento.
                memorandumDocumento.Encabezado.Destinatario = new MemorandumPersona(encabezadoMemorandum.Destinatario, encabezadoMemorandum.CargoDestinatario); // Se asocia el destinatario del documento.
                memorandumDocumento.Encabezado.Remitente = new MemorandumPersona(encabezadoMemorandum.Remitente, encabezadoMemorandum.CargoRemitente); // Se asocia el remitente del documento.
                // TODO: añadir fecha del documento para parámetro.
                return memorandumDocumento; // Retorna el objeto MemorandumDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un objeto Paragraph con la información de un párrafo para añadir al documento.
        /// </summary>
        /// <param name="texto">Contenido del párrafo.</param>
        /// <param name="primerParrafo">Flag que valida si el texto es el primer párrafo del documento.</param>
        /// <param name="font">Objeto Font.</param>
        /// <returns></returns>
        private Paragraph GenerarParrafoMemorandumDevolucion(string texto, bool primerParrafo, Font font)
        {
            try
            {
                var parrafoDoc = new Paragraph(texto, font); // Se genera una nueva instancia del objeto Paragraph.
                parrafoDoc.Alignment = Element.ALIGN_JUSTIFIED; // Se asocia la alineación justified.
                parrafoDoc.SpacingBefore = primerParrafo ? 20 : 5; // espacio antes de chantar el parrafo.
                parrafoDoc.FirstLineIndent = 20; // Se define la sangría de la primera línea.
                return parrafoDoc; // Retorna el objeto Paragraph.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un objeto Paragraph con la información de un párrafo para añadir al documento.
        /// </summary>
        /// <param name="parrafoMemorandum">Objeto ParrafoMemorandum.</param>
        /// <param name="font">Objeto Font.</param>
        /// <returns></returns>
        private Paragraph GenerarParrafoMemorandumDevolucion(ParrafoMemorandum parrafoMemorandum, Font font)
        {
            try
            {
                return GenerarParrafoMemorandumDevolucion(parrafoMemorandum.Texto, parrafoMemorandum.Numero.Equals("1"), font);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de añadir los párrafos del documento de devolución.
        /// </summary>
        /// <param name="listadoParrafo">Listado donde se guadan los párrafos del documento.</param>
        /// <param name="listadoParrafoMemorandum">Listado que contiene los parrafos a guardar en el documento.</param>
        /// <param name="font">Objeto Font.</param>
        private void AñadirParrafoMemorandumDevolucion(List<KeyValuePair<DocumentoTipoParrafo, object>> listadoParrafo, IList<ParrafoMemorandum> listadoParrafoMemorandum, Font font)
        {
            try
            {
                foreach (var parrafo in listadoParrafoMemorandum.OrderBy(p => p.Numero).ToList()) // Se recorre el listado de párrafos del documento.
                {
                    switch (parrafo.Tipo) // Se valida el tipo de párrafo.
                    {
                        case "P": // Párrafo.
                            listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), GenerarParrafoMemorandumDevolucion(parrafo, font))); // Se añade el párrafo al documento.
                            break;
                        case "L": // Listado.
                            listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), GenerarListadoParrafoMemorandumDevolucion(parrafo.Texto, font))); // Se añade el listado al documento.
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar un listado a añadir el parrafo del documento.
        /// </summary>
        /// <param name="listadoHtml">Listado en Html a incorporar en el documento.</param>
        /// <param name="font">Objeto Font.</param>
        /// <returns></returns>
        private List GenerarListadoParrafoMemorandumDevolucion(string listadoHtml, Font font)
        {
            try
            {
                List listado = new List(false, true, 20f); // Se genera una nueva instancia del objeto List.
                listado.IsLowercase = true; // Se define el listado en minúscula.
                listado.IndentationLeft = 40f; // Se añade el padding left del listado.
                foreach (var texto in ObtenerTextoListadoMemorandumDevolucion(listadoHtml)) // Se recorre el listado.
                    listado.Add(new ListItem(texto, font)); // Se añade el texto al listado.
                return listado; // Retorna el objeto List.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que obtiene un arreglo con el texto a incorporar como listado en el documento de devolución.
        /// </summary>
        /// <param name="listadoHtml">Listado html que contiene el texto a extrar.</param>
        /// <returns></returns>
        private String[] ObtenerTextoListadoMemorandumDevolucion(string listadoHtml)
        {
            try
            {
                listadoHtml = listadoHtml.Replace("<ol type='a' style='padding-left: 10em;'>", string.Empty); // Se elimina el tag html ol.
                listadoHtml = listadoHtml.Replace("</ol>", string.Empty); // Se elimina el tag html ol.
                return SmaHelper.ObtenerTextoLimpioHtml(listadoHtml, "li"); // Se obtiene el texto asociado al listado.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un objeto Paragraph con la información de la unidad fiscalizable y el titular a añadir en el documento de devolución.
        /// </summary>
        /// <param name="listadoParrafo">Listado donde se guadan los párrafos del documento.</param>
        /// <param name="listadoProcesoFiscalizacion">Listado que contiene información de procesos de fiscalización y sus unidades fiscalizables.</param>
        /// <param name="font">Objeto Font.</param>
        /// <returns></returns>
        private void AñadirUnidadFiscalizablePersonaMemorandumDevolucion(List<KeyValuePair<DocumentoTipoParrafo, object>> listadoParrafo, IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> listadoProcesoFiscalizacion, Font font)
        {
            try
            {
                var persona = LibreriaBaseSma.Servicios.Persona.GetPersonaByUnidadFiscalizableId(listadoProcesoFiscalizacion.Select(l => l.UnidadFiscalizableId).FirstOrDefault()); // Se obtiene la información del titular.
                var parrafo = "En razón de lo anterior, esta División devuelve los siguientes informes de fiscalización ambiental, relativa a la Unidad Fiscalizable [nombre unidad fiscalizable], cuyo titular es [Razón social titular UF]:";
                parrafo = parrafo.Replace("[nombre unidad fiscalizable]", listadoProcesoFiscalizacion.Select(l => l.UnidadFiscalizableNombre).FirstOrDefault()); // Se añade el nombre de la unidad fiscalizable.
                if (persona != null && persona.Any()) // Existe registro de persona.
                    parrafo = parrafo.Replace("[Razón social titular UF]", string.Join(", ", persona.Select(p => p.NombreRazonSocial).Distinct())); // Se elimina contenido asociado al titular.
                else // Caso contrario.
                    parrafo = parrafo.Replace(", cuyo titular es [Razón social titular UF]", string.Empty); // Se elimina contenido asociado al titular.
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), GenerarParrafoMemorandumDevolucion(parrafo, false, font))); // Se añade el texto al listado de parrafo.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un objeto Paragraph con el listado de los expedientes de los procesos de fiscalización del del documento de devolución.
        /// </summary>
        /// <param name="listadoParrafo">Listado donde se guadan los párrafos del documento.</param>
        /// <param name="listadoProcesoFiscalizacion">Listado que contiene información de procesos de fiscalización.</param>
        /// <param name="font">Objeto Font.</param>
        /// <returns></returns>
        private void AñadirListadoExpedienteMemorandumDevolucion(List<KeyValuePair<DocumentoTipoParrafo, object>> listadoParrafo, IList<SPS_ProcesoFiscalizacionUnidadFiscalizable_ResultDto> listadoProcesoFiscalizacion, Font font)
        {
            try
            {
                List list = new List(List.ORDERED, 20f); // Se genera una nueva instancia del objeto List.
                list.SetListSymbol("\u2022"); // Se define el simbolo del listado.
                list.IndentationLeft = 40f; // Se añade el padding left del listado.
                foreach (var item in listadoProcesoFiscalizacion) // Se recorre el listado.
                    list.Add(new ListItem(item.Expediente, font)); // Se añade el expediente del procesos de fiscalización al listado.
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), list)); // Se añade el listado al parrafo.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de añadir el motivo de la devolución al documento.
        /// </summary>
        /// <param name="listadoParrafo">Listado donde se guadan los párrafos del documento.</param>
        /// <param name="motivoDevolucion">Motivo de la devolución.</param>
        /// <param name="font">Objeto Font.</param>
        private void AñadirMotivoDevolucionMemorandum(List<KeyValuePair<DocumentoTipoParrafo, object>> listadoParrafo, string motivoDevolucion, Font font)
        {
            try
            {
                var tituloDevolucion = new Paragraph("MOTIVO DE DEVOLUCIÓN:", new Font(Font.FontFamily.HELVETICA, 11, Font.BOLD, BaseColor.BLACK)); // Se define el título de la devolución.
                tituloDevolucion.Alignment = Element.ALIGN_LEFT; // Se define el tipo de alineación.
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), tituloDevolucion)); // Se añade el título al listado de parrafo.
                var cuerpoDevolucion = new Paragraph(motivoDevolucion, font); // Se genera una nueva instancia del objeto Paragraph.
                cuerpoDevolucion.Alignment = Element.ALIGN_JUSTIFIED; // Se define el tipo de alineación.
                cuerpoDevolucion.FirstLineIndent = 20; // Se define la sangría de la primera línea.
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), cuerpoDevolucion)); // Se añade el texto al listado de parrafo.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de añadir el texto final al documento de devolución.
        /// </summary>
        /// <param name="listadoParrafo">Listado donde se guadan los párrafos del documento.</param>
        /// <param name="font">Objeto Font.</param>
        private void AñadirTextoFinalDocumentoDevolucion(List<KeyValuePair<DocumentoTipoParrafo, object>> listadoParrafo, Font font)
        {
            try
            {
                const string texto1 = "En base a lo anterior solicitamos la publicación de los referidos informes en el sistema nacional de fiscalización ambiental conjuntamente con el presente memorando.";
                const string texto2 = "Sin otro particular, le saluda atentamente,";
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), GenerarParrafoMemorandumDevolucion(texto1, false, font)));
                listadoParrafo.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(), GenerarParrafoMemorandumDevolucion(texto2, false, font)));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera la firma del memorándum de devolución.
        /// </summary>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <returns></returns>
        private MemorandumFirma GenerarFirmaMemorandumDevolucion(EncabezadoMemorandum encabezadoMemorandum)
        {
            try
            {
                var memorandumFirma = new MemorandumFirma // Se crea una instancia del objeto MemorandumFirma.
                {
                    Cargo = encabezadoMemorandum.CargoRemitente, // Se asocia el cargo del remitente.
                    Organismo = "SUPERINTENDENCIA DEL MEDIO AMBIENTE", // Se asocia el organismo del remitente.
                    Firmante = encabezadoMemorandum.Remitente // Se asocia el nombre del remitente.
                }; // Retorna el objeto MemorandumFirma.
                return memorandumFirma; // Retorna el objeto MemorandumFirma.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera la firma de distribución del memorándum de devolución.
        /// </summary>
        /// <param name="listadoPreInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <returns></returns>
        private MemorandumFirmaDistribucion GenerarFirmaDistribucionMemorandumDevolucion(IEnumerable<int> listadoPreInstruccionId)
        {
            try
            {
                var memorandumFirmaDistribucion = new MemorandumFirmaDistribucion // Se crea una instancia del objeto MemorandumFirmaDistribucion.
                {
                    Adjunto = new List<string> { "Lo indicado" }, // Se define el texto adjunto.
                    Cc = new List<string> { "División de Sanción y Cumplimiento" }, // Se define las copias del documento.
                    Distribucion = SmaHelper.ObtenerSiglaInstructor(listadoPreInstruccionId) // Se añade las iniciales de los instructores de la pre-instrucción.
                };
                return memorandumFirmaDistribucion;// Retorna el objeto MemorandumFirmaDistribucion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion, PreInstruccionDevolucion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoDevolucionMotivo">Objeto TipoDevolucionMotivo.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="detalleResolucion">Detalle de la resolución de la propuesta.</param>
        /// <param name="numeroMemorandum">Número del memorándum.</param>
        /// <param name="nombreInternoDocumento">Nombre interno del documento.</param>
        private void IngresarDevolucionDefinitiva(int preInstruccionId, LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo tipoDevolucionMotivo, DateTime fechaDocumento, string detalleResolucion, int numeroMemorandum, string nombreInternoDocumento)
        {
            try
            {
                var preInstruccionAccion = IngresarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.DevoluciónDefinitiva, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, fechaDocumento, detalleResolucion); // Se ingresa un registro en la tabla PreInstruccionAccion.
                _preInstruccionService.RegistrarPreInstruccionDevolucion(preInstruccionAccion, new List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> { tipoDevolucionMotivo }, SmaSeguridad.UserId);
                _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.DevoluciónDefinitivaInforme, fechaDocumento, SmaSeguridad.UserId);
                GuardarMemorandumPreInstruccionDocumento(preInstruccionId, (byte)EnumPreInstruccionTipoDocumento.DevoluciónInforme, preInstruccionAccion.PreInstruccionAccionId, fechaDocumento, numeroMemorandum, "MEMO DEVOLUCIÓN", nombreInternoDocumento); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
                _preInstruccionService.ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.DevueltoFiscalizacion, fechaDocumento, SmaSeguridad.UserId);
                _preInstruccionService.RegistrarPreInstruccionBitacora(preInstruccionId, "Se realiza una devolución definitiva de informe a DFZ.", SmaSeguridad.UserId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de generar un memo en formato pdf y de registrarlo en un proceso sancionatorio determinado.
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="preInstruccionAccionId">Identificador de la acción de la pre-instrucción.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="numeroMemorandum">Número del memorándum.</param>
        /// <param name="nombreDocumento">Nombre del Documento.</param>
        /// <param name="nombreInternoDocumento">Nombre interno del documento.</param>
        /// </summary>
        private void GuardarMemorandumPreInstruccionDocumento(int preInstruccionId, byte preInstruccionTipoDocumentoId, int preInstruccionAccionId, DateTime fechaDocumento, int numeroMemorandum, string nombreDocumento, string nombreInternoDocumento)
        {
            try
            {
                var rutaDocumento = Path.Combine(SmaHelper.ObtenerDirectorioTemporalDocumento(), nombreInternoDocumento); // Se obtiene la ruta del archivo.
                var directorioPreInstruccion = SmaHelper.ObtenerDirectorioDocumentoPreInstruccion(preInstruccionId); // Se genera el path donde se guardará el documento.
                var fileInfo = new FileInfo(rutaDocumento); // Se crea una instancia del objeto FileInfo con la información del documento.
                var preInstruccionDocumento = new PreInstruccionDocumentoDto // Se crea una instancia del objeto PreInstruccionDocumentoDto.
                {
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    PreInstruccionTipoDocumentoId = preInstruccionTipoDocumentoId, // Se asocia el identificador del tipo de documento.
                    PreInstruccionAccionId = preInstruccionAccionId, // Se asocia el identificador de la acción de la pre-instrucción.
                    Orden = (byte)preInstruccionDocumentoRepository.ObtenerProximoOrden(preInstruccionId), // Se asocia el orden del documento.
                    FechaDocumento = DateTime.Today, // Se asocia la fecha del documento.
                    Nombre = nombreDocumento, // Se asocia el nombre del documento.
                    Numero = numeroMemorandum, // Se asocia el número del documento.
                    Año = Convert.ToInt16(fechaDocumento.Year), // Se asocia el año del documento.
                    InternalFileName = nombreInternoDocumento, // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = "application/pdf", // Se asocia el tipo de archivo del documento.
                    ContentLength = (int)fileInfo.Length, // Se asocia el tamaño del documento.
                    ExtensionName = ".pdf", // Se obtiene la extensión del documento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                    FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Reservado = false, // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                if (!Directory.Exists(directorioPreInstruccion)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(directorioPreInstruccion); // Se crea el directorio.
                if (!IonicZip.ComprimirArchivo(rutaDocumento, nombreInternoDocumento, directorioPreInstruccion + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = String.Format("Ha ocurrido un error al comprimir el archivo {0}.", nombreDocumento); // Se asigna un mensaje de error personalizado.
                    throw new Exception(TempData["Error"].ToString()); // Se genera una excepción con un mensaje personalizado del error.
                }
                preInstruccionDocumentoRepository.Add(preInstruccionDocumento); // Se ingresa un registro en la tabla PreInstruccionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion.
        /// </summary>
        /// <param name="preInstruccionTipoAccionId">Identificador del tipo de acción de la pre-instrucción.</param>
        /// <param name="relPropuestaPreInstruccionId">Identificador de la relación de la propuesta de la pre-instrucción.</param>
        /// <param name="fecha">Fecha de la acción.</param>
        /// <param name="detalle">Detalle de la acción.</param>
        /// <returns></returns>
        private PreInstruccionAccionDto IngresarPreInstruccionAccion(byte preInstruccionTipoAccionId, int relPropuestaPreInstruccionId, DateTime fecha, string detalle)
        {
            try
            {
                var preInstruccionAccion = new PreInstruccionAccionDto // Se crea un nuevo objeto PreInstruccionAccionDto.
                {
                    PreInstruccionTipoAccionId = preInstruccionTipoAccionId, // Se asocia el tipo de acción.
                    RelPropuestaPreInstruccionId = relPropuestaPreInstruccionId, // Se asocia el identificador de la relación de la propuesta de la pre-instrucción.
                    Fecha = fecha, // Se asocia la fecha de la acción.
                    Detalle = detalle.Trim(), // Se asocia el detalle de la acción.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                return preInstruccionAccionRepository.Add(preInstruccionAccion); // Se ingresa un registro en la tabla PreInstruccionAccion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de realizar la derivación parcial de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="descripcion">Motivo de la devolución.</param>
        /// <param name="tipoDevolucionMotivo">Objeto TipoDevolucionMotivo.</param>
        private void PreInstruccionDerivacionTotal(int preInstruccionId, string descripcion, LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo tipoDevolucionMotivo)
        {
            try
            {
                var preInstruccionAccionId = preInstruccionAccionRepository.Get(preInstruccionId, (byte)EnumPreInstruccionTipoAccion.DevoluciónDefinitiva).PreInstruccionAccionId; // Se obtiene un registro de la tabla PreInstruccionAccion.
                var preInstruccionDevolucionId = preInstruccionDevolucionRepository.GetByPreInstruccionAccionId(preInstruccionAccionId).PreInstruccionDevolucionId; // Se obtiene un registro de la tabla PreInstruccionDevolucion.
                var listadoProcesoFiscalizacionId = ObtenerProcesoFiscalizacionIdDisponibleDerivacion(preInstruccionId); // Se obtienen los proceso de fiscalización asociados a una pre-instrucción que no esten devueltos ni publicados en SNIFA.
                IngresarPreInstruccionDevolucionProcesoFiscalizacion(preInstruccionDevolucionId, listadoProcesoFiscalizacionId); // Se ingresa un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                SmaHelper.DerivacionProcesoFiscalizacion(preInstruccionDevolucionId, listadoProcesoFiscalizacionId, descripcion, new List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo>() { tipoDevolucionMotivo }); // Se derivan los procesos de fiscalización.
                DevolucionAntecedenteProcesoFiscalizacion(listadoProcesoFiscalizacionId); // Se actualiza el estado de los antecedentes de procesos de fiscalización.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la tabla PreInstruccionDevolucion.</param>
        /// <param name="listadoProcesoFiscalizacionId">Listado de identificadores de procesos de fiscalización.</param>
        private void IngresarPreInstruccionDevolucionProcesoFiscalizacion(int preInstruccionDevolucionId, IEnumerable<int> listadoProcesoFiscalizacionId)
        {
            try
            {
                IPreInstruccionDevolucionProcesoFiscalizacion preInstruccionDevolucionProcesoFiscalizacionRepository = new RPreInstruccionDevolucionProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId) // Se recorre el listado.
                {
                    var preInstruccionDevolucionProcesoFiscalizacion = new PreInstruccionDevolucionProcesoFiscalizacionDto // Se crea una instancia del objeto PreInstruccionDevolucionProcesoFiscalizacionDto.
                    {
                        PreInstruccionDevolucionId = preInstruccionDevolucionId, // Se asocia el identificador de la devolución de la pre-instrucción.
                        ProcesoFiscalizacionId = procesoFiscalizacionId, // Se asocia el identificador del proceso de fiscalización.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    preInstruccionDevolucionProcesoFiscalizacionRepository.Add(preInstruccionDevolucionProcesoFiscalizacion); // Se ingresa un nuevo registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza el estado de un listado de antecedentes de procesos de fiscalización a "Devolución Definitiva".
        /// </summary>
        /// <param name="listadoProcesoFiscalizacionId">Listado de identificadores de procesos de fiscalización.</param>
        private static void DevolucionAntecedenteProcesoFiscalizacion(IEnumerable<int> listadoProcesoFiscalizacionId)
        {
            try
            {
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId) // Se recorre el listado.
                {
                    var antecedenteProcesoFiscalizacion = antecedenteProcesoFiscalizacionRepository.GetByProcesoFiscalizacionId(procesoFiscalizacionId); // Se obtiene un registro de la AntecedenteProcesoFiscalizacion.
                    if (antecedenteProcesoFiscalizacion != null) // Existe el registro.
                    {
                        antecedenteProcesoFiscalizacion.AntecedenteEstadoId = (byte)EnumAntecedenteEstado.DevoluciónDefinitiva; // Se cambia el estado del antecedente.
                        antecedenteProcesoFiscalizacion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        antecedenteProcesoFiscalizacion.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                        antecedenteProcesoFiscalizacionRepository.Update(antecedenteProcesoFiscalizacion); // Se actualiza un registro de la tabla AntecedenteProcesoFiscalizacion.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir una devolución definitiva de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void GenerarNotificacionDevolucionDefinitiva(int preInstruccionId)
        {
            const string titulo = "Devolución Definitiva de Informe a DFZ"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha realizado una devolución definitiva de informe a DFZ asociada a la pre-instrucción " + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "'>clic aquí</a>.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PreInstruccionDevolucionDefinitiva, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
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
        /// Método que se encarga de actualizar una propuesta determinada.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <param name="detalleResolucion">Detalle de la resolución de la propuesta.</param>
        /// <param name="resolucion">Resolución de la propuesta.</param>
        private void ActualizarPreInstruccionPropuesta(PreInstruccionPropuestaDto preInstruccionPropuestaDto, string detalleResolucion, bool resolucion)
        {
            try
            {
                preInstruccionPropuestaDto.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario.
                preInstruccionPropuestaDto.DetalleResolucion = detalleResolucion.Trim(); // Se asocia el detalle de la resolución.
                preInstruccionPropuestaDto.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual.
                preInstruccionPropuestaDto.Resolucion = resolucion; // Se asocia el flag de la resolución de la propuesta.
                preInstruccionPropuestaRepository.Update(preInstruccionPropuestaDto); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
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
                if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }
        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de planificacion de productos
        /// </summary>
        /// <param name="usuariosPropuestas">Colección de usuarios y tupla de planificaciuones y respuestas</param>
        /// <param name="estadoResolucion">Estado de las respuestas</param>
        private void EnviarEmailPropuestaPlanificacionRespuesta(Dictionary<int, Dictionary<int, int>> usuariosPropuestas, bool estadoResolucion, bool esRespuestaMasiva)
        {
            var usuariosDestinatarios = usuariosPropuestas.Select(x => x.Key).Distinct().ToList();
            const string subject = "Respuesta a Propuesta de planificacion del proceso sancionatorio - SIPROS";
            var sb = new StringBuilder();
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");

            if (estadoResolucion)
            {
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de planificación:</p>");
                foreach (var item in usuariosPropuestas)
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", SmaHelper.ObtenerInformacionUsuario(item.Key).NombreUsuario));
                    sb.Append("<ol>");
                    foreach (var tupleValue in item.Value)
                    {
                        int propuestaId = tupleValue.Key;
                        int procesoSancionId = tupleValue.Value;
                        var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId);
                        sb.Append(String.Format("<li>Expediente: {0} <ul>", procesoSancion.ProcesoSancion.Expediente));
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ol>");
                }
            }
            else
            {
                sb.Append("<p>Desde SIPROS se ha(n) respondido la(s) siguiente(s) propuesta(s):</p>");
                foreach (var item in usuariosPropuestas)
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", SmaHelper.ObtenerInformacionUsuario(item.Key).NombreUsuario));
                    sb.Append("<ol>");
                    foreach (var tupleValue in item.Value)
                    {
                        var propuesta = propuestaRepository.GetById(tupleValue.Key);
                        var propuestaDetalle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(tupleValue.Key);
                        var propuestaXml = SmaHelper.DeserializeXmlStringToObject<PropuestaDetalle>(propuestaDetalle.DetalleXml, "PropuestaDetalle");

                        sb.Append(String.Format("<b>Propuesta Id: {0}</b>", tupleValue.Key));
                        sb.Append("<li>Encargados<ul>");
                        sb.Append(String.Format("<li>Instructor: <b>{0}</b></li>", propuestaXml.Titular));
                        sb.Append(String.Format("<li>Suplente: <b>{0}</b></li>", propuestaXml.Suplente));
                        sb.Append(String.Format("<li>Técnico: <b>{0}</b></li>", propuestaXml.Tecnico));
                        usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.TitularId));
                        usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.SuplenteId));
                        usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.TecnicoId));
                        sb.Append("</ul></li>");

                        if (!esRespuestaMasiva)
                            sb.Append(String.Format("<p>Detalle resolución: {0}</p>", propuesta.DetalleResolucion != null && propuesta.DetalleResolucion != string.Empty ? propuesta.DetalleResolucion : "Sin detalle"));
                    }
                    sb.Append("</ol>");
                }
            }
            var correosDestinatarios = new List<string>();
            foreach (var item in usuariosDestinatarios)
                correosDestinatarios.Add(SmaHelper.ObtenerInformacionUsuario(item).Email);
            sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
            sb.Append("<p>Respuesta: <b>" + ((estadoResolucion) ? "Aprobada" : "Rechazada") + "</b><br />");
            sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
            if (esRespuestaMasiva)
                sb.Append("Detalle Respuesta: <b>" + ((estadoResolucion) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
            sb.Append("<p>Para visualizar los detalles de la(s) " + (estadoResolucion ? "procesos sancionatorios" : "propuesta(s)") + " y/o dar una respuesta, ir al SIPROS.");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(", ", correosDestinatarios.ToList());
            var cc = SmaHelper.ObtenerCorreoJefatura();
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc);
        }
        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la respuesta de la propuesta de creación pre-instrucción.
        /// </summary>
        /// <param name="usuariosPropuestas">Colección de usuarios y tupla de propuestas y preInstrucciones</param>
        /// <param name="estadoResolucion">Estado de las respuestas</param>
        private void EnviarEmailPropuestaCreacionRespuesta(Dictionary<int, Dictionary<int, int>> usuariosPropuestas, bool estadoResolucion, bool esRespuestaMasiva)
        {
            var usuariosDestinatarios = usuariosPropuestas.Select(x => x.Key).Distinct().ToList();
            const string subject = "Respuesta a Propuesta de creación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");

            if (estadoResolucion)
            {
                sb.Append("<p>Desde SIPROS ha sido respondida una(s) propuesta(s) de creación de las siguientes pre-instrucciones:</p>");
                foreach (var item in usuariosPropuestas)
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", SmaHelper.ObtenerInformacionUsuario(item.Key).NombreUsuario));
                    sb.Append("<ol>");
                    foreach (var tupleValue in item.Value)
                    {
                        int propuestaId = tupleValue.Key;
                        int preInstruccionId = tupleValue.Value;
                        var preInstruccion = preInstruccionRepository.Resumen(preInstruccionId);
                        sb.Append(String.Format("<li>Pre-Instrucción Id: {0} <ul>", preInstruccion.PreInstruccion.PreInstruccionId));
                        if (preInstruccion.Personas.Any())
                        {
                            sb.Append("<li>Titular(es)<ul>");
                            foreach (var persona in preInstruccion.Personas)
                                sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.UnidadesFiscalizables.Any())
                        {
                            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                            foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables)
                                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                            sb.Append("</ul></li>");
                        }
                        if (preInstruccion.Antecedentes.Any())
                        {
                            sb.Append("<li>Antecedente(s)<ul>");
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DFZ")))
                            {
                                sb.Append("<li>Informes de Fiscalización<ul>");
                                foreach (var informe in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DFZ")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("DEN")))
                            {
                                sb.Append("<li>Denuncias<ul>");
                                foreach (var denuncia in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("DEN")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("MP")))
                            {
                                sb.Append("<li>Medidas Provisionales<ul>");
                                foreach (var medidaProvisional in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("MP")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA")))
                            {
                                sb.Append("<li>Reportes de Seguimiento<ul>");
                                foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                                sb.Append("</ul></li>");
                            }
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ol>");
                }
            }
            else
            {
                sb.Append("<p>Desde SIPROS se ha(n) respondido la(s) siguiente(s) propuesta(s):</p>");
                foreach (var item in usuariosPropuestas)
                {
                    sb.Append(String.Format("<p><b>- {0}</b></p>", SmaHelper.ObtenerInformacionUsuario(item.Key).NombreUsuario));
                    sb.Append("<ol>");
                    foreach (var tupleValue in item.Value)
                    {
                        var propuesta = propuestaRepository.GetById(tupleValue.Key);
                        var propuestaDetelle = propuestaDetalleRepository.GetPropuestaDetalleByPropuestaId(tupleValue.Key);
                        var propuestaXml = SmaHelper.DeserializeXmlStringToObject<PropuestaDetalle>(propuestaDetelle.DetalleXml, "PropuestaDetalle");
                        var unidadesFiscalizables = propuestaXml.UnidadesFiscalizables;
                        var antecedentesSolicitud = propuestaXml.Antecedentes;
                        sb.Append(String.Format("<b>Propuesta Id: {0}</b>", tupleValue.Key));
                        sb.Append("<li>Encargados<ul>");
                        sb.Append(String.Format("<li>Instructor: <b>{0}</b></li>", propuestaXml.Titular));
                        sb.Append(String.Format("<li>Suplente: <b>{0}</b></li>", propuestaXml.Suplente));
                        sb.Append(String.Format("<li>Técnico: <b>{0}</b></li>", propuestaXml.Tecnico));
                        if (propuestaXml.TitularId != null)
                            usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.TitularId));
                        if (propuestaXml.SuplenteId != null)
                            usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.SuplenteId));
                        if (propuestaXml.TecnicoId != null)
                            usuariosDestinatarios.Add(Convert.ToInt32(propuestaXml.TecnicoId));
                        sb.Append("</ul></li>");
                        sb.Append("<ul>");
                        if (unidadesFiscalizables.Any())
                        {
                            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                            foreach (var unidadFiscalizable in unidadesFiscalizables)
                                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                            sb.Append("</ul></li>");
                        }
                        if (antecedentesSolicitud.Any())
                        {
                            sb.Append("<li>Antecedente(s)<ul>");
                            if (antecedentesSolicitud.Any(a => a.Tipo.Equals("DFZ")))
                            {
                                sb.Append("<li>Informes de Fiscalización<ul>");
                                foreach (var informe in antecedentesSolicitud.Where(a => a.Tipo.Equals("DFZ")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (antecedentesSolicitud.Any(a => a.Tipo.Equals("DEN")))
                            {
                                sb.Append("<li>Denuncias<ul>");
                                foreach (var denuncia in antecedentesSolicitud.Where(a => a.Tipo.Equals("DEN")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (antecedentesSolicitud.Any(a => a.Tipo.Equals("MP")))
                            {
                                sb.Append("<li>Medidas Provisionales<ul>");
                                foreach (var medidaProvisional in antecedentesSolicitud.Where(a => a.Tipo.Equals("MP")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (antecedentesSolicitud.Any(a => a.Tipo.Equals("REQ")))
                            {
                                sb.Append("<li>Requerimientos de Ingreso<ul>");
                                foreach (var requerimientoIngreso in antecedentesSolicitud.Where(a => a.Tipo.Equals("REQ")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", requerimientoIngreso.Expediente));
                                sb.Append("</ul></li>");
                            }
                            if (antecedentesSolicitud.Any(a => a.Tipo.Equals("SSA")))
                            {
                                sb.Append("<li>Reportes de Seguimiento<ul>");
                                foreach (var reporteSeguimiento in antecedentesSolicitud.Where(a => a.Tipo.Equals("SSA")))
                                    sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                                sb.Append("</ul></li>");
                            }
                            sb.Append("</ul></li>");
                        }
                        sb.Append("</ul>");
                        if (!esRespuestaMasiva)
                            sb.Append(String.Format("<p>Detalle resolución: {0}</p>", propuesta.DetalleResolucion != null && propuesta.DetalleResolucion != string.Empty ? propuesta.DetalleResolucion : "Sin detalle"));
                    }
                    sb.Append("</ol>");
                }
            }
            var correosDestinatarios = new List<string>();
            foreach (var item in usuariosDestinatarios)
                correosDestinatarios.Add(SmaHelper.ObtenerInformacionUsuario(item).Email);
            sb.Append("<p>La respuesta fue realizada por: <b>" + SmaSeguridad.UserName + "</b>, indicando lo siguiente:</p>");
            sb.Append("<p>Respuesta: <b>" + ((estadoResolucion) ? "Aprobada" : "Rechazada") + "</b><br />");
            sb.Append("Fecha Respuesta: <b>" + DateTime.Today.ToShortDateString() + "</b><br />");
            if (esRespuestaMasiva)
                sb.Append("Detalle Respuesta: <b>" + ((estadoResolucion) ? "Aprobada masivamente" : "Rechazada masivamente") + "</b></p>");
            sb.Append("<p>Para visualizar los detalles de la(s) " + (estadoResolucion ? "pre-instrucción(es)" : "propuesta(s)") + " y/o dar una respuesta, ir al SIPROS.");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(", ", correosDestinatarios.ToList());
            var cc = SmaHelper.ObtenerCorreoJefatura();
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc);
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
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                        {
                            sb.Append("<li>Reportes de Seguimiento<ul>");
                            foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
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
                if (!string.IsNullOrEmpty(antecedenteXml))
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

                return new List<Models.Xml.Antecedente>();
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
                    _preInstruccionService.RegistrarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro, SmaSeguridad.UserId); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                    IngresarPreInstruccionInstructor(item, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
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
                        _preInstruccionService.RegistrarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro, SmaSeguridad.UserId); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
                        IngresarPreInstruccionInstructor(item, Functions.GetValorInt(agrupacionEncargado.TitularId), Functions.GetValorInt(agrupacionEncargado.SuplenteId), Functions.GetValorInt(agrupacionEncargado.TecnicoId)); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                    }
                    else // Caso contrario.
                    {
                        var preInstruccion = preInstruccionRepository.GetById(item); // Se obtiene un registro de la tabla PreInstruccion.
                        preInstruccion.PreInstruccionEstadoId = (byte)EnumPreInstruccionEstado.EnCurso; // Se asocia el estado de la pre-instrucción.
                        preInstruccion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
                        _preInstruccionService.RegistrarPreInstruccionFecha(item, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro, SmaSeguridad.UserId); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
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
                    _preInstruccionService.RegistrarPreInstruccionFecha(item.PreInstruccionId, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro, SmaSeguridad.UserId); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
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
                        _preInstruccionService.RegistrarPreInstruccionFecha(item.PreInstruccionId, (byte)EnumPreInstruccionTipoFecha.AgrupacionPreInstruccion, preInstruccion.FechaRegistro, SmaSeguridad.UserId); // Se ingresa la fecha del registro de agrupación de pre-instrucción.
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
                    if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                    {
                        sb.Append("<li>Reportes de Seguimiento<ul>");
                        foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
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
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                        {
                            sb.Append("<li>Reportes de Seguimiento<ul>");
                            foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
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
                    case "SSA":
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
                if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            if (listadoAntecedente.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento.
            {
                sb.Append("<li>Reportes de Seguimiento<ul>");
                foreach (var reporteSeguimiento in listadoAntecedente.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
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
                        if (preInstruccion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                        {
                            sb.Append("<li>Reportes de Seguimiento<ul>");
                            foreach (var reporteSeguimiento in preInstruccion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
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
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Función que retorna el encabezado del memorandum de la propuesta masiva de devolución.
        /// </summary>
        /// <param name="encabezadoXml">String que contiene el xml del encabezado de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public Models.Xml.EncabezadoMemorandum ObtenerEncabezadoPreInstruccionPropuestaDevolucion(string encabezadoXml)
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
        public static IList<Models.Xml.ParrafoMemorandum> ObtenerParrafoPreInstruccionPropuestaDevolucion(string antecedenteXml)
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

        /// <summary>
        /// Genera y guarda el memorándum que designa fiscal instructor de los casos de ruido en el expediente de la pre-instrucción
        /// </summary>
        /// <param name="preInstruccion">DTO que contiene la información de la pre-instrucción</param>
        /// <param name="fechaApruebaPropuesta">Fecha de aprobación de la propuesta</param>
        /// <returns></returns>
        private async Task<Boolean> GuardarMemoDesignaFiscalInstructorRuidoAsync(PreInstruccionDto preInstruccion, DateTime fechaApruebaPropuesta)
        {
            var resp = true;
            if (preInstruccion.FlujoRuido)
                resp = await _preInstruccionService.GuardarMemoDesignaFiscalInstructorAsync(preInstruccion.PreInstruccionId, fechaApruebaPropuesta, SmaSeguridad.UserId);
            return resp;
        }
        #endregion

        #region MetodosDevolucion
        public PartialViewResult _PropuestaMasiva(int id)
        {
            try
            {
                var cargosSancion = new List<int>() { (int)EnumCargo.JefeDivisionDeSancionYCumplimiento };
                var listadoRemitentes = ObtenerOrganigramaPorElementoYCargo((int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento, cargosSancion);

                var cargosFiscalizacion = new List<int>() { (int)EnumCargo.JefeDivisionDeFiscalizacion, (int)EnumCargo.JefeOficinaRegional };
                var listadoDestinatarios = ObtenerOrganigramaPorElementoYCargo((int)EnumOrganigramaElemento.DivisiónFiscalización, cargosFiscalizacion);

                var listadoSistemaDestino = new List<SelectListItem>
                {
                    new SelectListItem() {Value = ((int) EnumSistema.Sisfa).ToString(), Text = "DFZ", Selected = true},
                    new SelectListItem() {Value = ((int) EnumSistema.Sif).ToString(), Text = "FCL"}
                };

                ViewBag.PreInstruccionId = id;
                ViewBag.PropuestaOrigen = (int)EnumPropuestaOrigen.PreInstruccion;
                ViewBag.PropuestaTipo = (int)EnumPropuestaTipo.PropuestaDerivacion;

                ViewBag.ddlSistemaDestino = listadoSistemaDestino;
                ViewBag.ddlDestinatario = new MultiSelectList(listadoDestinatarios, "Value", "Text", "Group.Name");
                ViewBag.ddlRemitente = new MultiSelectList(listadoRemitentes, "Value", "Text");

                ViewBag.SistemaId = Functions.ObtenerSistemaId();
                ViewBag.SistemaDefectoId = (int) EnumSistema.Sisfa;

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        [HttpPost, ValidateInput(false)]
        public async Task<JsonResult> PropuestaMasiva(FormCollection formCollection)
        {
            try
            {
                var preInstruccionId = await GenerarPropuestaDevolucion(formCollection);
                var result = new { Success = "True", PreInstruccionId = preInstruccionId };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<PartialViewResult> _DocumentoDevolucion(int id = 0, string textoPorDefecto = "")
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();

                var propuesta = rPropuesta.Resumen(id) ?? new DataTransferObject.Model.Propuesta();

                ViewBag.TextoPorDefecto = textoPorDefecto;
                ViewBag.Encabezado = ObtenerEncabezadoPropuestaDevolucion(propuesta.PropuestaDerivacion?.FirstOrDefault()?.EncabezadoXml);
                ViewBag.Parrafo = ObtenerParrafoPropuestaDevolucion(propuesta.PropuestaDerivacion?.FirstOrDefault()?.ParrafoXml);
                ViewBag.Motivo = ObtenerMotivoPropuestaDevolucion(propuesta.PropuestaDerivacion?.FirstOrDefault()?.MotivoXml);

                return PartialView(propuesta);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        /// <summary>
        /// Función que retorna el nombre del cargo de una jefatura dependiendo del género de la persona
        /// </summary>
        /// <param name="generoId">Identificador del género de la persona</param>
        /// <param name="nombreCargo">Nombre del cargo</param>
        /// <returns></returns>
        private String ObtenerCargoJefaturaPorGenero(int? generoId, string nombreCargo)
        {
            if (generoId == (int)EnumGenero.Femenino)
                nombreCargo = nombreCargo.Replace("Jefe", "Jefa");
            return nombreCargo;
        }

        /// <summary>
        /// Función que retorna la jefatura y el subrogante de un elemento determinado para cargarse en un dropdownlist.
        /// </summary>
        /// <param name="elementoId"></param>
        /// <param name="cargos"></param>
        /// <returns></returns>
        private List<SelectListItem> ObtenerOrganigramaPorElementoYCargo(int elementoId, List<int> cargos)
        {
            var listadoCargos = new List<SelectListItem>();

            var elementos = Organigrama.ObtenerOrganigramaPorOrganigramaElemento(elementoId) ?? new List<LibreriaBaseSma.OrganigramaService.Organigrama>();
            var elementosFiltrados = elementos.Where(e => e.CargoId != null && cargos.Contains((int)e.CargoId)).ToList();

            foreach (var organigrama in elementosFiltrados)
            {
                var jefatura = LibreriaBaseSma.Servicios.Persona.GetPersonaById(organigrama.PersonaId);
                if (jefatura != null)
                    listadoCargos.Add(new SelectListItem()
                    {
                        Value = $"{organigrama.PersonaId}|{organigrama.CargoId}|{ObtenerCargoJefaturaPorGenero(jefatura.GeneroId, organigrama.CargoNombre)}|Titular",
                        Text = organigrama.NombreCompleto2,
                        Group = new SelectListGroup() { Name = organigrama.ElementoNombre }
                    });

                if (organigrama.RutOriginal.ToUpper() != organigrama.SubroganteRutOriginal.ToUpper())
                {
                    var subrogante = organigrama.SubrogantePersonaId != null ? LibreriaBaseSma.Servicios.Persona.GetPersonaById((int)organigrama.SubrogantePersonaId) : null;
                    if (subrogante != null)
                        listadoCargos.Add(new SelectListItem()
                        {
                            Value = $"{organigrama.SubrogantePersonaId}|{organigrama.CargoId}|{ObtenerCargoJefaturaPorGenero(subrogante?.GeneroId, organigrama.CargoNombre)}|Subrogante",
                            Text = $"{organigrama.SubroganteNombreCompleto2} (S)",
                            Group = new SelectListGroup() { Name = organigrama.ElementoNombre }
                        });
                }
            }

            return listadoCargos;
        }

        [AnonimoSma, HttpPost]
        public JsonResult ObtenerOrganigramaPorElementoYCargo(int sistemaId)
        {
            var elementoId = 0;
            var cargos = new List<int>();
            switch (sistemaId)
            {
                case (int)EnumSistema.Sif:
                    elementoId = (int)EnumOrganigramaElemento.DivisiónFiscalía;
                    cargos.Add((int)EnumCargo.JefeDivisionDeFiscalia);
                    break;
                case (int)EnumSistema.Sipros:
                    elementoId = (int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento;
                    cargos.Add((int)EnumCargo.JefeDivisionDeSancionYCumplimiento);
                    break;
                default:
                    elementoId = (int)EnumOrganigramaElemento.DivisiónFiscalización;
                    cargos.AddRange(new List<int>() { (int)EnumCargo.JefeDivisionDeFiscalizacion, (int)EnumCargo.JefeOficinaRegional });
                    break;
            }

            var listadoCargos = ObtenerOrganigramaPorElementoYCargo(elementoId, cargos);

            var data = new { Success = "True", listadoCargos };
            return Json(data);
        }

        /// <summary>
        /// Método que se encarga de realizar una propuesta de devolución de procesos de fiscalización.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private async Task<int> GenerarPropuestaDevolucion(FormCollection formCollection)
        {
            IMotivoDevolucion rMotivoDevolucion = new RMotivoDevolucion();

            var sistemaId = Functions.ObtenerSistemaId();
            byte sistemaDestinoId = formCollection["ddlSistemaDestino"] == string.Empty ? Convert.ToByte(0) : Convert.ToByte(formCollection["ddlSistemaDestino"]);

            var tipoPublicacionId = int.Parse(formCollection["hdnTipoPublicacionId"]);
            var antecedenteTipoId = (int)EnumAntecedenteTipo.PreInstruccion;

            var preInstruccionId = int.Parse(formCollection["hdnPreInstruccionId"]);
            var propuestaOrigen = int.Parse(formCollection["hdnPropuestaOrigenId"]);
            var propuestaTipo = int.Parse(formCollection["hdnPropuestaTipoId"]);

            var materia = formCollection["hdnMateriaDevolucion"].Trim();
            var antecedente = formCollection["hdnAntecedenteDevolucion"].Trim();
            var parrafos = formCollection["hdnContenidoParrafos"].Trim();

            var motivoDevolucion = formCollection["ddlMotivoDevolucion"].ToString().Split(',').Select(int.Parse).ToList();
            var propuestaDetalle = formCollection["txtPropuestaDetalle"].Trim();
            var motivoDerivacion = formCollection["txtMotivoDerivacion"].Trim();

            var encabezadoXml = new EncabezadoMemorandum();
            var parrafosXml = new ParrafoMemorandumCollection();
            var motivosXml = new MotivoMemorandumCollection();

            var destinatarioElementoId = ObtenerElementoSegunSistemaId(Convert.ToByte(sistemaDestinoId));

            var destinatario = ObtenerPersonaMemorandum(destinatarioElementoId, formCollection["hdnDestinatario"].Trim());
            var remitente = ObtenerPersonaMemorandum((int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento, formCollection["hdnRemitente"].Trim());

            var motivosDevolucion = await rMotivoDevolucion.GetMotivoDevolucionBySistemaId(sistemaId, sistemaDestinoId, tipoPublicacionId);
            var motivos = motivosDevolucion.Where(md => motivoDevolucion.Contains(md.DevolucionMotivoId)).Select(md=>md.GlosaDevolucionMotivo).ToList() ?? new List<string>();

            GenerarXmlEncabezadoMemorandum(encabezadoXml, materia, antecedente, destinatario, remitente);
            GenerarXmlParrafoMemorandum(parrafosXml, parrafos);
            GenerarXmlMotivoMemorandum(motivosXml, motivos);

            var propuesta = IngresarPropuesta(propuestaDetalle, propuestaOrigen, propuestaTipo);
            IngresarMotivoDevolucion(propuesta.PropuestaId, motivoDevolucion);
            IngresarPropuestaDerivacion(propuesta.PropuestaId, motivoDerivacion, encabezadoXml, parrafosXml, motivosXml, sistemaDestinoId);
            IngresarPropuestaAntecedente(propuesta.PropuestaId, antecedenteTipoId, preInstruccionId, true);

            foreach (var item in ObtenerProcesoFiscalizacionIdDisponibleDerivacion(preInstruccionId))
                IngresarPropuestaAntecedente(propuesta.PropuestaId, (int)EnumAntecedenteTipo.ProcesoFiscalizacion, item);

            EnviarCorreoElectronicoPropuestaDerivacion(propuesta.PropuestaId, sistemaDestinoId);

            return preInstruccionId;
        }

        /// <summary>
        /// Función que permite obtener los procesos de fiscalización asociados a una pre-instrucción que se encuentran disponibles para realizar una derivación.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private IList<int> ObtenerProcesoFiscalizacionIdDisponibleDerivacion(int preInstruccionId)
        {
            IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente();
            var listadoAntecedenteId = preInstruccionAntecedenteRepository.ObtenerListadoAntecedenteId(preInstruccionId, (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización);
            var listadoProcesoFiscalizacionId = antecedenteRepository.GetProcesoFiscalizacionById(listadoAntecedenteId.ToList()).Where(e => e.EstadoId == (int)EnumProcesoFiscalizacionEstado.DerivadoSancion).Select(e => e.AntecedenteId);
            return listadoProcesoFiscalizacionId.ToList();
        }

        /// <summary>
        /// Función que genera un objeto PersonaMemorandum con información del titular o subrogante de una división determinada.
        /// </summary>
        /// <param name="elementoId">Identificador elemento del organigrama.</param>
        /// <param name="idPersona">Identificador de la persona</param>
        /// <returns></returns>
        private PersonaMemorandum ObtenerPersonaMemorandum(int elementoId, string idPersona)
        {
            var personaMemorandum = new PersonaMemorandum();

            int personaId;
            if (int.TryParse(idPersona, out personaId))
            {
                var elementos = Organigrama.ObtenerOrganigramaPorOrganigramaElemento(elementoId) ?? new List<LibreriaBaseSma.OrganigramaService.Organigrama>();
                var elementosFiltrados = elementos.Where(e => e.PersonaId == personaId || e.SubrogantePersonaId == personaId).ToList();

                foreach (var funcionario in elementosFiltrados)
                {
                    if (funcionario.PersonaId == personaId)
                    {
                        var jefatura = LibreriaBaseSma.Servicios.Persona.GetPersonaById(funcionario.PersonaId);
                        personaMemorandum.Nombre = funcionario.NombreCompleto2.ToUpper();
                        personaMemorandum.Cargo = ObtenerCargoJefaturaPorGenero(jefatura.GeneroId, funcionario.CargoNombre).ToUpper();
                        personaMemorandum.PersonaId = funcionario.PersonaId;
                    }
                    else if (funcionario.SubrogantePersonaId == personaId)
                    {
                        var subrogante = LibreriaBaseSma.Servicios.Persona.GetPersonaById((int)funcionario.SubrogantePersonaId);
                        personaMemorandum.Nombre = funcionario.SubroganteNombreCompleto2.ToUpper();
                        personaMemorandum.Cargo = ObtenerCargoJefaturaPorGenero(subrogante.GeneroId, funcionario.CargoNombre).ToUpper() + " (S)";
                        personaMemorandum.PersonaId = (int)funcionario.SubrogantePersonaId;
                    }
                }
            }

            return personaMemorandum;
        }

        /// <summary>
        /// Método que genera un xml con el encabezado de un memorándum.
        /// </summary>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <param name="materiaMemoranum">Materia del memorándum.</param>
        /// <param name="antecedenteMemorandum">Antecedente del memorándum</param>
        /// <param name="destinatarioMemorandum">Objeto PersonaMemorandum.</param>
        /// <param name="remitenteDestinatario">Objeto PersonaMemorandum.</param>
        private void GenerarXmlEncabezadoMemorandum(EncabezadoMemorandum encabezadoMemorandum, string materiaMemoranum, string antecedenteMemorandum, PersonaMemorandum destinatarioMemorandum, PersonaMemorandum remitenteDestinatario)
        {
            try
            {
                encabezadoMemorandum.Destinatario = destinatarioMemorandum.Nombre;
                encabezadoMemorandum.CargoDestinatario = destinatarioMemorandum.Cargo;
                SmaUsuario usuarioDestinatario = AutenticacionSma.SmaSeguridad.ObtenerUsuarioPorPersonaId(destinatarioMemorandum.PersonaId);
                if (usuarioDestinatario != null)
                {
                    encabezadoMemorandum.DestinatarioId = usuarioDestinatario.UsuarioId;
                }
                else
                {
                    throw new Exception("Destinatario no encontrado.");
                }

                encabezadoMemorandum.Remitente = remitenteDestinatario.Nombre;
                encabezadoMemorandum.CargoRemitente = remitenteDestinatario.Cargo;
                SmaUsuario usuarioRemitente = AutenticacionSma.SmaSeguridad.ObtenerUsuarioPorPersonaId(remitenteDestinatario.PersonaId);
                if (usuarioRemitente != null)
                {
                    encabezadoMemorandum.RemitenteId = usuarioRemitente.UsuarioId;
                }
                else
                {
                    throw new Exception("Remintente no encontrado.");
                }
                encabezadoMemorandum.Materia = materiaMemoranum;
                encabezadoMemorandum.Antecedente = antecedenteMemorandum;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que genera un xml con los parrafos del memorándum.
        /// </summary>
        /// <param name="parrafoMemorandumCollection">Colección que contiene los parrafos del documento de memorándum.</param>
        /// <param name="parrafos">Contiene todos los valores enviados por el formulario</param>
        private void GenerarXmlParrafoMemorandum(ParrafoMemorandumCollection parrafoMemorandumCollection, string parrafos)
        {
            var i = 1;
            var parrafoSplit = parrafos.Split('|');

            foreach (var parrafo in parrafoSplit)
            {
                var parrafoMemorandum = new ParrafoMemorandum
                {
                    Numero = i.ToString(),
                    Texto = parrafo,
                    Tipo = SmaHelper.ContainsHTML(parrafo) ? "H" : "P"
                };

                parrafoMemorandumCollection.Add(parrafoMemorandum);
                i++;
            }
        }

        /// <summary>
        /// Método que genera un xml con los motivos de devolución del memorándum.
        /// </summary>
        /// <param name="motivosXml">Colección que contiene los motivos del documento de memorándum.</param>
        /// <param name="motivos">Contiene todos los valores enviados por el formulario</param>
        private void GenerarXmlMotivoMemorandum(MotivoMemorandumCollection motivoMemorandumCollection, List<string> motivos)
        {
            foreach (var motivo in motivos)
            {
                var motivoMemorandum = new MotivoMemorandum
                {
                    Texto = motivo.Trim()
                };

                motivoMemorandumCollection.Add(motivoMemorandum);
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDetalle"></param>
        /// <param name="propuestaOrigen"></param>
        /// <param name="propuestaTipo"></param>
        /// <returns></returns>
        private PropuestaDto IngresarPropuesta(string propuestaDetalle, int propuestaOrigen, int propuestaTipo)
        {
            IPropuesta rPropuesta = new RPropuesta();

            var propuesta = new PropuestaDto
            {
                PropuestaTipoId = propuestaTipo,
                PropuestaOrigenId = propuestaOrigen,
                FechaRegistro = DateTime.Now,
                PropuestaDetalle = propuestaDetalle,
                ResponsableUsuarioId = SmaSeguridad.UserId,
                EstadoRegistroId = true
            };

            propuesta = rPropuesta.Add(propuesta);

            return propuesta;
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PropuestaMotivo.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta.</param>
        /// <param name="motivosDevolucion">Motivo de devolución de la propuesta</param>
        private void IngresarMotivoDevolucion(int propuestaId, List<int> motivosDevolucion)
        {
            IPropuestaMotivo rPropuestaMotivo = new RPropuestaMotivo();

            foreach (var devolucionMotivoId in motivosDevolucion)
            {
                var propuestaMotivo = new PropuestaMotivoDto
                {
                    PropuestaId = propuestaId,
                    DevolucionMotivoId = devolucionMotivoId,
                    FechaRegistro = DateTime.Now,
                    EstadoRegistroId = true,
                    UsuarioId = SmaSeguridad.UserId
                };

                rPropuestaMotivo.Add(propuestaMotivo);
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PropuestaDerivacion.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta.</param>
        /// <param name="motivoDerivacion">Motivo de la derivación de la propuesta.</param>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <param name="parrafoMemorandumCollection">Objeto ParrafoMemorandumCollection.</param>
        private void IngresarPropuestaDerivacion(int propuestaId, string motivoDerivacion, EncabezadoMemorandum encabezadoMemorandum, ParrafoMemorandumCollection parrafoMemorandumCollection, MotivoMemorandumCollection motivoMemorandumCollection, byte sistemaDestinoId)
        {
            IPropuestaDerivacion rPropuestaDerivacion = new RPropuestaDerivacion();

            var propuestaDerivacion = new PropuestaDerivacionDto
            {
                PropuestaId = propuestaId,
                MotivoDerivacion = motivoDerivacion,
                EncabezadoXml = encabezadoMemorandum.GetXml().InnerXml,
                ParrafoXml = parrafoMemorandumCollection.GetXml().InnerXml,
                MotivoXml = motivoMemorandumCollection.GetXml().InnerXml,
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = SmaSeguridad.UserId,
                SistemaDestinoId = sistemaDestinoId
            };

            rPropuestaDerivacion.Add(propuestaDerivacion);
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PropuestaAntecedente.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta.</param>
        /// <param name="antecedenteTipoId">Identificador del tipo de antecedente</param>
        /// <param name="antecedenteId">Identificador del antecedente</param>
        /// <param name="origen">Origen de la propuesta</param>
        private void IngresarPropuestaAntecedente(int propuestaId, int antecedenteTipoId, int antecedenteId, bool origen = false)
        {
            IPropuestaAntecedente rPropuestaAntecedente = new RPropuestaAntecedente();

            var propuestaAntecedente = new PropuestaAntecedenteDto()
            {
                PropuestaId = propuestaId,
                AntecedenteTipoId = antecedenteTipoId,
                AntecedenteId = antecedenteId,
                Origen = origen,
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = SmaSeguridad.UserId
            };

            rPropuestaAntecedente.Add(propuestaAntecedente);
        }

        /// <summary>
        /// Función que retorna el encabezado del memorandum de la propuesta masiva de devolución.
        /// </summary>
        /// <param name="encabezadoXml">String que contiene el xml del encabezado de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public Models.Xml.EncabezadoMemorandum ObtenerEncabezadoPropuestaDevolucion(string encabezadoXml)
        {
            if (!string.IsNullOrEmpty(encabezadoXml))
            {
                var doc = new XmlDocument();

                doc.LoadXml(encabezadoXml);
                return (from x in XDocument.Parse(doc.OuterXml).Elements("EncabezadoMemorandum")
                        select
                            new Models.Xml.EncabezadoMemorandum
                            {
                                Destinatario = Functions.GetValorString(Xml.GetValorElemento(x, "Destinatario")),
                                DestinatarioId = (int) Functions.GetValorInt(Xml.GetValorElemento(x, "DestinatarioId")),
                                CargoDestinatario = Functions.GetValorString(Xml.GetValorElemento(x, "CargoDestinatario")),
                                Remitente = Functions.GetValorString(Xml.GetValorElemento(x, "Remitente")),
                                RemitenteId = (int)Functions.GetValorInt(Xml.GetValorElemento(x, "RemitenteId")),
                                CargoRemitente = Functions.GetValorString(Xml.GetValorElemento(x, "CargoRemitente")),
                                Materia = Functions.GetValorString(Xml.GetValorElemento(x, "Materia")),
                                Antecedente = Functions.GetValorString(Xml.GetValorElemento(x, "Antecedente")),
                            }).SingleOrDefault();
            }

            return new EncabezadoMemorandum();
        }

        /// <summary>
        /// Función que retorna un listado de los parrafos asociados a la propuesta masiva de devolución.
        /// </summary>
        /// <param name="parrafoXml">String que contiene el xml de los parrafos de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public static IList<Models.Xml.ParrafoMemorandum> ObtenerParrafoPropuestaDevolucion(string parrafoXml)
        {
            if (!string.IsNullOrEmpty(parrafoXml))
            {
                var doc = new XmlDocument();

                doc.LoadXml(parrafoXml); // Se lee el xml de los parrafos de la propuesta masiva de devolución.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("ParrafoMemorandumCollection").Elements("ParrafoMemorandum")
                        select
                            new Models.Xml.ParrafoMemorandum
                            {
                                Tipo = Functions.GetValorString(Xml.GetValorElemento(x, "Tipo")), // Se obtiene el tipo de de parrafo.
                                Texto = Functions.GetValorString(Xml.GetValorElemento(x, "Texto")), // Se obtiene el texto del parrafo.
                                Numero = Functions.GetValorString(Xml.GetValorElemento(x, "Numero")), // Se obtiene el número del parrafo.
                            }).ToList();
            }
            else
            {
                return new List<ParrafoMemorandum>();
            }
        }

        /// <summary>
        /// Función que retorna un listado de los motivos asociados a la propuesta masiva de devolución.
        /// </summary>
        /// <param name="motivoXml">String que contiene el xml de los motivos de la propuesta masiva de devolución.</param>
        /// <returns></returns>
        public static IList<Models.Xml.MotivoMemorandum> ObtenerMotivoPropuestaDevolucion(string motivoXml)
        {
            if (!string.IsNullOrEmpty(motivoXml))
            {
                var doc = new XmlDocument();

                doc.LoadXml(motivoXml); // Se lee el xml de los parrafos de la propuesta masiva de devolución.
                return (from x in XDocument.Parse(doc.OuterXml).Elements("MotivoMemorandumCollection").Elements("MotivoMemorandum")
                        select
                            new Models.Xml.MotivoMemorandum
                            {
                                Texto = Functions.GetValorString(Xml.GetValorElemento(x, "Texto")), // Se obtiene el texto del motivo.
                            }).ToList();
            }
            else
            {
                return new List<MotivoMemorandum>();
            }
        }

        private String DestinoDerivacion(int sistemaId)
        {
            var destino = string.Empty;
            switch (sistemaId)
            {
                case (int)EnumSistema.Sisfa:
                    destino = "DFZ";
                    break;
                case (int)EnumSistema.Sif:
                    destino = "DJU";
                    break;
            }
            return destino;
        }

        /// <summary>
        /// Función que permite enviar un correo a jefatura por una nueva propuesta de derivación generada
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta</param>
        /// <param name="sistemaDestinoId">Identificador del sistema de destino</param>
        private void EnviarCorreoElectronicoPropuestaDerivacion(int propuestaId, int sistemaDestinoId)
        {
            const string subject = "Propuesta de Derivación - SIPROS";
            var sb = new StringBuilder();

            IPropuesta rPropuesta = new RPropuesta();

            var propuesta = rPropuesta.Resumen(propuestaId) ?? new DataTransferObject.Model.Propuesta();
            var procesoFiscalizacionId = propuesta.PropuestaAntecedente.Where(a => !a.Origen && a.AntecedenteTipoId == (int)EnumAntecedenteTipo.ProcesoFiscalizacion).Select(a => a.AntecedenteId).ToList();
            var listadoProcesoFiscalizacion = antecedenteRepository.GetProcesoFiscalizacionById(procesoFiscalizacionId);

            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS ha sido generada un propuesta de derivación con la siguiente información:</p>");
            sb.Append("<p>Destino: <b>" + DestinoDerivacion(sistemaDestinoId) + "</b></p>");
            if (listadoProcesoFiscalizacion != null && listadoProcesoFiscalizacion.Any())
            {
                sb.Append("<p><Proceso(s) de Fiscalización: ");
                sb.Append("<ul>");
                foreach(var procesoFiscalizacion in listadoProcesoFiscalizacion)
                {
                    sb.Append($"<li>{procesoFiscalizacion.Expediente}</li>");
                }
                sb.Append("</ul></p>");
            }
            sb.Append("<p>Analista: <b>" + SmaSeguridad.UserName + "</b></p>");
            sb.Append("<p>Detalle Propuesta: <b>" + propuesta.PropuestaDetalle + "</b></p>");
            sb.Append("<p>Para revisar los detalles de la propuesta y/o dar una respuesta, ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("PreInstruccionRespuesta", "Propuesta", new { id = propuestaId }) + "'>aquí</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p>");
            sb.Append("</td></tr>");

            var to = SmaHelper.ObtenerCorreoJefatura();
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to);
        }

        private static int ObtenerElementoSegunSistemaId(int sistemaDestinoId)
        {
            int destinatarioElementoId = 0;
            switch (sistemaDestinoId)
            {
                case (int)EnumSistema.Sisfa:
                    destinatarioElementoId = (int)EnumOrganigramaElemento.DivisiónFiscalización;
                    break;
                case (int)EnumSistema.Sif:
                    destinatarioElementoId = (int)EnumOrganigramaElemento.DivisiónFiscalía;
                    break;
                case (int)EnumSistema.Sipros:
                    destinatarioElementoId = (int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento;
                    break;
                default:
                    break;
            }

            return destinatarioElementoId;
        }
        #endregion

        #region RespuestaDerivacion
        [HttpPost]
        public async Task<JsonResult> RespuestaMasiva(List<int> propuestaAprobada, List<int> propuestaRechazada)
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();

                if (propuestaRechazada?.Any() ?? false)
                {
                    foreach (var propuestaId in propuestaRechazada)
                    {
                        var propuestaDto = rPropuesta.GetById(propuestaId);

                        propuestaDto.FechaResolucion = DateTime.Now;
                        propuestaDto.DetalleResolucion = "Rechazado masivamente";
                        propuestaDto.ResolucionUsuarioId = SmaSeguridad.UserId;
                        propuestaDto.Resolucion = false;

                        rPropuesta.Update(propuestaDto);

                        await NotificacionRespuestaPropuesta(propuestaId);
                    }
                }

                if (propuestaAprobada?.Any() ?? false)
                {
                    await AprobacionMasiva(propuestaAprobada, "Aprobado masivamente", SmaSeguridad.UserId);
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

        [HttpPost, ValidateInput(false)]
        public async Task<JsonResult> AprobacionMasiva(List<int> propuestasId, string detalle, int usuarioId)
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();
                List<bool> aprobaciones = new List<bool>();

                foreach (var propuestaId in propuestasId)
                {
                    var numeroMemorandum = await rPropuesta.ObtenerNumeroMemorandum((int)EnumMemorandumTipo.MemorandumDerivacion, DateTime.Now.Year);
                    var propuesta = rPropuesta.Resumen(propuestaId) ?? new DataTransferObject.Model.Propuesta();
                    var encabezado = ObtenerEncabezadoPropuestaDevolucion(propuesta.PropuestaDerivacion?.FirstOrDefault()?.EncabezadoXml);
                    var parrafos = ObtenerParrafoPropuestaDevolucion(propuesta.PropuestaDerivacion?.FirstOrDefault()?.ParrafoXml);
                    var preInstruccionId = propuesta.PropuestaAntecedente.Where(p => p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.PreInstruccion).Select(p => p.AntecedenteId).FirstOrDefault();
                    SmaHelper.CrearCarpetaExpedientePreInstruccion(preInstruccionId);
                    var enviarPropuesta = await rPropuesta.EnviarPropuesta(propuesta, encabezado, parrafos, numeroMemorandum, usuarioId);

                    if (enviarPropuesta)
                    {
                        var propuestaDto = rPropuesta.GetById(propuestaId);
                        propuestaDto.FechaResolucion = DateTime.Now;
                        propuestaDto.DetalleResolucion = detalle;
                        propuestaDto.ResolucionUsuarioId = SmaSeguridad.UserId;
                        propuestaDto.Resolucion = true;
                        rPropuesta.Update(propuestaDto);
                        await rPropuesta.SumarNumeroMemorandum(numeroMemorandum, DateTime.Now.Year, preInstruccionId, (int)EnumMemorandumOrigen.PreInstruccion, (int)EnumMemorandumTipo.MemorandumDerivacion, usuarioId);
                        await NotificacionRespuestaPropuesta(propuesta.PropuestaId);
                    }

                    aprobaciones.Add(enviarPropuesta);
                }

                var resultado = aprobaciones.Count() == aprobaciones.Count(c => c);

                return Json(resultado, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<bool> NotificacionRespuestaPropuesta(int propuestaId)
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();

                var response = false;
                var propuesta = rPropuesta.Resumen(propuestaId) ?? new DataTransferObject.Model.Propuesta();
                var rutaEmailUser = Functions.ObtenerValorAppSettings("GetEmailUser");
                var preInstruccionId = propuesta.PropuestaAntecedente.FirstOrDefault(p => p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.PreInstruccion).AntecedenteId;
                var procesoFiscalizacionId = propuesta.PropuestaAntecedente.Where(p => !p.Origen && p.AntecedenteTipoId == (int)EnumAntecedenteTipo.ProcesoFiscalizacion).Select(p => p.AntecedenteId).ToList();
                var listadoProcesoFiscalizacion = antecedenteRepository.GetProcesoFiscalizacionById(procesoFiscalizacionId);
                var sistemaDestinoId = propuesta.PropuestaDerivacion?.FirstOrDefault()?.SistemaDestinoId ?? 0;
                var sistemaOrigenId = (int)EnumSistemaSma.Sipros;
                var preInstruccion = preInstruccionRepository.Resumen(preInstruccionId);

                var accionPropuesta = (propuesta.Resolucion ?? false) ? "Aprobada" : "Rechazada";
                var subject = $"{((propuesta.Resolucion ?? false) ? "Aprobación" : "Rechazo")} de Propuesta de Derivación - SIPROS";

                #region Resolutor Propuesta
                dynamic resolutor = await SmaHelper.ConsumeGetRestService<dynamic>(Functions.ObtenerValorAppSettings("GetUserInformation") + propuesta.ResolucionUsuarioId);
                string nombreResolutor = resolutor["nombreCompleto"] != null ? Functions.CambiarPrimeraLetraMayusculaPorPalabra(Convert.ToString(resolutor["nombreCompleto"])) : string.Empty;
                #endregion

                #region CorreosConCopia
                List<string> copia = new List<string>();

                string pathAdminOrigen = string.Format(rutaEmailUser, sistemaOrigenId, "&&", (int)EnumPerfil.Jefatura);
                string[] adminsOrigen = await SmaHelper.ConsumeGetRestService<string[]>(pathAdminOrigen);
                if (adminsOrigen != null)
                    copia.AddRange(adminsOrigen.ToList());
                copia = copia.Distinct().ToList();
                string cc = Functions.DevolverTextoAnidado(copia, ",");
                #endregion

                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccion.Encargado.TitularId, preInstruccion.Encargado.SuplenteId, preInstruccion.Encargado.TecnicoId)).ToList();
                var mailDestinatario = string.Join(", ", listadoUsuario.Select(u => u.Email).Distinct());

                if (!string.IsNullOrEmpty(mailDestinatario))
                {
                    var sb = new StringBuilder();
                    sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                    sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                    sb.Append("<p>Desde SIPROS ha sido respondida una propuesta de derivación de la siguiente pre-instrucción:</p>");
                    sb.Append($"<b>Pre-Instrucción Id: {preInstruccionId}</b><ul>");
                    if (preInstruccion.Personas.Any())
                    {
                        sb.Append("<li>Titular(es)<ul>");
                        foreach (var persona in preInstruccion.Personas)
                            sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                        sb.Append("</ul></li>");
                    }
                    if (preInstruccion.UnidadesFiscalizables.Any())
                    {
                        sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                        foreach (var unidadFiscalizable in preInstruccion.UnidadesFiscalizables)
                            sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                        sb.Append("</ul></li>");
                    }
                    sb.Append("</ul>");
                    if (listadoProcesoFiscalizacion != null && listadoProcesoFiscalizacion.Any())
                    {
                        sb.Append("<p><Proceso(s) de Fiscalización: ");
                        sb.Append("<ul>");
                        foreach (var procesoFiscalizacion in listadoProcesoFiscalizacion)
                        {
                            sb.Append($"<li>{procesoFiscalizacion.Expediente}</li>");
                        }
                        sb.Append("</ul></p>");
                    }
                    sb.Append("<p>Destino: <b>" + DestinoDerivacion(sistemaDestinoId) + "</b></p>");
                    sb.Append($"<p>La respuesta fue realizada por: <b>{nombreResolutor}</b>, indicando lo siguiente:</p>");
                    sb.Append($"<p>Respuesta: <b>{accionPropuesta}</b><br />");
                    sb.Append($"Fecha Respuesta: <b>{DateTime.Now.ToShortDateString()}</b><br />");
                    sb.Append($"Detalle Respuesta: <b>{propuesta.DetalleResolucion}</b></p>");
                    sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                    sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                    sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                    sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");

                    var correoDto = new CorreoDTO
                    {
                        idSistema = sistemaOrigenId,
                        subject = subject,
                        to = mailDestinatario,
                        cc = cc,
                        mensaje = sb.ToString()
                    };

                    response = await SmaHelper.ConsumePostRestService<bool>(Functions.ObtenerValorAppSettings("SendEmailAsync"), correoDto);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public async Task<JsonResult> Respuesta(int hdnPropuesta, int hdnActividadAdministrativaId, bool rdoResolucion, string txtDetalle)
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();

                var propuestaDto = rPropuesta.GetById(hdnPropuesta);

                propuestaDto.FechaResolucion = DateTime.Now;
                propuestaDto.DetalleResolucion = txtDetalle;
                propuestaDto.ResolucionUsuarioId = SmaSeguridad.UserId;
                propuestaDto.Resolucion = rdoResolucion;

                rPropuesta.Update(propuestaDto);

                await NotificacionRespuestaPropuesta(hdnPropuesta);
                return Json(hdnActividadAdministrativaId, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Respuesta(int id = 0)
        {
            try
            {
                IPropuesta rPropuesta = new RPropuesta();
                var propuesta = rPropuesta.Resumen(id) ?? new DataTransferObject.Model.Propuesta();
                if (propuesta.PropuestaId == 0)
                {
                    TempData["Error"] = "No existen registros de la propuesta en el sistema.";
                    return View("Error");
                }
                if (propuesta.Resolucion != null)
                {
                    TempData["Error"] = "La propuesta ya ha sido respondida. Favor de ver el detalle en el sistema.";
                    return View("Error");
                }
                var preInstruccionId = propuesta.PropuestaAntecedente.FirstOrDefault(pa => pa.AntecedenteTipoId == (int)EnumAntecedenteTipo.PreInstruccion)?.AntecedenteId ?? 0;
                ViewBag.Propuesta = propuesta;
                ViewBag.PreInstruccionId = preInstruccionId;
                ViewBag.Usuario = SmaSeguridad.ObtenerUsuario(new List<int>() { propuesta.ResponsableUsuarioId }).FirstOrDefault() ?? new SmaUsuario();
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }
        #endregion
    }
}