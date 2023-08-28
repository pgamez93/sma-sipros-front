using System;
using System.IO;
using System.Web;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Sipros.Services;
using iTextSharp.text;
using AutenticacionSma;
using Sipros.Models.Enum;
using System.Diagnostics;
using iTextSharp.text.pdf;
using System.Configuration;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using Sipros.Models.Repository;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using DataTransferObject.General;
using AutenticacionSma.Models.ViewModel;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de los Procedimientos Sancionatorios.
    /// </summary>
    [AccesoSma]
    public class ProcesoSancionController : Controller
    {
        #region Propiedades
        private readonly ICommonService _commonService;
        private readonly IModeloSancionService _modeloSancionService;
        private readonly IProcesoSancionService _procesoSancionService;

        private IRuidos ruidos = new RRuidos();
        private ISpdc servicioSpdc = new RSpdc();
        private IPropuesta propuestaRepository = new RPropuesta();
        private INotificacion notificacionRepository = new RNotificacion();
        private IPropuestaDetalle rPropuestaDetalle = new RPropuestaDetalle();
        private IModeloSancion modeloSancionRepository = new RModeloSancion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        private IProcesoSancionHecho procesoSancionHechoRepository = new RProcesoSancionHecho();
        private IProcesoSancionFecha procesoSancionFechaRepository = new RProcesoSancionFecha();
        private IPropuestaAntecedente propuestaAntecedenteRepository = new RPropuestaAntecedente();
        private IProcesoSancionEstado procesoSancionEstadoRepository = new RProcesoSancionEstado();
        private IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion();
        private IPlanificacionProducto planificacionProductoRepository = new RPlanificaiconProducto();
        private IProcesoSancionDocumento procesoSancionDocumentoRepository = new RProcesoSancionDocumento();
        private IProcesoSancionAntecedente procesoSancionAntecedenteRepository = new RProcesoSancionAntecedente();
        private IProcesoSancionTipoDocumento procesoSancionTipoDocumentoRepository = new RProcesoSancionTipoDocumento();
        private IProcesoSancionTipoNotificacion procesoSancionTipoNotificacion = new RProcesoSancionTipoNotificacion();
        private IProcesoSancionAmpliacionPlazo procesoSancionAmpliacionPlazoRepository = new RProcesoSancionAmpliacionPlazo();
        #endregion

        public ProcesoSancionController(ICommonService commonService, IModeloSancionService modeloSancionService, IProcesoSancionService procesoSancionService)
        {
            _commonService = commonService;
            _modeloSancionService = modeloSancionService;
            _procesoSancionService = procesoSancionService;
        }

        #region ActionResult
        /// <summary>
        /// Función que retorna el buscador de procedimientos sancionatorios.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlInstrumento = new MultiSelectList(SmaHelper.FetchAllInstrumentoTipo(LibreriaBaseSma.Servicios.Instrumento.FetchAllInstrumentoTipo()), "InstrumentoTipoId", "Nombre"); // Se genera un dropdownlist con los tipos de instrumentos.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre"); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.ddlCategoria = new MultiSelectList(ListarCategoriaBuscador(), "Value", "Text"); // Se genera un dropdownlist de las categorías disponibles del buscador.
                ViewBag.ddlEstado = new MultiSelectList(procesoSancionEstadoRepository.FetchAll(), "ProcesoSancionEstadoId", "GlosaEstado"); // Se genera un dropdownlist con los estados de un procedimiento sancionatorio en DSC.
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
        /// Acción que retorna un listado de procedimientos sancionatorios que coincidan con los filtros de búsqueda enviados en el formulario.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        public ActionResult Resultado(FormCollection formCollection)
        {
            try
            {
                var buscadorNombre = !string.IsNullOrEmpty(formCollection["txtNombre"]) ? formCollection["txtNombre"].Trim() : null; // Se obtiene el nombre del titular o de la unidad fiscalizable descrita en el buscador.
                var buscadorUnidadFiscalizableId = !string.IsNullOrEmpty(formCollection["txtUnidadFiscalizableId"]) ? Convert.ToInt32(formCollection["txtUnidadFiscalizableId"].Trim()) : (int?)null; // Se obtiene el identificador de la unidad fiscalizable descrita en el buscador.
                var buscadorInstrumento = !string.IsNullOrEmpty(formCollection["ddlInstrumento"]) ? (int[])formCollection.GetValue("ddlInstrumento").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de los instrumentos filtrados en el buscador.
                var buscadorRegion = !string.IsNullOrEmpty(formCollection["ddlRegion"]) ? (int[])formCollection.GetValue("ddlRegion").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las regiones filtradas en el buscador.
                var buscadorComuna = !string.IsNullOrEmpty(formCollection["ddlComuna"]) ? (int[])formCollection.GetValue("ddlComuna").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las comunas filtradas en el buscador.
                var buscadorCategoria = !string.IsNullOrEmpty(formCollection["ddlCategoria"]) ? (int[])formCollection.GetValue("ddlCategoria").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las categorías filtradas en el buscador.
                var buscadorEstado = !string.IsNullOrEmpty(formCollection["ddlEstado"]) ? (int[])formCollection.GetValue("ddlEstado").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de los estados filtrados en el buscador.
                var buscadorFiscalizacion = !string.IsNullOrEmpty(formCollection["txtFiscalizacion"]) ? formCollection["txtFiscalizacion"].Trim() : null; // Se obtiene el expediente de fiscalización descrita en el buscador.
                var buscadorSancionatorio = !string.IsNullOrEmpty(formCollection["txtSancionatorio"]) ? formCollection["txtSancionatorio"].Trim() : null; // Se obtiene el expediente del sancionatorio descrita en el buscador.
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlInstrumento = new MultiSelectList(LibreriaBaseSma.Servicios.Instrumento.FetchAllInstrumentoTipo(), "InstrumentoTipoId", "Nombre", buscadorInstrumento); // Se genera un dropdownlist con los tipos de instrumentos.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre", buscadorRegion); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.ddlCategoria = new MultiSelectList(ListarCategoriaBuscador(), "Value", "Text", buscadorCategoria); // Se genera un dropdownlist de las categorías disponibles del buscador.
                ViewBag.ddlEstado = new MultiSelectList(procesoSancionEstadoRepository.FetchAll(), "ProcesoSancionEstadoId", "GlosaEstado", buscadorEstado); // Se genera un dropdownlist con los estados de un procedimiento sancionatorio en DSC.
                ViewBag.TxtNombre = buscadorNombre; // Se asocia el nombre de la unidad fiscalizable.
                ViewBag.TxtUnidadFiscalizableId = buscadorUnidadFiscalizableId.ToString(); // Se asocia el identificador de la unidad fiscalizable.
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.txtFiscalizacion = buscadorFiscalizacion; // Se asocia el expediente de fiscalización.
                ViewBag.txtSancionatorio = buscadorSancionatorio; // Se asocia el expediente del sancionatorio.
                return View(procesoSancionRepository.BuscarProcesoSancion(buscadorUnidadFiscalizableId, buscadorNombre, buscadorInstrumento, buscadorRegion, buscadorComuna, buscadorCategoria, buscadorEstado, buscadorFiscalizacion, buscadorSancionatorio));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna la ficha de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del procedimiento sancionatorio.</param>
        /// <returns></returns>
        public async Task<ActionResult> Ficha(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id))
                {
                    TempData["Error"] = "No existen registros del Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                IPreInstruccion preInstruccionRepository = new RPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccion.
                IPreInstruccionPropuesta preInstruccionPropuestaRepository = new RPreInstruccionPropuesta(); // Se crea una instancia al repositorio de la tabla PreInstruccionPropuesta.
                IRelProcesoSancionPreInstruccion relProcesoSancionPreInstruccionRepository = new RRelProcesoSancionPreInstruccion(); // Se crea una instancia al repositorio de la tabla PreInstruccionPropuesta.
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var preInstruccionId = relProcesoSancionPreInstruccionRepository.GetPreInstruccionId(id); // Se obtiene un identificador de pre-instrucción asociada al proceso sancionatorio.
                ViewBag.PreInstruccion = preInstruccionRepository.ResumenCompleto(preInstruccionId); // Se obtiene el resumen de la pre-instrucción asociada al proceso sancionatorio.
                ViewBag.HistorialPropuestas = preInstruccionPropuestaRepository.FetchAllByPreInstruccionId(preInstruccionId); // Se obtiene un listado del historial de propuestas de la pre-instrucción.
                ViewBag.ModeloSancionatorio = await _modeloSancionService.ModelosSancionatoriosTerminados(id);
                ViewBag.ValorUta = Diccionario.ObtenerValorUta(DateTime.Now.Year, DateTime.Now.Month); // Se obtiene el valor en CLP de la UTA.
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(id);
                if (procesoSancionProgramaCumplimiento != null && procesoSancionProgramaCumplimiento.InstrumentoSmaId != null)
                {
                    var pdcId = await GetProgramaCumplimiento(id);
                    var reporteFinal = pdcId != null ? await ObtenerReporteFinalProgramaCumplimiento(Convert.ToInt64(pdcId)): null;
                    ViewBag.ReporteFinalPdc = reporteFinal != null && reporteFinal.id > 0;
                    ViewBag.LinkDescargaPdc = LibreriaBaseSma.Servicios.Instrumento.GetInstrumentoByInstrumentoSmaId((int)procesoSancionProgramaCumplimiento.InstrumentoSmaId).LinkDocumentoExterno;
                }
                ViewBag.ProgramaCumplimiento = procesoSancionProgramaCumplimiento;
                var procesoSancion = procesoSancionRepository.GetById(id); // Se obtiene un registro de la tabla ProcesoSancion.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                ViewBag.ModeloSancionDisponibleParaEdicion = modeloSancionRepository.AvailableForEditing(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId);
                ViewBag.ListadoAccionMeta = await servicioSpdc.GetAccionMetaByProcesoSancionId(id);
                var fechaNotificacionFdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la fecha de notificación de formulación de cargos.
                ViewBag.FechaNotificacionFdC = fechaNotificacionFdC; // Se asocia la fecha de notificación de formulación de cargos.
                ViewBag.sltProcesoSancionTipoNotificacion = new SelectList(procesoSancionTipoNotificacion.GetAllActive(), "ProcesoSancionTipoNotificacionId", "GlosaTipoNotificacion"); // Se cargan los tipos de notificacion.
                if (SmaHelper.ValidarAccesoProcesoSancion(id) && procesoSancion.ProcesoSancionEstadoId == (byte) EnumProcesoSancionEstado.FormulaciónDeCargos) // Se valida que el usuario pueda interactuar en el sancionatorio en estado formulación de cargos.
                {
                    var fechaFdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la última fecha de formulación de cargos.
                    if (fechaNotificacionFdC == null && (Diccionario.GetDiaHabil(Convert.ToDateTime(fechaFdC), DateTime.Now, 0) > 2))   // Se verificar que no exista fecha de notificacion formulación de cargos y hayan transcurridos 2 días habiles desde la formulación de cargos.
                    {
                        TempData["ModalNotificacionFdC"] = true; // Se muestra modal que pregunta la existencia del documento de notificación de formulación de cargos.
                    }
                    var fechaLimitePdc = procesoSancionFechaRepository.ObtenerFecha(procesoSancion.ProcesoSancionId, (byte) EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la fecha limite para presentar el programa de cumplimiento.
                    if (fechaLimitePdc != null && fechaLimitePdc.Value.Date < DateTime.Now.Date) // Se ha excedido el tiempo para presentar el programa de cumplimiento.
                    {
                        ViewBag.ExisteDocumentoAmpliacionPlazo = procesoSancionDocumentoRepository.Exists(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC) || procesoSancionDocumentoRepository.Exists(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC); // Se valida que exista un documento de ampliación de plazo en el proceso sancionatorio.
                        TempData["ExcedeFechaLimitePdC"] = true; // Se muestra modal que pregunta el motivo por el cual no se ha presentado el documento de programa de cumplimiento.
                        ViewBag.FechaLimitePdC = fechaLimitePdc; // Se asocia la fecha límite para presentar el programa de cumplimiento.
                        ViewBag.NuevaFechaLimitePdC = Diccionario.SumarDiaHabil(Convert.ToDateTime(fechaLimitePdc), 5); // Se calcula la nueva fecha límite para presentar el programa de cumplimiento.
                        ViewBag.ddlTipoDocumentoAmpliacionPlazoPdc = new SelectList(ObtenerListadoAmpliacionPlazoPdc(), "ProcesoSancionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documento.
                    }
                }

                var procesoSancionDocumentos = procesoSancionDocumentoRepository.FetchAll(id);
                ViewBag.ExisteNotificacionFallidaFdC = procesoSancionDocumentos?.Any(d => d.ProcesoSancionTipoDocumentoId == (int)EnumProcesoSancionTipoDocumento.NotificacionFallidaFdC) ?? false;
                var lstJefaturaYSubrogante = SmaHelper.ObtenerJefacturaYSubrogante();
                var lstFiscalSubrogante = SmaHelper.ObtenerFiscalYSubrogante();
                var lstCategoriaClasificacion = await SmaHelper.ObtenerCategoriasClasificacionInfraccion();
                var listadoInstructor = SmaHelper.ObtenerInstructores();
                lstCategoriaClasificacion.RemoveAt(lstCategoriaClasificacion.FindIndex(x => Convert.ToInt32(x.Value) == (int)EnumCategoriaClasificacionInfraccion.Gravísimas));
                ViewBag.ddlJefaturaYSubrogante = new SelectList(lstJefaturaYSubrogante, "Value", "Text");
                ViewBag.ddlCategoriaClasificacionInfraccion = new SelectList(lstCategoriaClasificacion, "Value", "Text");
                ViewBag.ddlInstructorDictamen = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlInstructorApruebaPDC = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlFiscalYSubrogante = new SelectList(lstFiscalSubrogante, "Value", "Text", lstFiscalSubrogante[0]);
                var esFaenaConstruccion = false;
                var procesoSancionResumen = procesoSancionRepository.ResumenCompleto(id);
                if (procesoSancionResumen.Antecedentes.Any(a => a.Tipo.Equals("DFZ")))
                {
                    var procesoFiscalizacionId = procesoSancionResumen.Antecedentes.Select(a => a.AntecedenteId).ToList();
                    if (procesoFiscalizacionId.Count > 0)
                    {
                        var informeResultadoRuido = await ruidos.GetInformeResultadoRuidoPorProcesoFiscalizacion(procesoFiscalizacionId);
                        if (informeResultadoRuido.Count > 0)
                        {
                            var informeRuido = await ruidos.GetInformeRuidoByIdAsync(informeResultadoRuido.FirstOrDefault().InformeId);
                            if (informeRuido != null)
                            {
                                esFaenaConstruccion = informeRuido.FuenteEmisora.TipoFuente.Id == 5;
                            }
                        }
                    }
                }
                ViewBag.OtrosAntecedentes = _commonService.ObtenerOtrosAntecedentes(procesoSancionResumen.UnidadesFiscalizables.Select(u => u.UnidadFiscalizableId).ToList(), procesoSancionResumen.Antecedentes.ToList());
                ViewBag.esFaenaConstruccion = esFaenaConstruccion;
                ViewBag.UnidadesFiscalizables = procesoSancionResumen.UnidadesFiscalizables.ToArray();
                ViewBag.SuperacionNormaRuido = await SmaHelper.ObtieneMaxSuperacionNormaRuido(procesoSancionResumen.Antecedentes);
                ViewBag.ddlClasificacionInfraccionDictamenRuido = new SelectList(await SmaHelper.ObtenerClasificacionInfraccionDictamenRuido(), "Value", "Text", procesoSancionResumen.Hechos.FirstOrDefault().ClasificacionInfraccion.ClasificacionInfraccionId);

                IPropuesta propuestaRepository = new RPropuesta();
                ViewBag.HistorialPropuestasPlanificacion = propuestaRepository.GetPropuestasByFilters((int)EnumPropuestaOrigen.ProcedimientoSancionatorio, (int)EnumPropuestaTipo.PropuestaPlanificacion, id);

                return View(procesoSancionResumen);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para re-asignar los encargados de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult AsignarEncargado(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                var procesoSancion = procesoSancionRepository.Resumen(id); // Se obtiene un resumen con información de la pre-instrucción.
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.TitularId); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.SuplenteId); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.TecnicoId); // Se genera un dropdownlist del instructores que son técnicos.
                return View(procesoSancion); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se re-asigna el instructor titular, instructor suplente y/o técnico de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="ddlInstructor">Identificador del instructor.</param>
        /// <param name="ddlSuplente">Identidicador del instructor suplente.</param>
        /// <param name="ddlTecnico">Identificador del técnico.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AsignarEncargado(int hdnProcesoSancion, int ddlInstructor, int ddlSuplente, int ddlTecnico)
        {
            try
            {
                if (!procesoSancionRepository.Exists(hdnProcesoSancion)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                IngresarProcesoSancionInstructor(hdnProcesoSancion, ddlInstructor, ddlSuplente, ddlTecnico); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(ddlInstructor, ddlSuplente, ddlTecnico)); // Se obtiene una listado de encargados con su respectiva información.
                var procesoSancion = procesoSancionRepository.Resumen(hdnProcesoSancion); // Se obtiene un resumen del proceso sancionatorio.
                GenerarNotificacionBitacoraEncargado(procesoSancion, listadoUsuario); // Se genera una notificación de cada usuario involucrado y una bitacora al proceso sancionatorio.
                EnviarEmailAsignarEncargado(procesoSancion, listadoUsuario); // Se envía un correo electrónico a los encargados del sancionatorio y jefatura informando del cambio.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir un documento a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult AgregarDocumento(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var procesoSancion = procesoSancionRepository.Resumen(id); // Se obtiene un resumen del proceso sancionatorio.
                ViewBag.ddlTipoDocumento = new SelectList(ObtenerListadoDocumentoDisponible(procesoSancion.Estado.EstadoId, procesoSancion.ProcesoSancion.ProcesoSancionId), "ProcesoSancionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documento.
                ViewBag.OrdenDocumento = procesoSancionDocumentoRepository.ObtenerProximoOrden(id); // Se obtiene el orden del nuevo documento.
                if (procesoSancion.Estado.EstadoId == (byte)EnumProcesoSancionEstado.PdcAnálisis) // Estado del Sancionatorio PdC en análisis. (El código va sin tildes po favoooo)
                {
                    procesoSancion = procesoSancionRepository.ResumenCompleto(id); // Se obtiene el resumen completo del sancionatorio.
                    ViewBag.NumeroSancionatorio = ObtenerExpedienteDisponibleProgramaCumplimiento(); // Se optiene el próximo número de sancionatorio de programa de cumplimiento.
                }
                ViewBag.ExisteModeloSancionatorio = modeloSancionRepository.Exists(id, procesoSancionVersionRepository.GetByProcesoSancionId(id).ProcesoSancionVersionId); // Se valida que exista un modelo sancionatorio asociado al proceso sancionatorio.
                ViewBag.sltProcesoSancionTipoNotificacion = new SelectList(procesoSancionTipoNotificacion.GetAllActive(), "ProcesoSancionTipoNotificacionId", "GlosaTipoNotificacion"); // Se cargan los tipos de notificacion.
                return View(procesoSancion); // Se énvía la información del proceso sancionatorio al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar un documento a un proceso sancionatorio determinada.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AgregarDocumento(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var procesoSancionId = Convert.ToInt32(formCollection["hdnProcesoSancion"].Trim()); // Se obtiene el identificador del proceso sancionatorio.
                var proceso = ValidarFormularioAgregarDocumento(procesoSancionId, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                DesactivarDocumentoProgramaCumplimiento(procesoSancionId, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim())); // Se desactiva el documento previo marcado como programa de cumplimiento.
                IngresarProcesoSancionDocumento(procesoSancion, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                await CambiarEstadoSancionatorio(procesoSancion, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                return RedirectToAction("Ficha", new { id = procesoSancionId }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para editar un documento de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del documento asociado al proceso sancionatorio.</param>
        /// <returns></returns>
        public async Task<ActionResult> EditarDocumento(int id = 0)
        {
            try
            {
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                if (procesoSancionDocumento == null) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros del documento en el sistema.";
                    return View("Error");
                }
                if (!procesoSancionRepository.Exists(procesoSancionDocumento.ProcesoSancionId)) // No existe el proceso sancionatorio.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionDocumento.ProcesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                ObtenerParametrosFormularioEditarDocumento(procesoSancionDocumento.ProcesoSancionId, procesoSancionDocumento.ProcesoSancionTipoDocumentoId); // Se obtienen los parámetros personalizados tipo de documento.
                ViewBag.Documento = procesoSancionDocumento; // Se asocia el objeto ProcesoSancionDocumento.
                ViewBag.TipoDocumento = procesoSancionTipoDocumentoRepository.GetById(procesoSancionDocumento.ProcesoSancionTipoDocumentoId).GlosaTipoDocumento; // Se obtiene el nombre del tipo de documento.
                return View(procesoSancionRepository.Resumen(procesoSancionDocumento.ProcesoSancionId)); // Se énvía la información del proceso sancionatorio al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de editar un documento asociado un proceso sancionatorio determinada.
        /// </summary>
        /// <param name="hdnProcesoSancionDocumento">Identificador del documento asociado al proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> EditarDocumento(int hdnProcesoSancionDocumento, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = await ValidarFormularioEditarDocumento(hdnProcesoSancionDocumento, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(hdnProcesoSancionDocumento); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionDocumento.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                DesactivarDocumentoProgramaCumplimiento(procesoSancionDocumento.ProcesoSancionId, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim())); // Se desactiva el documento previo marcado como programa de cumplimiento.
                ActualizarProcesoSancionDocumento(procesoSancion, procesoSancionDocumento, formCollection, flDocumento); // Se actualiza el documento asociado al proceso sancionatorio.
                CambiarRegistroSancionatorio(procesoSancion, formCollection); // Se cambian los registros del sancionatorio según corresponda.
                return RedirectToAction("Ficha", new { id = procesoSancionDocumento.ProcesoSancionId }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult Publicar()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se publica el proceso sancionatorio con toda su información en snifa.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Publicar(int hdnProcesoSancion)
        {
            try
            {
                if (!procesoSancionRepository.Exists(hdnProcesoSancion)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(hdnProcesoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var resumenProcesoSancion = procesoSancionRepository.Resumen(hdnProcesoSancion); // Se obtiene un resumen del proceso sancionatorio.
                await PublicarProcesoFiscalizacion(resumenProcesoSancion); // Se publican en SNIFA los procesos de fiscalización asociados al proceso sancionatorio.
                PublicarProcesoSancion(resumenProcesoSancion.ProcesoSancion); // Se publica en SNIFA el proceso sancionatorio.
                PublicarDocumentoProcesoSancion(resumenProcesoSancion.ProcesoSancion); // Se publican los documentos a SNIFA.
                if (!resumenProcesoSancion.ProcesoSancion.ProcesoPublico) // Proceso sancionatorio no publicado en SNIFA.
                    EnviarCorreoElectronicoPublicacionSnifa(resumenProcesoSancion); // Se envía un correo electrónico informando la publicación del sancionatorio en SNIFA.
                TempData["Snifa"] = true; // Se define el proceso de publicación completado.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult ActivarCargaProgramaCumplimiento()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se activa nuevamente la carga del programa de cumplimiento de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ActivarCargaProgramaCumplimiento(int hdnProcesoSancion)
        {
            try
            {
                if (!procesoSancionRepository.Exists(hdnProcesoSancion))
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                var procesoSancion = procesoSancionRepository.GetById(hdnProcesoSancion);
                procesoSancion.ProcesoSancionEstadoId = (byte) EnumProcesoSancionEstado.FormulaciónDeCargos;
                procesoSancion.UsuarioId = SmaSeguridad.UserId;
                procesoSancionRepository.Update(procesoSancion);
                TempData["ModalActivarCargaPdc"] = true;
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion });
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para realizar una reformulación de cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public async Task<ActionResult> ReformularCargos(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var procesoSancion = procesoSancionRepository.ResumenCompleto(id); // Se obtiene un resumen del proceso sancionatorio.
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.TitularId); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.SuplenteId); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto", procesoSancion.EncargadoSancion.TecnicoId); // Se genera un dropdownlist del instructores que son técnicos.
                ViewBag.ListadoInfraccion = await SmaHelper.ObtenerInfracciones(); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ddlTipoDocumento = new SelectList(procesoSancionTipoDocumentoRepository.FetchAll(new List<Byte> { (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.Otros }), "ProcesoSancionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documentos.
                ViewBag.ListadoClasificacion = await SmaHelper.ObtenerClasificacionInfraccion(); // Se genera un dropdownlist de la clasificación de la infracción.
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente); // Se genera un dropdownlist de materia ambiental receptor ambiente.
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano); // Se genera un dropdownlist de materia ambiental receptor humano.
                ViewBag.ListadoSectorPersona = new SelectList(LibreriaBaseSma.Servicios.Persona.FetchAllSectorPersona(), "SectorPersonaId", "Nombre"); // Se genera un dropdownlist del sector de la persona.
                ViewBag.ListadoActividadEconomica = SmaHelper.ObtenerActividadEconomica(); // Se genera un dropdownlist de la actividad económica.
                ViewBag.ListadoTipoPersonaTamano = LibreriaBaseSma.Servicios.Persona.FetchAllTipoPersonaTamano(); // Se genera un dropdownlist del tamaño de persona.

                return View(procesoSancion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de reformular cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="hdnDocumento">Objeto que contiene los documentos enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ReformularCargos(int hdnProcesoSancion, FormCollection formCollection, HttpPostedFileBase[] hdnDocumento)
        {
            try
            {
                var proceso = ValidarFormularioFormularCargos(hdnProcesoSancion, formCollection, hdnDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                DesactivarRegistroProcesoSancion(hdnProcesoSancion); // Se desactivan los registros activos del proceso sancionatorio.
                var procesoSancion = procesoSancionRepository.ResumenCompleto(hdnProcesoSancion); // Se obtiene un registro de la tabla ProcesoSancion.
                ActualizarProcesoSancionPorReformulacionCargos(hdnProcesoSancion, ObtenerFechaReformulacionCargos(formCollection), SmaSeguridad.UserId); // Se actualiza un registro de la tabla ProcesoSancion.
                ActualizarProcesoSancionVersion(hdnProcesoSancion); // Se ingresa un nuevo registro en la tabla ProcesoSancionVersion.
                ActualizarEncargadoSancionatorio(hdnProcesoSancion, formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstructor.
                ActualizarTitularSancionatorio(hdnProcesoSancion, formCollection); // Se actualiza un registro de la tabla ProcesoSancionPersona.
                IngresarHechoSancionatorio(hdnProcesoSancion, formCollection); // Se ingresan/modifican los hechos del sancionatorio.
                ActualizarInstrumentoSancionatorio(hdnProcesoSancion, formCollection); // Se ingresan los instrumentos del sancionatorio.
                IngresarDocumentoSancionatorio(hdnProcesoSancion, procesoSancion.ProcesoSancion.Expediente, formCollection, hdnDocumento); // Se ingresan los documentos a la base de datos y repositorio de almacenamiento.
                IngresarFechaSancionatorio(hdnProcesoSancion, ObtenerFechaReformulacionCargos(formCollection)); // Se ingresan las fechas asociadas a la reformulación de cargos.
                IngresarBitacoraReformulacionCargos(hdnProcesoSancion, ObtenerFechaReformulacionCargos(formCollection)); // Se ingresa una bitácora de la reformulación de cargos asociada al proceso sancionatorio.
                GenerarNotificacionReformulacionCargos(hdnProcesoSancion, procesoSancion.ProcesoSancion.Expediente); // Se generan notificaciones a los usuarios con perfil de jefatura.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para agregar nuevos antecedentes a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult AgregarAntecedente(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                return View(procesoSancionRepository.Resumen(id)); // Se énvía la información del proceso sancionatorio al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar nuevos antecedentes un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="hdnDenuncia">Listado que contiene las denuncias a asociar.</param>
        /// <param name="hdnProcesoFiscalizacion">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="hdnMedidaProvisional">Listado que contiene las medidas provisionales a asociar.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AgregarAntecedente(int hdnProcesoSancion, IList<int> hdnDenuncia, IList<int> hdnProcesoFiscalizacion, IList<int> hdnMedidaProvisional, IList<int> hdnReporteSeguimiento)
        {
            try
            {
                var proceso = ValidarFormularioAgregarAntecedente(hdnProcesoSancion, hdnDenuncia, hdnProcesoFiscalizacion, hdnMedidaProvisional, hdnReporteSeguimiento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (hdnDenuncia != null && hdnDenuncia.Count > 0) // Existen denuncias que se agregaron.
                {
                    IngresarProcesoSancionAntecedente(hdnProcesoSancion, (byte)EnumPreInstruccionAntecedenteTipo.Denuncia, hdnDenuncia); // Asocia el antecedente al proceso sancionatorio.
                    SmaHelper.FinalizarDenunciaPorFormulacionCargos(procesoSancionRepository.GetById(hdnProcesoSancion), (List<int>)hdnDenuncia); // Cambia el estado de la denuncia a terminado y guarda el documento de formulación de cargos como respuesta de las denuncias asociadas.
                }
                if (hdnProcesoFiscalizacion != null && hdnProcesoFiscalizacion.Count > 0) // Existen procesos de fiscalización que se agregaron.
                {
                    IngresarProcesoSancionAntecedente(hdnProcesoSancion, (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización, hdnProcesoFiscalizacion); // Se asocia el antecedente al proceso sancionatorio.
                    SmaHelper.ActualizarEstadoProcesoFiscalizacion(hdnProcesoSancion, (int)EnumEstadoProcesoFiscalizacion.SancionatorioEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio.
                }
                if (hdnMedidaProvisional != null && hdnMedidaProvisional.Count > 0) // Existen medidas provisionales que se agregaron.
                    IngresarProcesoSancionAntecedente(hdnProcesoSancion, (byte)EnumPreInstruccionAntecedenteTipo.MedidaProvisional, hdnMedidaProvisional); // Se asocia el antecedente al proceso sancionatorio.
                if (hdnReporteSeguimiento != null && hdnReporteSeguimiento.Count > 0) // Existen reportes de seguimiento que se agregaron.
                    IngresarProcesoSancionAntecedente(hdnProcesoSancion, (byte)EnumPreInstruccionAntecedenteTipo.ReporteSeguimiento, hdnReporteSeguimiento); // Se asocia el antecedente al proceso sancionatorio.
                IngresarBitacoraProcesoSancion(hdnProcesoSancion, DateTime.Now, "Agregan Nuevos Antecedentes", GenerarGlosaBitacoraAntecedente(hdnDenuncia, hdnProcesoFiscalizacion, hdnMedidaProvisional, hdnReporteSeguimiento), true); // Se genera una bitácora en el proceso sancionatorio.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para ingresar una bitácora a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult IngresarBitacora(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                return View(procesoSancionRepository.Resumen(id)); // Se obtiene un resumen del procesoSancionRepository.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se ingresa un nuevo registro en la bitácora de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="txtDetalle">Detalle de la bitácora.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult IngresarBitacora(int hdnProcesoSancion, string txtDetalle)
        {
            try
            {
                if (!procesoSancionRepository.Exists(hdnProcesoSancion)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(hdnProcesoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                if (string.IsNullOrEmpty(txtDetalle)) // Se valida el detalle de la bitácora.
                {
                    TempData["Error"] = "Se debe incorporar el detalle para registrar la bitácora.";
                    return View("Error");
                }
                IngresarBitacoraProcesoSancion(hdnProcesoSancion, DateTime.Now, null, txtDetalle, false); // Se ingresa un nuevo registro en la tabla ProcesoSancionBitacora.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult Suspender()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se suspende el proceso sancionatorio.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Suspender(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var procesoSancionId = Convert.ToInt32(formCollection["hdnProcesoSancion"].Trim()); // Se obtiene el identificador del proceso sancionatorio.
                var proceso = ValidarFormularioSuspender(procesoSancionId, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                IngresarProcesoSancionDocumento(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.Suspensión, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                IngresarProcesoSancionFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Suspensión, procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId).ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de la suspensión del proceso sancionatorio.
                IngresarBitacoraProcesoSancion(procesoSancion.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Suspensión de Proceso Sancionatorio", formCollection["txtObservacion"].Trim(), true); // Se genera una bitácora en el proceso sancionatorio.
                GenerarNotificacionProcesoSancionSuspendido(procesoSancion.ProcesoSancionId, procesoSancion.Expediente); // Se genera una notificación a jefatura de la suspensión del proceso sancionatorio.
                procesoSancion.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.Suspendido; // Se cambia el estado del proceso sancionatorio.
                procesoSancion.FechaRegistro = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se asocia la fecha de la suspensión del proceso sancionatorio.
                procesoSancion.ProgramaCumplimiento = false; // Se desmarca el sancionatorio como programa de cumplimiento.
                procesoSancionRepository.Update(procesoSancion); // Se actualiza un registro de la tabla ProcesoSancion.
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancion.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioSuspendido); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio.
                return RedirectToAction("Ficha", new { id = procesoSancionId }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult Archivar()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se archiva un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumentoArchivo">Contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Archivar(FormCollection formCollection, HttpPostedFileBase flDocumentoArchivo)
        {
            try
            {
                var procesoSancionId = Convert.ToInt32(formCollection["hdnProcesoSancion"].Trim()); // Se obtiene el identificador del proceso sancionatorio.
                var proceso = ValidarFormularioArchivar(procesoSancionId, formCollection, flDocumentoArchivo); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                IngresarProcesoSancionDocumento(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.ResoluciónFinalArchivado, formCollection, flDocumentoArchivo); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                IngresarProcesoSancionFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResoluciónArchivado, procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId).ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha en que se archivó del proceso sancionatorio.
                IngresarBitacoraProcesoSancion(procesoSancion.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Proceso Sancionatorio Archivado", String.Format("Se ha archivado el procedimiento sancionatorio {0}", procesoSancion.Expediente), true); // Se genera una bitácora en el proceso sancionatorio.
                GenerarNotificacionProcesoSancionArchivado(procesoSancion.ProcesoSancionId, procesoSancion.Expediente); // Se genera una notificación a jefatura de la archivación del proceso sancionatorio.
                procesoSancion.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.TerminadoArchivado; // Se cambia el estado del proceso sancionatorio.
                procesoSancion.FechaRegistro = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se asocia la fecha en la que se archiva el proceso sancionatorio.
                procesoSancion.FechaTermino = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se asocia la fecha de término del proceso sancionatorio.
                procesoSancionRepository.Update(procesoSancion); // Se actualiza un registro de la tabla ProcesoSancion.
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancion.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioArchivado); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio.
                return RedirectToAction("Ficha", new { id = procesoSancionId }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que genera un archivo zip con el consolidado de documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult GenerarArchivoConsolidado(int id = 0)
        {
            string[] tipoDocumentoDisponible = { "aplication/pdf", "application/pdf", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/octet-stream" }; // Solo se aceptarán documento PDF y doc.
            try
            {
                if (!procesoSancionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return View("Error");
                }
                var accesoSancionatorio = SmaHelper.ValidarAccesoProcesoSancion(id); // Se valida que el usuario este asociado al proceso sancionatorio.
                var procesoSancion = procesoSancionRepository.GetById(id); // Se obtiene un registro de la tabla ProcesoSancion.
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancion.Expediente); // Se genera el path donde se guardan los documentos del proceso sancionatorio.
                var rutaDirectorioTemporal = Path.Combine(SmaHelper.ObtenerDirectorioTemporalDocumento(), procesoSancion.Expediente); // Se obtiene la ruta donde se descomprimirán los archivos temporalmente.
                if (Directory.Exists(rutaDirectorioTemporal)) // Se verifica si existe el directorio.
                    Directory.Delete(rutaDirectorioTemporal, true); // Se elimina el directorio.
                Directory.CreateDirectory(rutaDirectorioTemporal); // Se crea el directorio.
                var listadoDocumento = procesoSancionDocumentoRepository.FetchAll(id).Where(d => tipoDocumentoDisponible.Contains(d.ContentType)); // Se obtiene un listado de documentos asociados al proceso sancionatorio.
                foreach (var procesoSancionDocumento in listadoDocumento) // Se recorre el listado.
                {
                    if (!accesoSancionatorio && procesoSancionDocumento.Reservado) continue; // No tiene acceso al documento.
                    var nombreDocumento = String.Format("{0}{1}", procesoSancionDocumento.Nombre.Replace("/", "-"), procesoSancionDocumento.ExtensionName); // Se obtiene el nombre del documento.
                    var rutaDocumento = Path.Combine(procesoSancionDirectory, procesoSancionDocumento.InternalFileName); // Se genera el nombre de la ruta del documento.
                    if (procesoSancionDocumento.Comprimido) // El archivo está comprimido.
                    {
                        if (!IonicZip.DescomprimirArchivo(String.Format("{0}.zip", rutaDocumento), rutaDirectorioTemporal)) // Se descomprime el archivo.
                        {
                            TempData["Error"] = String.Format("Ha ocurrido un error al generar el archivo consolidado. El documento que ha presentado problema es {0}.", procesoSancionDocumento.Nombre); // Se asigna un mensaje de error personalizado.
                            return View("Error"); // Redirecciona a la página de error.
                        }
                        System.IO.File.Move(Path.Combine(rutaDirectorioTemporal, procesoSancionDocumento.InternalFileName), Path.Combine(rutaDirectorioTemporal, procesoSancionDocumento.Orden + "_" + nombreDocumento)); // Se cambia el nombre al documento descomprimido.
                    }
                    else // Archivo normal.
                        System.IO.File.Copy(rutaDocumento, Path.Combine(rutaDirectorioTemporal, procesoSancionDocumento.Orden + "_" + nombreDocumento)); // Se cambia el nombre al documento descomprimido.
                }
                GenerarPortadaArchivoConsolidado(procesoSancionRepository.Resumen(id), rutaDirectorioTemporal); // Se debe generar archivo 0 de portada para el archivo consolidado.
                if (!IonicZip.ComprimirCarpeta(rutaDirectorioTemporal, procesoSancion.Expediente, rutaDirectorioTemporal)) // Se comprime la carpeta temporal con los documentos y se guarda en misma carpeta temporal.
                {
                    TempData["Error"] = String.Format("Ha ocurrido un error al generar el archivo consolidado. El error se ha presentado al momento de comprimir todos los documentos."); // Se asigna un mensaje de error personalizado.
                    return View("Error"); // Redirecciona a la página de error.
                }
                return File(Path.Combine(rutaDirectorioTemporal, String.Format("{0}.zip", procesoSancion.Expediente)), "application/x-zip-compressed", String.Format("{0}.zip", procesoSancion.Expediente)); // Se procede a descargar el archivo comprimido.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para determinar la sanción de proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public async Task<ActionResult> DeterminarSancion(int id = 0)
        {
            try
            {
                var proceso = await ValidarAccesoDeterminarSancion(id);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                var procesoSancionVersion = await _procesoSancionService.GetProcesoSancionVersionByProcesoSancionId(id);
                ViewBag.ValorUta = Diccionario.ObtenerValorUta(DateTime.Now.Year, DateTime.Now.Month);
                ViewBag.ListadoInfraccion = await SmaHelper.ObtenerInfracciones();
                ViewBag.ListadoClasificacion = await SmaHelper.ObtenerClasificacionInfraccion();
                ViewBag.ListadoCategoriaBeneficioEconomico = await _modeloSancionService.BeneficioEconomicoCategoriaFetchAll();
                ViewBag.ListadoSancion = await _commonService.SancionFetchAll();
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente);
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano);
                ViewBag.ListadoSectorPersona = new SelectList(LibreriaBaseSma.Servicios.Persona.FetchAllSectorPersona(), "SectorPersonaId", "Nombre");
                ViewBag.ListadoCategoriaAfectacion = await _modeloSancionService.CategoriaAfectacionFetchAll();
                ViewBag.ListadoActividadEconomica = SmaHelper.ObtenerActividadEconomica();
                ViewBag.ListadoTipoPersonaTamano = LibreriaBaseSma.Servicios.Persona.FetchAllTipoPersonaTamano();
                ViewBag.ListadoCircunstanciaValorSeriedad = await _modeloSancionService.CircunstanciaValorSeriedadFetchAll();
                ViewBag.ListadoAccionMeta = await servicioSpdc.GetAccionMetaByProcesoSancionId(id);
                ViewBag.ListadoTipoIncumplimientoPdc = new SelectList(await _modeloSancionService.ModeloSancionTipoIncumplimientoPdcFetchAll(), "ModeloSancionTipoIncumplimientoPdcId", "GlosaTipoIncumplimientoPdc");
                var modeloSancion = modeloSancionRepository.GetAvailableForEditing(id, procesoSancionVersion.ProcesoSancionVersionId);
                return View(modeloSancion != null ? await _modeloSancionService.GetResumenModeloSancionByIdAsync(id, modeloSancion.ModeloSancionId) : await _modeloSancionService.GetResumenModeloSancion(id, procesoSancionVersion.ProcesoSancionVersionId));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult ActualizarFechaNotificacionFdC()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Acción que se encarga de ampliar el plazo para la entrega del pdc, subir el documento de pdc o confirmar que el infractor simplemente no lo presentó.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="sltProcesoSancionTipoNotificacion">Identificador del tipo de notificación de formulación de cargos.</param>
        /// <param name="hdnFechaNotificacionFdC">Fecha actual de notificación de formulación de cargos.</param>
        /// <param name="txtEditarFechaNotificacionFdC">Nueva fecha de notificación de formulación de cargos.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ActualizarFechaNotificacionFdC(int hdnProcesoSancion, byte sltProcesoSancionTipoNotificacion, DateTime hdnFechaNotificacionFdC, DateTime txtEditarFechaNotificacionFdC)
        {
            try
            {
                var proceso = ValidarActualizarFechaNotificacionFdC(hdnProcesoSancion, sltProcesoSancionTipoNotificacion, hdnFechaNotificacionFdC, txtEditarFechaNotificacionFdC);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                txtEditarFechaNotificacionFdC = CalcularFechaNotificacion(sltProcesoSancionTipoNotificacion, txtEditarFechaNotificacionFdC);
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(hdnProcesoSancion);
                var fechaLimitePresentacionPdC = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, txtEditarFechaNotificacionFdC);
                var fechaLimiteDescargos = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, txtEditarFechaNotificacionFdC);
                var procesoSancionFecha = ActualizarProcesoSancionFecha(hdnProcesoSancion, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, txtEditarFechaNotificacionFdC);
                ActualizarProcesoSancionFecha(hdnProcesoSancion, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, fechaLimitePresentacionPdC);
                ActualizarProcesoSancionFecha(hdnProcesoSancion, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, fechaLimiteDescargos);
                ActualizarFechaProcesoSancionBitacora(hdnProcesoSancion, "Notificación Formulación de Cargos", txtEditarFechaNotificacionFdC, DetalleTipoNotifBitacoraSancion(sltProcesoSancionTipoNotificacion));
                ActualizarFechaProcesoSancionBitacora(hdnProcesoSancion, "Fecha Límite Presentación PdC", fechaLimitePresentacionPdC);
                ActualizarFechaProcesoSancionBitacora(hdnProcesoSancion, "Fecha Límite Descargos", fechaLimiteDescargos);
                RegistrarProcesoSancionNotificacion(procesoSancionFecha.ProcesoSancionFechaId, (byte)EnumProcesoSancionEstado.FormulaciónDeCargos, sltProcesoSancionTipoNotificacion);
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion });
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult ConfirmaEntregaNotificacionFdC()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Acción que se encarga de ampliar el plazo para la entrega del pdc, subir el documento de pdc o confirmar que el infractor simplemente no lo presentó.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumentoNotificacionFdC">Documento de notificación de formulación de cargos.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ConfirmaEntregaNotificacionFdC(int hdnProcesoSancion, FormCollection formCollection, HttpPostedFileBase flDocumentoNotificacionFdC)
        {
            try
            {
                var proceso = ValidarConfirmaEntregaNotificacionFdC(hdnProcesoSancion, formCollection, flDocumentoNotificacionFdC); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(hdnProcesoSancion); // Se obtiene un registro de la tabla ProcesoSancion.
                IngresarProcesoSancionDocumento(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos, Convert.ToDateTime(formCollection["txtFechaNotificacionFdC"].Trim()), formCollection["txtNombreNotificacionFdC"].Trim(), null, null, flDocumentoNotificacionFdC); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                await CambiarEstadoSancionatorio(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos, Convert.ToDateTime(formCollection["txtFechaNotificacionFdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que muestra la página de error del sistema ya que no se encuentra disponible por GET.
        /// </summary>
        /// <returns></returns>
        public ActionResult ConfirmaEntregaDocumentoPdc()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Acción que se encarga de ampliar el plazo para la entrega del pdc, subir el documento de pdc o confirmar que el infractor simplemente no lo presentó.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="rdoEntregaDocumentoPdC">Booleano que indica la acción a realizar.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumentoAmpliacionPlazoPdC">Documento que Resuelve Solicitud de Ampliación de Plazo.</param>
        /// <param name="flDocumentoEntregaPdC">Documento de Presentación del Programa de Cumplimiento.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> ConfirmaEntregaDocumentoPdc(int hdnProcesoSancion, byte rdoEntregaDocumentoPdC, FormCollection formCollection, HttpPostedFileBase flDocumentoAmpliacionPlazoPdC = null, HttpPostedFileBase flDocumentoEntregaPdC = null)
        {
            try
            {
                var proceso = ValidarConfirmaEntregaDocumentoPdc(hdnProcesoSancion, rdoEntregaDocumentoPdC, formCollection, flDocumentoAmpliacionPlazoPdC, flDocumentoEntregaPdC); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(hdnProcesoSancion); // Se obtiene un registro de la tabla ProcesoSancion.
                switch (rdoEntregaDocumentoPdC) // Se valida el tipo de acción.
                {
                    case 1: // Ampliación de plazo.
                        IngresarProcesoSancionDocumento(procesoSancion, Convert.ToByte(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"].Trim()), Convert.ToDateTime(formCollection["txtFechaAmpliacionPlazoPdC"].Trim()), formCollection["txtNombreAmpliacionPlazoPdC"].Trim(), formCollection["txtNumDocumento"], formCollection["txtAñoDocumento"], flDocumentoAmpliacionPlazoPdC); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                        await CambiarEstadoSancionatorio(procesoSancion, Convert.ToByte(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"].Trim()), Convert.ToDateTime(formCollection["txtFechaAmpliacionPlazoPdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                        break;
                    case 2: // Entrega de documento de programa de cumplimiento.
                        IngresarProcesoSancionDocumento(procesoSancion, (byte) EnumProcesoSancionTipoDocumento.PresentaciónPdC, Convert.ToDateTime(formCollection["txtFechaEntregaPdC"].Trim()), formCollection["txtNombreEntregaPdC"].Trim(), null, null, flDocumentoEntregaPdC); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                        await CambiarEstadoSancionatorio(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC, Convert.ToDateTime(formCollection["txtFechaEntregaPdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                        break;
                    case 3: // No fue entregado el programa de cumplimiento.
                        procesoSancion.ProcesoSancionEstadoId = (byte) EnumProcesoSancionEstado.DictamenProceso; // Se cambia el estado del proceso sancionatorio.
                        procesoSancion.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que confirmó la no entrega del programa de cumplimiento.
                        procesoSancionRepository.Update(procesoSancion); // Se actualiza un registro de la tabla ProcesoSancion.
                        break;
                }
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion }); // Redirecciona a la ficha del proceso sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para actualizar las infracciones de un procedimiento sancionatorio
        /// </summary>
        /// <param name="id">Identificador del procedimiento sancionatorio</param>
        /// <returns></returns>
        public async Task<ActionResult> Infraccion(int id = 0)
        {
            try
            {
                if (!procesoSancionRepository.Exists(id))
                {
                    TempData["Error"] = "No existen registros del procedimiento sancionatorio en el sistema.";
                    return View("Error");
                }
                ViewBag.ListadoInfraccion = await SmaHelper.ObtenerInfracciones();
                ViewBag.ListadoClasificacion = await SmaHelper.ObtenerClasificacionInfraccion();
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente);
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano);
                return View(procesoSancionRepository.ResumenCompleto(id));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar/modificar los hechos de un procedimiento sancionatorio.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del procedimiento sancionatorio</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Infraccion(int hdnProcesoSancion, FormCollection formCollection)
        {
            try
            {
                var proceso = ValidarFormularioInfraccion(hdnProcesoSancion, formCollection);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                ActualizarInfraccionProcesoSancion(hdnProcesoSancion, formCollection);
                return RedirectToAction("Ficha", new { id = hdnProcesoSancion });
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
        /// Función que retorna una bitácora de hitos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ObtenerFechaCalendario(int id)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository  = new RProcesoSancionBitacora(); // Se crea una instancia al repositorio de la tabla ProcesoSancionBitacora.
                var result = new { Success = "True", sancionFechas = procesoSancionBitacoraRepository.FetchAllByHito(id) };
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
        /// Función que ingresa una propuesta de planificación de un procedimiento sanciontarorio
        /// </summary>
        /// <param name="antecedenteId">Identificador del antecedente</param>
        /// <param name="antecedenteTipoId">Identificador del tipo de antecedente</param>
        /// <param name="productos">Colección diccionario de los productos de planificación a ingresar</param>
        /// <param name="detallePropuesta">Detalle o motivo de la propuesta</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult PropuestaPlanificacion(int antecedenteId, int antecedenteTipoId, Dictionary<int, string> productos, string detallePropuesta)
        {
            try
            {
                var response = true;
                var respMessage = "";
                string propuestaPlanificacionDetalle = GenerarXmlPlanificacion(antecedenteId, antecedenteTipoId, productos);
                var respPropuesta = IngresarPropuesta(detallePropuesta, (int)EnumPropuestaOrigen.ProcedimientoSancionatorio, (int)EnumPropuestaTipo.PropuestaPlanificacion);
                if (respPropuesta == null)
                {
                    respMessage = "Ocurrió un problema al ingresar la propuesta de planificación";
                    response = false;
                }
                IngresarPropuestaAntecedente(respPropuesta.PropuestaId, antecedenteTipoId, antecedenteId, true);
                var respPropuestaDetalle = IngresarPropuestaDetalle(respPropuesta.PropuestaId, propuestaPlanificacionDetalle);
                if (respPropuestaDetalle == null)
                {
                    respMessage = "Ocurrió un problema al ingresar el detalle de la propuesta de planificación";
                    response = false;
                }
                EnviarEmailPropuestaPlanificacion(respPropuesta.PropuestaId, antecedenteId, SmaHelper.DeserializeXmlStringToObject<Models.Xml.Planificacion>(propuestaPlanificacionDetalle, "Planificacion"), (int)EnumPropuestaTipo.PropuestaPlanificacion);
                respMessage = respPropuesta.PropuestaId.ToString();
                var result = new { Success = response ? "True" : "False", Message = respMessage };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [AnonimoSma, HttpPost]
        public ActionResult GetTypeNotifications()
        {
            try
            {
                var result = new { Success = "True", procesoSancionTipoNotificacion = procesoSancionTipoNotificacion.GetAllActive() };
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
        /// Función que retorna un listado de las categorías disponibles del buscador de procedimientos sancionatorios.
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> ListarCategoriaBuscador()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem() {Text = "Sancionatorios en DSC", Value = "1"},
                new SelectListItem() {Text = "Sancionatorios en Fiscalía", Value = "2"},
                new SelectListItem() {Text = "Sancionatorios PdC en Ejecución", Value = "3"},
                new SelectListItem() {Text = "Sancionatorios Terminados", Value = "4"},

            };
        }

        /// <summary>
        /// Método que asocia los nuevos instructores de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        private void IngresarProcesoSancionInstructor(int procesoSancionId, int instructorId, int suplenteId, int tecnicoId)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                var procesoSancionInstructor = procesoSancionInstructorRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionInstructor.
                if (procesoSancionInstructor != null) // Existe el registro.
                {
                    procesoSancionInstructor.FechaRegistro = DateTime.Now; // Se asocia la fecha de asignación de los encargados del proceso sancionatorio.
                    procesoSancionInstructor.InstructorId = instructorId; // Se asocia el instructor del proceso sancionatorio.
                    procesoSancionInstructor.InstructorSuplenteId = suplenteId; // Se asocia el instructor suplente del proceso sancionatorio.
                    procesoSancionInstructor.TecnicoId = tecnicoId; // Se asocia el técnico del proceso sancionatorio.
                    procesoSancionInstructor.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    procesoSancionInstructorRepository.Update(procesoSancionInstructor); // Se actualiza un registro de la tabla ProcesoSancionInstructor.
                }
                else // No existe el registro.
                {
                    procesoSancionInstructor = new ProcesoSancionInstructorDto // Se crea una instancia del objeto ProcesoSancionInstructorDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de los encargados del proceso sancionatorio.
                        InstructorId = instructorId, // Se asocia el instructor del proceso sancionatorio.
                        InstructorSuplenteId = suplenteId, // Se asocia el instructor suplente del proceso sancionatorio.
                        TecnicoId = tecnicoId, // Se asocia el técnico del proceso sancionatorio.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    procesoSancionInstructorRepository.Add(procesoSancionInstructor); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstructor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna un listado de enteros de los encargados de un proceso sancionatorio.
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
        /// Función que se encarga de generar una notificación y una bitácora de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancion">Objeto DatoProcesoSancionatorio.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        private void GenerarNotificacionBitacoraEncargado(DatoProcesoSancion procesoSancion, IList<SmaUsuario> listadoUsuario)
        {
            var sb = new StringBuilder();
            try
            {
                sb.Append(String.Format("Se han asignado nuevos instructores y/o técnico del proceso sancionatorio {0}: ", procesoSancion.ProcesoSancion.Expediente));
                sb.Append(String.Format("Titular: {0}, Suplente: {1}, Técnico: {2}. ", Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Titular), Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Suplente), Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Tecnico)));
                GenerarNotificacionEncargados(procesoSancion.ProcesoSancion.ProcesoSancionId, sb.ToString(), listadoUsuario); // Se genera una notificación en cada usuario involucrado.
                IngresarBitacoraProcesoSancion(procesoSancion.ProcesoSancion.ProcesoSancionId, DateTime.Now, "Asignación de Encargados", sb.ToString().Trim(), true); // Se genera una bitácora en el proceso sancionatorio.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación de la asignación de los encargados de un proceso sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="descripcion">Descripción de la notificación.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        private void GenerarNotificacionEncargados(int procesoSancionId, string descripcion, IList<SmaUsuario> listadoUsuario)
        {
            try
            {
                descripcion += "Para ver el detalle, <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "ProcesoSancion", new {id = procesoSancionId}) + "'>clic aquí</a>.";
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ProcesoSancionEncargado, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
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
        /// Método que se encarga de ingresar una bitácora a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="fecha">Fecha de la bitácora.</param>
        /// <param name="titulo">Titulo de la bitácora.</param>
        /// <param name="detalle">Detalle de la bitácora.</param>
        /// <param name="hito">Detalle de la bitácora.</param>
        private void IngresarBitacoraProcesoSancion(int procesoSancionId, DateTime fecha, string titulo, string detalle, bool hito)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora(); // Se crea una instancia al repositorio de la tabla ProcesoSancionBitacora.
                var procesoSancionBitacora = new ProcesoSancionBitacoraDto // Se crea una instancia del objeto ProcesoSancionBitacoraDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    FechaRegistro = fecha, // Se asocia la fecha de la bitácora.
                    Titulo = !string.IsNullOrEmpty(titulo) ? titulo.Trim() : null, // Se asocia el título de la bitácora.
                    Detalle = detalle, // Se asocia el detalle de la bitácora.
                    Hito = hito, // Se asocia el flag que marca como hito la bitácora.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionBitacoraRepository.Add(procesoSancionBitacora); // Se ingresa un registro en la tabla ProcesoSancionBitacora.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando de la asignación de instructores y/o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="procesoSancion">Objeto DatoProcesoSancionatorio.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        private void EnviarEmailAsignarEncargado(DatoProcesoSancion procesoSancion, IList<SmaUsuario> listadoUsuario)
        {
            const string subject = "Nueva Asignación de Encargados de un Procedimiento Sancionatorio - SIPROS";
            var sb = new StringBuilder();
            var emailList = listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct(); // Se genera una lista de correos destinatarios.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS ud. ha sido asignado(a) Instructor Titular, Instructor Suplente o Técnico del procedimiento sancionatorio <b>" + procesoSancion.ProcesoSancion.Expediente + "</b>.</p>");
            sb.Append("<p>");
            sb.Append("Como Instructor Titular ha sido asignado(a) " + Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Titular) + ".<br />");
            sb.Append("Como Instructor Suplente ha sido asignado(a) " + Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Suplente) + ".<br />");
            sb.Append("Como Técnico ha sido asignado(a) " + Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Tecnico) + ".");
            sb.Append("</p>");
            sb.Append("<p>El detalle del procedimiento sancionatorio es el siguiente:</p>");
            sb.Append("<ol>");
            sb.Append("<li>Titular(es)<ul>");
            foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
            sb.Append("</ul></li>");
            sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
            foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
            sb.Append("</ul></li>");
            if (procesoSancion.Antecedentes.Any()) // Existen antecedentes asociados.
            {
                sb.Append("<li>Antecedente(s)<ul>");
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ol>");
            sb.Append("<p>Para revisar los detalles ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancion.ProcesoSancion.ProcesoSancionId }) + "'>aquí</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(",", emailList); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se obtiene una lista de los correos que las personas con perfil jefe.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Función que retorna el listado de documentos disponibles para subir a un sancionatorio determinado dependiendo de su estado.
        /// </summary>
        /// <param name="procesoSancionEstadoId">Identificador del estado del proceso sancionatorio.</param>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public IList<ProcesoSancionTipoDocumentoDto> ObtenerListadoDocumentoDisponible(byte procesoSancionEstadoId, int procesoSancionId)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                var listadoTipoDocumento = new List<Byte>(); // Se genera una instancia a un listado de tipo entero.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                var procesoSancionInstructor = procesoSancionInstructorRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionInstructor.
                var esJefatura = SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador }));
                switch (procesoSancionEstadoId) // Se valida el estado del sancionatorio.
                {
                    case (byte)EnumProcesoSancionEstado.FormulaciónDeCargos:
                        listadoTipoDocumento.AddRange(new List<Byte>() // Se añaden documentos por defecto.
                        {
                            (byte) EnumProcesoSancionTipoDocumento.RegistroAsistenciaCumplimiento,
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        if (!procesoSancionFechaRepository.Exists(procesoSancionId, (byte) EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId)) // No existe fecha de notificación de formulación de cargos.
                        {
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos); // Se añade el tipo de documento.
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.NotificacionFallidaFdC); // Se añade el tipo de documento.
                        }
                        else // Caso contrario.
                        {
                            var fechaNotificacionFdc = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de notificación de formulación de cargos.
                            if (procesoSancionFechaRepository.Exists(procesoSancionId, (byte) EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId)) // Existe fecha de ampliación de plazo para presentar descargos.
                            {
                                if (Diccionario.GetDiaHabil(fechaNotificacionFdc, DateTime.Now, 0) <= 22) // 22 días hábiles al momento de tener ampliación de plazo para descargo.
                                    listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Descargos); // Se añade el tipo de documento.
                            }
                            else // Caso contrario.
                            {
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos); // Se añade el tipo de documento.
                                if (Diccionario.GetDiaHabil(fechaNotificacionFdc, DateTime.Now, 0) <= 15) // 15 días hábiles por defecto para presentar los descargos.
                                    listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Descargos); // Se añade el tipo de documento.
                            }
                            if (procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId)) // Existe fecha de ampliación de plazo para presentar el programa de cumplimiento.
                            {
                                if (Diccionario.GetDiaHabil(fechaNotificacionFdc, DateTime.Now, 0) <= 15) // 15 días hábiles al momento de tener ampliación de plazo para presentación de PdC.
                                    listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC); // Se añade el tipo de documento.
                            }
                            else // Caso contrario.
                            {
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC); // Se añade el tipo de documento.
                                if (Diccionario.GetDiaHabil(fechaNotificacionFdc, DateTime.Now, 0) <= 10) // 10 días hábiles por defecto para presentar el PdC.
                                    listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC); // Se añade el tipo de documento.
                            }
                            if (!procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId) && !procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId)) // No existe fecha de ampliación de plazo ni de descargos ni de presentación de PdC.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC); // Se añade el tipo de documento.

                            listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.PDCPresentacionExtemporanea,
                                (byte) EnumProcesoSancionTipoDocumento.PDCInadmisibilidadPorExtemporaneidad,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                                (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                            });
                        }
                        break;
                    case (byte)EnumProcesoSancionEstado.PdcAnálisis:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.RegistroAsistenciaCumplimiento,
                            (byte) EnumProcesoSancionTipoDocumento.DeclaraNoPresentadoPdc,
                            (byte) EnumProcesoSancionTipoDocumento.PdcSolicitaRevisiónDfz,
                            (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesDfz,
                            (byte) EnumProcesoSancionTipoDocumento.PdcObservacionesSma,
                            (byte) EnumProcesoSancionTipoDocumento.AprobaciónPdC,
                            (byte) EnumProcesoSancionTipoDocumento.PdcRefundido,
                            (byte) EnumProcesoSancionTipoDocumento.RechazoPdC,
                            (byte) EnumProcesoSancionTipoDocumento.Descargos,
                            (byte) EnumProcesoSancionTipoDocumento.Otros,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudAsistenciaAlCumplimiento,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.PdcEjecución:
                        if (!procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId))
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC);
                        listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC,
                                (byte) EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio,
                                (byte) EnumProcesoSancionTipoDocumento.PdcRefundido,
                                (byte) EnumProcesoSancionTipoDocumento.Otros,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                                (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                            });
                        break;
                    case (byte)EnumProcesoSancionEstado.PdcEjecutado:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.Otros,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                                (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                                (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                                (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                            });
                        if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId))
                        {
                            var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId);
                            if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura))
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen);
                        }
                        break;
                    case (byte)EnumProcesoSancionEstado.DictamenProceso:
                        var arrayEstadoAnterior = new[] { (byte)EnumProcesoSancionEstado.Reclamación, (byte)EnumProcesoSancionEstado.RespuestaTribunalAmbientalPendiente, (byte)EnumProcesoSancionEstado.EnCasación };
                        var arrayDocumentoAnterior = new[] { (byte)EnumProcesoSancionTipoDocumento.SentenciaTribunalAmbiental, (byte)EnumProcesoSancionTipoDocumento.SentenciaCorteSuprema };
                        var ultimoDocumentoProcesoSancion = procesoSancionDocumentoRepository.ObtenerUltimoDocumentoConExclusión(procesoSancionId, (byte)EnumProcesoSancionTipoDocumento.Otros); // Se obtiene el último documento del proceso sancionatorio.
                        if (arrayEstadoAnterior.Contains(procesoSancionRepository.ObtenerPenultimoEstado(procesoSancionId)) && arrayDocumentoAnterior.Contains(ultimoDocumentoProcesoSancion.ProcesoSancionTipoDocumentoId)) // Cumple la condición del último estado del sancionatorio con el último documento subido en éste.
                        {
                            listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.ReaperturaProcedimiento,
                                (byte) EnumProcesoSancionTipoDocumento.Otros,
                            });
                        }
                        else // Caso contrario.
                        {
                            listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio,
                                (byte) EnumProcesoSancionTipoDocumento.SolicitudDiligencias,
                                (byte) EnumProcesoSancionTipoDocumento.TérminoInvestigación,
                                (byte) EnumProcesoSancionTipoDocumento.Descargos,
                                (byte) EnumProcesoSancionTipoDocumento.Otros,
                            });
                            if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo de sanción asociado al sancionatorio.
                            {
                                var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                                if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura)) // Modelo de sanción terminado e instructores del caso.
                                    listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen); // Se añade el tipo de documento.
                            }
                        }
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.PDCPresentacionExtemporanea,
                            (byte) EnumProcesoSancionTipoDocumento.PDCInadmisibilidadPorExtemporaneidad,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudAsistenciaAlCumplimiento,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.NotificacionRechazoPDC,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.DictamenPendiente:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte)EnumProcesoSancionTipoDocumento.Otros,
                            (byte) EnumProcesoSancionTipoDocumento.PDCPresentacionExtemporanea,
                            (byte) EnumProcesoSancionTipoDocumento.PDCInadmisibilidadPorExtemporaneidad,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudAsistenciaAlCumplimiento,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.NotificacionRechazoPDC,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });

                        if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo de sanción asociado al sancionatorio.
                        {
                            var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                            if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura)) // Modelo de sanción terminado e instructores del caso.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen); // Se añade el tipo de documento.
                        }
                        if (procesoSancionRepository.GetById(procesoSancionId).ProgramaCumplimiento) // Proceso Sancionatorio flujo por programa de cumplimiento.
                        {
                            if ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura) // Instructores del caso.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen);
                        }
                        if (procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId)) // Existe fecha de ampliación de plazo para presentar descargos.
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Descargos); // Se añade el tipo de documento.
                        else // Caso contrario.
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos); // Se añade el tipo de documento.
                        break;
                    case (byte)EnumProcesoSancionEstado.TerminoProbatorio:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio,
                            (byte) EnumProcesoSancionTipoDocumento.Otros,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.TerminoProbatorioConcluido:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.TérminoInvestigación,
                            (byte) EnumProcesoSancionTipoDocumento.Otros,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });

                        if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo de sanción asociado al sancionatorio.
                        {
                            var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                            if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura)) // Modelo de sanción terminado e instructores del caso.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen); // Se añade el tipo de documento.
                        }
                        break;
                    case (byte)EnumProcesoSancionEstado.TérminoInvestigación:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.Otros,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable,
                            (byte) EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito,
                            (byte) EnumProcesoSancionTipoDocumento.SolicitudReposicion,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionTienePresente,
                            (byte) EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma
                        });
                        if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo de sanción asociado al sancionatorio.
                        {
                            var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                            if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura)) // Modelo de sanción terminado e instructores del caso.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen); // Se añade el tipo de documento.
                        }
                        break;
                    case (byte)EnumProcesoSancionEstado.Suspendido:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.ReabreProcedimientoSuspendido,
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.DevueltoDSCPorArt54:
                        if (procesoSancionFechaRepository.Exists(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificacionOrdenaNuevasDiligenciasArt54, procesoSancionVersion.ProcesoSancionVersionId))
                            listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen);
                        listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Otros);
                        break;
                    default:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        break;
                }
                return procesoSancionTipoDocumentoRepository.FetchAll(listadoTipoDocumento);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el listado de documentos de ampliación de plazo para subir un programa de cumplimiento a un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        public IList<ProcesoSancionTipoDocumentoDto> ObtenerListadoAmpliacionPlazoPdc()
        {
            try
            {
                return procesoSancionTipoDocumentoRepository.FetchAll(new List<Byte>()
                {
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC,
                    (byte) EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para subir un documento un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgregarDocumento(int procesoSancionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlTipoDocumento"])) // Se valida el tipo de documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el tipo de documento.";
                    return proceso;
                }
                var listadoDocumentoDisponible = ObtenerListadoDocumentoDisponible(procesoSancionRepository.GetById(procesoSancionId).ProcesoSancionEstadoId, procesoSancionId); // Se obtiene un listado de documentos disponibles a subir.
                if (listadoDocumentoDisponible.Any(r => r.ProcesoSancionTipoDocumentoId == Convert.ToByte(formCollection["ddlTipoDocumento"])) == false) // Se valida el tipo de documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El documento que se quiere subir no aplica para el estado actual del procedimiento sancionatorio.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC && string.IsNullOrEmpty(formCollection["rdoAsistenciaTitular"])) // Se valida la asistencia del titular.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe especificar la Asistencia del Titular.";
                    return proceso;
                }
                if ((new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC, (byte)EnumProcesoSancionTipoDocumento.RechazoPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumento"])) && string.IsNullOrEmpty(formCollection["txtNumero"])) // Se valida el número del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el número del documento.";
                    return proceso;
                }
                if ((new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC, (byte)EnumProcesoSancionTipoDocumento.RechazoPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumento"])) && string.IsNullOrEmpty(formCollection["txtAño"])) // Se valida el año del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el año del documento.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC) // Validaciones personalizadas para el documento de Aprobación de Programa de Cumplimiento.
                {
                    if (string.IsNullOrEmpty(formCollection["txtFechaAproximadaTerminoEjecucionPdC"])) // Se valida la fecha apróximada de término del programa de cumplimiento.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "Debe especificar la fecha aproximada de término ejecución del programa de cumplimiento.";
                        return proceso;
                    }
                    if (string.IsNullOrEmpty(formCollection["rdoBifurcarSancionatorio"])) // Se valida la bifurcación del sancionatorio.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "Se debe especificar si se debe realizar una bifurcación del procedimiento sancionatorio.";
                        return proceso;
                    }
                    if (formCollection["rdoBifurcarSancionatorio"].Equals("True") && string.IsNullOrEmpty(formCollection["chbHecho"])) // Se valida los hechos que pasarán a ser parte del nuevo sancionatorio.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "Se debe seleccionar al menos un hecho infraccional que el titular se haya comprometido a cumplir.";
                        return proceso;
                    }
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC && string.IsNullOrEmpty(formCollection["txtFechaTerminoEjecucionPdC"])) // Se valida la fecha de termino de ejecución del programa de cumplimiento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar la fecha de término de ejecución del programa de cumplimiento.";
                    return proceso;
                }
                if ((Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio && string.IsNullOrEmpty(formCollection["txtFechaTerminoProbatorio"])) || (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio && string.IsNullOrEmpty(formCollection["txtFechaTerminoProbatorio"])))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar la fecha de término probatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtNombre"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento a añadir al procedimiento sancionatorio.";
                    return proceso;
                }
                var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                if (flDocumento.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumento.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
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
        /// Método que se encarga de quitar la marca de programa de cumplimiento a un documento asociado a un proceso determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador del tipo de documento.</param>
        private void DesactivarDocumentoProgramaCumplimiento(int procesoSancionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                if (procesoSancionTipoDocumentoId == (byte) EnumProcesoSancionTipoDocumento.PdcRefundido) // Documento es un PdC Refundido.
                    procesoSancionDocumentoRepository.DesactivarDocumentoProgramaCumplimiento(procesoSancionId, SmaSeguridad.UserId); // Se desactiva el documento previo marcado como programa de cumplimiento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <param name="edicionDocumento">Flag que indica si corresponde a una edición de un documento existente.</param>
        private void IngresarProcesoSancionDocumento(ProcesoSancionDto procesoSancionDto, FormCollection formCollection, HttpPostedFileBase flDocumento, bool edicionDocumento = false)
        {
            try
            {
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId; // Se obtiene la versión actual del proceso sancionatorio.
                var listadodocumentoPdC = new byte[] { (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC, (byte)EnumProcesoSancionTipoDocumento.PdcRefundido }; // Se declara un arreglo que indica el listado de documentos que son de programa de cumplimiento.
                var procesoSancionDocumento = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                {
                    ProcesoSancionId = procesoSancionDto.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoDocumentoId = Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), // Se asocia el identificador del tipo de documento.
                    ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                    Orden = !string.IsNullOrEmpty(formCollection["txtOrden"]) ? Convert.ToInt32(formCollection["txtOrden"].Trim()) : procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionDto.ProcesoSancionId), // Se asocia el orden del documento.
                    FechaDocumento = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), // Se asocia la fecha del documento.
                    Nombre = formCollection["txtNombre"].Trim(), // Se asocia el nombre del documento.
                    Numero = !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt16(formCollection["txtNumero"].Trim()) : (Int16?)null, // Se asocia el número del documento.
                    Año = !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, // Se asocia el año del documento.
                    InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = flDocumento.ContentType, // Se asocia el tipo de archivo del documento.
                    ContentLength = flDocumento.ContentLength, // Se asocia el tamaño del documento.
                    ExtensionName = Path.GetExtension(flDocumento.FileName).ToLower(), // Se obtiene la extensión del documento.
                    ProgramaCumplimiento = (listadodocumentoPdC.Contains(Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()))), // Se asocia el flag que indica si el documento es un programa de cumplimiento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                    FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Reservado = (Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()) == (byte)EnumProcesoSancionTipoDocumento.Dictamen), // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                };
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente); // Se genera el path donde se guardará el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                if (!Directory.Exists(procesoSancionDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(procesoSancionDirectory); // Se crea el directorio.
                var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumento.InternalFileName); // Se genera el path temporal del archivo.
                flDocumento.SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumento.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", flDocumento.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                if (!System.IO.File.Exists(Path.Combine(procesoSancionDirectory, procesoSancionDocumento.InternalFileName + ".zip"))) // Se valida que exista el documento en la carpeta del expediente.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", flDocumento.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                procesoSancionDocumentoRepository.Add(procesoSancionDocumento); // Se ingresa un registro en la tabla ProcesoSancionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarProcesoSancionDocumento(ProcesoSancionDto procesoSancionDto, byte procesoSancionTipoDocumentoId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId; // Se obtiene la versión actual del proceso sancionatorio.
                var procesoSancionDocumento = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                {
                    ProcesoSancionId = procesoSancionDto.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoDocumentoId = procesoSancionTipoDocumentoId, // Se asocia el identificador del tipo de documento.
                    ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                    Orden = !string.IsNullOrEmpty(formCollection["txtOrden"]) ? Convert.ToByte(formCollection["txtOrden"].Trim()) : procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionDto.ProcesoSancionId), // Se asocia el orden del documento.
                    FechaDocumento = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), // Se asocia la fecha del documento.
                    Nombre = formCollection["txtNombre"].Trim(), // Se asocia el nombre del documento.
                    Numero = !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt16(formCollection["txtNumero"].Trim()) : (Int16?)null, // Se asocia el número del documento.
                    Año = !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, // Se asocia el año del documento.
                    InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = flDocumento.ContentType, // Se asocia el tipo de archivo del documento.
                    ContentLength = flDocumento.ContentLength, // Se asocia el tamaño del documento.
                    ExtensionName = Path.GetExtension(flDocumento.FileName).ToLower(), // Se obtiene la extensión del documento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                    FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Reservado = (procesoSancionTipoDocumentoId == (byte)EnumProcesoSancionTipoDocumento.Dictamen), // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente); // Se genera el path donde se guardará el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                if (!Directory.Exists(procesoSancionDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(procesoSancionDirectory); // Se crea el directorio.
                var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumento.InternalFileName); // Se genera el path temporal del archivo.
                flDocumento.SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumento.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", flDocumento.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                procesoSancionDocumentoRepository.Add(procesoSancionDocumento); // Se ingresa un registro en la tabla ProcesoSancionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="nombreDocumento">Nombre del documento.</param>
        /// <param name="numeroDocumento">Número del documento.</param>
        /// <param name="añoDocumento">Año del documento.</param>
        /// <param name="documentoDigital">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarProcesoSancionDocumento(ProcesoSancionDto procesoSancionDto, byte procesoSancionTipoDocumentoId, DateTime fechaDocumento, string nombreDocumento, string numeroDocumento, string añoDocumento, HttpPostedFileBase documentoDigital)
        {
            try
            {
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId; // Se obtiene la versión actual del proceso sancionatorio.
                var procesoSancionDocumento = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                {
                    ProcesoSancionId = procesoSancionDto.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoDocumentoId = procesoSancionTipoDocumentoId, // Se asocia el identificador del tipo de documento.
                    ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                    Orden = procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionDto.ProcesoSancionId), // Se asocia el orden del documento.
                    FechaDocumento = fechaDocumento, // Se asocia la fecha del documento.
                    Nombre = nombreDocumento, // Se asocia el nombre del documento.
                    Numero = !string.IsNullOrEmpty(numeroDocumento) ? Convert.ToInt16(numeroDocumento.Trim()) : (Int16?)null, // Se asocia el número del documento.
                    Año = !string.IsNullOrEmpty(añoDocumento) ? Convert.ToInt16(añoDocumento) : (Int16?)null, // Se asocia el año del documento.
                    InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = documentoDigital.ContentType, // Se asocia el tipo de archivo del documento.
                    ContentLength = documentoDigital.ContentLength, // Se asocia el tamaño del documento.
                    ExtensionName = Path.GetExtension(documentoDigital.FileName).ToLower(), // Se obtiene la extensión del documento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                    FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Reservado = (procesoSancionTipoDocumentoId == (byte)EnumProcesoSancionTipoDocumento.Dictamen), // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente); // Se genera el path donde se guardará el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                if (!Directory.Exists(procesoSancionDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(procesoSancionDirectory); // Se crea el directorio.
                var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumento.InternalFileName); // Se genera el path temporal del archivo.
                documentoDigital.SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumento.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", documentoDigital.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                procesoSancionDocumentoRepository.Add(procesoSancionDocumento); // Se ingresa un registro en la tabla ProcesoSancionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la glosa a incorporar en el calendario al subir la notificación de formulación de cargos.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipoNotificacion.</param>
        /// <returns></returns>
        private String DetalleTipoNotifBitacoraSancion(int id)
        {
            string response = string.Empty;
            switch (id)
            {
                case 1:
                    response = "Se notifica al titular personalmente que la SMA ha formulado cargos en su contra.";
                    break;
                case 2:
                    response = "Se notifica al titular mediante carta certificada que la SMA ha formulado cargos en su contra.";
                    break;
                case 3:
                    response = "Se notifica al titular mediante el diario oficial que la SMA ha formulado cargos en su contra.";
                    break;
                case 4:
                    response = "Se notifica al titular mediante correo electronico que la SMA ha formulado cargos en su contra.";
                    break;
                default:
                    response = "Se notifica al titular que la SMA ha formulado cargos en su contra.";
                    break;
            }
            return response;
        }

        /// <summary>
        /// Función que retorna la glosa a incorporar en el calendario al subir la notificación que aprueba el PdC
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipoNotificacion</param>
        /// <returns></returns>
        private String DetalleBitacoraNotificacionApruebaPdC(int id)
        {
            string response = string.Empty;
            switch (id)
            {
                case 1:
                    response = "Se notifica al titular personalmente que la SMA ha aprobado el programa de cumplimiento";
                    break;
                case 2:
                    response = "Se notifica al titular mediante carta certificada que la SMA ha aprobado el programa de cumplimiento";
                    break;
                case 3:
                    response = "Se notifica al titular mediante el diario oficial que la SMA ha aprobado el programa de cumplimiento";
                    break;
                case 4:
                    response = "Se notifica al titular mediante correo electronico que la SMA ha aprobado el programa de cumplimiento";
                    break;
                default:
                    response = "Se notifica al titular que la SMA ha aprobado el programa de cumplimiento";
                    break;
            }
            return response;
        }

        /// <summary>
        /// Función que se encarga de registrar una notificación de un proceso sancionatorio determinado
        /// </summary>
        /// <param name="procesoSancionFechaId">Identificador de la fecha de notificación del proceso sancionatorio</param>
        /// <param name="procesoSancionEstadoId">Identificador del estado del proceso sancionatorio</param>
        /// <param name="procesoSancionTipoNotificacionId">Identificador del tipo de notificación</param>
        /// <returns></returns>
        private ProcesoSancionNotificacionDto RegistrarProcesoSancionNotificacion(int procesoSancionFechaId, byte procesoSancionEstadoId, byte procesoSancionTipoNotificacionId)
        {
            IProcesoSancionNotificacion procesoSancionNotificacionRepository = new RProcesoSancionNotificacion();
            var procesoSancionNotificacion = new ProcesoSancionNotificacionDto();
            if (procesoSancionNotificacionRepository.Exists(procesoSancionFechaId))
                procesoSancionNotificacion = procesoSancionNotificacionRepository.Get(procesoSancionFechaId);
            else
                procesoSancionNotificacion = new ProcesoSancionNotificacionDto
                {
                    ProcesoSancionFechaId = procesoSancionFechaId,
                    ProcesoSancionEstadoId = procesoSancionEstadoId
                };
            procesoSancionNotificacion.ProcesoSancionTipoNotificacionId = procesoSancionTipoNotificacionId;
            procesoSancionNotificacion.EstadoRegistro = true;
            procesoSancionNotificacion.UsuarioId = SmaSeguridad.UserId;
            if (procesoSancionNotificacion.ProcesoSancionNotificacionId > 0)
                return procesoSancionNotificacionRepository.Update(procesoSancionNotificacion);
            else
                return procesoSancionNotificacionRepository.Add(procesoSancionNotificacion);
        }

        /// <summary>
        /// Método que se encarga de actualizar un estado de un proceso sancionatorio al subir un documento que marque un hito en el mismo.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private async Task CambiarEstadoSancionatorio(ProcesoSancionDto procesoSancionDto, byte procesoSancionTipoDocumentoId, DateTime fechaDocumento, FormCollection formCollection)
        {
            try
            {
                bool actualizarSancionatorio = true; // Se declara variable que indica actualizar un proceso sancionatorio.
                DateTime fechalimite, fechaLimitePresentacionPdC, fechaLimiteDescargos; // Se declaran variables de fechas a utilizar.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                switch (procesoSancionTipoDocumentoId)
                {
                    case (byte)EnumProcesoSancionTipoDocumento.PDCPresentacionExtemporanea:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.PDCPresentacionExtemporanea, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PDC Presentación Extemporánea", "Se presenta PDC fuera del plazo establecido", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.NotificacionFallidaFdC:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificacionFallidaFormulacionDeCargos, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Notificación Fallida de Formulación de Cargos", "No fue posible efectuar la notificación de la formulación de cargos", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PDCInadmisibilidadPorExtemporaneidad:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.PDCInadmisibilidadPorExtemporaneidad, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PDC – Inadmisibilidad por extemporaneidad", "Se declaró inadmisible el programa de cumplimiento, atendida su presentación de forma extemporánea", true);
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso; // Se cambia el estado del proceso sancionatorio.
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoCausalDeAfectacion:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.CertificadoMedicoConMeritoCausalAfectacion, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Certificado médico con causal de afectación", "Se presentó certificado médico con causal de afectación", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.CertificadoMedicoConMeritoReceptorVulnerable:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.CertificadoMedicoConMeritoReceptorVulnerable, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Certificado médico asociado a receptor vulnerable", "Se presentó certificado médico asociado a receptor vulnerable", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.CertificadoMedicoSinMerito:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.CertificadoMedicoSinMerito, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Certificado médico", "Se presentó certificado médico", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.SolicitudAsistenciaAlCumplimiento:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudAsistenciaAlCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Solicitud de Asistencia al Cumplimiento", "Se presentó solicitud de reunión de asistencia al cumplimiento", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.SolicitudReposicion:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudReposicion, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Presentación de recurso de reposición", "Se presentó recurso de reposición", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ResolucionTienePresenteDescargos:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResolucionTienePresenteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Resolución tiene presente descargos", "Se dictó resolución que tiene presente descargos", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ResolucionTieneIncorporadoAntecedentesQueIndica:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResolucionTieneIncorporadoAntecedentesQueIndica, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Resolución que tiene por incorporados los antecedentes que indica", "Se dictó resolución que incorpora nuevos antecedentes", true);
                        actualizarSancionatorio = false;
                        break;
                   case (byte)EnumProcesoSancionTipoDocumento.NotificacionRechazoPDC:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResolucionTieneIncorporadoAntecedentesQueIndica, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Notificación del Rechazo de PDC", "Se notifica al titular que se rechaza el programa de cumplimiento presentado", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ResolucionTienePresente:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResolucionTienePresente, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Resolución tiene presente", "Se emite resolución la tiene presente", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ResolucionPrevioProveerVengaEnForma:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ResolucionPrevioProveerVengaEnForma, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Resolución Previo Proveer - Venga en forma", "Se emite la resolución previo proveer", true);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos:
                        var tipoNotificacionFdC = Convert.ToByte(formCollection["sltProcesoSancionTipoNotificacion"].Trim());
                        var fechaNotificacionFdC = CalcularFechaNotificacion(tipoNotificacionFdC, fechaDocumento);
                        fechaLimitePresentacionPdC = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, fechaNotificacionFdC);
                        fechaLimiteDescargos = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, fechaNotificacionFdC);
                        var procesoSancionFecha = IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, fechaNotificacionFdC);
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC);
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaNotificacionFdC, "Notificación Formulación de Cargos", DetalleTipoNotifBitacoraSancion(tipoNotificacionFdC), true);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Fecha Límite Presentación PdC", "Fecha límite que tiene el titular para presentar el programa de cumplimiento.", true);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Fecha Límite Descargos", "Fecha límite que tiene el titular para presentar sus descargos.", true);
                        RegistrarProcesoSancionNotificacion(procesoSancionFecha.ProcesoSancionFechaId, procesoSancionDto.ProcesoSancionEstadoId, tipoNotificacionFdC);
                        if (procesoSancionAmpliacionPlazoRepository.Exists(procesoSancionDto.ProcesoSancionId, (int)EnumProcesoSancionAmpliacionPlazoTipo.AmpliacionAutomaticaPDCYDescargos))
                            AmpliacionPlazoPdcDescargos(procesoSancionDto, fechaDocumento, procesoSancionVersion);
                        actualizarSancionatorio = false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos:
                        fechalimite = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                        fechaLimiteDescargos = Diccionario.SumarDiaHabil(fechalimite, 7); // Se genera la nueva fecha límite de descargos.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la nueva fecha límite.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo de Descargos", "Se amplía el plazo para que el titular presente sus descargos asociados al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Nueva Fecha Límite Descargos", "Se actualiza la fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC:
                        fechalimite = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                        fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(fechalimite, 5); // Se genera la nueva fecha límite de presentación del programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo Presentación de PdC", "Se amplía el plazo para que el titular presente el programa de cumplimiento asociado al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Nueva Fecha Límite Presentación PdC", "Se actualiza la fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC:
                        AmpliacionPlazoPdcDescargos(procesoSancionDto, fechaDocumento, procesoSancionVersion);
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC:
                        DateTime fechaLimiteAprobacionRechazoPdc; // Se declara fecha a utilizar.
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.PdcAnálisis; // Se cambia el estado del proceso sancionatorio.
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Presentación de PdC", "Se presenta el programa de cumplimiento, en el cual el infractor propone una serie de medidas correctivas para que sean evaluadas por la SMA.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarProcesoSancionProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, procesoSancionDocumentoRepository.Get(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC).ProcesoSancionDocumentoId, Convert.ToBoolean(formCollection["rdoAsistenciaTitular"])); // Se ingresa un registro en la tabla ProcesoSancionProgramaCumplimiento.
                        fechaLimiteAprobacionRechazoPdc = Diccionario.SumarDiaHabil(fechaDocumento, 60); // Se genera la fecha límite para Aprobacion o Rechazo de  Pdc
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteAprobaciónRechazoPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteAprobacionRechazoPdc); // Se ingresa la fecha límite de Aprobación o Rechazo del PDC.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteAprobacionRechazoPdc, "Fecha Límite Aprobación o Rechazo PDC", " Fecha límite que tiene DSC para aprobar o rechazar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PdcRefundido:
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PdC Refundido", "Se sube el programa de cumplimiento refundido, el cual contiene las condiciones indicadas por la SMA para su respectiva aprobación.", true); // Se genera una bitácora en el proceso sancionatorio.
                        ActualizarProcesoSancionProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, procesoSancionDocumentoRepository.Get(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC).ProcesoSancionDocumentoId); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC:
                        if (!Convert.ToBoolean(formCollection["rdoBifurcarSancionatorio"].Trim())) // No se bifurca el proceso sancionatorio.
                        {
                            procesoSancionDto.ProcesoSancionEstadoId = (byte) EnumProcesoSancionEstado.PdcEjecución; // Se cambia el estado del proceso sancionatorio.
                            procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                            procesoSancionDto.ProgramaCumplimiento = true; // Se marca el sancionatorio como programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte) EnumProcesoSancionTipoFecha.ProgramaCumplimientoAprobado, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha de aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte) EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"])); // Se ingresa la fecha de termino apróximado de ejecución del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Aprobación de PdC", "Se aprueba el programa de cumplimiento presentado por el infractor, por lo que se suspende el procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"]), "Término Aproximado de Ejecución Programa de Cumplimiento", "Fecha estimada de término de ejecución del programa de cumplimiento asociado al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                            GenerarNotificacionApruebaProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, procesoSancionDto.Expediente); // Se genera una notificación a jefatura de la aprobación del programa de cumplimiento.
                            EnviarCorreoElectronicoPdcAprobacion(procesoSancionDto.ProcesoSancionId); // Se envía un correo electrónico a Fiscalía informando la aprobación del programa de cumplimiento.
                        }
                        else // Caso contrario.
                        {
                            var expedienteProcesoSancion = ObtenerExpedienteDisponibleProgramaCumplimiento(); // Se optiene el próximo número de sancionatorio de programa de cumplimiento.
                            procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso; // Se cambia el estado del proceso sancionatorio.
                            procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                            BifurcarProcesoSancionatorio(procesoSancionDto.ProcesoSancionId, expedienteProcesoSancion, formCollection["chbHecho"].Trim()); // Se bifurca el proceso sancionatorio, generando uno nuevo de tipo de programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.BifurcacionProcesoSancionatorio, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha de la bifurcación del procedimiento sancionatorio.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, procesoSancionDto.FechaRegistro, "Bifurcación de Procedimiento Sancionatorio", "Se bifurca el procedimiento sancionatorio, generando el nuevo procedimiento sancionatorio "+ expedienteProcesoSancion + ", el cual contiene todas las infracciones que el titular se ha comprometido a cumplir en su programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                            var nuevoProcesoSancion = procesoSancionRepository.GetByExpediente(expedienteProcesoSancion); // Se obtiene un registro de la tabla ProcesoSancion.
                            var nuevoProcesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(nuevoProcesoSancion.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                            IngresarProcesoSancionFecha(nuevoProcesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.BifurcacionProcesoSancionatorio, nuevoProcesoSancionVersion.ProcesoSancionVersionId, nuevoProcesoSancion.FechaRegistro); // Se ingresa la fecha de la bifurcación del procedimiento sancionatorio.
                            IngresarBitacoraProcesoSancion(nuevoProcesoSancion.ProcesoSancionId, procesoSancionDto.FechaRegistro, "Bifurcación de Procedimiento Sancionatorio", "Se bifurca el procedimiento sancionatorio " + procesoSancionDto.Expediente + ", generando este nuevo procedimiento sancionatorio, el cual contiene todas las infracciones que el titular se ha comprometido a cumplir en su programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                            IngresarProcesoSancionFecha(nuevoProcesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimientoAprobado, nuevoProcesoSancionVersion.ProcesoSancionVersionId, nuevoProcesoSancion.FechaRegistro); // Se ingresa la fecha de aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(nuevoProcesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, nuevoProcesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"])); // Se ingresa la fecha de termino apróximado de ejecución del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(nuevoProcesoSancion.ProcesoSancionId, fechaDocumento, "Aprobación de PdC", "Se aprueba el programa de cumplimiento presentado por el infractor, por lo que se suspende el procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                            IngresarBitacoraProcesoSancion(nuevoProcesoSancion.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"]), "Término Aproximado de Ejecución Programa de Cumplimiento", "Fecha estimada de término de ejecución del programa de cumplimiento asociado al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                            GenerarNotificacionApruebaProgramaCumplimiento(nuevoProcesoSancion.ProcesoSancionId, procesoSancionDto.Expediente, expedienteProcesoSancion); // Se genera una notificación a jefatura de la aprobación del programa de cumplimiento.
                            EnviarCorreoElectronicoPdcAprobacion(nuevoProcesoSancion.ProcesoSancionId); // Se envía un correo electrónico a Fiscalía informando la aprobación del programa de cumplimiento.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC:
                        actualizarSancionatorio = false;
                        var tipoNotificacionApruebaPdc = Convert.ToByte(formCollection["sltProcesoSancionTipoNotificacion"].Trim());
                        var fechaNotificacionApruebaPdc = CalcularFechaNotificacion(tipoNotificacionApruebaPdc, fechaDocumento);
                        var procesoSancionFechaNotApruebaPdc = IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaNotificacionApruebaPdc);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaNotificacionApruebaPdc, "Fecha de Notificación Aprobación PdC", DetalleBitacoraNotificacionApruebaPdC(tipoNotificacionApruebaPdc), true);
                        RegistrarProcesoSancionNotificacion(procesoSancionFechaNotApruebaPdc.ProcesoSancionFechaId, procesoSancionDto.ProcesoSancionEstadoId, tipoNotificacionApruebaPdc);
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PdcSolicitaRevisiónDfz:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.PdcSolicitaRevisiónDfz, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de revisión a DFZ.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PdC - Solicita Revisión a DFZ", "Se solicita la revisión del programa de cumplimiento presentado por el infractor a DFZ, con el objetivo de determinar si éste se aprueba o se rechaza.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PdcObservacionesDfz:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.PdcObservacionesDfz, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de las observaciones realizadas por DFZ sobre el programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PdC - Observaciones de DFZ", "Se responde a la solicitud de revisar el programa de cumplimiento presentado por el infractor, indicando sus observaciones.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PdcObservacionesSma:
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.PdcObservacionesSma, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de la que emite las observaciones de la SMA sobre programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "PdC - Observaciones de la SMA", "Se indica al infractor las condiciones necesarias para aprobar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.DeclaraNoPresentadoPdc:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        procesoSancionDto.ProgramaCumplimiento = false; // Se desmarca el sancionatorio como programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.DeclaraNoPresentadoPdC, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha de la declaración de no presentación del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Declara No Presentado Programa de Cumplimiento", "No se presenta el programa de cumplimiento por parte del infractor, por lo que ordena la consecución del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.RechazoPdC:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        procesoSancionDto.ProgramaCumplimiento = false; // Se desmarca el sancionatorio como programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.RechazoProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del rechazo del progrma de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Rechazo de Programa de Cumplimiento", "Se rechaza el programa de cumplimiento presentado por el infractor, por lo que ordena la consecución del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        RecalcularFechaLimiteBitacora(procesoSancionDto.ProcesoSancionId, "Fecha Límite Dictamen", RecalcularFechaLimiteDictamen(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, (byte)EnumProcesoSancionTipoFecha.RechazoProgramaCumplimiento));// recalcula fechas limite dictamen (presentacion pdc y rechazo pdc)
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        procesoSancionDto.ProgramaCumplimiento = false; // Se desmarca el sancionatorio como programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReinicioProcesoSancionatorio, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del reinicio del proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Reinicia Procedimiento Sancionatorio", "Se reinicia el procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancionDto.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio
                        RecalcularFechaLimiteBitacora(procesoSancionDto.ProcesoSancionId, "Fecha Límite Dictamen", RecalcularFechaLimiteDictamen(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, (byte)EnumProcesoSancionTipoFecha.ReinicioProcesoSancionatorio));// recalcula fechas limite dictamen (presentacion pdc y reinicia pdc)
                        await CambiarEstadoProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, (byte)EnumProgramaCumplimientoEstado.Finalizado);
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.PdcEjecutado; // Se cambia el estado del proceso sancionatorio.
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de ejecución satisfactoria del programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoEjecuciónProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoEjecucionPdC"].Trim())); // Se ingresa la fecha de termino del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ejecución Satisfactoria de PdC", "Se informa a Fiscalía la ejecución satisfactoria del programa de cumplimiento, con objeto de dictar la Resolución Final correspondiente.", true); // Se genera una bitácora en el proceso sancionatorio.
                        await CambiarEstadoProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, (byte)EnumProgramaCumplimientoEstado.Finalizado);
                        EnviarCorreoElectronicoEjecucionSatisfactoriaPdC(procesoSancionDto.ProcesoSancionId); // Se envía un correo electrónico a fiscalía informando la ejecución satisfactoria del programa de cumplimiento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.Descargos:
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Descargos, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha de los descargos.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Descargos", "Se sube documento donde el titular presenta sus descargos a los hechos indicados en la formulación de cargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.TerminoProbatorio;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AbreTérminoAprobatorio, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del inicio del termino probatorio.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"])); // Se ingresa la fecha del del termino probatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Abre Término Probatorio", "Se abre el término probatorio del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"]), "Concluye Término Probatorio", "Finaliza el plazo asociado al término probatorio del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio:
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha de término probatorio.
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmplíaTérminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del inicio del termino probatorio.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"])); // Se ingresa la fecha de ampliación del termino probatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo Término Probatorio", "Se amplía el plazo del término probatorio del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"]), "Concluye Término Probatorio", "Finaliza el plazo adicional asociado al término probatorio del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.TérminoInvestigación:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.TérminoInvestigación;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TérminoInvestigación, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha de termino de la investigación.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Término de la Investigación", "Se da término a la investigación del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.SolicitudDiligencias:
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudDiligencias, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de diligencias.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Solicitud de diligencias (sin término probatorio)", "Se sube documento de solicitud de diligencias del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.Dictamen:
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        if (procesoSancionDto.ProgramaCumplimiento) // Flujo de programa de cumplimiento.
                            procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.ResoluciónSancionatoriaPendienteSuperintendente; // Se cambia el estado del proceso sancionatorio.
                        else // Caso contrario
                        {
                            if (Diccionario.GetDiaHabil(procesoSancionDto.FechaRegistro, DateTime.Now, 0) > 9) // Se validan los días hábiles que han transcurrido desde la fecha del documento.
                                procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.ResoluciónSancionatoriaPendiente; // Se cambia el estado del proceso sancionatorio.
                            else // Caso contrario.
                                procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenEntregado; // Se cambia el estado del proceso sancionatorio.
                        }
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Dictamen, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del dictamen.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Dictamen", "Se sube el dictamen del procedimiento sancionatorio, el cual propone la sanción del caso al Superintendente.", true); // Se genera una bitácora en el proceso sancionatorio.
                        GenerarNotificacionDictamen(procesoSancionDto.ProcesoSancionId, procesoSancionDto.Expediente); // Se genera una notificación a jefatura comunicando la derivación del proceso sancionatorio a fiscalía.
                        await GenerarMemoDerivacionDictamenFiscaliaAsync(procesoSancionDto, SmaSeguridad.UserId); // Se genera el memo de derivación del dictamen.
                        EnviarCorreoElectronicoDictamen(procesoSancionDto.ProcesoSancionId); // Se envía un correo electrónico a Fiscalía informando la aprobación del programa de cumplimiento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ReabreProcedimientoSuspendido:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso;
                        procesoSancionDto.FechaRegistro = fechaDocumento;
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReabreProcedimientoSuspendido, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro);
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Reabre Procedimiento Sancionatorio Suspendido", "Se reabre el procedimiento sancionatorio suspendido.", true);
                        RecalcularFechaLimiteBitacora(procesoSancionDto.ProcesoSancionId, "Fecha Límite Dictamen", RecalcularFechaLimiteDictamen(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.Suspensión, (byte)EnumProcesoSancionTipoFecha.ReabreProcedimientoSuspendido));
                        SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancionDto.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioEnCurso);
                        break;
                    default:
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
                        break;
                }
                if (actualizarSancionatorio) // Se valida el flag de actualización del proceso sancionatorio.
                {
                    procesoSancionDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el usuario que realizó la acción.
                    procesoSancionRepository.Update(procesoSancionDto); // Se actualiza un registro de la tabla ProcesoSancion.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que encapsula funciones que amplian plazo de descargos y presentación pdc.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto</param>
        /// <param name="fechaDocumento">Fecha del documento</param>
        /// <param name="procesoSancionVersion">Objeto ProcesoSancionVersionDto</param>
        public void AmpliacionPlazoPdcDescargos(ProcesoSancionDto procesoSancionDto, DateTime fechaDocumento, ProcesoSancionVersionDto procesoSancionVersion)
        {
            try
            {
                var fechalimite = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                var fechaLimiteDescargos = Diccionario.SumarDiaHabil(fechalimite, 7); // Se genera la nueva fecha límite de descargos.
                IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la nueva fecha límite.
                IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo de Descargos", "Se amplía el plazo para que el titular presente sus descargos asociados al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Nueva Fecha Límite Descargos", "Se actualiza la fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                var fechaLimiteActualPresentacionPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                var fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(fechaLimiteActualPresentacionPdC, 5); // Se genera la nueva fecha límite de presentación del programa de cumplimiento.
                IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo Presentación de PdC", "Se amplía el plazo para que el titular presente el programa de cumplimiento asociado al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Nueva Fecha Límite Presentación PdC", "Se actualiza la fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Procesa datos para recalcular la fecha limite dictamen
        /// </summary>
        /// <param name="procesoSancionId">id de proceso sancion</param>
        /// <param name="procesoSancionVersionId">version proceso sancion</param>
        /// <param name="tipoFechaA">tipo de fecha A</param>
        /// <param name="tipoFechaB">tipo de fecha B</param>
        private DateTime RecalcularFechaLimiteDictamen(int procesoSancionId, int procesoSancionVersionId, byte tipoFechaA, byte tipoFechaB)
        {
            ProcesoSancionFechaDto fechaA;
            ProcesoSancionFechaDto fechaB;
            ProcesoSancionFechaDto fechaLimite;

            int diasHabiles;
            DateTime newDate;
            try
            {
                fechaA = procesoSancionFechaRepository.Get(procesoSancionId, tipoFechaA, procesoSancionVersionId);
                fechaB = procesoSancionFechaRepository.Get(procesoSancionId, tipoFechaB, procesoSancionVersionId);
                diasHabiles = Diccionario.GetDiaHabil(fechaA.Fecha, fechaB.Fecha, 0);

                fechaLimite = procesoSancionFechaRepository.Get(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, procesoSancionVersionId);

                newDate = Diccionario.SumarDiaHabil(fechaLimite.Fecha, diasHabiles);
                fechaLimite.Fecha = newDate;
                return procesoSancionFechaRepository.Update(fechaLimite).Fecha;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                fechaA = null;
                fechaB = null;
                fechaLimite = null;
            }
        }

        /// <summary>
        /// Actualiza la fecha de un proceso sancion bitacora, segun procesoSancionId y titulo
        /// </summary>
        /// <param name="procesoSancionId"></param>
        /// <param name="titulo"></param>
        /// <param name="fechaUpdate"></param>
        private void RecalcularFechaLimiteBitacora(int procesoSancionId, string titulo, DateTime fechaUpdate)
        {
            IProcesoSancionBitacora procesoSancionBitacora = new RProcesoSancionBitacora();
            ProcesoSancionBitacoraDto procesoSancionBitacoraDto;
            try
            {
                procesoSancionBitacoraDto = procesoSancionBitacora.Get(procesoSancionId, titulo);
                procesoSancionBitacoraDto.FechaRegistro = fechaUpdate;
                procesoSancionBitacora.Update(procesoSancionBitacoraDto);
            }
            catch(Exception)
            {
                throw;
            }
            finally
            {
                procesoSancionBitacora = null;
            }
        }

        /// <summary>
        /// Método que se encarga de setear los hechos de un proceso sancionatorio que se ha reiniciado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void ReiniciarHechoInstrumentoProcesoSancion(int procesoSancionId)
        {
            try
            {
                var listadoProcesoSancionHecho = procesoSancionHechoRepository.FetchAll(procesoSancionId); // Se obtiene un listado de registros activos de la tabla ProcesoSancionHecho.
                procesoSancionHechoRepository.Delete(procesoSancionId, SmaSeguridad.UserId); // Se eliminan los hechos asociados al proceso sancionatorio.
                foreach (var procesoSancionHecho in listadoProcesoSancionHecho) // Se recorre el listado.
                {
                    var nuevoProcesoSancionHecho = new ProcesoSancionHechoDto // Se genera una instancia del objeto ProcesoSancionHechoDto.
                    {
                        ProcesoSancionId = procesoSancionHecho.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                        TipoHechoId = procesoSancionHecho.TipoHechoId, // Se asocia el tipo de hecho.
                        InfraccionId = procesoSancionHecho.InfraccionId, // Se asocia la infracción de competencia de la SMA.
                        OrigenHechoId = (byte)EnumOrigenHecho.Reinicio, // Se asocia el origen del hecho sancionatorio.
                        ClasificacionInfraccionId = procesoSancionHecho.ClasificacionInfraccionId, // Se asocia la clasificación de la infracción.
                        Numero = procesoSancionHecho.Numero, // Se asocia el número del hecho.
                        Detalle = procesoSancionHecho.Detalle, // Se asocia el detalle del hecho.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    nuevoProcesoSancionHecho = procesoSancionHechoRepository.Add(nuevoProcesoSancionHecho); // Se ingresa un nuevo registro en la tabla ProcesoSancionHecho.
                    IProcesoSancionHechoInstrumento procesoSancionHechoInstrumentoRepository = new RProcesoSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoInstrumento.
                    var listadoProcesoSancionHechoInstrumento = procesoSancionHechoInstrumentoRepository.FetchAllByProcesoSancionHechoId(procesoSancionHecho.ProcesoSancionHechoId); // Se obtienen los instrumentos asociados al hecho.
                    foreach (var procesoSancionHechoInstrumento in listadoProcesoSancionHechoInstrumento) // Se recorre el listado.
                    {
                        var nuevoProcesoSancionHechoInstrumento = new ProcesoSancionHechoInstrumentoDto // Se crea una instancia del objeto ProcesoSancionHechoInstrumentoDto.
                        {
                            ProcesoSancionHechoId = nuevoProcesoSancionHecho.ProcesoSancionHechoId, // Se asocia el identificador del hecho.
                            InstrumentoSmaId = procesoSancionHechoInstrumento.InstrumentoSmaId, // Se asocia el indentificador del instrumento.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                        };
                        procesoSancionHechoInstrumentoRepository.Add(nuevoProcesoSancionHechoInstrumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoInstrumento.
                    }
                    IProcesoSancionHechoMateriaReceptor procesoSancionHechoMateriaReceptorRepository = new RProcesoSancionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoMateriaReceptor.
                    var listadoProcesoSancionHechoMateriaReceptor = procesoSancionHechoMateriaReceptorRepository.FetchAll(procesoSancionHecho.ProcesoSancionHechoId); // Se obtienen los cuerpos receptores asociados al hecho.
                    foreach (var procesoSancionHechoMateriaReceptor in listadoProcesoSancionHechoMateriaReceptor) // Se recorre el listado.
                    {
                        var nuevoProcesoSancionHechoMateriaReceptor = new ProcesoSancionHechoMateriaReceptorDto // Se crea una instancia del objeto ProcesoSancionHechoMateriaReceptorDto.
                        {
                            ProcesoSancionHechoId = nuevoProcesoSancionHecho.ProcesoSancionHechoId, // Se asocia el identificador del hecho.
                            MateriaAmbientalReceptorId = procesoSancionHechoMateriaReceptor.MateriaAmbientalReceptorId, // Se asocia el indentificador del cuerpo receptor.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                        };
                        procesoSancionHechoMateriaReceptorRepository.Add(nuevoProcesoSancionHechoMateriaReceptor); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionCuestionario.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionCuestionarioPreguntaId">Identificador de la pregunta.</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del sancionatorio.</param>
        /// <param name="respuesta">Respuesta asociada a la pregunta.</param>
        private void IngresarProcesoSancionCuestionatorio(int procesoSancionId, byte procesoSancionCuestionarioPreguntaId, int procesoSancionVersionId, bool respuesta)
        {
            try
            {
                IProcesoSancionCuestionario procesoSancionCuestionarioRepository = new RProcesoSancionCuestionario(); // Se crea una instancia al repositorio de la tabla ProcesoSancionCuestionario.
                var procesoSancionCuestionario = new ProcesoSancionCuestionarioDto // Se crea una instancia del objeto ProcesoSancionCuestionarioDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionCuestionarioPreguntaId = procesoSancionCuestionarioPreguntaId, // Se asocia el identificador de la pregunta del cuestionario.
                    ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Respuesta = respuesta, // Se asocia la respuesta asociada a la pregunta.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionCuestionarioRepository.Add(procesoSancionCuestionario); // Se ingresa un registro en la tabla ProcesoSancionCuestionario.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de retornar el próximo número disponible de un expediente de sancionatorio de tipo programa de cumplimiento.
        /// </summary>
        /// <returns></returns>
        private String ObtenerExpedienteDisponibleProgramaCumplimiento()
        {
            try
            {
                IPreInstruccionReservaExpediente preInstruccionReservaExpedienteRepository = new RPreInstruccionReservaExpediente(); // Se crea una instancia al repositorio de la tabla PreInstruccionReservaExpediente.
                return String.Format("P-{0}-{1}", Convert.ToString(preInstruccionReservaExpedienteRepository.ObtenerProximoExpedienteDisponible(EnumPreInstruccionAntecedenteTipo.ProgramaCumplimiento.ToString(), DateTime.Now.Year.ToString())).PadLeft(3, '0'), DateTime.Now.Year); // Se optiene el próximo número de sancionatorio de programa de cumplimiento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de bifurcar un procedimiento sancionatorio y generar uno nuevo de tipo de programa de cumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="expediente">Expediente del nuevo proceso sancionatorio.</param>
        /// <param name="listadoHecho">Listado de hechos que moveran al nuevo proceso sancionatorio.</param>
        private void BifurcarProcesoSancionatorio(int procesoSancionId, string expediente, string listadoHecho)
        {
            try
            {
                var proceso = procesoSancionRepository.BifurcarProcesoSancionatorio(procesoSancionId, expediente, listadoHecho, SmaSeguridad.UserId); // Se bifurca el proceso sancionatorio, generando uno nuevo de tipo de programa de cumplimiento.
                if (proceso.Respuesta) // Se bifurco correcamente el proceso sancionatorio.
                {
                    var directorioActualProcesoSancion = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionRepository.GetById(procesoSancionId).Expediente); // Se genera el path donde se guardan actualmente los documentos.
                    var directorioProcesoSancion = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(expediente); // Se genera el path donde se guardarán los documento.
                    if (!Directory.Exists(directorioProcesoSancion)) // Se verifica si existe el directorio.
                        Directory.CreateDirectory(directorioProcesoSancion); // Se crea el directorio.
                    var listadoProcesoSancionDocumento = procesoSancionDocumentoRepository.FetchAll(procesoSancionId); // Se obtiene un listado de los documentos activos del proceso sancionatorio.
                    foreach (var procesoSancionDocumento in listadoProcesoSancionDocumento) // Se recorre el listado.
                    {
                        var nombreArchivo = String.Format("{0}.zip", procesoSancionDocumento.InternalFileName); // Se genera el nombre completo del archivo.
                        if (System.IO.File.Exists(Path.Combine(directorioActualProcesoSancion, nombreArchivo))) // Existe el documento.
                            GestionArchivo.CopiarArchivo(nombreArchivo, directorioActualProcesoSancion, directorioProcesoSancion); // Se copia el archivo a la nueva carpeta.
                    }
                    var procesoSancion = procesoSancionRepository.GetByExpediente(expediente); // Se obtiene un registro de la tala ProcesoSancion.
                    var documentoAprobacionPdC = procesoSancionDocumentoRepository.Get(procesoSancion.ProcesoSancionId, procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId).ProcesoSancionVersionId, (byte) EnumProcesoSancionTipoDocumento.AprobaciónPdC);
                    if (documentoAprobacionPdC != null) // Existe el documento.
                    {
                        var nombreArchivo = String.Format("{0}.zip", documentoAprobacionPdC.InternalFileName); // Se genera el nombre completo del archivo.
                        if (System.IO.File.Exists(Path.Combine(directorioActualProcesoSancion, nombreArchivo))) // Existe el documento.
                            GestionArchivo.MoverArchivo(Path.Combine(directorioActualProcesoSancion, nombreArchivo), Path.Combine(directorioProcesoSancion, nombreArchivo)); // Se copia el archivo a la nueva carpeta.
                    }
                }
                else // Caso contrario.
                    throw new Exception("Ha ocurrido un error al bifurcar el procedimiento sancionatorio. Contacte a DSI.");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que ingresa un nuevo registro en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador del tipo de fecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del sancionatorio.</param>
        /// <param name="fechaRegistro">Fecha a registrar.</param>
        private ProcesoSancionFechaDto IngresarProcesoSancionFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, DateTime fechaRegistro)
        {
            var procesoSancionFecha = new ProcesoSancionFechaDto
            {
                ProcesoSancionId = procesoSancionId,
                ProcesoSancionTipoFechaId = procesoSancionTipoFechaId,
                ProcesoSancionVersionId = procesoSancionVersionId,
                Fecha = fechaRegistro,
                FechaRegistro = DateTime.Now,
                EstadoRegistroId = true,
                UsuarioId = SmaSeguridad.UserId
            };
            return procesoSancionFechaRepository.Add(procesoSancionFecha);
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <param name="asistenciaTitular">Booleano que indica la existencia de asistencia al titular.</param>
        private void IngresarProcesoSancionProgramaCumplimiento(int procesoSancionId, int procesoSancionDocumentoId, bool asistenciaTitular)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento();
                if (procesoSancionProgramaCumplimientoRepository.ExistsByProcesoSancionId(procesoSancionId))
                {
                    var activeRecord = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId);
                    activeRecord.EstadoRegistroId = false;
                    activeRecord.FechaRegistro = DateTime.Now;
                    activeRecord.UsuarioId = SmaSeguridad.UserId;
                    procesoSancionProgramaCumplimientoRepository.Update(activeRecord);
                }
                var procesoSancionProgramaCumplimiento = new ProcesoSancionProgramaCumplimientoDto
                {
                    ProcesoSancionId = procesoSancionId,
                    DocumentoId = procesoSancionDocumentoId,
                    AsistenciaTitular = asistenciaTitular,
                    ProcesoPublico = false,
                    FechaRegistro = DateTime.Now,
                    EstadoRegistroId = true,
                    UsuarioId = SmaSeguridad.UserId
                };
                procesoSancionProgramaCumplimientoRepository.Add(procesoSancionProgramaCumplimiento);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <param name="asistenciaTitular">Booleano que indica la existencia de asistencia al titular.</param>
        private void ActualizarProcesoSancionProgramaCumplimiento(int procesoSancionId, int procesoSancionDocumentoId, bool asistenciaTitular)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionProgramaCumplimiento.
                if (procesoSancionProgramaCumplimiento != null)
                {
                    if (procesoSancionProgramaCumplimiento.DocumentoId != procesoSancionDocumentoId || procesoSancionProgramaCumplimiento.AsistenciaTitular != asistenciaTitular) // Existen cambios en el registro.
                    {
                        procesoSancionProgramaCumplimiento.DocumentoId = procesoSancionDocumentoId; // Se asocia el identificador del documento.
                        procesoSancionProgramaCumplimiento.AsistenciaTitular = asistenciaTitular; // Se asocia el flag que indica si existe asistencia al titular en el programa de cumplimiento.
                        procesoSancionProgramaCumplimiento.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        procesoSancionProgramaCumplimiento.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        procesoSancionProgramaCumplimientoRepository.Update(procesoSancionProgramaCumplimiento); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        private void ActualizarProcesoSancionProgramaCumplimiento(int procesoSancionId, int procesoSancionDocumentoId)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancionProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionProgramaCumplimiento.
                if (procesoSancionProgramaCumplimiento.DocumentoId != procesoSancionDocumentoId) // Existen cambios en el registro.
                {
                    procesoSancionProgramaCumplimiento.DocumentoId = procesoSancionDocumentoId; // Se asocia el identificador del documento.
                    procesoSancionProgramaCumplimiento.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    procesoSancionProgramaCumplimiento.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                    procesoSancionProgramaCumplimientoRepository.Update(procesoSancionProgramaCumplimiento); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir la aprobación de un programa de cumplimiento asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionApruebaProgramaCumplimiento(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha aprobado un programa de cumplimiento asociado al proceso sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.Dictamen, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir la aprobación de un programa de cumplimiento asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="antiguoExpediente">Expediente del procedimiento sancionatorio.</param>
        /// <param name="nuevoExpediente">Expediente del nuevo procedimiento sancionatorio.</param>
        private void GenerarNotificacionApruebaProgramaCumplimiento(int procesoSancionId, string antiguoExpediente, string nuevoExpediente)
        {
            try
            {
                var descripcion = String.Format("Se ha bifurcado el procedimiento sancionatorio {0}, generando el procedimiento sancionatorio {1}, al cual se le ha aprobado un programa de cumplimiento'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", antiguoExpediente, nuevoExpediente);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.Dictamen, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando que se ha aprobado el programa de cumplimiento de un procedimiento sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoPdcAprobacion(int procesoSancionId)
        {
            const string subject = "Programa de Cumplimiento Aprobado por DSC - SIPROS";
            var sb = new StringBuilder();
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que ha sido aprobado un programa de cumplimiento correspondiente al procedimiento sancionatorio:</p>");
            sb.Append(String.Format("<p>Expediente: {0}</p>", procesoSancion.ProcesoSancion.Expediente));
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoFiscalizador(); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de generar un memo en formato pdf y de registrarlo en un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción</param>
        /// <returns></returns>
        private async Task GenerarMemoDerivacionDictamenFiscaliaAsync(ProcesoSancionDto procesoSancionDto, int usuarioId)
        {
            IPropuesta propuestaRepository = new RPropuesta();
            var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
            var nombreInternoDocumento = Guid.NewGuid().ToString(); // Se asocia el nombre interno que tendrá el archivo.
            var rutaDocumento = Path.Combine(pathDocumentoTemp, nombreInternoDocumento); // Se obtiene la ruta del archivo.
            var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente); // Se genera el path donde se guardará el documento.
            var numeroMemorandum = await propuestaRepository.ObtenerNumeroMemorandum((int)EnumMemorandumTipo.DerivacionDictamenSuperintendente, DateTime.Now.Year);
            GenerarDocumentoMemoDictamen(procesoSancionDto.ProcesoSancionId, rutaDocumento, (short)numeroMemorandum); // Se genera el memo del dictamen en formato pdf.
            var procesoSancionDocumento = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
            {
                ProcesoSancionId = procesoSancionDto.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                ProcesoSancionTipoDocumentoId = (byte)EnumProcesoSancionTipoDocumento.MemoDsc, // Se asocia el identificador del tipo de documento.
                ProcesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId, // Se asocia la versión actual del proceso sancionatorio.
                Orden = procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionDto.ProcesoSancionId), // Se asocia el orden del documento.
                FechaDocumento = DateTime.Today, // Se asocia la fecha del documento.
                Nombre = "MEMO DERIVACIÓN DICTAMEN A SUPERINTENDENTE", // Se asocia el nombre del documento.
                Numero = (short)numeroMemorandum, // Se asocia el número del documento.
                Año = Convert.ToInt16(DateTime.Today.Year), // Se asocia el año del documento.
                InternalFileName = nombreInternoDocumento, // Se asocia el nombre interno que tendrá el archivo.
                ContentType = "application/pdf", // Se asocia el tipo de archivo del documento.
                ContentLength = 1, // Se asocia el tamaño del documento.
                ExtensionName = ".pdf", // Se obtiene la extensión del documento.
                Comprimido = true, // Se asocia el flag de archivo comprimido.
                UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                Reservado = false, // Se asocia el flag de documento reservado.
                ProcesoPublico = false, // Se asocia el flag de documento público.
                EstadoRegistroId = true, // Se asocia el flag de registro activo.
                UsuarioId = usuarioId // Se asocia el id del usuario que realizó la acción.
            };
            if (!IonicZip.ComprimirArchivo(rutaDocumento, nombreInternoDocumento, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
            {
                TempData["Error"] = String.Format("Ha ocurrido un error al comprimir el archivo {0}.", procesoSancionDocumento.Nombre); // Se asigna un mensaje de error personalizado.
                throw new Exception(TempData["Error"].ToString()); // Se genera una excepción con un mensaje personalizado del error.
            }
            procesoSancionDocumento = procesoSancionDocumentoRepository.Add(procesoSancionDocumento); // Se ingresa un registro en la tabla ProcesoSancionDocumento.

            if (procesoSancionDocumento.ProcesoSancionDocumentoId > 0)
                await propuestaRepository.SumarNumeroMemorandum(numeroMemorandum, DateTime.Now.Year, procesoSancionDto.ProcesoSancionId, (int)EnumMemorandumOrigen.ProcesoSancion, (int)EnumMemorandumTipo.DerivacionDictamenSuperintendente, usuarioId);
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir el dictamen asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionDictamen(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha subido el dictamen asociado al procedimiento sancionatorio {0}, por lo que ha sido derivado a Fiscalía. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.Dictamen, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado. TODO añadir jefatura de fiscalía.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el nombre del instructor que está subiendo el dictamen para añadirlo en la firma del memo que se genera automáticamente.
        /// </summary>
        /// <param name="encargadoSancion">Objeto Encargado.</param>
        /// <returns></returns>
        private String ObtenerNombreInstructorMemoDictamen(Encargado encargadoSancion)
        {
            try
            {
                if (encargadoSancion.TitularId == SmaSeguridad.UserId)
                    return encargadoSancion.Titular;
                else if (encargadoSancion.SuplenteId == SmaSeguridad.UserId)
                    return encargadoSancion.Suplente;
                else
                    return encargadoSancion.Titular;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que genera el memorándum de derivación de Dictamen a Fiscalía
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio</param>
        /// <param name="rutaDocumento">Ruta del documento a generar</param>
        /// <param name="numeroMemo">Número del memo</param>
        public void GenerarDocumentoMemoDictamen(int procesoSancionId, string rutaDocumento, short numeroMemo)
        {
            #region Declaración de Variables
            var rutaLogoSma = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "logoComprobante.png"); // Se obtiene la ruta de la imagen del logo de la sma.
            var rutaLogoGobierno = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "logo-gob_memo.png"); // Se obtiene la ruta de la imagen del logo del gobierno.
            var rutaLogoTimbre = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "sello-dsc.png"); // Se obtiene la ruta de la imagen del logo de timbre enviado.
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen del proceso sancionatorio.
            #endregion

            #region Se aplican las fuentes, colores y estilos
            Font verdana = FontFactory.GetFont("Verdana", 10, Font.NORMAL, BaseColor.BLACK);
            Font arial = FontFactory.GetFont("Arial", 12, Font.BOLD, BaseColor.BLACK);
            Font arialNegrita = FontFactory.GetFont("Arial", 10, Font.BOLD, BaseColor.BLACK);
            Font arialNormal = FontFactory.GetFont("Arial", 10, Font.NORMAL, BaseColor.BLACK);
            #endregion

            #region Definición del documento
            Document documentoMemo = new Document((procesoSancion.Personas.Count > 1) ? PageSize.A4 : PageSize.LETTER); // Documento tamaño Carta.
            PdfWriter writer = PdfWriter.GetInstance(documentoMemo, new FileStream(rutaDocumento, FileMode.Create)); // Se crea la instancia del documento.
            documentoMemo.Open(); // Se abre el documento.
            #endregion

            #region Logo Sma
            Image logoSma = Image.GetInstance(rutaLogoSma); // Se crea la instancia de la imagen.
            logoSma.SetAbsolutePosition(40, ((procesoSancion.Personas.Count > 1) ? 735 : 700)); // Se define la posición del logo.
            logoSma.ScaleToFit(190, 190); // Se define el tamaño del logo
            documentoMemo.Add(logoSma); // Se ingresa el logo al documento.
            #endregion

            #region Logo Gobierno
            Image logoGob = Image.GetInstance(rutaLogoGobierno); // Se crea la instancia de la imagen.
            logoGob.SetAbsolutePosition(511, ((procesoSancion.Personas.Count > 1) ? 735 : 685)); // Se define la posición del logo.
            logoGob.ScaleToFit(60, 60); // Se define el tamaño del logo
            documentoMemo.Add(logoGob); // Se ingresa el logo al documento.
            #endregion

            #region Título
            documentoMemo.Add(new Paragraph("\n\n\n\n"));
            Paragraph titulo = new Paragraph(new Chunk("MEMORÁNDUM D.S.C. - Dictamen Nº " + String.Format("{0} / {1}", numeroMemo, DateTime.Today.Year), arial));
            titulo.Alignment = Element.ALIGN_CENTER; // Se define la alineación del párrafo.
            documentoMemo.Add(titulo); // Se añade el párrafo al documento.
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            #endregion

            #region Tabla Encabezado
            PdfPTable tablaEncabezado = new PdfPTable(2); // Se genera una tabla con 2 columnas.
            tablaEncabezado.TotalWidth = 530f; // Se define el ancho de la tabla.
            tablaEncabezado.LockedWidth = true; // Para que tome el cambio anterior.
            tablaEncabezado.SetWidths(new float[] { 80f, 450f }); // Se define en proporciones el ancho de las columnas.

            PdfPCell cell1 = new PdfPCell(new Paragraph(new Chunk("A:", arialNegrita)));
            cell1.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell1.PaddingTop = 4f; // Se define el padding top de la celda.
            cell1.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell1.Border = 0;
            tablaEncabezado.AddCell(cell1); // Se añade la celda a la tabla.

            PdfPCell cell2 = new PdfPCell(new Paragraph(new Chunk("SUPERINTENDENTE DEL MEDIO AMBIENTE", arialNegrita)));
            cell2.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell2.PaddingTop = 4f; // Se define el padding top de la celda.
            cell2.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell2.Border = 0;
            tablaEncabezado.AddCell(cell2); // Se añade la celda a la tabla.

            PdfPCell cell3 = new PdfPCell(new Paragraph(new Chunk("DE:", arialNegrita)));
            cell3.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell3.PaddingTop = 4f; // Se define el padding top de la celda.
            cell3.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell3.Border = 0;
            tablaEncabezado.AddCell(cell3); // Se añade la celda a la tabla.

            PdfPCell cell4 = new PdfPCell();
            cell4.AddElement(new Paragraph(new Chunk(procesoSancion.EncargadoSancion.Titular.ToUpper(), arialNegrita)));
            cell4.AddElement(new Paragraph(new Chunk("INSTRUCTOR(A)", arialNegrita)));
            cell4.AddElement(new Paragraph(new Chunk("DIVISIÓN DE SANCIÓN Y CUMPLIMIENTO", arialNegrita)));
            cell4.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell4.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell4.Border = 0;
            tablaEncabezado.AddCell(cell4); // Se añade la celda a la tabla.

            PdfPCell cell6 = new PdfPCell(new Paragraph(new Chunk("MAT.", arialNegrita)));
            cell6.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell6.PaddingTop = 4f; // Se define el padding top de la celda.
            cell6.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell6.Border = 0;
            tablaEncabezado.AddCell(cell6); // Se añade la celda a la tabla.

            PdfPCell cell7 = new PdfPCell(new Paragraph(new Chunk("REMITE DICTAMEN ROL: " + procesoSancion.ProcesoSancion.Expediente, arialNegrita)));
            cell7.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell7.PaddingTop = 4f; // Se define el padding top de la celda.
            cell7.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell7.Border = 0;
            tablaEncabezado.AddCell(cell7); // Se añade la celda a la tabla.

            PdfPCell cell8 = new PdfPCell(new Paragraph(new Chunk("FECHA:", arialNegrita)));
            cell8.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell8.PaddingTop = 4f; // Se define el padding top de la celda.
            cell8.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell8.Border = 0;
            tablaEncabezado.AddCell(cell8); // Se añade la celda a la tabla.

            PdfPCell cell9 = new PdfPCell(new Paragraph(new Chunk(Functions.ObtenerFechaFormatoEscrito(DateTime.Today).ToUpper(), arialNegrita)));
            cell9.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
            cell9.PaddingTop = 4f; // Se define el padding top de la celda.
            cell9.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cell9.Border = 0;
            tablaEncabezado.AddCell(cell9); // Se añade la celda a la tabla.

            documentoMemo.Add(tablaEncabezado); // Se añade la tabla al documento.
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.

            // Genera línea
            var y = writer.GetVerticalPosition(true);
            PdfContentByte linea = writer.DirectContent;
            linea.SetLineWidth(0.85f);
            linea.MoveTo(documentoMemo.Left, y);
            linea.LineTo(documentoMemo.Right, y);
            linea.Stroke();
            #endregion

            #region Cuerpo
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            Paragraph cuerpo; // Se declara la instancia al objeto Paragraph.
            if (procesoSancion.Personas.Count > 1) // Existe más de un titular.
            {
                cuerpo = new Paragraph("De conformidad a lo dispuesto en el artículo 53 de la Ley Orgánica de la Superintendencia del Medio Ambiente, se remite dictamen del procedimiento administrativo sancionatorio Rol " + procesoSancion.ProcesoSancion.Expediente + ", seguido contra:\n\n", arialNormal);
                cuerpo.Alignment = Element.ALIGN_JUSTIFIED;
                documentoMemo.Add(cuerpo);

                List numeracion = new List(List.ORDERED, 20f);
                numeracion.SetListSymbol("\u2022");
                numeracion.IndentationLeft = 20f;

                foreach (var item in procesoSancion.Personas) // Se recorre el listado.
                {
                    var listadoUnidadFiscalizable = procesoSancion.UnidadesFiscalizables.Where(u => LibreriaBaseSma.Servicios.UnidadFiscalizable.GetUnidadFiscalizablePorPersona(item.PersonaId).Contains(u.UnidadFiscalizableId)).ToList(); // Se obtiene un listado de las unidades fiscalizables asociadas al titular.
                    var unidadFiscalizable = string.Empty; // Se declara variable string que contendrá el consolidado de unidades fiscalizables del memo del dictamen.
                    if (listadoUnidadFiscalizable.Count > 1) // Existe más de una unidad fiscalizable.
                    {
                        foreach (var uf in listadoUnidadFiscalizable) // Se recorre el listado.
                        {
                            if (uf == listadoUnidadFiscalizable.LastOrDefault()) // Ultimo item.
                                unidadFiscalizable = unidadFiscalizable.Substring(0, unidadFiscalizable.Length - 1) + " y " + uf.Nombre;
                            else // Caso contrario.
                                unidadFiscalizable += uf.Nombre + ",";
                        }
                    }
                    else // Caso contrario.
                        unidadFiscalizable = listadoUnidadFiscalizable.Any() ? listadoUnidadFiscalizable[0].Nombre : string.Empty;
                    numeracion.Add(new ListItem(String.Format("{0}, Rol Único Tributario Nº {1}, titular del proyecto {2}\n", item.Nombre, item.Rut, unidadFiscalizable), arialNormal));
                }
                documentoMemo.Add(numeracion);
                cuerpo = new Paragraph("\nEl expediente sancionatorio se encuentra disponible en el sitio SNIFA.\n\nSaluda atentamente.", arialNormal);
                documentoMemo.Add(cuerpo);
            }
            else // Caso contrario.
            {
                var unidadFiscalizable = string.Empty; // Se declara variable string que contendrá el consolidado de unidades fiscalizables del memo del dictamen.
                if (procesoSancion.UnidadesFiscalizables.Count > 1) // Existe más de una unidad fiscalizable.
                {
                    foreach (var item in procesoSancion.UnidadesFiscalizables) // Se recorre el listado.
                    {
                        if (item == procesoSancion.UnidadesFiscalizables.LastOrDefault()) // Ultimo item.
                            unidadFiscalizable = unidadFiscalizable.Substring(0, unidadFiscalizable.Length - 1) + " y " + item.Nombre;
                        else // Caso contrario.
                            unidadFiscalizable += item.Nombre + ",";
                    }
                }
                else // Caso contrario.
                    unidadFiscalizable = procesoSancion.UnidadesFiscalizables[0].Nombre;
                cuerpo = new Paragraph("De conformidad a lo dispuesto en el artículo 53 de la Ley Orgánica de la Superintendencia del Medio Ambiente, " +
                                             "se remite dictamen del procedimiento administrativo sancionatorio Rol " +
                                             procesoSancion.ProcesoSancion.Expediente + ", seguido contra " + procesoSancion.Personas[0].Nombre +
                                             ", Rol Único Tributario Nº " + procesoSancion.Personas[0].Rut + ", titular del proyecto " +
                                             unidadFiscalizable + ".\n" +
                                             "El expediente sancionatorio se encuentra disponible en el sitio SNIFA.\n\n" +
                                             "Saluda atentamente.", arialNormal);
                cuerpo.Alignment = Element.ALIGN_JUSTIFIED;
                documentoMemo.Add(cuerpo);
            }

            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            #endregion

            #region Logo Timbre
            Image logoTimbre = Image.GetInstance(rutaLogoTimbre); // Se crea la instancia de la imagen.
            logoTimbre.SetAbsolutePosition(200, ((procesoSancion.Personas.Count > 1) ? 218 : 290)); // Se define la posición del logo.
            logoTimbre.ScaleToFit(110, 110); // Se define el tamaño del logo
            #endregion

            #region Tabla Firma
            PdfPTable firma = new PdfPTable(1); // Se genera una tabla con 1 columna.
            firma.TotalWidth = 300f; // Se define el ancho de la tabla.
            firma.LockedWidth = true; // Para que tome el cambio anterior.

            PdfPCell cellImage = new PdfPCell(logoTimbre);
            cellImage.Border = 0;
            cellImage.HorizontalAlignment = Element.ALIGN_CENTER;
            cellImage.VerticalAlignment = Element.ALIGN_MIDDLE;
            firma.AddCell(cellImage);

            PdfPCell cellfirma1 = new PdfPCell(new Paragraph(new Chunk(ObtenerNombreInstructorMemoDictamen(procesoSancion.EncargadoSancion).ToUpper(), arialNormal)));
            cellfirma1.HorizontalAlignment = 50; // Se define el alineamiento al centro.
            cellfirma1.PaddingTop = 4f; // Se define el padding top de la celda.
            cellfirma1.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cellfirma1.Border = 0;
            cellfirma1.HorizontalAlignment = Element.ALIGN_CENTER;
            firma.AddCell(cellfirma1); // Se añade la celda a la tabla.

            PdfPCell cellfirma2 = new PdfPCell(new Paragraph(new Chunk("INSTRUCTOR(A)", arialNormal)));
            cellfirma2.HorizontalAlignment = 50; // Se define el alineamiento al centro.
            cellfirma2.PaddingTop = 4f; // Se define el padding top de la celda.
            cellfirma2.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cellfirma2.Border = 0;
            cellfirma2.HorizontalAlignment = Element.ALIGN_CENTER;
            firma.AddCell(cellfirma2); // Se añade la celda a la tabla.

            PdfPCell cellfirma3 = new PdfPCell(new Paragraph(new Chunk("DIVISIÓN DE SANCIÓN Y CUMPLIMIENTO", arialNormal)));
            cellfirma3.HorizontalAlignment = 50; // Se define el alineamiento al centro.
            cellfirma3.PaddingTop = 4f; // Se define el padding top de la celda.
            cellfirma3.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cellfirma3.Border = 0;
            cellfirma3.HorizontalAlignment = Element.ALIGN_CENTER;
            firma.AddCell(cellfirma3); // Se añade la celda a la tabla.

            PdfPCell cellfirma4 = new PdfPCell(new Paragraph(new Chunk("SUPERINTENDENCIA DEL MEDIO AMBIENTE", arialNormal)));
            cellfirma4.HorizontalAlignment = 50; // Se define el alineamiento al centro.
            cellfirma4.PaddingTop = 4f; // Se define el padding top de la celda.
            cellfirma4.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            cellfirma4.Border = 0;
            cellfirma4.HorizontalAlignment = Element.ALIGN_CENTER;
            firma.AddCell(cellfirma4); // Se añade la celda a la tabla.

            documentoMemo.Add(firma);

            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            if (procesoSancion.Personas.Count == 1)
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
            #endregion

            #region Tabla copias
            PdfPTable copias = new PdfPTable(1); // Se genera una tabla con 1 columna.
            copias.TotalWidth = 300f; // Se define el ancho de la tabla.
            copias.LockedWidth = true; // Para que tome el cambio anterior.

            PdfPCell copias1 = new PdfPCell(new Paragraph(new Chunk("CC:", arialNormal)));
            copias1.HorizontalAlignment = 0; // Se define el alineamiento al centro.
            copias1.PaddingTop = 4f; // Se define el padding top de la celda.
            copias1.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            copias1.Border = 0;
            copias.AddCell(copias1); // Se añade la celda a la tabla.

            PdfPCell copias2 = new PdfPCell(new Paragraph(new Chunk("1.- Fiscalía", arialNormal)));
            copias2.HorizontalAlignment = 0; // Se define el alineamiento al centro.
            copias2.PaddingTop = 4f; // Se define el padding top de la celda.
            copias2.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            copias2.Border = 0;
            copias.AddCell(copias2); // Se añade la celda a la tabla.

            PdfPCell copias3 = new PdfPCell(new Paragraph(new Chunk("2.- División de Sanción y Cumplimiento", arialNormal)));
            copias3.HorizontalAlignment = 0; // Se define el alineamiento al centro.
            copias3.PaddingTop = 4f; // Se define el padding top de la celda.
            copias3.PaddingBottom = 5f; // Se define el padding bottom de la celda.
            copias3.Border = 0;
            copias.AddCell(copias3); // Se añade la celda a la tabla.

            copias.HorizontalAlignment = Element.ALIGN_LEFT;
            documentoMemo.Add(copias);
            documentoMemo.Close(); // Se cierra el documento.
            #endregion
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a fiscalía de la derivación de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoDictamen(int procesoSancionId)
        {
            const string subject = "Derivación de Procedimiento Sancionatorio a Fiscalía - SIPROS";
            var sb = new StringBuilder();
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append($"<p>Desde SIPROS se comunica que se ha subido el dictamen asociado al procedimiento sancionatorio <b>{procesoSancion.ProcesoSancion.Expediente}</b>, por lo que éste se ha sido derivado a Fiscalía. ");
            sb.Append("El detalle del procedimiento sancionatorio es el siguiente:</p>");
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.Antecedentes.Any()) // Existen antecedentes asociados.
            {
                sb.Append("<li>Antecedente(s)<ul>");
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefaturaFiscalia(); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de publicar en SNIFA los procesos de fiscalización asociados a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="resumenProcesoSancion">Objeto DatoProcesoSancion.</param>
        private async Task PublicarProcesoFiscalizacion(DatoProcesoSancion resumenProcesoSancion)
        {
            var antecedentesDFZ = resumenProcesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ") && !a.ProcesoPublico).ToList();

            if (antecedentesDFZ.Any())
            {
                var programaCumplimiento = antecedentesDFZ.Where(a => !a.ProcesoPublico && a.Expediente.Contains("-PC-")).ToList();
                var formulacion = antecedentesDFZ.Where(a => !a.ProcesoPublico && !a.Expediente.Contains("-PC-")).ToList();

                if(programaCumplimiento.Any())
                    await SmaHelper.PublicacionProcesoFiscalizacion((byte)EnumTipoPublicacion.PDC, programaCumplimiento, SmaSeguridad.UserId);
                else if(formulacion.Any())
                    await SmaHelper.PublicacionProcesoFiscalizacion((byte)EnumTipoPublicacion.FDC, formulacion, SmaSeguridad.UserId);
            }
        }


        /// <summary>
        /// Método que se encarga de publicar en SNIFA un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="resumenProcesoSancion">Objeto ProcesoSancion.</param>
        private void PublicarProcesoSancion(ProcesoSancion resumenProcesoSancion)
        {
            try
            {
                if (!resumenProcesoSancion.ProcesoPublico) // Proceso sancionatorio no publicado en SNIFA.
                {
                    var procesoSancion = procesoSancionRepository.GetById(resumenProcesoSancion.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                    procesoSancion.ProcesoPublico = true; // Se cambia el flag de registro público.
                    procesoSancion.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    procesoSancionRepository.Update(procesoSancion); // Se actualiza un registro de la tabla ProcesoSancion.
                }
                IProcesoSancionHistorialPublico procesoSancionHistorialPublicoRepository = new RProcesoSancionHistorialPublico();
                procesoSancionHistorialPublicoRepository.Add(new ProcesoSancionHistorialPublicoDto // Se crea una instancia del objeto ProcesoSancionHistorialPublicoDto.
                {
                    ProcesoSancionId = resumenProcesoSancion.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                }); // Se añade un nuevo registro en la tabla ProcesoSancionHistorialPublico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de publicar en SNIFA todoso los documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="resumenProcesoSancion"></param>
        private void PublicarDocumentoProcesoSancion(ProcesoSancion resumenProcesoSancion)
        {
            try
            {
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(resumenProcesoSancion.ProcesoSancionId).ProcesoSancionVersionId; // Se obtiene el identificador de la versión del sancionatorio.
                var listadoDocumentoProcesoSancion = procesoSancionDocumentoRepository.FetchAll(resumenProcesoSancion.ProcesoSancionId); // Se obtiene un listado de los documentos asociados al sancionatorio.
                foreach (var procesoSancionDocumento in listadoDocumentoProcesoSancion) // Se recorre el listado.
                {
                    if (procesoSancionDocumento.ProcesoSancionVersionId == procesoSancionVersionId) // Documentos actuales del sancionatorio (misma versión).
                    {
                        if (SmaHelper.ObtenerListadoDocumentoDsc().Any(id => id == procesoSancionDocumento.ProcesoSancionTipoDocumentoId)) // Documento de DSC.
                        {
                            if (procesoSancionDocumento.ProcesoSancionTipoDocumentoId == (byte)EnumProcesoSancionTipoDocumento.Dictamen) // Documento es Dictamen.
                            {
                                if (!procesoSancionDocumento.Reservado && !procesoSancionDocumento.ProcesoPublico) // Dictamen ya no es reservado.
                                {
                                    procesoSancionDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                                    procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                                    procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                                    IngresarHistorialPublicacionDocumento(procesoSancionDocumento.ProcesoSancionDocumentoId); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
                                }
                            }
                            else // Caso contrario.
                            {
                                if (!procesoSancionDocumento.ProcesoPublico) // Documento no publicado.
                                {
                                    procesoSancionDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                                    procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                                    procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                                    IngresarHistorialPublicacionDocumento(procesoSancionDocumento.ProcesoSancionDocumentoId); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
                                }
                            }
                        }
                    }
                    else // Caso contrario.
                    {
                        if (!procesoSancionDocumento.ProcesoPublico) // Documento no publicado.
                        {
                            procesoSancionDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                            procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                            procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                            IngresarHistorialPublicacionDocumento(procesoSancionDocumento.ProcesoSancionDocumentoId); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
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
        /// Método que se encarga de ingresar un registro en la tabla HistorialPublicacionDocumento.
        /// </summary>
        /// <param name="procesoSancionDocumentoId">Identificador de la tabla ProcesoSancionDocumento.</param>
        private void IngresarHistorialPublicacionDocumento(int procesoSancionDocumentoId)
        {
            try
            {
                IHistorialPublicacionDocumento historialPublicacionDocumentoRepository = new RHistorialPublicacionDocumento(); // Se crea una instancia al repositorio de la tabla HistorialPublicacionDocumento.
                var procesoSancionDocumentoHistorialPublico = new HistorialPublicacionDocumentoDto // Se crea una instancia del objeto HistorialPublicacionDocumentoDto.
                {
                    ModuloTipoDocumentoId = (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, // Se asocia el tipo de documento.
                    DocumentoId = procesoSancionDocumentoId, // Se asocia el identificador del documento del proceso sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                historialPublicacionDocumentoRepository.Add(procesoSancionDocumentoHistorialPublico); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando la publicación de un procedimiento sancionatorio en SNIFA.
        /// </summary>
        /// <param name="procesoSancion">Objeto DatoProcesoSancionatorio.</param>
        private void EnviarCorreoElectronicoPublicacionSnifa(DatoProcesoSancion procesoSancion)
        {
            const string subject = "Publicación de Procedimiento Sancionatorio en SNIFA - SIPROS";
            var sb = new StringBuilder();
            var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(procesoSancion.EncargadoSancion.TitularId, procesoSancion.EncargadoSancion.SuplenteId, procesoSancion.EncargadoSancion.TecnicoId)); // Se obtiene una listado de encargados con su respectiva información.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que se ha publicado un nuevo procedimiento sancionatorio en SNIFA. ");
            sb.Append("El detalle del procedimiento sancionatorio es el siguiente:</p>");
            sb.Append(String.Format("<p>Expediente: {0}</p>", procesoSancion.ProcesoSancion.Expediente));
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.Antecedentes.Any()) // Existen antecedentes asociados.
            {
                sb.Append("<li>Antecedente(s)<ul>");
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Para revisar la información publicada en SNIFA ingrese al siguiente <a href='http://snifa.sma.gob.cl/Sancionatorio'>link</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtienen los destinatarios del correo electrónico.
            var cc = string.Join(",", listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct()); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }


        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una suspensión a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioSuspender(int procesoSancionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtNombre"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtObservacion"])) // Se valida la observación de la suspensón.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe añadir una observación/descripción de la suspención del procedimiento sancionatorio.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento a añadir al procedimiento sancionatorio.";
                    return proceso;
                }
                var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                if (flDocumento.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumento.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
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
        /// Función que se encarga de generar una notificación al suspender un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionProcesoSancionSuspendido(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha suspendido el procedimiento sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ProcesoSancionSuspendido, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que genera la portada del zip que contiene los documentos de un procedimiento sancionatorio.
        /// </summary>
        /// <param name="datoProcesoSancion">Objeto DatoProcesoSancion.</param>
        /// <param name="rutaDirectorioTemporal">Ruta del directorio temporal donde se alojan los documentos antes de consolidarse en un archivo comprimido.</param>
        private void GenerarPortadaArchivoConsolidado(DatoProcesoSancion datoProcesoSancion, string rutaDirectorioTemporal)
        {
            try
            {
                var document = Novacode.DocX.Create(Path.Combine(rutaDirectorioTemporal, String.Format("0_Portada_{0}.doc", datoProcesoSancion.ProcesoSancion.Expediente))); // Se crea el documento de portada.
                document.AddHeaders();
                document.AddFooters();

                document.PageLayout.Orientation = Novacode.Orientation.Portrait;
                document.DifferentFirstPage = false;

                Novacode.Table tablaLogos = document.AddTable(1, 2);
                tablaLogos.AutoFit = Novacode.AutoFit.Window;
                tablaLogos.Alignment = Novacode.Alignment.center;
                tablaLogos.Design = Novacode.TableDesign.TableNormal;

                Novacode.Image image1 = document.AddImage(Server.MapPath("~/Images/logo-gob_memo.png"));
                Novacode.Picture picture1 = image1.CreatePicture();
                Novacode.Image image2 = document.AddImage(Server.MapPath("~/Images/logoSMA_memo.png"));
                Novacode.Picture picture2 = image2.CreatePicture();

                tablaLogos.Rows[0].Cells[0].Paragraphs[0].AppendPicture(picture1);
                tablaLogos.Rows[0].Cells[0].Paragraphs[0].Alignment = Novacode.Alignment.left;
                tablaLogos.Rows[0].Cells[1].Paragraphs[0].AppendPicture(picture2);
                tablaLogos.Rows[0].Cells[1].Paragraphs[0].Alignment = Novacode.Alignment.right;

                document.InsertTable(tablaLogos);

                Novacode.Footer PiePagina = document.Footers.odd;
                Novacode.Paragraph parrafoPiePagina = PiePagina.InsertParagraph();
                Novacode.Hyperlink linkSMA = document.AddHyperlink("www.sma.gob.cl", new Uri("http://www.sma.gob.cl"));
                parrafoPiePagina.Append("Superintendencia del Medio Ambiente – Gobierno de Chile\nTeatinos 280, pisos 8 y 9, Santiago / ").AppendHyperlink(linkSMA);
                parrafoPiePagina.Alignment = Novacode.Alignment.center;

                Novacode.Paragraph Salto0 = document.InsertParagraph("");
                Salto0.AppendLine("\n\n\n\n\n\n\n\n\n");

                Novacode.Paragraph Titulo = document.InsertParagraph();
                if (datoProcesoSancion.Personas.Count > 1) // Sancionatorio con más de un titular.
                {
                    Titulo.AppendLine("Procedimiento Sancionatorio Rol N° " + datoProcesoSancion.ProcesoSancion.Expediente + "\n").FontSize(14).Bold();
                    foreach (var persona in datoProcesoSancion.Personas)
                        Titulo.AppendLine(persona.Nombre + "\n").FontSize(14).Bold();
                }
                else // Caso contrario
                    Titulo.AppendLine("Procedimiento Sancionatorio Rol N° " + datoProcesoSancion.ProcesoSancion.Expediente + "\n" + datoProcesoSancion.Personas[0].Nombre + ".").FontSize(14).Bold();
                Titulo.Alignment = Novacode.Alignment.center;

                Novacode.Paragraph firma = document.InsertParagraph();

                if (datoProcesoSancion.UnidadesFiscalizables.Count > 1) // Sancionatorio con más de una unidad fiscalizable.
                {
                    foreach (var unidadFiscalizable in datoProcesoSancion.UnidadesFiscalizables)
                        firma.AppendLine(unidadFiscalizable.Nombre + "\n");
                }
                else // Caso contrario
                    firma.AppendLine(datoProcesoSancion.UnidadesFiscalizables[0].Nombre);

                firma.AppendLine(Functions.ObtenerFechaFormatoEscrito(DateTime.Today));
                firma.Alignment = Novacode.Alignment.center;

                document.Save();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para agregar nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="denunciaId">Listado que contiene las denuncias a asociar.</param>
        /// <param name="fiscalizacionId">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="medidaProvisionalId">Listado que contiene las medidas provisionales a asociar.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgregarAntecedente(int procesoSancionId, IList<int> denunciaId, IList<int> fiscalizacionId, IList<int> medidaProvisionalId, IList<int> reporteSeguimientoId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (denunciaId == null && fiscalizacionId == null && medidaProvisionalId == null && reporteSeguimientoId == null) // No viene ningún antecedente para vincular al proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe añadir al menos un nuevo antecedente para asociarlo al procedimiento sancionatorio.";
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
        /// Método que se encarga de añadir nuevos antecedentes a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador del tipo de antecente a ingresar.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes del proceso sancionatorio a ingresar.</param>
        private void IngresarProcesoSancionAntecedente(int procesoSancionId, byte procesoSancionTipoAntecedenteId, IList<int> listadoAntecedente)
        {
            try
            {
                IAntecedenteMedidaProvisional antecedenteMedidaProvisionalRepository = new RAntecedenteMedidaProvisional(); // Se crea una instancia al repositorio de la tabla AntecedenteMedidaProvisional.
                foreach (var antecedente in listadoAntecedente) // Se recorre el listado.
                {
                    if (!procesoSancionAntecedenteRepository.Exists(procesoSancionId, procesoSancionTipoAntecedenteId, Convert.ToInt32(antecedente))) // No existe el registro.
                    {
                        IngresarProcesoSancionAntecedente(procesoSancionId, procesoSancionTipoAntecedenteId, Convert.ToInt32(antecedente)); // Se ingresa un nuevo registro en la tabla PreInstruccionAntecedente.
                        antecedenteMedidaProvisionalRepository.Delete(Convert.ToInt32(antecedente), SmaSeguridad.UserId); // Se desactiva la medida provisional como antecedente, para que no pueda ser utilizado en otra pre-instrucción y/o proceso sancionatorio.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador del tipo de antecedente.</param>
        /// <param name="antecedenteId">Identificador del antecedente.</param>
        private void IngresarProcesoSancionAntecedente(int procesoSancionId, byte procesoSancionTipoAntecedenteId, int antecedenteId)
        {
            try
            {
                var procesoSancionAntecedente = new ProcesoSancionAntecedenteDto // Se crea una instancia del objeto ProcesoSancionAntecedenteDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoAntecedenteId = procesoSancionTipoAntecedenteId, // Se asocia el identificador del tipo de antecedente.
                    AntecedenteId = antecedenteId, // Se asocia el identificador del antecedente.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionAntecedenteRepository.Add(procesoSancionAntecedente); // Se ingresa un registro en la tabla ProcesoSancionAntecedente.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna una glosa con los antecedentes agregados a un proceso sancionatorios para añadirlos a la bitácora de hitos del mismo.
        /// </summary>
        /// <param name="denunciaId">Listado que contiene las denuncias a asociar.</param>
        /// <param name="fiscalizacionId">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="medidaProvisionalId">Listado que contiene las medidas provisionales a asociar.</param>
        /// <returns></returns>
        private String GenerarGlosaBitacoraAntecedente(IList<int> denunciaId, IList<int> fiscalizacionId, IList<int> medidaProvisionalId, IList<int> reporteSeguimientoId)
        {
            var sb = new StringBuilder();
            try
            {
                IAntecedente antecedenteRepository = new RAntecedente();
                sb.Append("<p>Se añaden los siguientes antecedentes al procedimiento sancionatorio:</p>");
                if (denunciaId != null && denunciaId.Count > 0) // Existen denuncias que se agregaron.
                {
                    var stringDenuncia = string.Empty; // Se declara variable de las denuncias.
                    foreach (var item in denunciaId) // Se recorre el listado.
                    {
                        var denuncia = antecedenteRepository.GetDenunciaById(item); // Se obtiene la información de la denuncia.
                        stringDenuncia += String.Format("{0},", denuncia.Expediente);
                    }
                    sb.Append(String.Format("<p>- Denuncias: {0}.</p>", stringDenuncia.Substring(0, stringDenuncia.Length - 1))); // Se añade el listado de denuncias.
                }
                if (fiscalizacionId != null && fiscalizacionId.Count > 0) // Existen procesos de fiscalización que se agregaron.
                {
                    var stringProcesoFiscalizacion = string.Empty; // Se declara variable de los procesos de fiscalización.
                    foreach (var item in fiscalizacionId) // Se recorre el listado.
                    {
                        var procesoFiscalizacion = antecedenteRepository.GetProcesoFiscalizacionById(item); // Se obtiene la información del proceso de fiscalización.
                        stringProcesoFiscalizacion += String.Format("{0},", procesoFiscalizacion.Expediente);
                    }
                    sb.Append(String.Format("<p>- Procesos de Fiscalización: {0}.</p>", stringProcesoFiscalizacion.Substring(0, stringProcesoFiscalizacion.Length - 1))); // Se añade el listado de los procesos de fiscalización.
                }
                if (medidaProvisionalId != null && medidaProvisionalId.Count > 0) // Existen medidas provisionales que se agregaron.
                {
                    var stringMedidaProvisional = string.Empty; // Se declara variable de las medidas provisionales.
                    foreach (var item in medidaProvisionalId) // Se recorre el listado.
                    {
                        var medidaProvisional = antecedenteRepository.GetMedidaProvisionalById(item); // Se obtiene la información de la medida provisional.
                        stringMedidaProvisional += String.Format("{0},", medidaProvisional.Expediente);
                    }
                    sb.Append(String.Format("<p>- Medidas Provisionales: {0}.</p>", stringMedidaProvisional.Substring(0, stringMedidaProvisional.Length - 1))); // Se añade el listado de las medidas provisionales.
                }
                if (reporteSeguimientoId != null && reporteSeguimientoId.Count > 0)
                {
                    var stringReporteSeguimiento = string.Empty;
                    foreach (var item in reporteSeguimientoId)
                    {
                        var reporteSeguimiento = antecedenteRepository.GetReporteSeguimientoById(item);
                        stringReporteSeguimiento += String.Format("{0},", reporteSeguimiento.Nombre);
                    }
                    sb.Append(String.Format("<p>- Reporte seguimiento: {0}.</p>", stringReporteSeguimiento.Substring(0, stringReporteSeguimiento.Length - 1))); // Se añade el listado de los reportes de seguimiento.
                }
                return sb.ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una reformulación de cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioFormularCargos(int procesoSancionId, FormCollection formCollection, HttpPostedFileBase[] flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlInstructor"])) // Se valida el instructor del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el instructor titular del proceso sancionatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlSuplente"])) // Se valida el instructor suplente del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el instructor suplente del proceso sancionatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlTecnico"])) // Se valida el técnico del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el técnico del proceso sancionatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlTipoPersonaTamano"])) // Se valida el tamaño económico del titular asociado al sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente el tamaño económico del titular asociado al proceso sancionatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlSectorPersona"])) // Se valida el sector de la persona asociado al sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente la tipología del infractor del titular asociado al proceso sancionatorio.";
                    return proceso;
                }
                var posInstrumentoSmaId = 0; // Se declara variable que se utilizará para la pocisión de los instrumentos.
                if (string.IsNullOrEmpty(formCollection["hdnNumero"])) // Se valida el número del hecho del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente un hecho infraccional al proceso sancionatorio.";
                    return proceso;
                }
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del número asociado al hecho.
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle del hecho del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente el detalle del hecho infraccional al proceso sancionatorio.";
                    return proceso;
                }
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[])); // Se genera un arreglo de string del detalle del hecho.
                if (string.IsNullOrEmpty(formCollection["ddlInfraccion"])) // Se valida la infracción del hecho del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la infracción a todos los hechos del proceso sancionatorio.";
                    return proceso;
                }
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la infracción.
                if (string.IsNullOrEmpty(formCollection["ddlClasificacion"])) // Se valida la clasificación de la infracción del hecho del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la clasificación de la infracción a todos los hechos del proceso sancionatorio.";
                    return proceso;
                }
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la clasificación.
                if (string.IsNullOrEmpty(formCollection["hdnInstrumentoSmaId"]) || string.IsNullOrEmpty(formCollection["hdnCantidadInstrumento"])) // Se valida el instrumento del hecho del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente al menos un instrumento a todos los hechos del proceso sancionatorio.";
                    return proceso;
                }
                var hdnInstrumentoSmaId = (string[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(string[])); // Se genera un arreglo de int del identificador del instrumento.
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[])); // Se genera un arreglo de int de la cantidad de instrumentos asociados al hecho.
                for (var i = 0; i < hdnNumero.Length; i++) // Se recorre el listado.
                {
                    if (string.IsNullOrEmpty(txtDetalle[i])) // Se valida el hecho de la formulación de cargos.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar el detalle del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlInfraccion[i] == 0) // Se valida la infracción del hecho de la formulación de cargos.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlClasificacion[i] == 0) // Se valida la clasificación de la infracción del hecho de la formulación de cargos.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la clasificación de la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (hdnCantidadInstrumento[i] == 0) // Se valida el instrumento asociado hecho de la formulación de cargos.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar al menos un instrumento al hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    for (var j = 0; j < hdnCantidadInstrumento[i]; j++) // Se recorre el listado de instrumentos.
                    {
                        int validNumbers;
                        if ((!int.TryParse(hdnInstrumentoSmaId[posInstrumentoSmaId], out validNumbers))) // Se valida el intrumento asociado al hecho de la formulación de cargos.
                        {
                            proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                            proceso.Mensaje = String.Format("Instrumento inválido asociado al hecho n°{0}.", hdnNumero[i]);
                            return proceso;
                        }
                        posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
                    }
                }
                if (flDocumento == null) // Se valida la existencia de documento(s).
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se han adjuntado documentos en la formulación de cargos.";
                    return proceso;
                }
                var hdnTipoDocumento = (int[])formCollection.GetValue("hdnTipoDocumento").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del tipo del documento.
                if (hdnTipoDocumento.Any() == false) // Se valida la existencia de documento(s).
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se han adjuntado documentos en la formulación de cargos.";
                    return proceso;
                }
                for (var i = 0; i < hdnTipoDocumento.Length; i++) // Se recorre el listado.
                {
                    if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumento[i].FileName).ToLower()))
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento[i].FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
                        return proceso;
                    }
                }
                if (hdnTipoDocumento.Any(t => t.Equals((int)EnumProcesoSancionTipoDocumento.ReformulaciónCargos)) == false) // Se valida la existencia del documento de reformulación de cargos.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Es obligación adjuntar el documento de Reformulación de Cargos.";
                    return proceso;
                }

                if (hdnTipoDocumento.Any(t => t.Equals((int)EnumProcesoSancionTipoDocumento.ReformulaciónCargos)) == false) // Se valida la existencia del documento de reformulación de cargos.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Es obligación adjuntar el documento de Reformulación de Cargos.";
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
        /// Se desactivan todos los registros del proceso sancionatorio (Fechas, encargados físcalía, etc) por una reformulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void DesactivarRegistroProcesoSancion(int procesoSancionId)
        {
            try
            {
                IProcesoSancionNotificacion procesoSancionNotificacionRepository = new RProcesoSancionNotificacion();
                DesactivarRegistroProcesoSancionInstructorFiscalia(procesoSancionId);
                procesoSancionFechaRepository.Delete(procesoSancionId, SmaSeguridad.UserId);
                procesoSancionNotificacionRepository.Delete(procesoSancionId, SmaSeguridad.UserId);
                DesactivarHitoPorReformulacionCargos(procesoSancionId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Se desactiva un registro de la tabla ProcesoSancionInstructorFiscalia.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void DesactivarRegistroProcesoSancionInstructorFiscalia(int procesoSancionId)
        {
            try
            {
                IProcesoSancionInstructorFiscalia procesoSancionInstructorFiscaliaRepository = new RProcesoSancionInstructorFiscalia();
                procesoSancionInstructorFiscaliaRepository.Delete(procesoSancionId, SmaSeguridad.UserId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de desactivar todos los hitos de un proceso sancionatorio por una reformulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void DesactivarHitoPorReformulacionCargos(int procesoSancionId)
        {
            try
            {
                var listadoApagar = new List<string>() { "Notificación Formulación de Cargos", "Nueva Fecha Límite Presentación PdC", "Nueva Fecha Límite Descargos", "Fecha Límite Presentación PdC", "Fecha Límite Dictamen", "Fecha Límite Descargos", "Fecha Límite Aprobación o Rechazo PDC" };
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora();
                var listadoHito = procesoSancionBitacoraRepository.FetchAllByHito(procesoSancionId);
                if (listadoHito.Any(l => listadoApagar.Contains(l.Titulo)))
                {
                    foreach (var hito in listadoHito.Where(l => listadoApagar.Contains(l.Titulo)))
                    {
                        hito.EstadoRegistroId = false;
                        procesoSancionBitacoraRepository.Update(hito);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Se actualiza el procedimiento sancionatorio a raíz de una reformulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio</param>
        /// <param name="fechaReformulacionCargos">Fecha en la cual se hizo la reformulación de cargos</param>
        /// <param name="usuarioId">Identificador del usuario</param>
        private void ActualizarProcesoSancionPorReformulacionCargos(int procesoSancionId, DateTime fechaReformulacionCargos, int usuarioId)
        {
            var procesoSancionDto = procesoSancionRepository.GetById(procesoSancionId);
            procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.FormulaciónDeCargos;
            procesoSancionDto.FechaRegistro = fechaReformulacionCargos;
            procesoSancionDto.ProgramaCumplimiento = false;
            procesoSancionDto.MultaTotalUta = (double?)null;
            procesoSancionDto.UsuarioId = usuarioId;
            procesoSancionRepository.Update(procesoSancionDto);
        }

        /// <summary>
        /// Método que permite realizar una nueva versión de un proceso sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private ProcesoSancionVersionDto ActualizarProcesoSancionVersion(int procesoSancionId)
        {
            try
            {
                var procesoSancionVersionActual = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                procesoSancionVersionActual.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                procesoSancionVersionActual.EstadoRegistroId = false; // Se inhabilita esta versión del proceso sancionatorio.
                procesoSancionVersionActual.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                procesoSancionVersionRepository.Update(procesoSancionVersionActual); // Se actualiza un registro de la tabla ProcesoSancionVersion.
                return IngresarProcesoSancionVersion(procesoSancionId, (procesoSancionVersionActual.Version + 1)); // Se ingresa un nuevo registro en la tabla ProcesoSancionVersion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="version">Nueva versión del proceso sancionatorio.</param>
        private ProcesoSancionVersionDto IngresarProcesoSancionVersion(int procesoSancionId, int version)
        {
            try
            {
                var procesoSancionVersion = new ProcesoSancionVersionDto // Se crea un nuevo objeto ProcesoSancionVersion.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    Version = Convert.ToByte(version), // Se asocia la versión del proceso sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionVersion = procesoSancionVersionRepository.Add(procesoSancionVersion); // Se ingresa un nuevo registro en la tabla ProcesoSancionVersion.
                return procesoSancionVersion;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la fecha de reformulación de cargos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private DateTime ObtenerFechaReformulacionCargos(FormCollection formCollection)
        {
            try
            {
                var fechaReformulacion = new DateTime(); // Se inicializa la variable que contiene la fecha de reformulación de cargos.
                var hdnTipoDocumento = (byte[])formCollection.GetValue("hdnTipoDocumento").ConvertTo(typeof(byte[])); // Se genera un arreglo de entero del tipo del documento.
                var hdnFechaDocumento = (DateTime[])formCollection.GetValue("hdnFechaDocumento").ConvertTo(typeof(DateTime[])); // Se genera un arreglo de la fecha del documento.
                for (var i = 0; i < hdnTipoDocumento.Length; i++) // Se recorren los documentos.
                    if (hdnTipoDocumento[i] == (byte) EnumProcesoSancionTipoDocumento.ReformulaciónCargos) // Documento de Reformulación de Cargos.
                    {
                        fechaReformulacion = hdnFechaDocumento[i]; // Se asocia la fecha de reformulación de cargos.
                        break;
                    }
                return fechaReformulacion;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que asocia los instructores de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarEncargadoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                var instructorId = Convert.ToInt32(formCollection["ddlInstructor"].Trim()); // Se asocia el instructor de la pre-instrucción.
                var suplenteId = Convert.ToInt32(formCollection["ddlSuplente"].Trim()); // Se asocia el instructor suplente de la pre-instrucción.
                var tecnicoId = Convert.ToInt32(formCollection["ddlTecnico"].Trim()); // Se asocia el técnico de la pre-instrucción.
                var procesoSancionInstructor = procesoSancionInstructorRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionInstructor.
                if ((procesoSancionInstructor.InstructorId != instructorId) || (procesoSancionInstructor.InstructorSuplenteId != suplenteId) || (procesoSancionInstructor.TecnicoId != tecnicoId)) // Existe algún cambio de los encargados del sancionatorio.
                {
                    procesoSancionInstructor.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    procesoSancionInstructor.FechaRegistro = DateTime.Now; // Se asocia la fecha de inhabilitación del registro.
                    procesoSancionInstructor.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    procesoSancionInstructorRepository.Update(procesoSancionInstructor); // Se actualiza un registro de la tabla ProcesoSancionInstructor.
                    var procesoSancionInstructorNuevo = new ProcesoSancionInstructorDto // Se crea una instancia del objeto ProcesoSancionInstructorDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                        InstructorId = instructorId, // Se asocia el instructor de la pre-instrucción.
                        InstructorSuplenteId = suplenteId, // Se asocia el instructor suplente de la pre-instrucción.
                        TecnicoId = tecnicoId, // Se asocia el técnico de la pre-instrucción.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la creación.
                    };
                    procesoSancionInstructorRepository.Add(procesoSancionInstructorNuevo); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstructor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza la información de los titulares asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarTitularSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersona.
                var hdnPersona = (int[])formCollection.GetValue("hdnPersona").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona.
                var ddlTipoPersonaTamano = (byte[])formCollection.GetValue("ddlTipoPersonaTamano").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador tipo de tamaño.
                var ddlSectorPersona = (byte[])formCollection.GetValue("ddlSectorPersona").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador del sector de la persona.


                if (procesoSancionPersonaRepository.Delete(procesoSancionId, SmaSeguridad.UserId))
                {
                    for (int i = 0; i < hdnPersona.Length; i++) // Se recorre el arreglo del identificador de persona.
                    {
                        //var procesoSancionPersona = procesoSancionPersonaRepository.Get(procesoSancionId, hdnPersona[i]); // Se obtiene un registro de la tabla ProcesoSancionPersona.

                       /* var procesoSancionPersona = new ProcesoSancionPersonaDto();
                        procesoSancionPersona.SectorPersonaId = ddlSectorPersona[i]; // Se asocia el identificador del sector de la persona.
                        procesoSancionPersona.TipoPersonaTamanoId = ddlTipoPersonaTamano[i]; // Se asocia el tamaño de la persona.
                        procesoSancionPersona.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        procesoSancionPersona.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        procesoSancionPersona.EstadoRegistroId = true; // estado activo
                        procesoSancionPersonaRepository.Update(procesoSancionPersona); // Se actualiza un registro de la tabla ProcesoSancionPersona.
                        ActualizarProcesoSancionPersonaActividadEconomica(procesoSancionPersona.ProcesoSancionPersonaId, (i + 1), formCollection); // Se actualiza un registro de la tabla ProcesoSancionPersonaActividadEconomica.
                        */

                        var persona = LibreriaBaseSma.Servicios.Persona.GetPersonaById(hdnPersona[i]); // Se obtiene la información de la persona.
                        var procesoSancionPersona = new ProcesoSancionPersonaDto // Se crea una instancia del objeto ProcesoSancionPersonaDto.
                        {
                            ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                            SectorPersonaId = ddlSectorPersona[i], // Se asocia el identificador del sector de la persona.
                            PersonaId = persona.PersonaId, // Se asocia el identificador de la persona.
                            TipoPersonaTamanoId = ddlTipoPersonaTamano[i], // Se asocia el tamaño de la persona.
                            RutTitular = persona.RutCompleto, // Se asocia el rut del titular.
                            NombreTitular = persona.NombreRazonSocial, // Se asocia el nombre del titular.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };

                        procesoSancionPersona = procesoSancionPersonaRepository.Add(procesoSancionPersona); // Se actualiza un registro de la tabla ProcesoSancionPersona.
                        ActualizarProcesoSancionPersonaActividadEconomica(procesoSancionPersona.ProcesoSancionPersonaId, (i + 1), formCollection); // Se actualiza un registro de la tabla ProcesoSancionPersonaActividadEconomica.
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro en la tabla ProcesoSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <param name="numero">Número del titular.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarProcesoSancionPersonaActividadEconomica(int procesoSancionPersonaId, int numero, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionPersonaActividadEconomica procesoSancionPersonaActividadEconomicaRepository = new RProcesoSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersonaActividadEconomica.
                var nombreDropDownList = String.Format("ddlActividadEconomica_{0}", numero); // Se obtiene el nombre del input donde se registraron las actividades económicas del titular.
                var ddlActividadEconomica = !string.IsNullOrEmpty(formCollection[nombreDropDownList]) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador de la actividad económica.
                if (ddlActividadEconomica != null) // Existe el registro.
                {
                    var listadoActividadEconomicaAsociado = procesoSancionPersonaActividadEconomicaRepository.FetchAll(procesoSancionPersonaId); // Se obtienen todas las actividades económicas asociadas a la persona.
                    AgregarRelacionPersonaActividadEconomica(procesoSancionPersonaId, listadoActividadEconomicaAsociado, ddlActividadEconomica); // Se agrega la relación de la persona con las actividades económicas.
                    EliminarRelacionPersonaActividadEconomica(procesoSancionPersonaId, listadoActividadEconomicaAsociado, ddlActividadEconomica); // Se elimina la relación de la persona con la actividades económicas.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de agregar una relación de una o más actividades económicas asociadas a una persona de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <param name="listadoActividadEconomicaAsociado">Listado de actividad económica asociado a una persona de un proceso sancionatorio determinado.</param>
        /// <param name="actividadEconomicaSeleccionado">Listado de la actividad económica seleccionado en el formulario.</param>
        private void AgregarRelacionPersonaActividadEconomica(int procesoSancionPersonaId, IList<ProcesoSancionPersonaActividadEconomicaDto> listadoActividadEconomicaAsociado, byte[] actividadEconomicaSeleccionado)
        {
            try
            {
                IProcesoSancionPersonaActividadEconomica procesoSancionPersonaActividadEconomicaRepository = new RProcesoSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersonaActividadEconomica.
                var listadoActividadEconomica = actividadEconomicaSeleccionado.Except(listadoActividadEconomicaAsociado.Select(l => l.ActividadEconomicaSubCategoriaId)).ToList(); // Se obtiene las actividades económicas a asociar a la persona.
                if (listadoActividadEconomica.Any()) // Existe algun registro.
                {
                    foreach (var item in listadoActividadEconomica) // Se recorre el listado.
                    {
                        var procesoSancionPersonaActividadEconomica = new ProcesoSancionPersonaActividadEconomicaDto // Se crea una instancia del objeto ProcesoSancionPersonaActividadEconomica.
                        {
                            ProcesoSancionPersonaId = procesoSancionPersonaId, // Se asocia el identificador de la tabla ProcesoSancionPersona.
                            ActividadEconomicaSubCategoriaId = item, // Se asocia la subcategoría de la actividad económica de la persona.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        procesoSancionPersonaActividadEconomicaRepository.Add(procesoSancionPersonaActividadEconomica); // Se ingresa un nuevo registro en la tabla ProcesoSancionPersonaActividadEconomica.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de eliminar la relación de una o más actividades económicas asociadas a una persona de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionPersonaId">Identificador de la tabla ProcesoSancionPersona.</param>
        /// <param name="listadoActividadEconomicaAsociado">Listado de actividad económica asociado a una persona de un proceso sancionatorio determinado.</param>
        /// <param name="actividadEconomicaSeleccionado">Listado de la actividad económica seleccionado en el formulario.</param>
        private void EliminarRelacionPersonaActividadEconomica(int procesoSancionPersonaId, IList<ProcesoSancionPersonaActividadEconomicaDto> listadoActividadEconomicaAsociado, byte[] actividadEconomicaSeleccionado)
        {
            try
            {
                IProcesoSancionPersonaActividadEconomica procesoSancionPersonaActividadEconomicaRepository = new RProcesoSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersonaActividadEconomica.
                var eliminarListadoActividadEconomica = listadoActividadEconomicaAsociado.Select(l => l.ActividadEconomicaSubCategoriaId).Except(actividadEconomicaSeleccionado).ToList(); // Se obtiene un listado de actividades económicas a eliminar.
                if (eliminarListadoActividadEconomica.Any()) // Existe algun registro.
                {
                    foreach (var item in eliminarListadoActividadEconomica) // Se recorre el listado.
                    {
                        var procesoSancionPersonaActividadEconomica = procesoSancionPersonaActividadEconomicaRepository.Get(procesoSancionPersonaId, item); // Se obtiene un registro de la tabla ProcesoSancionPersonaActividadEconomica.
                        procesoSancionPersonaActividadEconomica.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        procesoSancionPersonaActividadEconomica.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                        procesoSancionPersonaActividadEconomica.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        procesoSancionPersonaActividadEconomicaRepository.Update(procesoSancionPersonaActividadEconomica); // Se actualiza un registro de la tabla ProcesoSancionPersonaActividadEconomica.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa la fecha de formulación de cargos y la fecha límite a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="fechaFormulacionCargo">Fecha de la formulación de cargos.</param>
        private void IngresarFechaSancionatorio(int procesoSancionId, DateTime fechaFormulacionCargo)
        {
            try
            {
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                IngresarProcesoSancionFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, fechaFormulacionCargo); // Se ingresa la fecha de la formulación de cargos.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una bitácora al momento de reformular cargos a proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="fechaFormulacionCargo">Fecha de la formulación de cargos.</param>
        private void IngresarBitacoraReformulacionCargos(int procesoSancionId, DateTime fechaFormulacionCargo)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora(); // Se crea una instancia al repositorio de la tabla ProcesoSancionBitacora.
                var mensajeBitacora = "Se realiza una reformulación de cargos al procedimiento sancionatorio, producto de nuevos antecedentes.";
                var procesoSancionBitacora = new ProcesoSancionBitacoraDto // Se crea una instancia del objeto ProcesoSancionBitacoraDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    FechaRegistro = fechaFormulacionCargo, // Se asocia la fecha y hora actual del sistema.
                    Titulo = "Reformulación de Cargos", // Se asocia el título de la bitácora.
                    Detalle = mensajeBitacora, // Se asocia el detalle de la bitácora.
                    Hito = true, // Se asocia el flag que marca como hito la bitácora.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionBitacoraRepository.Add(procesoSancionBitacora); // Se ingresa un registro en la tabla ProcesoSancionBitacora.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar las infracciones a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarHechoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                var posInstrumentoSmaId = 0; // Se declara variable que se utilizará para la pocisión de los instrumentos.
                var hdnHechoId = (int[])formCollection.GetValue("hdnHechoId").ConvertTo(typeof(int[])); // Se genera un arreglo de int del identificador del hecho.
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del número asociado al hecho.
                var ddlTipoHecho = (!string.IsNullOrEmpty(formCollection["ddlTipoHecho"])) ? (byte[])formCollection.GetValue("ddlTipoHecho").ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador del tipo de hecho.
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[])); // Se genera un arreglo de string del detalle del hecho.
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la infracción.
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la clasificación.
                var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[])); // Se genera un arreglo de int del identificador del instrumento.
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[])); // Se genera un arreglo de int de la cantidad de instrumentos asociados al hecho.
                procesoSancionHechoRepository.Delete(procesoSancionId, hdnHechoId, SmaSeguridad.UserId); // Se eliminan los hechos que no vienen en el formulario.
                for (var i = 0; i < hdnHechoId.Length; i++) // Se recorre el listado.
                {
                    var procesoSancionHecho = RegistrarProcesoSancionHecho(procesoSancionId, hdnHechoId[i], ((ddlTipoHecho != null) ? ddlTipoHecho[i] : (byte?)null), ddlInfraccion[i], ddlClasificacion[i], hdnNumero[i], txtDetalle[i]); // Se ingresa o actualiza un registro de la tabla ProcesoSancionHecho.
                    posInstrumentoSmaId = RegistrarProcesoSancionHechoInstrumento(procesoSancionHecho.ProcesoSancionHechoId, hdnInstrumentoSmaId, hdnCantidadInstrumento[i], posInstrumentoSmaId); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoInstrumento.
                    RegistrarProcesoSancionHechoCuerpoReceptor(procesoSancionHecho.ProcesoSancionHechoId, ddlClasificacion[i], hdnNumero[i], formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar o actualizar un hecho asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionHechoId">Identificador del hecho.</param>
        /// <param name="tipoHechoId">Identificador del tipo de hecho.</param>
        /// <param name="infraccionId">Identificador de la infracción.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="detalle">Detalle del hecho.</param>
        private ProcesoSancionHechoDto RegistrarProcesoSancionHecho(int procesoSancionId, int procesoSancionHechoId, byte? tipoHechoId, byte infraccionId, byte clasificacionInfraccionId, byte numero, string detalle)
        {
            try
            {
                var procesoSancionHecho = new ProcesoSancionHechoDto(); // Se genera una instancia del objeto ProcesoSancionHechoDto.
                if (procesoSancionHechoId > 0) // Contiene datos.
                {
                    if (procesoSancionHechoRepository.Exists(procesoSancionHechoId)) // Existe el registro.
                        procesoSancionHecho = procesoSancionHechoRepository.GetById(procesoSancionHechoId); // Se obtiene un registro de la tabla ProcesoSancionHecho.
                    else
                        procesoSancionHecho = new ProcesoSancionHechoDto(); // Se genera una instancia del objeto ProcesoSancionHechoDto.
                }
                else // Caso contrario.
                    procesoSancionHecho = new ProcesoSancionHechoDto(); // Se genera una instancia del objeto ProcesoSancionHechoDto.
                procesoSancionHecho.ProcesoSancionId = procesoSancionId; // Se asocia el identificador del proceso sancionatorio.
                procesoSancionHecho.TipoHechoId = (tipoHechoId != null) ? Convert.ToByte(tipoHechoId) : (byte?)null; // Se asocia el tipo de hecho.
                procesoSancionHecho.InfraccionId = infraccionId; // Se asocia la infracción de competencia de la SMA.
                procesoSancionHecho.SancionId = (byte?)null;
                procesoSancionHecho.OrigenHechoId = (byte)EnumOrigenHecho.FormulaciónDeCargos; // Se asocia el origen del hecho sancionatorio.
                procesoSancionHecho.ClasificacionInfraccionId = clasificacionInfraccionId; // Se asocia la clasificación de la infracción.
                procesoSancionHecho.Numero = numero; // Se asocia el número del hecho.
                procesoSancionHecho.Detalle = detalle.Trim(); // Se asocia el detalle del hecho.
                procesoSancionHecho.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                procesoSancionHecho.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                procesoSancionHecho.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (procesoSancionHecho.ProcesoSancionHechoId > 0) // Existe el registro.
                    procesoSancionHecho = procesoSancionHechoRepository.Update(procesoSancionHecho); // Se actualiza un registro de la tabla ProcesoSancionHecho.
                else // Caso contrario.
                    procesoSancionHecho = procesoSancionHechoRepository.Add(procesoSancionHecho); // Se ingresa un nuevo registro en la tabla ProcesoSancionHecho.
                return procesoSancionHecho; // Se retorna el objeto.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un instrumento a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador del hecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="cantidadInstrumento">Cantidad de instrumentos asociados al hecho.</param>
        /// <param name="posInstrumentoSmaId">Posición del arreglo de instrumentos.</param>
        private Int32 RegistrarProcesoSancionHechoInstrumento(int procesoSancionHechoId, int[] instrumentoSmaId, int cantidadInstrumento, int posInstrumentoSmaId)
        {
            try
            {
                IProcesoSancionHechoInstrumento procesoSancionHechoInstrumentoRepository = new RProcesoSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoInstrumento.
                var listadoInstrumentoSma = new List<int>(); // Se declara un listado de entero que registrará los instrumentos del hecho.
                for (var j = 0; j < cantidadInstrumento; j++) // Se recorre el listado.
                {
                    if (!procesoSancionHechoInstrumentoRepository.Exists(procesoSancionHechoId, instrumentoSmaId[posInstrumentoSmaId])) // No existe el registro.
                    {
                        var procesoSancionHechoInstrumento = new ProcesoSancionHechoInstrumentoDto // Se crea una instancia del objeto ProcesoSancionHechoInstrumentoDto.
                        {
                            ProcesoSancionHechoId = procesoSancionHechoId, // Se asocia el identificador del hecho.
                            InstrumentoSmaId = instrumentoSmaId[posInstrumentoSmaId], // Se asocia el indentificador del instrumento.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                        };
                        procesoSancionHechoInstrumentoRepository.Add(procesoSancionHechoInstrumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoInstrumento.
                    }
                    listadoInstrumentoSma.Add(instrumentoSmaId[posInstrumentoSmaId]); // Se añade al listado el instrumento.
                    posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
                }
                procesoSancionHechoInstrumentoRepository.Delete(procesoSancionHechoId, listadoInstrumentoSma, SmaSeguridad.UserId); // Se eliminan los instrumentos que no vienen en el formulario.
                return posInstrumentoSmaId; // Se retorna la posición del instrumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un cuerpo receptor a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador del hecho.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarProcesoSancionHechoCuerpoReceptor(int procesoSancionHechoId, byte clasificacionInfraccionId, int numero, FormCollection formCollection)
        {
            try
            {
                var cuerpoReceptor = new byte[] { 1, 2, 8, 9/*, 16*/ };
                var nombreDropDownList = String.Format("ddlCuerpoReceptor{0}", numero); // Se obtiene el nombre del input donde se registraron los cuerpos receptores del hecho.
                IProcesoSancionHechoMateriaReceptor procesoSancionHechoMateriaReceptorRepository = new RProcesoSancionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoMateriaReceptor.
                if (cuerpoReceptor.Contains(clasificacionInfraccionId)) // La clasificación de la infracción incluye cuerpo receptor.
                {
                    var ddlCuerpoReceptor = !string.IsNullOrEmpty(nombreDropDownList) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador del cuerpo receptor.
                    if (ddlCuerpoReceptor != null) // Existe el registro.
                    {
                        procesoSancionHechoMateriaReceptorRepository.Delete(procesoSancionHechoId, ddlCuerpoReceptor, SmaSeguridad.UserId); // Se eliminan los cuerpos receptores que no vienen en el formulario.
                        foreach (var item in ddlCuerpoReceptor) // Se recorre el listado.
                        {
                            if (!procesoSancionHechoMateriaReceptorRepository.Exists(procesoSancionHechoId, item)) // No existe el registro.
                            {
                                var procesoSancionHechoMateriaReceptor = new ProcesoSancionHechoMateriaReceptorDto // Se crea una instancia del objeto ProcesoSancionHechoMateriaReceptorDto.
                                {
                                    ProcesoSancionHechoId = procesoSancionHechoId, // Se asocia el identificador del hecho.
                                    MateriaAmbientalReceptorId = item, // Se asocia el indentificador del cuerpo receptor.
                                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                                    UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                                };
                                procesoSancionHechoMateriaReceptorRepository.Add(procesoSancionHechoMateriaReceptor); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
                            }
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
        /// Método que se encarga de ingresar las infracciones a una procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarInstrumentoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionInstrumento procesoSancionInstrumentoRepository = new RProcesoSancionInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstrumento.
                var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[])); // Se genera un arreglo de int del identificador del instrumento.
                for (var i = 0; i < hdnInstrumentoSmaId.Length; i++) // Se recorre el listado.
                    procesoSancionInstrumentoRepository.Save(procesoSancionId, hdnInstrumentoSmaId[i], SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstrumento.
                procesoSancionInstrumentoRepository.Delete(procesoSancionId, hdnInstrumentoSmaId.AsEnumerable(), SmaSeguridad.UserId); // Se eliminan los registros que no fueron enviados en el formulario.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa los documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="expediente">Expediente del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="hdnDocumento">Objeto que contiene los documentos enviados por el formulario.</param>
        private void IngresarDocumentoSancionatorio(int procesoSancionId, string expediente, FormCollection formCollection, HttpPostedFileBase[] hdnDocumento)
        {
            try
            {
                var posDocumento = 0; // Se declara la posición del arreglo de documentos.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(expediente); // Se genera el path donde se guardará el documento.
                if (!Directory.Exists(procesoSancionDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(procesoSancionDirectory); // Se crea el directorio.
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId).ProcesoSancionVersionId; // Se obtiene la versión actual del proceso sancionatorio.
                var hdnTipoDocumento = (byte[])formCollection.GetValue("hdnTipoDocumento").ConvertTo(typeof(byte[])); // Se genera un arreglo de entero del tipo del documento.
                var hdnFechaDocumento = (DateTime[])formCollection.GetValue("hdnFechaDocumento").ConvertTo(typeof(DateTime[])); // Se genera un arreglo de la fecha del documento.
                var hdnNombreDocumento = (string[])formCollection.GetValue("hdnNombreDocumento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del nombre del documento.
                var hdnNumeroDocumento = (string[])formCollection.GetValue("hdnNumeroDocumento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del número del documento.
                var hdnAñoDocumento = (string[])formCollection.GetValue("hdnAñoDocumento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del año del documento.
                for (var i = 0; i < hdnTipoDocumento.Length; i++) // Se recorren los documentos.
                {
                    var procesoSancionDocumentoDto = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                        ProcesoSancionTipoDocumentoId = hdnTipoDocumento[i], // Se asocia el identificador del tipo de documento.
                        ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                        Orden = procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionId), // Se asocia el orden del documento.
                        FechaDocumento = hdnFechaDocumento[i], // Se asocia la fecha del documento.
                        Nombre = hdnNombreDocumento[i].Trim(), // Se asocia el nombre del documento.
                        Numero = !string.IsNullOrEmpty(hdnNumeroDocumento[i]) ? Convert.ToInt16(hdnNumeroDocumento[i].Trim()) : (Int16?)null, // Se asocia el número del documento.
                        Año = !string.IsNullOrEmpty(hdnAñoDocumento[i]) ? Convert.ToInt16(hdnAñoDocumento[i].Trim()) : (Int16?)null, // Se asocia el año del documento.
                        InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                        ContentType = hdnDocumento[posDocumento].ContentType, // Se asocia el tipo de archivo del documento.
                        ContentLength = hdnDocumento[posDocumento].ContentLength, // Se asocia el tamaño del documento.
                        ExtensionName = Path.GetExtension(hdnDocumento[posDocumento].FileName).ToLower(), // Se obtiene la extensión del documento.
                        ProgramaCumplimiento = false, // Se asocia el flag de si el documento aplica a programa de cumplimiento.
                        Comprimido = true, // Se asocia el flag de archivo comprimido.
                        UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                        FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        Reservado = (hdnTipoDocumento[i] == (byte)EnumProcesoSancionTipoDocumento.Dictamen), // Se asocia el flag de documento reservado.
                        ProcesoPublico = false, // Se asocia el flag de documento público.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumentoDto.InternalFileName); // Se genera el path temporal del archivo.
                    hdnDocumento[posDocumento].SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                    if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumentoDto.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                    {
                        TempData["Error"] = "Ha ocurrido un error al subir un documento al sistema."; // Se asigna un mensaje de error personalizado.
                        throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", hdnDocumento[posDocumento].FileName)); // Se genera una excepción con un mensaje personalizado del error.
                    }
                    procesoSancionDocumentoRepository.Add(procesoSancionDocumentoDto); // Se ingresa un registro en la tabla ProcesoSancionDocumento.
                    posDocumento++;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación de la reformulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionReformulacionCargos(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha realizado una reformulación de cargos al proceso sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ProcedimientoSancionatorioFormulaciónCargos, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a fiscalía la ejecución satisfactoria de un programa de cumplimiento determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoEjecucionSatisfactoriaPdC(int procesoSancionId)
        {
            const string subject = "Derivación de Procedimiento Sancionatorio a Fiscalía - SIPROS";
            var sb = new StringBuilder();
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que se ha ejecutado satisfactoriamente un programa de cumplimiento, por lo que ha sido derivado a la División de Fiscalía.");
            sb.Append("El detalle del procedimiento sancionatorio es el siguiente:</p>");
            sb.Append(String.Format("<p>Expediente: {0}</p>", procesoSancion.ProcesoSancion.Expediente));
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.Antecedentes.Any()) // Existen antecedentes asociados.
            {
                sb.Append("<li>Antecedente(s)<ul>");
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefaturaFiscalia(); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a DFZ la actualización de un programa de cumplimiento determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoPdcRefundido(int procesoSancionId)
        {
            var sb = new StringBuilder();
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
            string subject = "Programa de Cumplimiento Refundido " + procesoSancion.ProcesoSancion.Expediente + " - SIPROS";
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que se ha subido un programa de cumplimiento refundido, por lo que la información asociada al programa de cumplimiento en curso se ha actualizado automáticamente en SNIFA.");
            sb.Append("El detalle del procedimiento sancionatorio es el siguiente:</p>");
            sb.Append(String.Format("<p>Expediente: {0}</p>", procesoSancion.ProcesoSancion.Expediente));
            sb.Append("<ul>");
            if (procesoSancion.Personas.Any()) // Existen personas asociadas.
            {
                sb.Append("<li>Titular(es)<ul>");
                foreach (var persona in procesoSancion.Personas) // Se recorre el listado de titulares.
                    sb.Append(String.Format("<li><b>{0}</b>, <b>{1}</b></li>", persona.Nombre, persona.Rut));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.UnidadesFiscalizables.Any()) // Existen unidades fiscalizables asociadas.
            {
                sb.Append("<li>Unidad(es) Fiscalizable(s)<ul>");
                foreach (var unidadFiscalizable in procesoSancion.UnidadesFiscalizables) // Se recorre el listado de unidades fiscalizables.
                    sb.Append(String.Format("<li><b>{0}</b></li>", unidadFiscalizable.Nombre));
                sb.Append("</ul></li>");
            }
            if (procesoSancion.Antecedentes.Any()) // Existen antecedentes asociados.
            {
                sb.Append("<li>Antecedente(s)<ul>");
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen informes de fiscalización asociadas.
                {
                    sb.Append("<li>Informes de Fiscalización<ul>");
                    foreach (var informe in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado de informes de fiscalización.
                        sb.Append(String.Format("<li><b>{0}</b></li>", informe.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas.
                {
                    sb.Append("<li>Denuncias<ul>");
                    foreach (var denuncia in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DEN"))) // Se recorre el listado de denuncias.
                        sb.Append(String.Format("<li><b>{0}</b></li>", denuncia.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("MP"))) // Existen medidas provisionales asociadas.
                {
                    sb.Append("<li>Medidas Provisionales<ul>");
                    foreach (var medidaProvisional in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("MP"))) // Se recorre el listado de medidas provisionales.
                        sb.Append(String.Format("<li><b>{0}</b></li>", medidaProvisional.Expediente));
                    sb.Append("</ul></li>");
                }
                if (procesoSancion.Antecedentes.Any(a => a.Tipo.Equals("SSA"))) // Existen reportes de seguimiento asociados.
                {
                    sb.Append("<li>Reportes de Seguimiento<ul>");
                    foreach (var reporteSeguimiento in procesoSancion.Antecedentes.Where(a => a.Tipo.Equals("SSA"))) // Se recorre el listado de reportes de seguimiento.
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Expediente));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoFiscalizador(); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a los encargados del proyecto un error al publicar un programa de cumplimiento determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="mensajeError">Detalle del error.</param>
        private void EnviarCorreoElectronicoInformandoErrorPublicarPdc(int procesoSancionId, string mensajeError)
        {
            const string subject = "Error al Publicar Programa de Cumplimiento - SIPROS";
            var sb = new StringBuilder();
            var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se comunica que ha ocurrido un error al publicar un programa de cumplimiento como instrumento asociado al procedimiento sancionatorio <b>" + procesoSancion.ProcesoSancion.Expediente + "</b>.<br>");
            sb.Append("El detalle del error es el siguiente: " + mensajeError + ".</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios del correo electrónico.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de setear parametros en el formulario de edición de documentos de un proceso sancionatorio.
        /// </summary>
        private void ObtenerParametrosFormularioEditarDocumento(int procesoSancionId, byte procesoSancionTipoDocumentoId)
        {
            try
            {
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                switch (procesoSancionTipoDocumentoId) // Se valida el tipo de documento.
                {
                    case (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC:
                        IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento();
                        ViewBag.AsistenciaTitular = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId)?.AsistenciaTitular ?? false;
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC:
                        ViewBag.TerminoAproxEjecucionPdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancionId, (byte) EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, procesoSancionVersion.ProcesoSancionVersionId);
                        break;

                    case (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC:
                        ViewBag.TerminoEjecucionPdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId);
                        break;

                    case (byte)EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio:
                    case (byte)EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio:
                        ViewBag.TerminoProbatorio = procesoSancionFechaRepository.ObtenerFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId);
                        break;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para editar un documento un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDocumentoId">Identificador del documento asociado al proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private async Task<Proceso> ValidarFormularioEditarDocumento(int procesoSancionDocumentoId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(procesoSancionDocumentoId); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                if (procesoSancionDocumento == null) // No existe el registro.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros del documento en el sistema.";
                    return proceso;
                }
                if (!procesoSancionRepository.Exists(procesoSancionDocumento.ProcesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionDocumento.ProcesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC && string.IsNullOrEmpty(formCollection["rdoAsistenciaTitular"])) // Se valida la asistencia del titular.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe especificar la Asistencia del Titular.";
                    return proceso;
                }
                if ((new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC, (byte)EnumProcesoSancionTipoDocumento.RechazoPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumento"])) && string.IsNullOrEmpty(formCollection["txtNumero"])) // Se valida el número del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el número del documento.";
                    return proceso;
                }
                if ((new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC, (byte)EnumProcesoSancionTipoDocumento.RechazoPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumento"])) && string.IsNullOrEmpty(formCollection["txtAño"])) // Se valida el año del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el año del documento.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC && string.IsNullOrEmpty(formCollection["txtFechaAproximadaTerminoEjecucionPdC"])) // Se valida la fecha apróximada de término del programa de cumplimiento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar la fecha aproximada de término ejecución del programa de cumplimiento.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC && string.IsNullOrEmpty(formCollection["txtFechaTerminoEjecucionPdC"])) // Se valida la fecha de termino de ejecución del programa de cumplimiento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar la fecha de término de ejecución del programa de cumplimiento.";
                    return proceso;
                }
                if ((Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio || (Convert.ToByte(formCollection["ddlTipoDocumento"]) == (byte)EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio)) && string.IsNullOrEmpty(formCollection["txtFechaTerminoProbatorio"]))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar la fecha de término probatorio.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtNombre"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (flDocumento != null) // Se valida la existencia del documento.
                {
                    var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                    if (flDocumento.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                        return proceso;
                    }
                    if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumento.FileName).ToLower()))
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
                        return proceso;
                    }
                }
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar un documento asociado a un proceso sancionatorio.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        private void ActualizarProcesoSancionDocumento(ProcesoSancionDto procesoSancionDto, ProcesoSancionDocumentoDto procesoSancionDocumentoDto, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                if (flDocumento != null) // Existe nuevo documento.
                {
                    procesoSancionDocumentoDto.EstadoRegistroId = false; // Se desactiva el registro actual.
                    procesoSancionDocumentoDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                    procesoSancionDocumentoRepository.Update(procesoSancionDocumentoDto); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                    IngresarProcesoSancionDocumento(procesoSancionDto, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                }
                else // Caso contrario.
                    EditarProcesoSancionDocumento(procesoSancionDocumentoDto, formCollection); // Se actualiza la información asociada al documento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar la información asociada a un documento de un proceso sancionatorio.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void EditarProcesoSancionDocumento(ProcesoSancionDocumentoDto procesoSancionDocumentoDto, FormCollection formCollection)
        {
            try
            {
                procesoSancionDocumentoDto.Nombre = formCollection["txtNombre"].Trim(); // Se asocia el nombre del documento.
                procesoSancionDocumentoDto.FechaDocumento = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se asocia la fecha del documento.
                if((new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC, (byte)EnumProcesoSancionTipoDocumento.RechazoPdC }).Contains(procesoSancionDocumentoDto.ProcesoSancionTipoDocumentoId))
                {
                    procesoSancionDocumentoDto.Numero = Convert.ToInt16(formCollection["txtNumero"].Trim()); // Se asocia el número del documento.
                    procesoSancionDocumentoDto.Año = Convert.ToInt16(formCollection["txtAño"].Trim()); // Se asocia el año del documento.
                }
                procesoSancionDocumentoDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                procesoSancionDocumentoRepository.Update(procesoSancionDocumentoDto); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar los registros de un proceso sancionatorio al editar un documento que marque un hito en el mismo.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void CambiarRegistroSancionatorio(ProcesoSancionDto procesoSancionDto, FormCollection formCollection)
        {
            try
            {
                var actualizarSancionatorio = false;
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                switch (Convert.ToByte(formCollection["ddlTipoDocumento"].Trim())) // Se valida el tipo de documento.
                {
                    case (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de formulación de cargos es distinta a la registrada en el sistema.
                        {
                            var fechaFormulacionCargos = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim());
                            var fechaLimiteDictamen = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, fechaFormulacionCargos);
                            ActualizarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, fechaLimiteDictamen);
                            ActualizarFechaProcesoSancionBitacora(procesoSancionDto.ProcesoSancionId, "Fecha Límite Dictamen", fechaLimiteDictamen);
                            ActualizarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, fechaFormulacionCargos);
                            ActualizarFechaProcesoSancionBitacora(procesoSancionDto.ProcesoSancionId, "Formulación de Cargos", fechaFormulacionCargos);
                            procesoSancionDto.FechaInicio = fechaFormulacionCargos;
                            actualizarSancionatorio = true;
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de formulación de cargos es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de formulación de cargos.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha de formulación de cargos.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Reformulación de Cargos", "Se modifica la fecha de la reformulación de cargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargos:
                        var fechaAmpliacionDescargos = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de ampliación de descargos.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaAmpliacionDescargos) // La fecha de ampliación de plazo es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de solicitud de ampliación de plazo.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Ampliación de Plazo de Descargos", "Se modifica la fecha asociada a la ampliación del plazo para que el titular presente sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC:
                        var fechaAmpliacionPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de ampliación de descargos.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaAmpliacionPdC) // La fecha de ampliación de plazo es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de solicitud de ampliación de plazo.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Ampliación de Plazo de Descargos", "Se modifica la fecha asociada a la ampliación del plazo para que el titular presente el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC:
                        var fechaProgramaCumplimiento = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaProgramaCumplimiento) // La fecha de programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha del programa de cumplimiento.
                            ActualizarFechaProcesoSancionBitacora(procesoSancionDto.ProcesoSancionId, "Presentación de PdC", Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()));
                        }
                        ActualizarProcesoSancionProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, procesoSancionDocumentoRepository.Get(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC).ProcesoSancionDocumentoId, Convert.ToBoolean(formCollection["rdoAsistenciaTitular"])); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.PdcRefundido:
                        var fechaProgramaCumplimientoRefundido = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaProgramaCumplimientoRefundido) // La fecha de programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "PdC Refundido", "Se modifica la fecha del programa de cumplimiento refundido.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        ActualizarProcesoSancionProgramaCumplimiento(procesoSancionDto.ProcesoSancionId, procesoSancionDocumentoRepository.Get(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC).ProcesoSancionDocumentoId); // Se actualiza un registro de la tabla ProcesoSancionProgramaCumplimiento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AprobaciónPdC:
                        var fechaProgramaCumplimientoAprobado = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimientoAprobado, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de la aprobación del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaProgramaCumplimientoAprobado) // La fecha de la aprobación del programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimientoAprobado, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ProgramaCumplimientoAprobado, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de la aprobación del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Aprobación de PdC", "Se modifica la fecha de la aprobación del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        var fechaTerminoAproximadoEjecuciónPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de término aproximado de la ejecución del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"].Trim()) != fechaTerminoAproximadoEjecuciónPdC) // La fecha de término aproximado de ejecución del programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoAproximadoEjecuciónPdC, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaAproximadaTerminoEjecucionPdC"].Trim())); // Se ingresa la fecha de termino apróximado de ejecución del programa de cumplimiento.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC:
                        var fechaNotificacionAprobacionPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de notificación de la aprobación del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaNotificacionAprobacionPdC) // La fecha de notificación es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de notificación de la aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha de notificación de la aprobación del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Fecha de Notificación Aprobación PdC", "Se modifica la fecha de la notificación de la aprobación del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC:
                        var fechaEjecuciónProgramaCumplimiento = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de la ejecución satisfactoria del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaEjecuciónProgramaCumplimiento) // La fecha de la ejecución del programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la aprobación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de ejecución satisfactoria del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Ejecución Satisfactoria de PdC", "Se modifica la fecha de la ejecución satisfactoria del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        var fechaTerminoEjecuciónPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoEjecuciónProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de término de ejecución del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaTerminoEjecucionPdC"].Trim()) != fechaTerminoEjecuciónPdC) // La fecha de término de ejecución del programa de cumplimiento es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoEjecuciónProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual del termino de ejecución del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoEjecuciónProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoEjecucionPdC"].Trim())); // Se ingresa la fecha de termino de ejecución del programa de cumplimiento.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.RechazoPdC:
                        var fechaRechazoPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.RechazoProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha del rechazo del programa de cumplimiento.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaRechazoPdC) // La fecha de rechazo es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.RechazoProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual del rechazo del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.RechazoProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha del rechazo del programa de cumplimiento.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Rechazo de PdC", "Se modifica la fecha de rechazo del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.Descargos:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Descargos, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de descargos es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Descargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de descargos.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Descargos, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de los descargos.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Descargos", "Se modifica la fecha de los descargos del titular.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio:
                        var fechaReinicioSancionatorio = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReinicioProcesoSancionatorio, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de reinicio del proceso sancionatorio.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaReinicioSancionatorio) // La fecha de reinicio del sancionatorio es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReinicioProcesoSancionatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha asociada al reinicio del proceso sancionatorio.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReinicioProcesoSancionatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha del reinicio del proceso sancionatorio.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Reinicia Procedimiento Sancionatorio", "Se modifica la fecha del reinicio del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AbreTérminoProbatorio:
                        var fechaAbreTerminoProbatorio = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AbreTérminoAprobatorio, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha del inicio del termino probatorio.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaAbreTerminoProbatorio) // La fecha de la inicio del termino probatorio es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AbreTérminoAprobatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha de inicio de término probatorio.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AbreTérminoAprobatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha del inicio del termino probatorio.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Abre Término Probatorio", "Se modifica la fecha de la apertura del término probatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        var fechaTerminoProbatorio = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de término aprobatorio.
                        if (Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"].Trim()) != fechaTerminoProbatorio) // La fecha de término probatorio es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual del término aprobatorio.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"].Trim())); // Se ingresa la fecha del término probatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.AmplíaTérminoProbatorio:
                        var fechaAmpliaTerminoProbatorio = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmplíaTérminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de la ampliación del termino probatorio.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaAmpliaTerminoProbatorio) // La fecha de la ampliación del termino probatorio es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmplíaTérminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha de ampliación de término probatorio.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmplíaTérminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de la ampliación del termino probatorio.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Ampliación de Plazo Término Probatorio", "Se modifica la fecha de la ampliación del término probatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        if (Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de término probatorio es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual del término aprobatorio.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoProbatorio, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoProbatorio"].Trim())); // Se ingresa la fecha del término probatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.TérminoInvestigación:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TérminoInvestigación, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de término de la investigación es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TérminoInvestigación, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha asociada al término de la investigación.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TérminoInvestigación, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha del término de la investigación.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Término de la Investigación", "Se modifica la fecha del término de la investigación del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.SolicitudDiligencias:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudDiligencias, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de solicitud de diligencias es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudDiligencias, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha asociada a la solicitud de diligencias.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.SolicitudDiligencias, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha de solicitud de diligencias.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Solicitud de diligencias (sin término probatorio)", "Se modifica la fecha de la solicitud de diligencias del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        }
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.Dictamen:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Dictamen, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha del dictamen es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Dictamen, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha asociada al dictamen.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.Dictamen, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la fecha del dictamen.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Dictamen", "Se modifica la fecha del dictamen del procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                            if (procesoSancionDto.ProcesoSancionEstadoId == (byte) EnumProcesoSancionEstado.ResoluciónSancionatoriaPendiente || procesoSancionDto.ProcesoSancionEstadoId == (byte) EnumProcesoSancionEstado.DictamenEntregado) // Sancionatorio en fiscalía con posibilidad de edición.
                            {
                                procesoSancionDto.FechaRegistro = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se asocia la fecha del documento.
                                if (Diccionario.GetDiaHabil(procesoSancionDto.FechaRegistro, DateTime.Now, 0) > 9) // Se validan los días hábiles que han transcurrido desde la fecha del documento.
                                    procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.ResoluciónSancionatoriaPendiente; // Se cambia el estado del proceso sancionatorio.
                                else // Caso contrario.
                                    procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenEntregado; // Se cambia el estado del proceso sancionatorio.
                                procesoSancionDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el usuario que realizó la acción.
                                procesoSancionRepository.Update(procesoSancionDto); // Se actualiza un registro de la tabla ProcesoSancion.
                            }
                        }
                        break;
                    default:
                        break;
                }
                if (actualizarSancionatorio)
                {
                    procesoSancionDto.UsuarioId = SmaSeguridad.UserId;
                    procesoSancionRepository.Update(procesoSancionDto);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para generar/modificar un modelo sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        private async Task<Proceso> ValidarAccesoDeterminarSancion(int procesoSancionId)
        {
            var proceso = new Proceso { Respuesta = true };
            if (!procesoSancionRepository.Exists(procesoSancionId))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "No existen registros de la procedimiento sancionatorio en el sistema.";
                return proceso;
            }
            if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "El usuario no está asignado como encargado del procedimiento sancionatorio, por lo que no es posible visualizar la página.";
                return proceso;
            }
            var procesoSancion = procesoSancionRepository.GetById(procesoSancionId);
            var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId);
            var existeModeloSancion = modeloSancionRepository.Exists(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId);
            var disponibleParaEdicion = modeloSancionRepository.AvailableForEditing(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId);
            if (existeModeloSancion && !disponibleParaEdicion)
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "El estado del modelo sancionatorio no es válido para ejecutar la funcionalidad (ya que se encuentra terminado), por lo que no es posible visualizar la página.";
                return proceso;
            }
            var listadoEstadoPosible = new List<byte>() { (byte)EnumProcesoSancionEstado.DictamenPendiente, (byte)EnumProcesoSancionEstado.DictamenProceso, (byte)EnumProcesoSancionEstado.TérminoInvestigación, (byte)EnumProcesoSancionEstado.TerminoProbatorioConcluido };
            if (!existeModeloSancion && !listadoEstadoPosible.Contains(procesoSancion.ProcesoSancionEstadoId) && SmaHelper.ObtenerListadoEstadoDsc().Contains(procesoSancion.ProcesoSancionEstadoId))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "El estado del procedimiento sancionatorio no es válido para ejecutar la funcionalidad, por lo que no es posible visualizar la página.";
                return proceso;
            }

            /******************************************** Eliminar validación cuando se aborde la multi-titularidad ************************************************************/
            IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona();
            if (procesoSancionPersonaRepository.FetchAll(procesoSancionId).Count > 1)
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Ha ocurrido un error al cargar la página. Si el problema persiste, contacte a DSI.";
                return proceso;
            }
            return proceso;
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para subir un documento de notificación de formulación de cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        ///
        /// <param name="hdnFechaNotificacionFdC">Fecha actual de notificación de formulación de cargos.</param>
        /// <param name="txtEditarFechaNotificacionFdC">Nueva fecha de notificación de formulación de cargos.</param>
        /// <returns></returns>
        private Proceso ValidarActualizarFechaNotificacionFdC(int procesoSancionId, byte sltProcesoSancionTipoNotificacion, DateTime hdnFechaNotificacionFdC, DateTime txtEditarFechaNotificacionFdC)
        {
            try
            {
                var proceso = new DataTransferObject.General.Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros del Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador }))) // Se valida que el usuario tenga los permisos necesarios.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no tiene asignado el perfil de jefatura, por lo que no es posible realizar la acción.";
                    return proceso;
                }
                if (sltProcesoSancionTipoNotificacion <= 0)
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de notificación de formulación de cargos es inválido.";
                    return proceso;
                }
                if (hdnFechaNotificacionFdC == txtEditarFechaNotificacionFdC) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se pueden guardar los cambios ya que no se ha modificado la fecha de notificación de formulación de cargos.";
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
        /// Función que válida las condiciones mínimos para subir un documento de notificación de formulación de cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumentoNotificacionFdC">Documento de notificación de formulación de cargos.</param>
        /// <returns></returns>
        private Proceso ValidarConfirmaEntregaNotificacionFdC(int procesoSancionId, FormCollection formCollection, HttpPostedFileBase flDocumentoNotificacionFdC)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new DataTransferObject.General.Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros del Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaNotificacionFdC"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtNombreNotificacionFdC"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (flDocumentoNotificacionFdC == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento de ampliación de plazo.";
                    return proceso;
                }
                var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                if (flDocumentoNotificacionFdC.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumentoNotificacionFdC.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoNotificacionFdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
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
        /// Función que válida las condiciones mínimos para subir un documento de ampliación de plazo de pdc, de presentación de pdc o en ultimo caso confirma la no entrega de dicho documento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="rdoEntregaDocumentoPdC">Booleano que indica la acción a realizar.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumentoAmpliacionPlazoPdC">Documento que Resuelve Solicitud de Ampliación de Plazo.</param>
        /// <param name="flDocumentoEntregaPdC">Documento de Presentación del Programa de Cumplimiento.</param>
        /// <returns></returns>
        private Proceso ValidarConfirmaEntregaDocumentoPdc(int procesoSancionId, byte rdoEntregaDocumentoPdC, FormCollection formCollection, HttpPostedFileBase flDocumentoAmpliacionPlazoPdC = null, HttpPostedFileBase flDocumentoEntregaPdC = null)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new DataTransferObject.General.Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros del Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (!(new List<byte>() {1, 2, 3}).Contains(rdoEntregaDocumentoPdC)) // Se valida la opción a realizar.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no ha seleccionado ninguna opción valida a realizar.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && string.IsNullOrEmpty(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"])) // Se valida el tipo de documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el tipo de documento de Ampliación de Plazo.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && (new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC, (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"])) && string.IsNullOrEmpty(formCollection["txtNumDocumento"])) // Se valida el número del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el número del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && (new List<byte>() { (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosDescargosPresentaciónPdC, (byte)EnumProcesoSancionTipoDocumento.AmpliaciónPlazosPresentaciónPdC }).Contains(Convert.ToByte(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"])) && string.IsNullOrEmpty(formCollection["txtAñoDocumento"])) // Se valida el año del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe especificar el año del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && string.IsNullOrEmpty(formCollection["txtFechaAmpliacionPlazoPdC"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && string.IsNullOrEmpty(formCollection["txtNombreAmpliacionPlazoPdC"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && flDocumentoAmpliacionPlazoPdC == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento de ampliación de plazo.";
                    return proceso;
                }
                var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                if (rdoEntregaDocumentoPdC == 1 && flDocumentoAmpliacionPlazoPdC.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 1 && !listadoArchivoPermitido.Contains(Path.GetExtension(flDocumentoAmpliacionPlazoPdC.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoAmpliacionPlazoPdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && string.IsNullOrEmpty(formCollection["rdoAsistenciaTitular"])) // Se valida la asistencia del titular.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe especificar la Asistencia del Titular.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && string.IsNullOrEmpty(formCollection["txtFechaEntregaPdC"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && string.IsNullOrEmpty(formCollection["txtNombreEntregaPdC"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && flDocumentoEntregaPdC == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento de Presentación de Programa de Cumplimiento.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && flDocumentoEntregaPdC.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (rdoEntregaDocumentoPdC == 2 && !listadoArchivoPermitido.Contains(Path.GetExtension(flDocumentoEntregaPdC.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoEntregaPdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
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
        /// Función que válida las condiciones mínimos para archivar un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioArchivar(int procesoSancionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!procesoSancionRepository.Exists(procesoSancionId)) // No existe el proceso sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Proceso Sancionatorio en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoProcesoSancion(procesoSancionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado del Proceso Sancionatorio, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtNombre"])) // Se valida el nombre del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida la existencia del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se ha adjuntado el documento a añadir al procedimiento sancionatorio.";
                    return proceso;
                }
                var limiteTamañoDocumento = Functions.ObtenerValorAppSettingsInt("LimiteTamañoDocumento"); // Se obtiene el límite del tamaño del documento.
                if (flDocumento.ContentLength > limiteTamañoDocumento) // Se valida el tamaño del archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = $"El archivo adjunto no debe superar los {SmaHelper.ConvertBytesToMegabytes(limiteTamañoDocumento)}MB.";
                    return proceso;
                }
                if (!listadoArchivoPermitido.Contains(Path.GetExtension(flDocumento.FileName).ToLower()))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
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
        /// Función que se encarga de generar una notificación al archivar un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionProcesoSancionArchivado(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha archivado el procedimiento sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ProcesoSancionArchivo, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
                notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
                foreach (var item in SmaHelper.ObtenerJefatura()) // Se recorre el listado.
                    notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que calcula la fecha de notificación al titular
        /// </summary>
        /// <param name="procesoSancionTipoNotificacionId">Identificador del tipo de notificación</param>
        /// <param name="fechaNotificacion">Fecha de notificación del titular</param>
        /// <returns></returns>
        private DateTime CalcularFechaNotificacion(byte procesoSancionTipoNotificacionId, DateTime fechaNotificacion)
        {
            switch (procesoSancionTipoNotificacionId)
            {
                case (byte)EnumTipoNotificacion.CartaCertificada:
                    fechaNotificacion = Diccionario.SumarDiaHabil(fechaNotificacion, 3);
                    break;
                case (byte)EnumTipoNotificacion.DiarioOficial:
                    fechaNotificacion = Diccionario.SumarDiaHabil(fechaNotificacion, 1);
                    break;
            }
            return fechaNotificacion;
        }

        /// <summary>
        /// Método que se encarga de actualizar una fecha de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del sancionatorio.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador del tipo de fecha.</param>
        /// <param name="fecha">Fecha a actualizar.</param>
        private ProcesoSancionFechaDto ActualizarProcesoSancionFecha(int procesoSancionId, int procesoSancionVersionId, byte procesoSancionTipoFechaId, DateTime fecha)
        {
            var procesoSancionFecha = procesoSancionFechaRepository.Get(procesoSancionId, procesoSancionTipoFechaId, procesoSancionVersionId);
            if (procesoSancionFecha != null)
            {
                procesoSancionFecha.Fecha = fecha;
                procesoSancionFecha.FechaRegistro = DateTime.Now;
                procesoSancionFecha.UsuarioId = SmaSeguridad.UserId;
                return procesoSancionFechaRepository.Update(procesoSancionFecha);
            }
            return null;
        }

        /// <summary>
        /// Método que se encarga de actualizar la fecha de la bitácora de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="titulo">Título del hito.</param>
        /// <param name="fecha">Fecha a actualizar.</param>
        private void ActualizarFechaProcesoSancionBitacora(int procesoSancionId, string titulo, DateTime fecha)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora();
                var procesoSancionBitacora = procesoSancionBitacoraRepository.Get(procesoSancionId, titulo);
                if (procesoSancionBitacora != null)
                {
                    procesoSancionBitacora.FechaRegistro = fecha;
                    procesoSancionBitacora.UsuarioId = SmaSeguridad.UserId;
                    procesoSancionBitacoraRepository.Update(procesoSancionBitacora);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar la fecha de la bitácora de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="titulo">Título del hito.</param>
        /// <param name="fecha">Fecha a actualizar.</param>
        /// <param name="detalle">Detalle del hito.</param>
        private void ActualizarFechaProcesoSancionBitacora(int procesoSancionId, string titulo, DateTime fecha, string detalle)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora();
                var procesoSancionBitacora = procesoSancionBitacoraRepository.Get(procesoSancionId, titulo);
                if (procesoSancionBitacora != null)
                {
                    procesoSancionBitacora.FechaRegistro = fecha;
                    procesoSancionBitacora.Detalle = detalle;
                    procesoSancionBitacora.UsuarioId = SmaSeguridad.UserId;
                    procesoSancionBitacoraRepository.Update(procesoSancionBitacora);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para agregar/modificar los hechos de un procedimiento sancionatorio
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario</param>
        /// <returns></returns>
        private Proceso ValidarFormularioInfraccion(int procesoSancionId, FormCollection formCollection)
        {
            var proceso = new Proceso { Respuesta = true };
            if (!procesoSancionRepository.Exists(procesoSancionId))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "No existen registros del procedimiento sancionatorio en el sistema";
                return proceso;
            }
            var posInstrumentoSmaId = 0;
            if (string.IsNullOrEmpty(formCollection["hdnNumero"]))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "Se debe incorporar obligatoriamente un hecho infraccional al procedimiento sancionatorio";
                return proceso;
            }
            var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[]));
            if (string.IsNullOrEmpty(formCollection["txtDetalle"]))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "Se debe incorporar obligatoriamente el detalle del hecho infraccional al procedimiento sancionatorio";
                return proceso;
            }
            var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[]));
            if (string.IsNullOrEmpty(formCollection["ddlInfraccion"]))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "Se debe seleccionar obligatoriamente la infracción a todos los hechos del procedimiento sancionatorio";
                return proceso;
            }
            var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[]));
            if (string.IsNullOrEmpty(formCollection["ddlClasificacion"]))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "Se debe seleccionar obligatoriamente la clasificación de la infracción a todos los hechos del procedimiento sancionatorio";
                return proceso;
            }
            var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[]));
            if (string.IsNullOrEmpty(formCollection["hdnInstrumentoSmaId"]) || string.IsNullOrEmpty(formCollection["hdnCantidadInstrumento"]))
            {
                proceso.Respuesta = false;
                proceso.Mensaje = "Se debe incorporar obligatoriamente al menos un instrumento a todos los hechos del procedimiento sancionatorio";
                return proceso;
            }
            var hdnInstrumentoSmaId = (string[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(string[]));
            var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[]));
            for (var i = 0; i < hdnNumero.Length; i++)
            {
                if (string.IsNullOrEmpty(txtDetalle[i]))
                {
                    proceso.Respuesta = false;
                    proceso.Mensaje = String.Format("Se debe ingresar el detalle del hecho n°{0}.", hdnNumero[i]);
                    return proceso;
                }
                if (ddlInfraccion[i] == 0)
                {
                    proceso.Respuesta = false;
                    proceso.Mensaje = String.Format("Se debe seleccionar la infracción del hecho n°{0}.", hdnNumero[i]);
                    return proceso;
                }
                if (ddlClasificacion[i] == 0)
                {
                    proceso.Respuesta = false;
                    proceso.Mensaje = String.Format("Se debe seleccionar la clasificación de la infracción del hecho n°{0}.", hdnNumero[i]);
                    return proceso;
                }
                if (hdnCantidadInstrumento[i] == 0)
                {
                    proceso.Respuesta = false;
                    proceso.Mensaje = String.Format("Se debe ingresar al menos un instrumento al hecho n°{0}.", hdnNumero[i]);
                    return proceso;
                }
                for (var j = 0; j < hdnCantidadInstrumento[i]; j++)
                {
                    int validNumbers;
                    if ((!int.TryParse(hdnInstrumentoSmaId[posInstrumentoSmaId], out validNumbers)))
                    {
                        proceso.Respuesta = false;
                        proceso.Mensaje = String.Format("Instrumento inválido asociado al hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    posInstrumentoSmaId++;
                }
            }
            return proceso;
        }

        /// <summary>
        /// Método que se encarga de ingresar/modificar los hechos de un procedimiento sancionatorio
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario</param>
        private void ActualizarInfraccionProcesoSancion(int procesoSancionId, FormCollection formCollection)
        {
            var posInstrumentoSmaId = 0;
            var hdnHechoId = (int[])formCollection.GetValue("hdnHechoId").ConvertTo(typeof(int[]));
            var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[]));
            var ddlTipoHecho = (!string.IsNullOrEmpty(formCollection["ddlTipoHecho"])) ? (byte[])formCollection.GetValue("ddlTipoHecho").ConvertTo(typeof(byte[])) : null;
            var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[]));
            var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[]));
            var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[]));
            var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[]));
            var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[]));
            procesoSancionHechoRepository.Delete(procesoSancionId, hdnHechoId, SmaSeguridad.UserId);
            for (var i = 0; i < hdnHechoId.Length; i++)
            {
                var procesoSancionHecho = RegistrarProcesoSancionHecho(procesoSancionId, hdnHechoId[i], ((ddlTipoHecho != null) ? ddlTipoHecho[i] : (byte?)null), ddlInfraccion[i], ddlClasificacion[i], hdnNumero[i], txtDetalle[i]);
                posInstrumentoSmaId = RegistrarProcesoSancionHechoInstrumento(procesoSancionHecho.ProcesoSancionHechoId, hdnInstrumentoSmaId, hdnCantidadInstrumento[i], posInstrumentoSmaId);
                RegistrarProcesoSancionHechoCuerpoReceptor(procesoSancionHecho.ProcesoSancionHechoId, ddlClasificacion[i], hdnNumero[i], formCollection);
            }
        }

        public async Task<long?> GetProgramaCumplimiento(int procesoSancionId)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("GetPdcByProcesoSancionId").Replace("{id}", procesoSancionId.ToString());
                var pdc = await SmaHelper.ConsumeGetRestService<dynamic>(uri);
                return pdc;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return 0;
            }
        }


        public async Task<bool> CambiarEstadoProgramaCumplimiento(int procesoSancionId, byte estadoId)
        {
            try
            {
                var pdc = await GetProgramaCumplimiento(procesoSancionId);
                if (pdc != null && pdc > 0)
                {
                    var headers = new Dictionary<string, string>();
                    headers.Add("X-UsuarioId", SmaSeguridad.UserId.ToString());
                    var uriCambiarEstadoPdc = Functions.ObtenerValorAppSettings("PutEstadoPdc").Replace("{id}", pdc.ToString());
                    var requestBody = new { estadoId };

                    await SmaHelper.ConsumePatchRestService<dynamic>(uriCambiarEstadoPdc, requestBody, headers: headers);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<dynamic> ObtenerReporteFinalProgramaCumplimiento(long programaCumplimientoId)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("GetReporteFinalPdc").Replace("{id}", programaCumplimientoId.ToString());
                var reporte = await SmaHelper.ConsumeGetRestService<dynamic>(uri);
                return reporte;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        /// <summary>
        /// Función que ingresa un nuevo registro en la tabla Propuesta.
        /// </summary>
        /// <param name="propuestaDetalle"></param>
        /// <param name="propuestaOrigen"></param>
        /// <param name="propuestaTipo"></param>
        /// <returns></returns>
        private PropuestaDto IngresarPropuesta(string propuestaDetalle, int propuestaOrigen, int propuestaTipo)
        {
            var propuesta = new PropuestaDto
            {
                PropuestaTipoId = propuestaTipo,
                PropuestaOrigenId = propuestaOrigen,
                FechaRegistro = DateTime.Now,
                PropuestaDetalle = propuestaDetalle,
                ResponsableUsuarioId = SmaSeguridad.UserId,
                EstadoRegistroId = true
            };
            propuesta = propuestaRepository.Add(propuesta);
            return propuesta;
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
            propuestaAntecedenteRepository.Add(propuestaAntecedente);
        }

        /// <summary>
        /// Función que ingresa un registro a la tabla PropuestaDetalle
        /// </summary>
        /// <param name="propuestaId">Indentificador de la Propuesta</param>
        /// <param name="propuestaDetalle">Detalle de la propuesta</param>
        /// <returns></returns>
        private PropuestaDetalleDto IngresarPropuestaDetalle(int propuestaId, string propuestaDetalle)
        {
            var propuestaDetalleDto = new PropuestaDetalleDto
            {
                PropuestaId = propuestaId,
                FechaRegistro = DateTime.Now,
                DetalleXml = propuestaDetalle,
                UsuarioId = SmaSeguridad.UserId,
                EstadoRegistroId = true
            };
            propuestaDetalleDto = rPropuestaDetalle.Add(propuestaDetalleDto);
            return propuestaDetalleDto;
        }

        /// <summary>
        /// Función que genera el detalle xml de una planificación.
        /// </summary>
        /// <param name="antecedenteId">Identificador del antecedente</param>
        /// <param name="antecedenteTipoId">Identificador del tipo de antecedente</param>
        /// <param name="productos">Colección diccionario de los productos de planificación</param>
        /// <returns></returns>
        public string GenerarXmlPlanificacion(int antecedenteId, int antecedenteTipoId, Dictionary<int, string> productos)
        {
            var listProductos = new List<Models.Xml.PlanificacionProducto>();
            foreach (var item in productos)
            {
                Models.Xml.PlanificacionProducto producto = new Models.Xml.PlanificacionProducto() { ProductoTipoId = item.Key, FechaLimite = item.Value };
                listProductos.Add(producto);
            }

            Models.Xml.Planificacion propuestaDetalle = new Models.Xml.Planificacion()
            {
                Productos = listProductos
            };
            return SmaHelper.SerializeXmlToString<Models.Xml.Planificacion>(propuestaDetalle);
        }

        /// <summary>
        /// Función que se encarga de enviar un correo electrónico informando que se ha generado una nueva propuesta de planificiación.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta</param>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio</param>
        /// <param name="planificacionXml">Detalle xml de la planificación</param>
        /// <param name="tipoPropuesta">Tipo de propuesta</param>
        private void EnviarEmailPropuestaPlanificacion(int propuestaId, int procesoSancionId, Models.Xml.Planificacion planificacionXml, int tipoPropuesta)
        {
            var propuestaTipo = propuestaRepository.ObtenerPropuestasTipoById(tipoPropuesta);
            string subject = propuestaTipo.GlosaPropuestaTipo + " - SIPROS";
            var procesoSancion = procesoSancionRepository.GetById(procesoSancionId);
            var lstProductoTipo = planificacionProductoRepository.FetchAllPlanificacionProductoTipo();
            var sb = new StringBuilder();
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append(String.Format("<p>Desde SIPROS se ha creado una <b>{0}</b> en el procedimiento sancionatorio <b>{1}</b>. El contenido de la propuesta es la siguiente:</p>", propuestaTipo.GlosaPropuestaTipo, procesoSancion.Expediente));
            sb.Append(String.Format("<b>Propuesta Id: {0}</b>", propuestaId));
            sb.Append("<p>Fechas Planificadas:</p><ul>");
            foreach (var item in planificacionXml.Productos)
            {
                string productoNombre = lstProductoTipo.FirstOrDefault(p => p.PlanificacionProductoTipoId == item.ProductoTipoId).GlosaPlanificacionProductoTipo;
                sb.Append(String.Format("<li>{0}: <b>{1}</b></li>", productoNombre, item.FechaLimite));
            }
            sb.Append("</ul><br>");
            sb.Append("<p>Usuario: <b>" + Functions.ObtenerInformacionUsuario().NombreCompleto + "</b>, Fecha Propuesta: <b>" + DateTime.Now.ToShortDateString() + "</b>.</p>");
            sb.Append("</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefatura();
            var cc = Functions.ObtenerInformacionUsuario().Email;
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc);
        }
        #endregion
    }
}