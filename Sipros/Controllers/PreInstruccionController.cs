using System;
using System.IO;
using System.Web;
using System.Text;
using System.Linq;
using Sipros.Models;
using System.Web.Mvc;
using Sipros.Services;
using Newtonsoft.Json;
using AutenticacionSma;
using Sipros.Models.Xml;
using System.Diagnostics;
using Sipros.Models.Enum;
using System.Globalization;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using System.Threading.Tasks;
using Sipros.Models.Constante;
using Sipros.Models.Repository;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using Sipros.Models.ApiRest.Sif;
using System.Collections.Generic;
using DataTransferObject.General;
using Sipros.Models.ApiRest.Sipros;
using AutenticacionSma.Models.ViewModel;
using Encargado = Sipros.Models.Xml.Encargado;
using Antecedente = Sipros.Models.Xml.Antecedente;
using Persona = LibreriaBaseSma.Servicios.Persona;
using Instrumento = LibreriaBaseSma.Servicios.Instrumento;
using EnumNotificacionTipo = Sipros.Models.Enum.EnumNotificacionTipo;
using EnumAntecedenteEstado = Sipros.Models.Enum.EnumAntecedenteEstado;
using UnidadFiscalizable = LibreriaBaseSma.Servicios.UnidadFiscalizable;
using EnumPreInstruccionEstado = Sipros.Models.Enum.EnumPreInstruccionEstado;
using EnumProcesoFiscalizacionEstado = Sipros.Models.Enum.EnumProcesoFiscalizacionEstado;
using EnumProcesoSancionTipoAntecedente = Sipros.Models.Enum.EnumProcesoSancionTipoAntecedente;
using EnumPreInstruccionAntecedenteTipo = Sipros.Models.Enum.EnumPreInstruccionAntecedenteTipo;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de las Pre-Instrucciones.
    /// </summary>
    [AccesoSma]
    public class PreInstruccionController : Controller
    {
        #region Propiedades
        private readonly ICommonService _commonService;
        private readonly IPreInstruccionService _preInstruccionService;
        private readonly IRequerimientoIngresoService _requerimientoIngresoService;
        private IPropuesta propuestaRepository = new RPropuesta();
        private IAntecedente antecedenteRepository = new RAntecedente();
        private INotificacion notificacionRepository = new RNotificacion();
        private IPreInstruccion preInstruccionRepository = new RPreInstruccion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private IProcesoSancionTipo procesoSancionTipoRepository = new RProcesoSancionTipo();
        private IPreInstruccionHecho preInstruccionHechoRepository = new RPreInstruccionHecho();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        private IPreInstruccionEstado preInstruccionEstadoRepository = new RPreInstruccionEstado();
        private IPreInstruccionAccion preInstruccionAccionRepository = new RPreInstruccionAccion();
        private IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion();
        private IPreInstruccionDocumento preInstruccionDocumentoRepository = new RPreInstruccionDocumento();
        private IPreInstruccionPropuesta preInstruccionPropuestaRepository = new RPreInstruccionPropuesta();
        private IPreInstruccionInstructor preInstruccionInstructorRepository = new RPreInstruccionInstructor();
        private IPreInstruccionAgrupacion preInstruccionAgrupacionRepository = new RPreInstruccionAgrupacion();
        private IPreInstruccionDevolucion preInstruccionDevolucionRepository = new RPreInstruccionDevolucion();
        private IRelPropuestaPreInstruccion relPropuestaPreInstruccionRepository = new RRelPropuestaPreInstruccion();
        private IPreInstruccionNotificacion preInstruccionNotificacionRepository = new RPreInstruccionNotificacion();
        private IPreInstruccionTipoDocumento preInstruccionTipoDocumentoRepository = new RPreInstruccionTipoDocumento();
        private IPreInstruccionTipoPropuesta preInstruccionTipoPropuestaRepository = new RPreInstruccionTipoPropuesta();
        private IProcesoSancionTipoDocumento procesoSancionTipoDocumentoRepository = new RProcesoSancionTipoDocumento();
        private IProcesoSancionAmpliacionPlazo procesoSancionAmpliacionPlazoRepository = new RProcesoSancionAmpliacionPlazo();
        private IPreInstruccionNotificacionTipo preInstruccionNotificacionTipoRepository = new RPreInstruccionNotificacionTipo();
        private IRelPropuestaPreInstruccionTipo relPropuestaPreInstruccionTipoRepository = new RRelPropuestaPreInstruccionTipo();
        private IPreInstruccionSubTipoPropuesta preInstruccionSubtipoPropuestaRepository = new RPreInstruccionSubTipoPropuesta();
        private IPreInstruccionReservaExpediente preInstruccionReservaExpedienteRepository = new RPreInstruccionReservaExpediente();
        private IRequerimientoInformacionDestinatario requerimientoInformacionDestinatario = new RRequerimientoInformacionDestinatario();
        private IRelPreInstruccionUnidadFiscalizable relPreInstruccionUnidadFiscalizableRepository = new RRelPreInstruccionUnidadFiscalizable();
        private IPreInstruccionRequerimientoInformacion preInstruccionRequerimientoInformacionRepository = new RPreInstruccionRequerimientoInformacion();
        #endregion

        public PreInstruccionController(IPreInstruccionService preInstruccionService, IRequerimientoIngresoService requerimientoIngresoService, ICommonService commonService)
        {
            _preInstruccionService = preInstruccionService;
            _requerimientoIngresoService = requerimientoIngresoService;
            _commonService = commonService;
        }

        #region ActionResult
        /// <summary>
        /// Función que retorna el buscador de pre-instrucciones.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlInstrumento = new MultiSelectList(SmaHelper.FetchAllInstrumentoTipo(Instrumento.FetchAllInstrumentoTipo()), "InstrumentoTipoId", "Nombre"); // Se genera un dropdownlist con los tipos de instrumentos.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre"); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.ddlEstado = new MultiSelectList(preInstruccionEstadoRepository.FetchAll(), "PreInstruccionEstadoId", "GlosaEstado"); // Se genera un dropdownlist con los estados de una pre-instrucción.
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
                var buscadorPreInstruccion = !string.IsNullOrEmpty(formCollection["txtPreInstruccion"]) ? Convert.ToInt32(formCollection["txtPreInstruccion"].Trim()) : (int?)null; // Se obtiene el nombre de la unidad fiscalizable descrita en el buscador.
                var buscadorUnidadFiscalizable = !string.IsNullOrEmpty(formCollection["txtNombre"]) ? formCollection["txtNombre"].Trim() : null; // Se obtiene el nombre de la unidad fiscalizable descrita en el buscador.
                var buscadorUnidadFiscalizableId = !string.IsNullOrEmpty(formCollection["txtUnidadFiscalizableId"]) ? Convert.ToInt32(formCollection["txtUnidadFiscalizableId"].Trim()) : (int?)null; // Se obtiene el identificador de la unidad fiscalizable descrita en el buscador.
                var buscadorRegion = !string.IsNullOrEmpty(formCollection["ddlRegion"]) ? (int[])formCollection.GetValue("ddlRegion").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las regiones filtradas en el buscador.
                var buscadorComuna = !string.IsNullOrEmpty(formCollection["ddlComuna"]) ? (int[])formCollection.GetValue("ddlComuna").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de las comunas filtradas en el buscador.
                var buscadorEstado = !string.IsNullOrEmpty(formCollection["ddlEstado"]) ? (int[])formCollection.GetValue("ddlEstado").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de los estados filtrados en el buscador.
                var buscadorInstrumento = !string.IsNullOrEmpty(formCollection["ddlInstrumento"]) ? (int[])formCollection.GetValue("ddlInstrumento").ConvertTo(typeof(int[])) : null; // Se genera una lista de enteros de los instrumentos filtrados en el buscador.
                var buscadorFiscalizacion = !string.IsNullOrEmpty(formCollection["txtFiscalizacion"]) ? formCollection["txtFiscalizacion"].Trim() : null; // Se obtiene el nombre de la unidad fiscalizable descrita en el buscador.
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlInstrumento = new MultiSelectList(Instrumento.FetchAllInstrumentoTipo(), "InstrumentoTipoId", "Nombre", buscadorInstrumento); // Se genera un dropdownlist con los tipos de instrumentos.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre", buscadorRegion); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.ddlEstado = new MultiSelectList(preInstruccionEstadoRepository.FetchAll(), "PreInstruccionEstadoId", "GlosaEstado", buscadorEstado); // Se genera un dropdownlist con los estados de una pre-instrucción.
                ViewBag.txtPreInstruccion = buscadorPreInstruccion.ToString(); // Se asocia el identificador de la pre-instrucción.
                ViewBag.TxtNombre = buscadorUnidadFiscalizable; // Se asocia el nombre de la unidad fiscalizable.
                ViewBag.TxtUnidadFiscalizableId = buscadorUnidadFiscalizableId.ToString(); // Se asocia el identificador de la unidad fiscalizable.
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.txtFiscalizacion = buscadorFiscalizacion; // Se asocia el expediente de fiscalización.
                return View(preInstruccionRepository.BuscarPreInstruccion(buscadorPreInstruccion, buscadorUnidadFiscalizableId, buscadorUnidadFiscalizable, buscadorRegion, buscadorComuna, buscadorEstado, buscadorInstrumento, buscadorFiscalizacion));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna la ficha de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public async Task<ActionResult> Ficha(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }

                IPropuesta rPropuesta = new RPropuesta();

                var antecedenteTipoId = (int)EnumAntecedenteTipo.PreInstruccion;
                var sinPropuestasPendientes = !rPropuesta.ObtenerPropuestasPendientes(antecedenteTipoId, id).Any();

                ViewBag.HistorialPropuestas = preInstruccionPropuestaRepository.FetchAllByPreInstruccionId(id); // Se obtiene un listado del historial de propuestas de la pre-instrucción.
                ViewBag.HistorialEncargados = preInstruccionInstructorRepository.ObtenerListadoHistoricoEncargados(id); // Se obtiene un listado del historial de encargados de la pre-instrucción.
                ViewBag.HistorialEstados = preInstruccionRepository.ListadoHistoricoEstado(id); // Se obtiene un listado del historial de estados de la pre-instrucción.
                ViewBag.RequerimientoInformacion = preInstruccionRequerimientoInformacionRepository.FetchAll(id); // Se obtiene un listado de los requerimientos de información de la pre-instrucción.
                ViewBag.ArchivoProvisional = preInstruccionAccionRepository.FetchAllArchivoProvisional(id); // Se obtiene un listado de los archivos provisionales de la pre-instrucción.
                ViewBag.CorreccionTemprana = preInstruccionAccionRepository.FetchAllCorreccionTemprana(id); // Se obtiene un listado de las asistencias de corrección temprana de la pre-instrucción.
                ViewBag.DevolucionDefinitiva = preInstruccionDevolucionRepository.FetchAll(id, (byte)EnumPreInstruccionTipoAccion.DevoluciónDefinitiva); // Se obtiene un listado de las devoliciones definitivas de informe de la pre-instrucción.
                ViewBag.PublicacionSnifa = preInstruccionDevolucionRepository.FetchAll(id, (byte)EnumPreInstruccionTipoAccion.PublicaciónEnSnifa); // Se obtiene un listado de las publicaciones en snifa de proceso de fiscalización de la pre-instrucción.
                ViewBag.ReservaRol = (preInstruccionReservaExpedienteRepository.ExistsByPreInstruccionId(id)) ? preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(id).Expediente : null; // Se obtiene el rol reservado si es que existe.
                ViewBag.DevolucionProcesoFiscalizacion = preInstruccionRepository.ListadoDevolucionProcesoFiscalizacion(id); // Se obtiene un listado de devoluciones de procesos de fiscalización asociadas a la pre-instrucción.

                var resumen = preInstruccionRepository.ResumenCompleto(id); // Se obtiene un resumen completo de la pre-instrucción.
                ViewBag.SinPropuestasPendientes = sinPropuestasPendientes;

                var lstJefaturaYSubrogante = SmaHelper.ObtenerJefacturaYSubrogante();
                var listadoFiscalInstructor = SmaHelper.ObtenerInstructores();
                ViewBag.ddlJefaturaCPP = new SelectList(lstJefaturaYSubrogante, "Value", "Text");
                ViewBag.ddlJefaturaYSubrogante = new SelectList(lstJefaturaYSubrogante, "Value", "Text");
                ViewBag.ddlInstructorResolucion = new SelectList(listadoFiscalInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlInstructorTitular = new SelectList(listadoFiscalInstructor, "UsuarioId", "NombreCompleto", resumen.Encargado.TitularId);
                ViewBag.ddlInstructorSuplente = new SelectList(listadoFiscalInstructor, "UsuarioId", "NombreCompleto", resumen.Encargado.SuplenteId);

                ViewBag.SuperacionNormaRuido = await SmaHelper.ObtieneMaxSuperacionNormaRuido(resumen.Antecedentes);
                ViewBag.FlujoRuido = resumen.PreInstruccion.FlujoRuido;
                ViewBag.OtrosAntecedentes = _commonService.ObtenerOtrosAntecedentes(resumen.UnidadesFiscalizables.Select(u => u.UnidadFiscalizableId).ToList(), resumen.Antecedentes.ToList());

                return View(resumen);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para crear una nueva pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public ActionResult Nuevo()
        {
            try
            {
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores que son técnicos.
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
        /// Función que se encarga de generar pre-instrucciones personalizadas a través de antecedentes seleccionados en un formulario.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Nuevo(FormCollection formCollection)
        {
            try
            {
                var esJefatura = Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (int)EnumPerfil.Jefatura, (int)EnumPerfil.Administrador })).Any(us => us.UsuarioId == SmaSeguridad.UserId);//SmaHelper.ObtenerJefatura().Any(us => us.UsuarioId == SmaSeguridad.UserId);
                var arrUnidadesFiscalizables = JsonConvert.DeserializeObject<List<Base>>(formCollection["hdnUnidadesFiscalizables"]);
                var hdnIntructor = !string.IsNullOrEmpty(formCollection["ddlInstructor"]) ? Convert.ToInt32(formCollection["ddlInstructor"].Trim()) : (int?)null; // Se obtiene el instructor asignado de la pre-instrucción.
                var hdnSuplente = !string.IsNullOrEmpty(formCollection["ddlSuplente"]) ? Convert.ToInt32(formCollection["ddlSuplente"].Trim()) : (int?)null; // Se obtiene el instructor suplente asignado de la pre-instrucción.
                var hdnTecnico = !string.IsNullOrEmpty(formCollection["ddlTecnico"]) ? Convert.ToInt32(formCollection["ddlTecnico"].Trim()) : (int?)null; // Se obtiene el técnico asignado de la pre-instrucción.
                var chbDenuncia = !string.IsNullOrEmpty(formCollection["chbDenuncia"]) ? (int[])formCollection.GetValue("chbDenuncia").ConvertTo(typeof(int[])) : (int[])null; // Se obtiene el listado de las denuncias a asignar como antecedentes de pre-instrucción.
                var chbProcesoFiscalizacion = !string.IsNullOrEmpty(formCollection["chbProcesoFiscalizacion"]) ? (int[])formCollection.GetValue("chbProcesoFiscalizacion").ConvertTo(typeof(int[])) : (int[])null; // Se obtiene el listado de los procesos de fiscalización a asignar como antecedentes de pre-instrucción.
                var chbMedidaProvisional = !string.IsNullOrEmpty(formCollection["chbMedidaProvisional"]) ? (int[])formCollection.GetValue("chbMedidaProvisional").ConvertTo(typeof(int[])) : (int[])null; // Se obtiene el listado de las medidas provisionales a asignar como antecedentes de pre-instrucción.
                var chbRequerimientoIngreso = !string.IsNullOrEmpty(formCollection["chbRequerimientoIngreso"]) ? (int[])formCollection.GetValue("chbRequerimientoIngreso").ConvertTo(typeof(int[])) : (int[])null;
                var chbReporteSeguimiento = !string.IsNullOrEmpty(formCollection["chbReporteSeguimiento"]) ? (int[])formCollection.GetValue("chbReporteSeguimiento").ConvertTo(typeof(int[])) : (int[])null; // Se obtiene el listado de los reportes de seguimiento a asignar como antecedentes de pre-instrucción.

                var proceso = ValidarFormularioNuevo(formCollection); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }

                if (esJefatura)
                {
                    // Crear Pre-Instrucción
                    var respuesta = preInstruccionRepository.CrearPreInstruccion(hdnIntructor, hdnSuplente, hdnTecnico, chbDenuncia, chbProcesoFiscalizacion, chbMedidaProvisional, chbRequerimientoIngreso, chbReporteSeguimiento, SmaSeguridad.UserId); // Se genera la pre-instrucción.
                    if (!respuesta.Respuesta) // Ocurrió un problema al ejecutar el procedimiento almacenado.
                    {
                        TempData["Error"] = respuesta.Mensaje; // Se parametriza el mensaje de error.
                        return View("Error"); // Redirecciona a la página de error.
                    }
                    if (chbProcesoFiscalizacion != null) // Se asociaron procesos de fiscalización.
                        SmaHelper.ActualizarEstadoProcesoFiscalizacion(chbProcesoFiscalizacion, (int)EnumEstadoProcesoFiscalizacion.PreInstruccionEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados.
                    var preInstruccionId = Convert.ToInt32(respuesta.Mensaje.Split(';')[1]); // Se obtienen el identificador de la pre-instrucción generada.
                    var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(hdnIntructor, hdnSuplente, hdnTecnico)); // Se obtiene una listado de encargados con su respectiva información.
                    GenerarNotificacionEncargados(preInstruccionId, listadoUsuario); // Se genera una notificación en cada usuario.
                    EnviarEmailAsignarEncargadoMasivo(new List<int> { preInstruccionId }, listadoUsuario, hdnIntructor, hdnSuplente, hdnTecnico); // Se envía un correo electrónico a los encargados y jefatura informando la creación y asignación de la pre-instrucción.
                    return RedirectToAction("Ficha", new {id = preInstruccionId }); // Redirecciona a la ficha de la pre-instrucción.
                }
                else
                {
                    // Crear Propuesta de Creación Pre-Instrucción
                    string propuestaCreacionDetalle = await GenerarXmlCreacionPropuestaDetalle(hdnIntructor, hdnSuplente, hdnTecnico, arrUnidadesFiscalizables, chbDenuncia, chbProcesoFiscalizacion, chbMedidaProvisional, chbRequerimientoIngreso, chbReporteSeguimiento);
                    var respPropuesta = IngresarPropuesta(string.Empty, (int)EnumPropuestaOrigen.PreInstruccion, (int)EnumPropuestaTipo.CreacionPreIntruccion);
                    if (respPropuesta == null)
                    {
                        TempData["Error"] = "Ocurrió un problema al ingresar la propuesta de creación de pre-instrucción";
                        return View("Error");
                    }
                    var respPropuestaDetalle = IngresarPropuestaDetalle(respPropuesta.PropuestaId, propuestaCreacionDetalle);
                    if (respPropuestaDetalle == null)
                    {
                        TempData["Error"] = "Ocurrió un problema al ingresar el detalle de la propuesta";
                        return View("Error");
                    }
                    EnviarEmailPropuestaDetalle(respPropuesta.PropuestaId, SmaHelper.DeserializeXmlStringToObject<Models.Xml.PropuestaDetalle>(propuestaCreacionDetalle,"PropuestaDetalle"), (int)EnumPropuestaTipo.CreacionPreIntruccion);
                    TempData["CreacionPropuesta"] = true;
                    return RedirectToAction("DetallePropuestaCreacion", "Propuesta", new { id = respPropuesta.PropuestaId });
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que genera la colección de propuestas detalle
        /// </summary>
        /// <param name="instructorId">Identificador del titular encargado</param>
        /// <param name="suplenteId">Identificador del suplente encargado</param>
        /// <param name="tecnicoId">Identificador del técnico encargado</param>
        /// <param name="unidadesFiscalizables">Colección de unidades fiscalizables</param>
        /// <param name="denuncias">Colección de identificadores de denuncias</param>
        /// <param name="procesosFiscalizacion">Colección de identificadores de procesos fiscalización</param>
        /// <param name="medidasProvisionales">Colección de identificadores de medidas provisinoales</param>
        /// <param name="requerimientosIngreso">Colección de identificadores de erquerimientos de ingreso</param>
        /// <param name="reportesSeguimiento">Colección de identificadores de reportes de seguimiento</param>
        /// <returns></returns>
        public async Task<string> GenerarXmlCreacionPropuestaDetalle(int? instructorId, int? suplenteId, int? tecnicoId, IList<Base> unidadesFiscalizables, IList<int> denuncias, IList<int> procesosFiscalizacion, IList<int> medidasProvisionales, IList<int> requerimientosIngreso, IList<int> reportesSeguimiento)
        {
            var arrUnidadesFiscalizables = new List<Base>();
            var arrAntecedentes = new List<DataTransferObject.Model.Antecedente>();

            foreach (var item in unidadesFiscalizables)
                arrUnidadesFiscalizables.Add(new Base { Id = item.Id, Nombre = item.Nombre });

            if (denuncias != null && denuncias.Count() > 0)
                foreach (var denunciaId in denuncias)
                    arrAntecedentes.Add(antecedenteRepository.GetDenunciaById(denunciaId));
            if (procesosFiscalizacion != null && procesosFiscalizacion.Count() > 0)
                foreach (var procesoFiscalizacionId in procesosFiscalizacion)
                    arrAntecedentes.Add(antecedenteRepository.GetProcesoFiscalizacionById(procesoFiscalizacionId));
            if (medidasProvisionales != null && medidasProvisionales.Count() > 0)
                foreach (var medidaProvisionalId in medidasProvisionales)
                    arrAntecedentes.Add(antecedenteRepository.GetMedidaProvisionalById(medidaProvisionalId));
            if (requerimientosIngreso != null && requerimientosIngreso.Count() > 0)
                foreach (var requerimientoIngresoId in requerimientosIngreso)
                {
                    var antecedenteReq = MapperRequerimientoIngresoToAntecedente(await _requerimientoIngresoService.GetRequerimientoIngresoByIdAsync(requerimientoIngresoId));
                    if(antecedenteReq != null) arrAntecedentes.Add(antecedenteReq);
                }
            if (reportesSeguimiento != null && reportesSeguimiento.Count() > 0)
                foreach (var reporteSeguimientoId in reportesSeguimiento)
                    arrAntecedentes.Add(antecedenteRepository.GetReporteSeguimientoById(reporteSeguimientoId));

            Models.Xml.PropuestaDetalle propuestaDetalle = new Models.Xml.PropuestaDetalle()
            {
                TitularId = instructorId != null ? instructorId : null,
                Titular = instructorId != null ? SmaHelper.ObtenerInformacionUsuario(Convert.ToInt32(instructorId)).NombreCompleto.Trim() : null,
                SuplenteId = suplenteId != null ? suplenteId : null,
                Suplente = suplenteId != null ? SmaHelper.ObtenerInformacionUsuario(Convert.ToInt32(suplenteId)).NombreCompleto.Trim() : null,
                TecnicoId = tecnicoId != null ? tecnicoId : null,
                Tecnico = tecnicoId != null ? SmaHelper.ObtenerInformacionUsuario(Convert.ToInt32(tecnicoId)).NombreCompleto.Trim() : null,
                UnidadesFiscalizables = arrUnidadesFiscalizables,
                Antecedentes = arrAntecedentes
            };
            return SmaHelper.SerializeXmlToString<Models.Xml.PropuestaDetalle>(propuestaDetalle);
        }

        /// <summary>
        /// Función que retorna un formulario con un listado de procesos de fiscalización no asignados a ninguna pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public ActionResult AsignarProcesoFiscalizacion()
        {
            try
            {
                IAntecedenteProcesoFiscalizacion antecedenteProcesoFiscalizacionRepository = new RAntecedenteProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla AntecedenteProcesoFiscalizacion.
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores que son técnicos.
                return View(antecedenteProcesoFiscalizacionRepository.ListarProcesoFiscalizacionNoAsignado());
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de generar pre-instrucciones a través de procesos de fiscalización seleccionados en un formulario.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AsignarProcesoFiscalizacion(FormCollection formCollection)
        {
            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                var proceso = ValidarFormularioProcesoFiscalizacionNoAsignado(formCollection); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var hdnIntructor = !string.IsNullOrEmpty(formCollection["hdnIntructor"]) ? Convert.ToInt32(formCollection["hdnIntructor"].Trim()) : (int?)null; // Se obtiene el instructor asignado de la pre-instrucción.
                var hdnSuplente = !string.IsNullOrEmpty(formCollection["hdnSuplente"]) ? Convert.ToInt32(formCollection["hdnSuplente"].Trim()) : (int?)null;  // Se obtiene el instructor suplente asignado de la pre-instrucción.
                var hdnTecnico = !string.IsNullOrEmpty(formCollection["hdnTecnico"]) ? Convert.ToInt32(formCollection["hdnTecnico"].Trim()) : (int?)null;  // Se obtiene el técnico asignado de la pre-instrucción.
                var procesoFiscalizacion = (int[])formCollection.GetValue("chbProcesoFiscalizacion").ConvertTo(typeof (int[])); // Se obtiene el listado de procesos de fiscalización a asignar como antecedentes de pre-instrucción.
                var respuesta = preInstruccionRepository.GenerarPreInstruccionMasivo(hdnIntructor, hdnSuplente, hdnTecnico, procesoFiscalizacion, SmaSeguridad.UserId); // Se genera la pre-instrucción.
                if (!respuesta.Respuesta) // Ocurrió un problema al ejecutar el procedimiento almacenado.
                {
                    TempData["Error"] = respuesta.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoFiscalizacion, (int)EnumEstadoProcesoFiscalizacion.PreInstruccionEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados.
                var preInstruccionId = preInstruccionAntecedenteRepository.GetPreInstruccionIdByProcesoFiscalizacionId(procesoFiscalizacion); // Se obtienen las pre-instrucciones generadas a los procesos de fiscalización.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(hdnIntructor, hdnSuplente, hdnTecnico)); // Se obtiene una listado de encargados con su respectiva información.
                foreach (var item in preInstruccionId) // Se recorre el listado.
                    GenerarNotificacionEncargados(item, listadoUsuario); // Se genera una notificación en cada usuario.
                EnviarEmailAsignarEncargadoMasivo(preInstruccionId, listadoUsuario, hdnIntructor, hdnSuplente, hdnTecnico); // Se envía un correo electrónico a los encargados y jefatura informando la creación y asignación de la pre-instrucción.
                return View("Success");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para re-asignar los encargados de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult AsignarEncargado(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                var preInstruccion = preInstruccionRepository.Resumen(id); // Se obtiene un resumen con información de la pre-instrucción.
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", preInstruccion.Encargado.TitularId); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", preInstruccion.Encargado.SuplenteId); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto", preInstruccion.Encargado.TecnicoId); // Se genera un dropdownlist del instructores que son técnicos.
                return View(preInstruccion); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se re-asigna el instructor titular, instructor suplente y/o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="ddlInstructor">Identificador del instructor.</param>
        /// <param name="ddlSuplente">Identidicador del instructor suplente.</param>
        /// <param name="ddlTecnico">Identificador del técnico.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AsignarEncargado(int hdnPreInstruccion, int? ddlInstructor, int? ddlSuplente, int? ddlTecnico)
        {
            try
            {
                if (!preInstruccionRepository.Exists(hdnPreInstruccion)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(ddlInstructor, ddlSuplente, ddlTecnico)); // Se obtiene una listado de encargados con su respectiva información.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarPreInstruccionInstructor(item.PreInstruccionId, ddlInstructor, ddlSuplente, ddlTecnico); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                }
                else // Caso contrario.
                    IngresarPreInstruccionInstructor(hdnPreInstruccion, ddlInstructor, ddlSuplente, ddlTecnico); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
                GenerarNotificacionEncargados(hdnPreInstruccion, listadoUsuario); // Se genera una notificación en cada usuario.
                EnviarEmailAsignarEncargado(hdnPreInstruccion, listadoUsuario, ddlInstructor, ddlSuplente, ddlTecnico); // Se envía un correo electrónico a los encargados y jefatura informando el cambio.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir un documento a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult AgregarDocumento(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var preInstruccion = preInstruccionRepository.Resumen(id); // Se obtiene un resumen de la pre-instrucción.
                ViewBag.ddlTipoDocumento = new SelectList(preInstruccionTipoDocumentoRepository.FetchAll(ObtenerListadoDocumentoPreInstruccion(preInstruccion.Estado.EstadoId, id)), "PreInstruccionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documento.
                ViewBag.PreInstruccionNotificacionTipo = new SelectList(preInstruccionNotificacionTipoRepository.GetAll(), "PreInstruccionNotificacionTipoId", "GlosaPreInstruccionNotificacionTipo"); // Se cargan los tipos de notificacion.
                ViewBag.OrdenDocumento = preInstruccionDocumentoRepository.ObtenerProximoOrden(id); // Se obtiene el orden del nuevo documento.
                return View(preInstruccion); // Se énvía la información de la pre-instrucción al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar un documento a una pre-instrucción determinada.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AgregarDocumento(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionId = Convert.ToInt32(formCollection["hdnPreInstruccion"].Trim()); // Se obtiene el identificador de la pre-instrucción.
                var notificacionTipoId = !string.IsNullOrEmpty(formCollection["PreInstruccionNotificacionTipo"])? Convert.ToByte(formCollection["PreInstruccionNotificacionTipo"].Trim()) : (byte)0;
                var preInstruccion = preInstruccionRepository.GetById(preInstruccionId);
                var proceso = ValidarFormularioAgregarDocumento(preInstruccionId, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarPreInstruccionDocumento(item.PreInstruccionId, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
                }
                else
                    IngresarPreInstruccionDocumento(preInstruccionId, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.

                RegistrarHitosPreInstruccion(preInstruccionId, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), notificacionTipoId, preInstruccion.PreInstruccionEstadoId);

                return RedirectToAction("Ficha", new { id = preInstruccionId }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que registra los hitos de la preinstruccion como la fechaTipo y la bitácora
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la preinstrucción</param>
        /// <param name="tipoDocumentoId">Identificador del tipo de documento</param>
        /// <param name="fechaDocumento">Fecha del documento</param>
        /// <returns></returns>
        public bool RegistrarHitosPreInstruccion(int preInstruccionId, int tipoDocumentoId, DateTime fechaDocumento, byte notificacionTipoId, byte preInstruccionEstadoId)
        {
            var resp = false;
            switch (tipoDocumentoId)
            {
                case (byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp:
                    _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (int)EnumPreInstruccionTipoFecha.InicioCorreccionPreprocedimental, fechaDocumento, SmaSeguridad.UserId);
                    RegistrarPreInstruccionBitacora(preInstruccionId, tipoDocumentoId);
                    if (preInstruccionEstadoId != (byte)EnumPreInstruccionEstado.CorrecciónPreProcedimental)
                        _preInstruccionService.ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.CorrecciónPreProcedimental, fechaDocumento, SmaSeguridad.UserId);
                    resp = true;
                    break;
                case (byte)EnumPreInstruccionTipoDocumento.CertificadoCausalidadAfectacion:
                    _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (int)EnumPreInstruccionTipoFecha.CertificadoCausalidadAfectacion, fechaDocumento, SmaSeguridad.UserId);
                    RegistrarPreInstruccionBitacora(preInstruccionId, tipoDocumentoId);
                    resp = true;
                    break;
                case (byte)EnumPreInstruccionTipoDocumento.NotificacionCPP:
                    var fechaNotificacion = SmaHelper.CalcularFechaLimiteNotificacion(notificacionTipoId, fechaDocumento);
                    var preInstruccionFecha = _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (int)EnumPreInstruccionTipoFecha.NotificacionCPP, fechaNotificacion, SmaSeguridad.UserId);
                    RegistrarPreInstruccionNotificacion(notificacionTipoId, preInstruccionFecha.PreInstruccionFechaId, preInstruccionEstadoId);
                    RegistrarPreInstruccionBitacora(preInstruccionId, tipoDocumentoId);
                    resp = true;
                    break;
                case (byte)EnumPreInstruccionTipoDocumento.DeclaraConformidad:
                    _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (int)EnumPreInstruccionTipoFecha.DeclaraConformidadCorreccionPreProcedimental, fechaDocumento, SmaSeguridad.UserId);
                    _preInstruccionService.ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.CorreccionPreProcedimientalTerminado, fechaDocumento, SmaSeguridad.UserId);
                    RegistrarPreInstruccionBitacora(preInstruccionId, tipoDocumentoId);
                    resp = true;
                    break;
                case (byte)EnumPreInstruccionTipoDocumento.MinutaAnálisisCaso:
                    _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.MinutaAnalisisCaso, fechaDocumento, SmaSeguridad.UserId);
                    _preInstruccionService.ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.Minuta, fechaDocumento, SmaSeguridad.UserId);
                    RegistrarPreInstruccionBitacora(preInstruccionId, tipoDocumentoId);
                    resp = true;
                    break;
                default:
                    break;
            }
            return resp;
        }

        /// <summary>
        /// Función que registra en la tabla PreInstruccionNotificacion
        /// </summary>
        /// <param name="notificacionTipoId">Tipo de notificacion</param>
        /// <param name="preInstruccionFechaId">Identificador de la tabla PreInstruccionFecha </param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la PreInstruccion</param>
        /// <returns></returns>
        public PreInstruccionNotificacionDto RegistrarPreInstruccionNotificacion(byte notificacionTipoId, int preInstruccionFechaId, byte preInstruccionEstadoId)
        {
            var notificacionDto = new PreInstruccionNotificacionDto() {
                PreInstruccionNotificacionTipoId = notificacionTipoId,
                PreInstruccionFechaId = preInstruccionFechaId,
                PreInstruccionEstadoId = preInstruccionEstadoId,
                FechaRegistro = DateTime.Now,
                EstadoRegistro = true,
                UsuarioId = SmaSeguridad.UserId
            };
            return preInstruccionNotificacionRepository.Add(notificacionDto);
        }

        /// <summary>
        /// Función que registra en la bitácora de la preinstrucción al momento de subir un documento
        /// </summary>
        /// <param name="preInstruccionId"> Identificador de la preinstrucción</param>
        /// <param name="tipoDocumentoId"> Identificador del tipo de documento</param>
        /// <returns></returns>
        public PreInstruccionBitacoraDto RegistrarPreInstruccionBitacora(int preInstruccionId, int tipoDocumentoId)
        {
            var documento = preInstruccionTipoDocumentoRepository.GetById(tipoDocumentoId);
            string txtBitacora = $"Se agrega el documento {documento.GlosaTipoDocumento}, por el usuario {SmaSeguridad.UserName}";

            return  _preInstruccionService.RegistrarPreInstruccionBitacora(preInstruccionId, txtBitacora, SmaSeguridad.UserId);
        }

        /// <summary>
        /// Función que retorna un formulario para ingresar una bitácora a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult IngresarBitacora(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se ingresa un nuevo registro en la bitácora de una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="txtDetalle">Detalle de la bitácora.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult IngresarBitacora(int hdnPreInstruccion, string txtDetalle)
        {
            try
            {
                if (!preInstruccionRepository.Exists(hdnPreInstruccion)) // No existe la pre-instrucción.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(hdnPreInstruccion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, txtDetalle, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionBitacora.
                }
                else // Caso contrario.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(hdnPreInstruccion, txtDetalle, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionBitacora.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para generar una propuesta a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult GenerarPropuesta(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                ViewBag.ddlTipoPropuesta = new SelectList(preInstruccionTipoPropuestaRepository.FetchAll(), "PreInstruccionTipoPropuestaId", "GlosaTipoPropuesta"); // Se genera un dropdownlist de los tipos de propuesta.
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se ingresa una nuevo registro en la propuesta de una pre-instrucción determinada.
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GenerarPropuesta(FormCollection formCollection)
        {
            try
            {
                int preInstruccionId = formCollection["hdnPreInstruccion"].ToString() == string.Empty ? 0 : Convert.ToInt32(formCollection["hdnPreInstruccion"]);
                int tipoPropuestaId = formCollection["ddlTipoPropuesta"].ToString() == string.Empty ? 0 : Convert.ToInt32(formCollection["ddlTipoPropuesta"]);
                List<int> listSubtipoPropuestaId = formCollection["ddlSubtipoPropuesta"].Split(',').Select(int.Parse).ToList();
                var detalle = formCollection["txtDetalle"].ToString();
                var proceso = ValidarFormularioPropuesta(preInstruccionId, tipoPropuestaId, listSubtipoPropuestaId, detalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                AnularPropuestaSinRespuesta(preInstruccionId); // Se anulan las propuestas sin respuesta asociadas a la pre-instrucción.
                var preInstruccionPropuesta = IngresarPreInstruccionPropuesta(preInstruccionId, tipoPropuestaId, listSubtipoPropuestaId, detalle); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                GenerarNotificacionPropuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, tipoPropuestaId); // Se genera la notificación a jefatura de la propuesta.
                EnviarEmailPropuestaPreInstruccion(preInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId, tipoPropuestaId, listSubtipoPropuestaId, detalle); // Se envía un correo electrónico informando que se ha generado una nueva propuesta.
                return RedirectToAction("Ficha", new { id = preInstruccionId }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para reservar un rol sancionatorio a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult ReservarRol(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioReservaExpediente(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var existeAutodenuncia = false; // Se define variable que se utilizará para validar la existencia de la autodenuncia.
                ViewBag.ddlTipoSancionatorio = new SelectList(procesoSancionTipoRepository.FetchAll(), "ProcesoSancionTipoId", "GlosaTipo"); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ddlAnoSancionatorio = new SelectList(SmaHelper.ObtenerRangoFechaDropDownList()); // Se genera un dropdownlist con un rango de año disponible para realizar la reserva de rol.
                var preInstruccion = preInstruccionRepository.Resumen(id); // Se obtiene un resumen de la pre-instrucción.
                if (preInstruccion.Antecedentes.Any(d => d.Tipo.Equals("DEN"))) // Se valida si existen denuncias asociadas a la pre-instrucción.
                {
                    ISiden sidenRepository = new RSiden(); // Se crea una instancia al repositorio al webservice de SIDEN.
                    existeAutodenuncia = sidenRepository.ExisteAutodenuncia(preInstruccion.Antecedentes.Where(d => d.Tipo.Equals("DEN")).Select(d => d.AntecedenteId).ToList()); // Se valida si existe una denuncia de tipo autodenuncia.
                }
                ViewBag.ExisteAutodenuncia = existeAutodenuncia; // Se asocia la variable que valida la existencia de la autodenuncia.
                return View(preInstruccion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se reserva un expediente sancionatorio a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="txtExpediente">Expediente sancionatorio a reservar.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ReservarRol(int hdnPreInstruccion, string txtExpediente)
        {
            try
            {
                var proceso = ValidarFormularioReservaExpediente(hdnPreInstruccion, txtExpediente); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        ReservaExpedientePreInstruccion(item.PreInstruccionId, txtExpediente); // Se ingresa un nuevo registro en la tabla PreInstruccionReservaExpediente.
                }
                else // Caso contrario.
                    ReservaExpedientePreInstruccion(hdnPreInstruccion, txtExpediente); // Se ingresa un nuevo registro en la tabla PreInstruccionReservaExpediente.
                GenerarNotificacionReservaExpediente(preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(hdnPreInstruccion)); // Se genera la notificación de la reserva del expediente sancionatorio.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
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
        public ActionResult LiberarRol()
        {
            return View("Error");
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se libera una reserva de expediente sancionatorio de una pre-instrucción determinada.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult LiberarRol(FormCollection formCollection)
        {
            var preInstruccionId = Convert.ToInt32(formCollection["hdnPreInstruccion"].Trim()); // Se obtiene el identificador de la pre-instrucción.
            var proceso = ValidarFormularioLiberarExpediente(preInstruccionId); // Se validan las condiciones mínimas para realizar la acción.
            if (!proceso.Respuesta) // Existe algún error de validación.
            {
                TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                return View("Error"); // Redirecciona a la página de error.
            }
            if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
            {
                var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    LiberarExpediente(item.PreInstruccionId); // Se libera el expediente asociada a la pre-instrucción.
            }
            else // Caso contrario.
                LiberarExpediente(preInstruccionId); // Se libera el expediente asociada a la pre-instrucción.
            return RedirectToAction("Ficha", new { id = preInstruccionId }); // Redirecciona a la ficha de la pre-instrucción.
        }

        /// <summary>
        /// Función que retorna un listado de todas las reservas de rol sancionatorio.
        /// </summary>
        /// <returns></returns>
        public ActionResult ListadoReservaRol()
        {
            try
            {
                return View(preInstruccionReservaExpedienteRepository.ListadoReservaExpediente());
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
        public ActionResult ExtenderTiempoReserva()
        {
            try
            {
                return View("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que extiende el tiempo de reserva de un expediente sancionatorio asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ExtenderTiempoReserva(int hdnPreInstruccion)
        {
            try
            {
                var proceso = ValidarFormularioLiberarExpediente(hdnPreInstruccion); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        ExtenderTiempoReservaExpediente(item.PreInstruccionId); // Se extiende el tiempo de reseva del expediente sancionatorio.
                }
                else // Caso contrario.
                    ExtenderTiempoReservaExpediente(hdnPreInstruccion); // Se extiende el tiempo de reseva del expediente sancionatorio.
                GenerarNotificacionExtensionReservaExpediente(preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(hdnPreInstruccion)); // Se genera la notificación de la extensión de la reserva del expediente sancionatorio.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario que permite agrupar dos o más pre-instrucciones.
        /// </summary>
        /// <returns></returns>
        public ActionResult AgruparPreInstruccion()
        {
            try
            {
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores que son técnicos.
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
        /// Se genera una propuesta de agrupación de las pre-instrucciones.
        /// </summary>
        /// <param name="hdnPreInstruccion">Listado que contiene los identificadores de las pre-instrucciones que se propone agrupar.</param>
        /// <param name="hdnInstructor">Identificador del instructor asociado a las pre-instrucciones.</param>
        /// <param name="hdnSuplente">Identificador del instructor suplente asociado a las pre-instrucciones.</param>
        /// <param name="hdnTecnico">Identificador del técnico asociado a las pre-instrucciones.</param>
        /// <param name="txtDetalle">String que contiene el detalle de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AgruparPreInstruccion(List<int> hdnPreInstruccion, int? hdnInstructor, int? hdnSuplente, int? hdnTecnico, string txtDetalle)
        {
            try
            {
                var proceso = ValidarFormularioAgruparPreInstruccion(hdnPreInstruccion, hdnInstructor, hdnTecnico, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var encargadoXml = new Encargado(); // Se crea una instancia de la colección Encargados.
                var antecedentesXml = new AntecedenteCollection(); // Se crea una instancia de la colección Antecedentes.
                GenerarXmlEncargado(encargadoXml, hdnInstructor, hdnSuplente, hdnTecnico); // Se genera la colección que contiene los encargados de la agrupación de pre-instrucción.
                GenerarXmlPreInstruccion(antecedentesXml, hdnPreInstruccion); // Se genera una colección que contiene la información de las pre-instrucciones.
                var preInstruccionPropuesta = IngresarPreInstruccionPropuesta(hdnPreInstruccion, (byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción, null, txtDetalle); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                IngresarPreInstruccionPropuestaAgrupacion(preInstruccionPropuesta.PreInstruccionPropuestaId, encargadoXml, antecedentesXml); // Se ingresa un registro en la tabla PreInstruccionPropuestaAgrupacion.
                GenerarNotificacionPropuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.AgruparPreInstrucción); // Se genera la notificación a jefatura de la propuesta.
                EnviarEmailPropuestaAgrupacion(preInstruccionPropuesta, hdnPreInstruccion); // Se envía un correo electrónico informado a la jefatura que se ha generado una nueva propuesta de agrupación de pre-instrucción.
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        private void GenerarXmlEncargado(DataTransferObject.Model.Encargado encargadoXml, int? hdnInstructor, int? hdnSuplente, int? hdnTecnico)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Función que retorna un formulario para realizar una formulación de cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public async Task<ActionResult> FormularCargos(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioFormularCargos(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var existeAutodenuncia = false; // Se define variable que se utilizará para validar la existencia de la autodenuncia.
                int? tipoSancionatorioId = null; // Se declara la variable que contendrá el identificador del tipo de sancionatorio si se ha reservado un expediente sancionatorio.
                var preInstruccion = preInstruccionRepository.ResumenCompleto(id); // Se obtiene un resumen de la pre-instrucción.
                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", preInstruccion.Encargado.TitularId); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto", preInstruccion.Encargado.SuplenteId); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto", preInstruccion.Encargado.TecnicoId); // Se genera un dropdownlist del instructores que son técnicos.
                var preInstruccionReservaExpediente = preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(id); // Se obtiene un registro de la tabla PreInstruccionReservaExpediente.
                if (preInstruccionReservaExpediente != null) // Existe el registro.
                    tipoSancionatorioId = ObtenerTipoExpedienteId(preInstruccionReservaExpediente.Expediente); // Se obtiene el tipo de sancionatorio.
                ViewBag.ReservaRol = (preInstruccionReservaExpediente != null) ? preInstruccionReservaExpediente.Expediente : null; // Se obtiene el rol reservado si es que existe.
                ViewBag.ddlTipoSancionatorio = new SelectList(procesoSancionTipoRepository.FetchAll(), "ProcesoSancionTipoId", "GlosaTipo", tipoSancionatorioId); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ListadoInfraccion = await SmaHelper.ObtenerInfracciones(); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ddlTipoDocumento = new SelectList(procesoSancionTipoDocumentoRepository.FetchAll(new List<Byte> { (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.Otros }), "ProcesoSancionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documentos.
                ViewBag.ListadoClasificacion = await SmaHelper.ObtenerClasificacionInfraccion(); // Se genera un dropdownlist de la clasificación de la infracción.
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente); // Se genera un dropdownlist de materia ambiental receptor ambiente.
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano); // Se genera un dropdownlist de materia ambiental receptor humano.
                ViewBag.ddlSectorPersona = new SelectList(Persona.FetchAllSectorPersona(), "SectorPersonaId", "Nombre"); // Se genera un dropdownlist del sector de la persona.
                ViewBag.ListadoActividadEconomica = SmaHelper.ObtenerActividadEconomica(); // Se genera un dropdownlist de la actividad económica.
                ViewBag.ListadoTipoPersonaTamano = Persona.FetchAllTipoPersonaTamano(); // Se genera un dropdownlist del tamaño de persona.
                if (preInstruccion.Antecedentes.Any(d => d.Tipo.Equals("DEN"))) // Se valida si existen denuncias asociadas a la pre-instrucción.
                {
                    ISiden sidenRepository = new RSiden(); // Se crea una instancia al repositorio al webservice de SIDEN.
                    existeAutodenuncia = sidenRepository.ExisteAutodenuncia(preInstruccion.Antecedentes.Where(d => d.Tipo.Equals("DEN")).Select(d => d.AntecedenteId).ToList()); // Se valida si existe una denuncia de tipo autodenuncia.
                }
                ViewBag.ExisteAutodenuncia = existeAutodenuncia; // Se asocia la variable que valida la existencia de la autodenuncia.
                return View(preInstruccion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de formular cargos a uno o más titulares y generar un procedimiento sancionatorio.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="hdnDocumento">Objeto que contiene los documentos enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult FormularCargos(FormCollection formCollection, HttpPostedFileBase[] hdnDocumento)
        {
            try
            {
                var preInstruccionId = Convert.ToInt32(formCollection["hdnPreInstruccion"].Trim()); // Se obtiene el identificador de la pre-instrucción.
                var proceso = ValidarFormularioFormularCargos(preInstruccionId, formCollection, hdnDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var preInstruccion = preInstruccionRepository.ResumenCompleto(preInstruccionId); // Se obtiene un resumen de la pre-instrucción.
                var procesoSancion = IngresarProcesoSancion(preInstruccionId, formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancion.
                IngresarProcesoSancionVersion(procesoSancion.ProcesoSancionId); // Se ingresa un nuevo registro en la tabla ProcesoSancionVersion.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId);
                IngresarProcesoSancionPreInstruccion(procesoSancion.ProcesoSancionId, preInstruccionId); // Se ingresa un nuevo registro en la tabla RelProcesoSancionPreInstruccion.
                IngresarAntecedenteSancionatorio(procesoSancion.ProcesoSancionId, preInstruccion.Antecedentes); // Se ingresa un nuevo registro en la tabla ProcesoSancionAntecedente.
                IngresarEncargadoSancionatorio(procesoSancion.ProcesoSancionId, formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstructor.
                IngresarTitularSancionatorio(procesoSancion.ProcesoSancionId, formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionPersona.
                IngresarUnidadFiscalizableSancionatorio(procesoSancion.ProcesoSancionId, preInstruccion.UnidadesFiscalizables); // Se ingresa un registro en la tabla ProcesoSancionUnidadFiscalizable.
                IngresarHechoSancionatorio(procesoSancion.ProcesoSancionId, formCollection); // Se ingresan los hechos del sancionatorio.
                IngresarInstrumentoSancionatorio(procesoSancion.ProcesoSancionId, formCollection); // Se ingresan los instrumentos del sancionatorio.
                IngresarDocumentoSancionatorio(procesoSancion.ProcesoSancionId, procesoSancion.Expediente, formCollection, hdnDocumento); // Se ingresan los documentos a la base de datos y repositorio de almacenamiento.
                IngresarFechaSancionatorio(procesoSancion.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaFormulacion"].Trim())); // Se ingresan las fechas asociadas a la formulación de cargos.
                IngresarBitacoraFormulacionCargos(preInstruccionId, procesoSancion.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaFormulacion"].Trim()), procesoSancion.Expediente); // Se ingresan bitácoras de formulación de cargos en la pre-instrucción y procedimiento sancionatorio generado.
                ActualizarEstadoPreInstruccionEnSancionatorio(preInstruccionId, procesoSancion.FechaRegistro); // Se actualiza el estado de la pre-instrucción al formular cargos.
                CalcularPlazoDictamen(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaFormulacion"].Trim()));
                AmpliacionPlazoPdcAutomatica(
                    procesoSancion.ProcesoSancionId,
                    (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[])),
                    Convert.ToBoolean(formCollection["hdnAmpliacionPlazoPdc"].Trim()),
                    formCollection["hdnDiasAmpliacionPdc"],
                    formCollection["hdnDiasAmpliacionDescargos"]);
                GenerarNotificacionFormulacionCargos(procesoSancion.ProcesoSancionId, procesoSancion.Expediente); // Se generan notificaciones a los usuarios con perfil de jefatura.
                ActualizarDenunciaAsociadaSancionatorio(procesoSancion, preInstruccion.Antecedentes); // Se cierran las denuncias asociadas a la formulación de cargos y se envía un correo informando al equipo de denuncias.
                ActualizarReferenciaCatastroUnidadFiscalizable(procesoSancion.ProcesoSancionId, formCollection); // Se actualiza la referencia de personas y unidades fiscalizables en el CUF.
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancion.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio.
                return RedirectToAction("Ficha", "ProcesoSancion", new { id = procesoSancion.ProcesoSancionId }); // Redirecciona a la ficha del procedimiento sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para asociar titulares a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult AsociarTitular(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                var preInstruccion = preInstruccionRepository.Resumen(id); // Se obtiene un resumen de la pre-instrucción.
                ViewBag.ListadoPersona = Persona.GetPersonaByUnidadFiscalizableId(preInstruccion.UnidadesFiscalizables.Select(u => u.UnidadFiscalizableId).Distinct()); // Se obtiene un listado de las personas asociadas a las unidades fiscalizables de la pre-instrucción.
                return View(preInstruccion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se asocian nuevos titularesw a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="chbPersona">Listado que contiene identificadores de personas para asociarlos a la pre-instrucción.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AsociarTitular(int hdnPreInstruccion, IEnumerable<int> chbPersona)
        {
            try
            {
                if (!preInstruccionRepository.Exists(hdnPreInstruccion)) // No existe la pre-instrucción.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarPreInstruccionPersona(item.PreInstruccionId, chbPersona); // Se ingresa un nuevo registro en la tabla RelPreInstruccionPersona.
                }
                else // Caso contrario.
                    IngresarPreInstruccionPersona(hdnPreInstruccion, chbPersona); // Se ingresa un nuevo registro en la tabla RelPreInstruccionPersona.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir un requerimiento de información a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult RequerimientoInformacion(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioRequerimientoInformacion(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                ViewBag.ddlDestinatario = new SelectList(requerimientoInformacionDestinatario.FetchAll(), "RequerimientoInformacionDestinatarioId", "GlosaDestinatario"); // Se genera un dropdownlist de los destinatarios del requerimiento de información.
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de ingresar un requerimiento de información a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult RequerimientoInformacion(int hdnPreInstruccion, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = ValidarFormularioRequerimientoInformacion(hdnPreInstruccion, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        IngresarRequerimientoInformacion(item.PreInstruccionId, formCollection, flDocumento); // Se ingresa el requerimiento de información.
                        ActualizarPreInstruccion(item, (byte)EnumPreInstruccionEstado.RequerimientoInformación, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, String.Format("Se ingresa un requerimiento de información de tipo {0}.", formCollection["rdoTipo"].Trim().Equals("1") ? "solicitud" : "respuesta"), SmaSeguridad.UserId); // Se ingresa una bitácora automática de requerimiento de información a la pre-instrucción.
                    }
                }
                else // Caso contrario.
                {
                    IngresarRequerimientoInformacion(hdnPreInstruccion, formCollection, flDocumento); // Se ingresa el requerimiento de información.
                    ActualizarPreInstruccion(hdnPreInstruccion, (byte)EnumPreInstruccionEstado.RequerimientoInformación, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(hdnPreInstruccion, String.Format("Se ingresa un requerimiento de información de tipo {0}.", formCollection["rdoTipo"].Trim().Equals("1") ? "solicitud" : "respuesta"), SmaSeguridad.UserId); // Se ingresa una bitácora automática de requerimiento de información a la pre-instrucción.
                }
                GenerarNotificacionRequerimientoInformacion(hdnPreInstruccion, formCollection["rdoTipo"].Trim().Equals("1")); // Se genera la notificación del requerimiento de información.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir un archivo provisional a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult ArchivoProvisional(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioArchivoProvisional(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de ingresar un archivo provisional a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ArchivoProvisional(int hdnPreInstruccion, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = ValidarFormularioArchivoProvisional(hdnPreInstruccion, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var documentoAdjunto = (formCollection["rdoDocumento"].Trim().Equals("1")) && (flDocumento != null); // Se valida que se haya adjuntado un documento.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        IngresarArchivoProvisional(item.PreInstruccionId, documentoAdjunto, formCollection, flDocumento); // Se ingresa el archivo provisional.
                        ActualizarPreInstruccion(item, (byte)EnumPreInstruccionEstado.ArchivoProvisional, documentoAdjunto ? Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) : DateTime.Today); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, "Se ingresa un archivo provisional a la pre-instrucción.", SmaSeguridad.UserId); // Se ingresa una bitácora automática del archivo provisional.
                    }
                }
                else // Caso contrario.
                {
                    IngresarArchivoProvisional(hdnPreInstruccion, documentoAdjunto, formCollection, flDocumento); // Se ingresa el archivo provisional.
                    ActualizarPreInstruccion(hdnPreInstruccion, (byte)EnumPreInstruccionEstado.ArchivoProvisional, documentoAdjunto ? Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) : DateTime.Today); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(hdnPreInstruccion, "Se ingresa un archivo provisional a la pre-instrucción.", SmaSeguridad.UserId); // Se ingresa una bitácora automática del archivo provisional.
                }
                ActualizarEstadoProcesoFiscalizacion(hdnPreInstruccion, (int)EnumEstadoProcesoFiscalizacion.ArchivadoProvisionalmente); // Se actualiza el estado de los procesos de fiscalización asociados a la pre-instrucción.
                GenerarNotificacionArchivoProvisional(hdnPreInstruccion); // Se genera la notificación del archivo provisional.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir una solicitud de revisión a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult SolicitudRevision(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioSolicitudRevision(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de ingresar una solicitud de revisión de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SolicitudRevision(int hdnPreInstruccion, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = ValidarFormularioSolicitudRevision(hdnPreInstruccion, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var relPropuestaPreInstruccionTipo = relPropuestaPreInstruccionTipoRepository.GetByPropuestaId(preInstruccionPropuestaRepository.ObtenerUltimaPropuestaAprobada(hdnPreInstruccion).PreInstruccionPropuestaId); // Se obtiene un registro de la tabla RelPropuestaPreInstruccionTipo.
                var tipoDevolucionId = SmaHelper.GetTipoDevolucionByPreInstruccionTipoPropuestaId(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionTipoPropuestaId).FirstOrDefault()); // Se obtiene el identificador del tipo de devolución.
                var devolucionMotivoId = SmaHelper.GetDevolucionMotivoByPreInstruccionTipoPropuestaId(Convert.ToByte(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionSubTipoPropuestaId).FirstOrDefault())); // Se obtiene el identificador del tipo de devolución.
                var tipoDevolucionMotivo = Diccionario.GetTipoDevolucionMotivo(tipoDevolucionId, devolucionMotivoId); // Se obtiene consume el servicio de diccionario y se obtiene el motivo de la devolución.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        IngresarSolicitudRevision(item.PreInstruccionId, formCollection, flDocumento); // Se ingresa la solicitud de revisión de informe.
                        ActualizarPreInstruccion(item, (byte)EnumPreInstruccionEstado.RevisiónInforme, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, "Se ingresa una solicitud de revisión de informe a DFZ.", SmaSeguridad.UserId); // Se ingresa una bitácora automática de la solicitud de revisión de informe.
                    }
                }
                else // Caso contrario.
                {
                    IngresarSolicitudRevision(hdnPreInstruccion, formCollection, flDocumento); // Se ingresa la solicitud de revisión de informe.
                    ActualizarPreInstruccion(hdnPreInstruccion, (byte)EnumPreInstruccionEstado.RevisiónInforme, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(hdnPreInstruccion, "Se ingresa una solicitud de revisión de informe a DFZ.", SmaSeguridad.UserId); // Se ingresa una bitácora automática de la solicitud de revisión de informe.
                }
                PreInstruccionDerivacionParcial(hdnPreInstruccion, relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionSubTipoPropuestaId).FirstOrDefault(), formCollection["txtDetalle"].Trim(), new List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> { tipoDevolucionMotivo }); // Se realiza la devolución parcial de los procesos de fiscalización a SISFA.
                ActualizarEstadoProcesoFiscalizacion(hdnPreInstruccion, (int)EnumEstadoProcesoFiscalizacion.DevolucionParcialFiscalizacion); // Se actualiza el estado de los procesos de fiscalización asociados a la pre-instrucción.
                GenerarNotificacionSolicitudRevision(hdnPreInstruccion); // Se genera la notificación de la solicitud de revisión de informe.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para realizar una publicación en SNIFA de los procesos de fiscalización (por IAP [sin denuncias] o resolución de cierre [con denuncias]) asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult PublicacionSnifa(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioPublicacionSnifa(id);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                return View(preInstruccionRepository.ResumenCompleto(id));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de realizar una publicación en SNIFA los procesos de fisalización asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <param name="flMemoPublicacion">Objeto que contiene el memorándum de publicación adjunto en el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> PublicacionSnifa(int hdnPreInstruccion, FormCollection formCollection, HttpPostedFileBase flDocumento, HttpPostedFileBase flMemoPublicacion)
        {
            try
            {
                var proceso = ValidarFormularioPublicacionSnifa(hdnPreInstruccion, formCollection, flDocumento, flMemoPublicacion);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                var tipoDevolucionMotivo = ObtenerTipoDevolucionMotivoByPreInstruccionId(hdnPreInstruccion);
                List<int> denuncias = string.IsNullOrEmpty(formCollection["hdnDenunciaId"].Trim()) ? new List<int>() : formCollection["hdnDenunciaId"].Trim().Split(',').Select(int.Parse).ToList();
                if (denuncias.Any())
                {
                    if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion))
                    {
                        var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion);
                        var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId);
                        foreach (var item in listadoPreInstruccion)
                        {
                            var preInstruccionDocumentoDto = _preInstruccionService.PublicarEnSnifaConDenuncia(item.PreInstruccionId, tipoDevolucionMotivo, formCollection, flDocumento, SmaSeguridad.UserId);
                            await _preInstruccionService.ArchivarDenuncia(denuncias, Convert.ToInt32(formCollection["ddlTipoArchivo"]), preInstruccionDocumentoDto, SmaSeguridad.UserId);
                        }
                    }
                    else
                    {
                        var preInstruccionDocumentoDto = _preInstruccionService.PublicarEnSnifaConDenuncia(hdnPreInstruccion, tipoDevolucionMotivo, formCollection, flDocumento, SmaSeguridad.UserId);
                        await _preInstruccionService.ArchivarDenuncia(denuncias, Convert.ToInt32(formCollection["ddlTipoArchivo"]), preInstruccionDocumentoDto, SmaSeguridad.UserId);
                    }
                    if (Convert.ToByte(formCollection["hdnPublicaPF"]) == 1)
                    {
                        var preInstruccionAccionId = preInstruccionAccionRepository.Get(hdnPreInstruccion, (byte)EnumPreInstruccionTipoAccion.PublicaciónEnSnifa).PreInstruccionAccionId;
                        _preInstruccionService.RegistrarPreInstruccionAccionDocumento(hdnPreInstruccion, (byte)EnumPreInstruccionTipoDocumento.MemorandumPublicacion, preInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento2"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero2"]) ? Convert.ToInt32(formCollection["txtNumero2"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño2"]) ? Convert.ToInt16(formCollection["txtAño2"].Trim()) : (Int16?)null, flMemoPublicacion, SmaSeguridad.UserId, true);
                        List<int> procesoFiscalizacionDenunciaIds = await _preInstruccionService.ObtenerProcesoFiscalizacionDenuncia(hdnPreInstruccion, denuncias);
                        await PublicarProcesoFiscalizacion((byte)EnumTipoPublicacion.ResolucionArchivoDenuncia, procesoFiscalizacionDenunciaIds, hdnPreInstruccion);
                    }
                }
                else
                {
                    if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion))
                    {
                        var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion);
                        var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId);
                        foreach (var item in listadoPreInstruccion)
                            PreInstruccionPublicacionEnSnifa(item.PreInstruccionId, tipoDevolucionMotivo, formCollection, flDocumento);
                    }
                    else
                        PreInstruccionPublicacionEnSnifa(hdnPreInstruccion, tipoDevolucionMotivo, formCollection, flDocumento);

                    var procesoFiscalizacionIds = ObtenerProcesoFiscalizacionDisponibleDevolucion(hdnPreInstruccion).ToList();
                    await PublicarProcesoFiscalizacion((byte)EnumTipoPublicacion.MemoPublicacion, procesoFiscalizacionIds, hdnPreInstruccion);
                    GenerarNotificacionPublicacionEnSnifa(hdnPreInstruccion);
                }
                _preInstruccionService.CambiarEstadoPreInstruccionEnBaseAntecedente(hdnPreInstruccion, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), SmaSeguridad.UserId);
                var documentoId = !string.IsNullOrEmpty(formCollection["chbPublicarDocumento"]) ? (int[])formCollection.GetValue("chbPublicarDocumento").ConvertTo(typeof(int[])) : null;
                if (documentoId != null)
                    _preInstruccionService.PublicarDocumentosPreInstruccion(documentoId.ToList(), SmaSeguridad.UserId);
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion });
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para ingresar documentos de asistencia para corrección temprana de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult AsistenciaCorreccionTemprana(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioCorreccionTemprana(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                ViewBag.ddlTipoDocumento = new SelectList(preInstruccionTipoDocumentoRepository.FetchAll(ObtenerDocumentoCorreccionTemprana()), "PreInstruccionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documento.
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de realizar una devolución definitiva de informes a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AsistenciaCorreccionTemprana(int hdnPreInstruccion, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = ValidarFormularioCorreccionTemprana(hdnPreInstruccion, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        IngresarCorreccionTemprana(item.PreInstruccionId, formCollection, flDocumento); // Se ingresa la acción y el documento.
                        ActualizarPreInstruccion(item, (byte)EnumPreInstruccionEstado.AsistenciaCorrecciónTemprana, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                    }
                }
                else // Caso contrario.
                {
                    IngresarCorreccionTemprana(hdnPreInstruccion, formCollection, flDocumento); // Se ingresa la acción y el documento.
                    ActualizarPreInstruccion(hdnPreInstruccion, (byte)EnumPreInstruccionEstado.AsistenciaCorrecciónTemprana, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                }
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para agregar nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult AgregarAntecedente(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioAgregarAntecedente(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar nuevos antecedentes una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="hdnDenuncia">Listado que contiene las denuncias a asociar.</param>
        /// <param name="hdnProcesoFiscalizacion">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="hdnMedidaProvisional">Listado que contiene las medidas provisionales a asociar.</param>
        /// <param name="hdnReporteSeguimiento">Listado que contiene los Reportes de Seguimiento a asociar.</param>
        /// <param name="txtDetalle">String que contiene el detalle de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AgregarAntecedente(int hdnPreInstruccion, IList<int> hdnDenuncia, IList<int> hdnProcesoFiscalizacion, IList<int> hdnMedidaProvisional, IList<int> hdnReporteSeguimiento,string txtDetalle)
        {
            try
            {
                var listSubtipoPropuestaId = new List<int>();

                var proceso = ValidarFormularioAgregarAntecedente(hdnPreInstruccion, hdnDenuncia, hdnProcesoFiscalizacion, hdnMedidaProvisional, hdnReporteSeguimiento, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var antecedenteCollection = new AntecedenteCollection(); // Se crea una instancia de la colección Antecedentes.
                if (hdnDenuncia != null && hdnDenuncia.Count > 0) // Existen denuncias que se agregaron.
                    foreach (var denunciaId in hdnDenuncia) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetDenunciaById(denunciaId)); // Se ingresa el antecedente a la colección.
                if (hdnProcesoFiscalizacion != null && hdnProcesoFiscalizacion.Count > 0) // Existen procesos de fiscalización que se agregaron.
                    foreach (var procesoFiscalizacionId in hdnProcesoFiscalizacion) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetProcesoFiscalizacionById(procesoFiscalizacionId)); // Se ingresa el antecedente a la colección.
                if (hdnMedidaProvisional != null && hdnMedidaProvisional.Count > 0) // Existen medidas provisionales que se agregaron.
                    foreach (var medidaProvisionalId in hdnMedidaProvisional) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetMedidaProvisionalById(medidaProvisionalId)); // Se ingresa el antecedente a la colección.
                if (hdnReporteSeguimiento != null && hdnReporteSeguimiento.Count > 0)
                {
                    IAntecedente antecedenteRepository = new RAntecedente();
                    foreach (var reporteSeguimientoId in hdnReporteSeguimiento)
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetReporteSeguimientoById(reporteSeguimientoId));
                }
                var preInstruccionPropuesta = IngresarPreInstruccionPropuesta(hdnPreInstruccion, (byte)EnumPreInstruccionTipoPropuesta.AgregarAntecedente, txtDetalle); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                IngresarPreInstruccionPropuestaAntecedente(preInstruccionPropuesta.PreInstruccionPropuestaId, antecedenteCollection, true); // Se ingresa un registro en la tabla PreInstruccionPropuestaAntecedente.
                GenerarNotificacionPropuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.AgregarAntecedente); // Se genera la notificación a jefatura de la propuesta.
                EnviarEmailPropuestaPreInstruccion(hdnPreInstruccion, preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.AgregarAntecedente, listSubtipoPropuestaId, txtDetalle); // Se envía un correo electrónico informando que se ha generado una nueva propuesta.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para eliminar antecedentes asociados a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult EliminarAntecedente(int id = 0)
        {
            try
            {
                var proceso = ValidarFormularioEliminarAntecedente(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                return View(preInstruccionRepository.Resumen(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar nuevos antecedentes una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="hdnDenuncia">Listado que contiene las denuncias a asociar.</param>
        /// <param name="hdnProcesoFiscalizacion">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="hdnMedidaProvisional">Listado que contiene las medidas provisionales a asociar.</param>
        /// <param name="txtDetalle">String que contiene el detalle de la propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult EliminarAntecedente(int hdnPreInstruccion, IList<int> hdnDenuncia, IList<int> hdnProcesoFiscalizacion, IList<int> hdnMedidaProvisional, string txtDetalle)
        {
            try
            {
                var listSubtipoPropuestaId = new List<int>();

                var proceso = ValidarFormularioEliminarAntecedente(hdnPreInstruccion, hdnDenuncia, hdnProcesoFiscalizacion, hdnMedidaProvisional, txtDetalle); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var antecedenteCollection = new AntecedenteCollection(); // Se crea una instancia de la colección Antecedentes.
                if (hdnDenuncia != null && hdnDenuncia.Count > 0) // Existen denuncias a eliminar.
                    foreach (var denunciaId in hdnDenuncia) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetDenunciaById(denunciaId)); // Se ingresa el antecedente a la colección.
                if (hdnProcesoFiscalizacion != null && hdnProcesoFiscalizacion.Count > 0) // Existen procesos de fiscalización a eliminar.
                    foreach (var procesoFiscalizacionId in hdnProcesoFiscalizacion) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetProcesoFiscalizacionById(procesoFiscalizacionId)); // Se ingresa el antecedente a la colección.
                if (hdnMedidaProvisional != null && hdnMedidaProvisional.Count > 0) // Existen medidas provisionales a eliminar.
                    foreach (var medidaProvisionalId in hdnMedidaProvisional) // Se recorre el listado
                        GenerarXmlAntecedente(antecedenteCollection, antecedenteRepository.GetMedidaProvisionalById(medidaProvisionalId)); // Se ingresa el antecedente a la colección.
                var preInstruccionPropuesta = IngresarPreInstruccionPropuesta(hdnPreInstruccion, (byte)EnumPreInstruccionTipoPropuesta.EliminarAntecedente, txtDetalle); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                IngresarPreInstruccionPropuestaAntecedente(preInstruccionPropuesta.PreInstruccionPropuestaId, antecedenteCollection, false); // Se ingresa un registro en la tabla PreInstruccionPropuestaAntecedente.
                GenerarNotificacionPropuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.EliminarAntecedente); // Se genera la notificación a jefatura de la propuesta.
                EnviarEmailPropuestaPreInstruccion(hdnPreInstruccion, preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.EliminarAntecedente, listSubtipoPropuestaId, txtDetalle); // Se envía un correo electrónico informando que se ha generado una nueva propuesta.
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario con las infracciones asociadas a una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        public async Task<ActionResult> Infraccion(int id = 0)
        {
            try
            {
                if (!preInstruccionRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Pre-Instrucción en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(id)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                ViewBag.ListadoInfraccion = await SmaHelper.ObtenerInfracciones(); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ListadoClasificacion = await SmaHelper.ObtenerClasificacionInfraccion(); // Se genera un dropdownlist de la clasificación de la infracción.
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente); // Se genera un dropdownlist de materia ambiental receptor ambiente.
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano); // Se genera un dropdownlist de materia ambiental receptor humano.
                return View(preInstruccionRepository.ResumenCompleto(id)); // Se obtiene un resumen de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar nuevos hechos una pre-instrucción determinada.
        /// </summary>
        /// <param name="hdnPreInstruccion">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Infraccion(int hdnPreInstruccion, FormCollection formCollection)
        {
            try
            {
                var proceso = ValidarFormularioInfraccion(hdnPreInstruccion, formCollection); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(hdnPreInstruccion)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(hdnPreInstruccion); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                    {
                        IngresarInfraccionPreInstruccion(item.PreInstruccionId, formCollection); // Se ingresan las infracciones de la pre-instrucción.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, String.Format("Se han modificado las infracciones asociadas a la pre-instrucción."), SmaSeguridad.UserId); // Se ingresa una bitácora automática de la modificación de infracciones de la pre-instrucción.
                    }
                }
                else // Caso contrario.
                {
                    IngresarInfraccionPreInstruccion(hdnPreInstruccion, formCollection); // Se ingresan las infracciones de la pre-instrucción.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(hdnPreInstruccion, String.Format("Se han modificado las infracciones asociadas a la pre-instrucción."), SmaSeguridad.UserId); // Se ingresa una bitácora automática de la modificación de infracciones de la pre-instrucción.
                }
                return RedirectToAction("Ficha", new { id = hdnPreInstruccion }); // Redirecciona a la ficha de la pre-instrucción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario que genera propuestas masivas de pre-instrucción.
        /// </summary>
        /// <returns></returns>
        public ActionResult PropuestaMasiva()
        {
            try
            {
                ViewBag.ddlDestinatario = new SelectList(ObtenerListadoJefaturaDivision((int)EnumOrganigramaElemento.DivisiónFiscalización), "Value", "Text"); // Se genera un dropdownlist de la jefatura de fiscalización.
                ViewBag.ddlRemitente = new SelectList(ObtenerListadoJefaturaDivision((int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento), "Value", "Text"); // Se genera un dropdownlist de la jefatura de sanción.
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
        /// Función que se encarga de generar una propuesta masiva de pre-instrucciones.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost, ValidateInput(false)]
        public ActionResult PropuestaMasiva(FormCollection formCollection)
        {
            try
            {
                var proceso = ValidarFormularioPropuestaMasiva(formCollection); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                switch (Convert.ToByte(formCollection["ddlTipoPropuesta"])) // Se valida el tipo de propuesta.
                {
                    //case (byte)EnumPreInstruccionTipoPropuesta.CartaAdvertencia:
                    //    break;
                    case (byte)EnumPreInstruccionTipoPropuesta.Publicacion:
                        GenerarPropuestaMasivaDevolucion(formCollection); // Se genera la propuesta masiva de devolución.
                        break;
                }
                return View("Success");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Metodo que elimina una pre-Instruccion
        /// </summary>
        /// <param name="preInstruccionId"></param>
        /// <param name="observacion"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult EliminarPreInstruccion(int preInstruccionId, string observacion)
        {
            DataTransferObject.Model.DatoPreInstruccion datoPreInstruccion = null;
            IList<SmaUsuario> listaUsuarios = null;
            try
            {
                // Se obtienen los datos necesarios para la notificación del correo antes de cambiar el estado del código.
                datoPreInstruccion  = preInstruccionRepository.Resumen(preInstruccionId); // rescatamos el resumen antes de cambiar el estado del registro
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                listaUsuarios = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.

                // se cambia estado de la pre-instruccion

                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion)
                    {
                        // se cambia estado de la pre-instruccion
                        PreInstruccionDto preInstruccion = preInstruccionRepository.GetById(preInstruccionId);
                        preInstruccion.EstadoRegistroId = false;
                        preInstruccion.UsuarioId = SmaSeguridad.UserId;
                        preInstruccionRepository.Update(preInstruccion);
                    }
                }
                else
                {
                    // eliminar pre-instrucción
                    PreInstruccionDto preInstruccion = preInstruccionRepository.GetById(preInstruccionId);
                    preInstruccion.EstadoRegistroId = false;
                    preInstruccion.UsuarioId = SmaSeguridad.UserId;
                    preInstruccionRepository.Update(preInstruccion);
                }

                // una vez se realiza el cambio de estado de la pre-instruccion, se agrega el motivo de la eliminacion a pre-instruccion-bitacora
                _preInstruccionService.RegistrarPreInstruccionBitacora(preInstruccionId, observacion, SmaSeguridad.UserId);

                return View("Success");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
            finally
            {
                // una vez realizado la eliminacion logica del registro, se envia un correo de notifacion a los encargados de esa pre-instruccion y a jefatura.
                try
                {
                    var emailList = listaUsuarios.Where(u => u.Email != null).Select(u => u.Email).Distinct(); // Se genera una lista de correos destinatarios.
                    string to = string.Join(",", emailList);
                    this.EnviarEmailEliminacionPreInstruccion(datoPreInstruccion, to, observacion);
                }
                catch(Exception e)
                {
                    ControlExcepcion.Save(e, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                }

            }
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Retorna pre-instrucciones bajo ciertos criterios de búsqueda
        /// </summary>
        /// <param name="estadoId">Identificador del estado de la pre-instrucción</param>
        /// <param name="unidadFiscalizableId">Identificador de la unidad fiscalizable</param>
        /// <param name="personaId">Identificador del titular</param>
        /// <param name="antecedenteId">Identificador del antecedente asociado a la pre-instrucción</param>
        /// <param name="tipoAntecenteId">Identificador del tipo de antecedente</param>
        /// <param name="model">DTO DataTableAjaxPostModel</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CustomServerSideSearchAction(IEnumerable<byte> estadoId, int? unidadFiscalizableId, int? personaId, int? antecedenteId, byte? tipoAntecenteId, DataTableAjaxPostModel model)
        {
            var page = (model.start / model.length) + 1;
            var resultRest = await _preInstruccionService.BuscarPreInstruccionAsync(estadoId, unidadFiscalizableId, personaId, antecedenteId, tipoAntecenteId, page, model.length);
            return Json(new
            {
                draw = model.draw,
                recordsTotal = resultRest?.RowCount ?? 0,
                recordsFiltered = resultRest?.RowCount ?? 0,
                data = resultRest?.Results ?? new List<PreInstruccionBaseDTO>()
            });
        }

        /// <summary>
        /// Función que se encarga de retorna uno o más antecedentes (denuncias, medidas provisionales, procesos de fiscalización, reportes de seguimiento) asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="id">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ObtenerAntecedentePorUnidadFiscalizableId(int id)
        {
            try
            {
                var result = new
                {
                    Success = "True", // Se asocia el mensaje de operación satisfactoria.
                    listadoAntecedente = antecedenteRepository.GetAntecedenteByUnidadFiscalizableId(id) // Se obtiene el listado de antecedentes.
                };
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
        /// Función que se encarga de retornar una lista de subtipos de propuestas de un tipo de propuesta determinada.
        /// </summary>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ObtenerSubtipoPropuestaPreInstruccion(int tipoPropuestaId)
        {
            try
            {
                var result = new
                {
                    Success = "True",
                    listadoSubtipoPropuesta = preInstruccionSubtipoPropuestaRepository.FetchAll(tipoPropuestaId).Select(s => new SelectListItem
                    {
                        Value = s.PreInstruccionSubTipoPropuestaId.ToString(CultureInfo.InvariantCulture),
                        Text = s.GlosaSubTipoPropuesta
                    }).ToList()
                };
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
        /// Función que se encarga de retorna el próximo número disponible de un expediente de sancionatorio.
        /// </summary>
        /// <param name="tipoSancionId">Identificador del tipo de sancionatorio.</param>
        /// <param name="añoSancionatorio">Año del tipo de sancionatorio.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ObtenerProximoExpedienteDisponible(string tipoSancionId, string añoSancionatorio)
        {
            try
            {
                var result =
                    new
                    {
                        Success = "True",
                        numeroSancionatorio = Convert.ToString(preInstruccionReservaExpedienteRepository.ObtenerProximoExpedienteDisponible(tipoSancionId, añoSancionatorio)).PadLeft(3, '0')
                    };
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
        /// Función que retorna un listado de pre-instrucciones que se pueden agrupar a través de una palabra clave que se puedan agrupar.
        /// </summary>
        /// <param name="textoBusqueda">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ListadoBuscadorAgrupacion(string textoBusqueda, string preinstruccionId)
        {
            try
            {
                var result = new { Success = "True", listadoPreInstruccion = preInstruccionRepository.ListadoBuscadorAgrupacion(textoBusqueda, preinstruccionId) };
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
        /// Función que retorna un listado de pre-instrucciones a través de una palabra clave para poder realizar acciones masivas.
        /// </summary>
        /// <param name="busquedaPorId">Booleano que indica si se busca por identificador o por palabra clave.</param>
        /// <param name="textoBusqueda">Texto del buscador.</param>
        /// <param name="preinstruccionId">Identificadores de pre-instrucción que no serán considerados en la búsqueda.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult ListadoBuscadorPropuestaMasiva(bool busquedaPorId, string textoBusqueda, string preinstruccionId)
        {
            try
            {
                var result = new { Success = "True", ListadoPreInstruccion = preInstruccionRepository.ListadoBuscadorPropuestaMasiva(busquedaPorId, textoBusqueda, preinstruccionId) };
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
        public PartialViewResult _Resumen(DataTransferObject.Model.DatoPreInstruccion preInstruccion)
        {
            return PartialView(preInstruccion);
        }

        public PartialViewResult _Denuncias(List<DataTransferObject.Model.Antecedente> antecedentes, int denunciaEstadoId = 0)
        {
            try
            {
                ViewBag.ProcesosFiscalizacion = antecedentes?.Where(a => a.Tipo.Equals("DFZ") && a.EstadoId == (int)EnumProcesoFiscalizacionEstado.DerivadoSancion)?.ToList();
                antecedentes = antecedentes?.Where(a => a.Tipo.Equals("DEN"))?.ToList() ?? new List<DataTransferObject.Model.Antecedente>();
                if (denunciaEstadoId != 0)
                    antecedentes = antecedentes.Where(d => d.EstadoId == denunciaEstadoId).ToList();
                return PartialView(antecedentes);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }
        #endregion

        #region Métodos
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
        /// Función que válida las condiciones mínimos para crear una pre-instrucción.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioNuevo(FormCollection formCollection)
        {
            var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
            if (string.IsNullOrEmpty(formCollection["ddlInstructor"]) && string.IsNullOrEmpty(formCollection["ddlTecnico"])) // Se validan los encargados de la pre-instrucción.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe asignar un instructor o un técnico obligatoriamente.";
                return proceso;
            }
            if (string.IsNullOrEmpty(formCollection["hdnUnidadFiscalizable"])) // Se valida el listado de unidades fiscalizables.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe seleccionar al menos una unidad fiscalizable para crear la pre-instrucción.";
                return proceso;
            }
            if (string.IsNullOrEmpty(formCollection["chbDenuncia"]) && string.IsNullOrEmpty(formCollection["chbProcesoFiscalizacion"]) && string.IsNullOrEmpty(formCollection["chbMedidaProvisional"]) && string.IsNullOrEmpty(formCollection["chbRequerimientoIngreso"]) && string.IsNullOrEmpty(formCollection["chbReporteSeguimiento"])) // Se valida el listado de antecedentes.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe seleccionar al menos un antecedente (denuncia, proceso de fiscalización, medida provisional, requerimiento de ingreso o reporte de seguimiento) para crear la pre-instrucción.";
                return proceso;
            }
            return proceso;
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una creación masiva de pre-instrucciones.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioProcesoFiscalizacionNoAsignado(FormCollection formCollection)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (string.IsNullOrEmpty(formCollection["hdnIntructor"]) && string.IsNullOrEmpty(formCollection["hdnTecnico"])) // Se validan los encargados de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe asignar un instructor o un técnico obligatoriamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["chbProcesoFiscalizacion"])) // Se valida el listado de procesos de fiscalización.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar al menos un proceso de fiscalización para asignarle un instructor y/o técnico.";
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
        /// Función que ingresa un nuevo registro en la tabla Propuesta.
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
        /// Función que ingresa un registro a la tabla PropuestaDetalle
        /// </summary>
        /// <param name="propuestaId">Indentificador de la Propuesta</param>
        /// <param name="propuestaDetalle">Detalle de la propuesta</param>
        /// <returns></returns>
        private PropuestaDetalleDto IngresarPropuestaDetalle(int propuestaId, string propuestaDetalle)
        {
            IPropuestaDetalle rPropuestaDetalle = new RPropuestaDetalle();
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
        /// Función que se encarga de generar una notificación de la asignación de los encargados de una pre-instrucción.
        /// </summary>
        /// <param name="origenId">Identificador del origen de la notificación.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        private void GenerarNotificacionEncargados(int origenId, IList<SmaUsuario> listadoUsuario)
        {
            var sb = new StringBuilder();
            try
            {
                var descripcion = "Se han asignado nuevos instructores y/o técnico de una pre-instrucción sancionatoria. Para ver el detalle, <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = origenId }) + "'>clic aquí</a>.";
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PreInstruccionEncargado, descripcion, origenId); // Se genera la notificación de la asignación de encargados.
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
        /// Método que se encarga de enviar un correo electrónico informando de la asignación de instructores y/o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        private void EnviarEmailAsignarEncargado(int preInstruccionId, IList<SmaUsuario> listadoUsuario, int? instructorId, int? suplenteId, int? tecnicoId)
        {
            const string subject = "Derivación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            var emailList = listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct(); // Se genera una lista de correos destinatarios.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS ud. ha sido asignado(a) Instructor Titular, Instructor Suplente o Técnico para las siguientes pre-instrucciones indicadas en el detalle.</p>");
            sb.Append("<p>");
            if (instructorId != null && listadoUsuario.Any(u => u.UsuarioId == instructorId))
                sb.Append("Como Instructor Titular ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == instructorId).NombreCompleto + ".<br />");
            if (suplenteId != null && listadoUsuario.Any(u => u.UsuarioId == suplenteId))
                sb.Append("Como Instructor Suplente ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == suplenteId).NombreCompleto + ".<br />");
            if (tecnicoId != null && listadoUsuario.Any(u => u.UsuarioId == tecnicoId))
                sb.Append("Como Técnico ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == tecnicoId).NombreCompleto + ".");
            sb.Append("</p>");
            sb.Append("<p>Las unidades fiscalizables asociadas a la pre-instrucción son las siguientes:<ol>");
            if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
            {
                var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId).PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                var listadoUnidadFiscalizableId = relPreInstruccionUnidadFiscalizableRepository.GetByPreInstruccionId(listadoPreInstruccion.Select(p => p.PreInstruccionId).AsEnumerable()).Select(p => p.UnidadFiscalizableId).ToList(); // Se obtienen las unidades fiscalizables asociadas a la pre-instrucción.
                var listadoUnidadFiscalizable = UnidadFiscalizable.GetListadoUnidadFiscalizable(listadoUnidadFiscalizableId); // Se obtienen los registros de la unidad fiscalizable.
                foreach (var item in listadoUnidadFiscalizable) // Se recorre el listado.
                    sb.Append("<li><b>" + item.Nombre + "</b></li>");
            }
            else // Caso contrario.
            {
                var listadoUnidadFiscalizableId = relPreInstruccionUnidadFiscalizableRepository.GetByPreInstruccionId(preInstruccionId).Select(p => p.UnidadFiscalizableId).ToList(); // Se obtienen las unidades fiscalizables asociadas a la pre-instrucción.
                var listadoUnidadFiscalizable = UnidadFiscalizable.GetListadoUnidadFiscalizable(listadoUnidadFiscalizableId); // Se obtienen los registros de la unidad fiscalizable.
                foreach (var item in listadoUnidadFiscalizable) // Se recorre el listado.
                    sb.Append("<li><b>" + item.Nombre + "</b></li>");
            }
            sb.Append("</ol></p>");
            sb.Append("<p>Para revisar los detalles ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "'>aquí</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(",", emailList); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se obtiene una lista de los correos que las personas con perfil jefe.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando de la asignación de instructores y/o técnico de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Listado de identificadores de pre-instrucción.</param>
        /// <param name="listadoUsuario">Listado que contiene la información de uno o más usuarios.</param>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        private void EnviarEmailAsignarEncargadoMasivo(IEnumerable<int> preInstruccionId, IList<SmaUsuario> listadoUsuario, int? instructorId, int? suplenteId, int? tecnicoId)
        {
            const string subject = "Derivación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            var emailList = listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct(); // Se genera una lista de correos destinatarios.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS usted ha sido asignado(a) Instructor Titular, Instructor Suplente o Técnico para las siguientes pre-instrucciones indicadas en el detalle.</p>");
            sb.Append("<p>");
            if (instructorId != null && listadoUsuario.Any(u => u.UsuarioId == instructorId))
                sb.Append("Como Instructor Titular ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == instructorId).NombreCompleto + ".<br />");
            if (suplenteId != null && listadoUsuario.Any(u => u.UsuarioId == suplenteId))
                sb.Append("Como Instructor Suplente ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == suplenteId).NombreCompleto + ".<br />");
            if (tecnicoId != null && listadoUsuario.Any(u => u.UsuarioId == tecnicoId))
                sb.Append("Como Técnico ha sido asignado(a) " + listadoUsuario.FirstOrDefault(u => u.UsuarioId == tecnicoId).NombreCompleto + ".");
            sb.Append("</p>");
            sb.Append("<ol>");
            foreach (var item in preInstruccionId) // Se recorre el listado.
            {
                var preInstruccion = preInstruccionRepository.Resumen(item); // Se obtiene el resumen de la pre-instrucción.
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
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = string.Join(",", emailList); // Se obtienen los destinatarios del correo electrónico.
            var cc = SmaHelper.ObtenerCorreoJefatura(); // Se obtiene una lista de los correos que las personas con perfil jefe.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Función que retorna un listado de documentos posibles a subir a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción.</param>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private IEnumerable<byte> ObtenerListadoDocumentoPreInstruccion(byte preInstruccionEstadoId, int preInstruccionId)
        {
            var preInstruccion = preInstruccionRepository.GetById(preInstruccionId);

            var listadoDocumento = new List<byte>(new byte[]
                {
                    (byte) EnumPreInstruccionTipoDocumento.Otro,
                    (byte) EnumPreInstruccionTipoDocumento.MinutaAnálisisCaso,
                    (byte) EnumPreInstruccionTipoDocumento.ActaReuniónOrganismosPúblicos,
                    (byte) EnumPreInstruccionTipoDocumento.EntregaVoluntariaAntecedentes,
                    (byte) EnumPreInstruccionTipoDocumento.OficiosOrganismosPúblicosSinPreviaSolicitudSma,
                    (byte) EnumPreInstruccionTipoDocumento.MemorandoDsc,
                    (byte) EnumPreInstruccionTipoDocumento.MemorandoDfz,
                    (byte) EnumPreInstruccionTipoDocumento.MemorandoOficinaRegional,
                    (byte) EnumPreInstruccionTipoDocumento.CartaAdvertencia
                });

            if (preInstruccion.FlujoRuido)
                listadoDocumento.Add((byte)EnumPreInstruccionTipoDocumento.CertificadoCausalidadAfectacion);

            var listadoDocumentoPreInstruccion = preInstruccionDocumentoRepository.FetchAll(preInstruccionId);

            if (listadoDocumentoPreInstruccion.Any(d => d.PreInstruccionTipoDocumentoId == (byte)EnumPreInstruccionTipoDocumento.CartaAdvertencia))
                listadoDocumento.Add((byte)EnumPreInstruccionTipoDocumento.RespuestaCartaAdvertencia);

            if (preInstruccionEstadoId == (byte)EnumPreInstruccionEstado.RequerimientoInformación)
            {
                listadoDocumento.AddRange(
                    new List<byte>(new byte[]
                    {
                            (byte) EnumPreInstruccionTipoDocumento.SolicitudAmpliaciónPlazo,
                            (byte) EnumPreInstruccionTipoDocumento.PronunciamientoSobreAmpliaciónPlazo
                    }));
            }
            if (preInstruccionEstadoId == (byte)EnumPreInstruccionEstado.CorrecciónPreProcedimental)
            {
                listadoDocumento.AddRange(
                    new List<byte>(new byte[]
                    {
                            (byte) EnumPreInstruccionTipoDocumento.DeclaraConformidad,
                            (byte) EnumPreInstruccionTipoDocumento.FormularioSolicitudAsistencia,
                            (byte) EnumPreInstruccionTipoDocumento.PresentaRespuestaRequerimiento
                    }));

                if (!listadoDocumentoPreInstruccion.Any(d => d.PreInstruccionTipoDocumentoId == (byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp))
                    listadoDocumento.Add((byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp);

                if (!listadoDocumentoPreInstruccion.Any(d => d.PreInstruccionTipoDocumentoId == (byte)EnumPreInstruccionTipoDocumento.NotificacionCPP))
                    listadoDocumento.Add((byte)EnumPreInstruccionTipoDocumento.NotificacionCPP);
            }

            if (preInstruccionEstadoId == (byte)EnumPreInstruccionEstado.EnCurso
                || preInstruccionEstadoId == (byte)EnumPreInstruccionEstado.Minuta
                || preInstruccionEstadoId == (byte)EnumPreInstruccionEstado.Pasivo)
                listadoDocumento.Add((byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp);

            return listadoDocumento;
        }

        /// <summary>
        /// Función que retorna un listado de documentos posibles a subir en etapa de asistencia para corrección temprana de una pre-instrucción determinada.
        /// </summary>
        /// <returns></returns>
        private IEnumerable<byte> ObtenerDocumentoCorreccionTemprana()
        {
            return new List<byte>(new byte[]
                {
                    (byte) EnumPreInstruccionTipoDocumento.CitaciónTitular,
                    (byte) EnumPreInstruccionTipoDocumento.NotificaciónCitación,
                    (byte) EnumPreInstruccionTipoDocumento.ActaReuniónAsistenciaSujetosRegulados,
                    (byte) EnumPreInstruccionTipoDocumento.EntregaVoluntariaAntecedentes
                });
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para subir un documento una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Documento enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgregarDocumento(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }

                if (Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()) == (byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp && string.IsNullOrEmpty(formCollection["txtNumero"])) // Se valida el numero de resolucion cuando es CPP
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el número de la resolución.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlTipoDocumento"])) // Se valida el tipo de documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente el tipo de documento.";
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
                    proceso.Mensaje = "No se ha adjuntado el documento a añadir a la pre-instrucción.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarPreInstruccionDocumento(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionDocumento = new PreInstruccionDocumentoDto // Se crea una instancia del objeto PreInstruccionDocumentoDto.
                {
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    PreInstruccionTipoDocumentoId = Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), // Se asocia el identificador del tipo de documento.
                    Orden = Convert.ToByte(formCollection["txtOrden"].Trim()), // Se asocia el orden del documento.
                    FechaDocumento = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), // Se asocia la fecha del documento.
                    Nombre = formCollection["txtNombre"].Trim(), // Se asocia el nombre del documento.
                    Numero = !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, // Se asocia el número del documento.
                    Año = !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : ObtenerAnioDocumento(Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())), // Se asocia el año del documento.
                    InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = flDocumento.ContentType, // Se asocia el tipo de archivo del documento.
                    ContentLength = flDocumento.ContentLength, // Se asocia el tamaño del documento.
                    ExtensionName = Path.GetExtension(flDocumento.FileName).ToLower(), // Se obtiene la extensión del documento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                    FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Reservado = true, // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                var preInstruccionDirectory = SmaHelper.CrearCarpetaExpedientePreInstruccion(preInstruccionId); // Se genera el path donde se guardará el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                var pathZip = Path.Combine(pathDocumentoTemp, preInstruccionDocumento.InternalFileName); // Se genera el path temporal del archivo.
                flDocumento.SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                if (!IonicZip.ComprimirArchivo(pathZip, preInstruccionDocumento.InternalFileName, preInstruccionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", flDocumento.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                preInstruccionDocumentoRepository.Add(preInstruccionDocumento); // Se ingresa un registro en la tabla PreInstruccionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Int16? ObtenerAnioDocumento(int tipoDocumentoId, DateTime fechaDocumento)
        {
            var anio = (Int16?)null;
            switch (tipoDocumentoId)
            {
                case (byte)EnumPreInstruccionTipoDocumento.ResolucionIniciaCpp:
                    anio = (Int16)fechaDocumento.Year;
                    break;
                default:
                    break;
            }
            return anio;
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una propuesta a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="subtipoPropuestaId">Identificador del subtipo de propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioPropuesta(int preInstruccionId, int tipoPropuestaId, List<int> listSubTipoPropuestaId, string detalle)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                }
                if (tipoPropuestaId == 0) // No existe el tipo de propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar una propuesta de tipo de acción.";
                    return proceso;
                }
                if (!listSubTipoPropuestaId.Any() && preInstruccionSubtipoPropuestaRepository.ExistByPreInstruccionTipoPropuestaId(tipoPropuestaId)) // No existe el tipo de propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar un subtipo de propuesta de acción.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(detalle)) // No existe el detalle de la propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la propuesta obligatoriamente.";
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
        /// Método que se encarga de anular las propuestas sin respuesta.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void AnularPropuestaSinRespuesta(int preInstruccionId)
        {
            try
            {
                if (preInstruccionPropuestaRepository.ExistePropuestaSinRespuesta(preInstruccionId)) // Existen propuestas sin respuesta asociadas a la pre-instrucción.
                {
                    var listadoPropuesta = preInstruccionPropuestaRepository.ObtenerPropuestasSinRespuesta(preInstruccionId); // Se obtienen las propuestas sin respuestas asociadas a la pre-instrucción.
                    foreach (var preInstruccionPropuesta in listadoPropuesta) // Se recorre el listado.
                    {
                        preInstruccionPropuesta.FechaResolucion = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        preInstruccionPropuesta.DetalleResolucion = "Se sobreescribe con nueva propuesta"; // Se asocia el mensaje por defecto.
                        preInstruccionPropuesta.Resolucion = false; // Se asocia el flag de rechazo de la propuesta.
                        preInstruccionPropuesta.ResolucionUsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                        preInstruccionPropuestaRepository.Update(preInstruccionPropuesta); // Se actualiza un registro de la tabla PreInstruccionPropuesta.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="listSubTipoPropuestaId">Identificador del subtipo de propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        private PreInstruccionPropuestaDto IngresarPreInstruccionPropuesta(int preInstruccionId, int tipoPropuestaId, List<int> listSubTipoPropuestaId, string detalle)
        {
            try
            {
                var preInstruccionPropuesta = new PreInstruccionPropuestaDto // Se crea una instancia del objeto PreInstruccionPropuesta
                {
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Detalle = detalle.Trim(), // Se asocia el detalle de la propuesta.
                    ResponsableUsuarioId = SmaSeguridad.UserId, // Se asocia el identificador del usuario.
                    EstadoRegistroId = true // Se asocia el flag de registro activo.
                };
                preInstruccionPropuesta = preInstruccionPropuestaRepository.Add(preInstruccionPropuesta); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                IngresarRelPropuestaPreInstruccionTipo(preInstruccionPropuesta.PreInstruccionPropuestaId, tipoPropuestaId, listSubTipoPropuestaId, SmaSeguridad.UserId);
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarRelPropuestaPreInstruccion(item.PreInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                }
                else // Caso contrario.
                    IngresarRelPropuestaPreInstruccion(preInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                return preInstruccionPropuesta;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un nuevo registro en la tabla RelPropuestaPreInstruccionTipo.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la tabla PreInstruccionPropuesta.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="listSubTipoPropuestaId">Listado que contiene los identificadores de los tipos de propuestas</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la acción.</param>
        private void IngresarRelPropuestaPreInstruccionTipo(int preInstruccionPropuestaId, int tipoPropuestaId, List<int> listSubTipoPropuestaId, int usuarioId)
        {
            if (!listSubTipoPropuestaId.Any() || (listSubTipoPropuestaId.Count == 1 && listSubTipoPropuestaId.First() == 0))
            {
                var relPropuestaPreInstruccionTipoDto = new RelPropuestaPreInstruccionTipoDto
                {
                    PreInstruccionPropuestaId = preInstruccionPropuestaId,
                    PreInstruccionTipoPropuestaId = Convert.ToByte(tipoPropuestaId),
                    PreInstruccionSubTipoPropuestaId = (byte?)null,
                    FechaRegistro = DateTime.Now,
                    EstadoRegistroId = true,
                    UsuarioId = usuarioId
                };
                relPropuestaPreInstruccionTipoRepository.Add(relPropuestaPreInstruccionTipoDto);
            }
            else
            {
                foreach (var subTipoPropuestaId in listSubTipoPropuestaId)
                {
                    var relPropuestaPreInstruccionTipoDto = new RelPropuestaPreInstruccionTipoDto
                    {
                        PreInstruccionPropuestaId = preInstruccionPropuestaId,
                        PreInstruccionTipoPropuestaId = Convert.ToByte(tipoPropuestaId),
                        PreInstruccionSubTipoPropuestaId = Convert.ToByte(subTipoPropuestaId),
                        FechaRegistro = DateTime.Now,
                        EstadoRegistroId = true,
                        UsuarioId = usuarioId
                    };
                    relPropuestaPreInstruccionTipoRepository.Add(relPropuestaPreInstruccionTipoDto);
                }
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        private PreInstruccionPropuestaDto IngresarPreInstruccionPropuesta(int preInstruccionId, byte tipoPropuestaId, string detalle)
        {
            try
            {
                var preInstruccionPropuesta = new PreInstruccionPropuestaDto // Se crea una instancia del objeto PreInstruccionPropuesta
                {
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Detalle = detalle.Trim(), // Se asocia el detalle de la propuesta.
                    ResponsableUsuarioId = SmaSeguridad.UserId, // Se asocia el identificador del usuario.
                    EstadoRegistroId = true // Se asocia el flag de registro activo.
                };
                preInstruccionPropuesta = preInstruccionPropuestaRepository.Add(preInstruccionPropuesta); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                var relPropuestaPreInstruccionTipoDto = new RelPropuestaPreInstruccionTipoDto // Se crea una instancia del objeto RelPropuestaPreInstruccionTipoDto.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuesta.PreInstruccionPropuestaId, // Se asocia el identificador de la propuesta.
                    PreInstruccionTipoPropuestaId = tipoPropuestaId, // Se asocia el identificador del tipo de propuesta.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                relPropuestaPreInstruccionTipoRepository.Add(relPropuestaPreInstruccionTipoDto); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccionTipo.
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarRelPropuestaPreInstruccion(item.PreInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                }
                else // Caso contrario.
                    IngresarRelPropuestaPreInstruccion(preInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                return preInstruccionPropuesta;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="listSubtipoPropuestaId">Identificador del subtipo de propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        private PreInstruccionPropuestaDto IngresarPreInstruccionPropuesta(List<int> preInstruccionId, byte tipoPropuestaId, List<int> listSubtipoPropuestaId, string detalle)
        {
            try
            {
                var preInstruccionPropuesta = new PreInstruccionPropuestaDto // Se crea una instancia del objeto PreInstruccionPropuesta
                {
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Detalle = detalle.Trim(), // Se asocia el detalle de la propuesta.
                    ResponsableUsuarioId = SmaSeguridad.UserId, // Se asocia el identificador del usuario.
                    EstadoRegistroId = true // Se asocia el flag de registro activo.
                };
                preInstruccionPropuesta = preInstruccionPropuestaRepository.Add(preInstruccionPropuesta); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                var relPropuestaPreInstruccionTipoDto = new RelPropuestaPreInstruccionTipoDto // Se crea una instancia del objeto RelPropuestaPreInstruccionTipoDto.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuesta.PreInstruccionPropuestaId, // Se asocia el identificador de la propuesta.
                    PreInstruccionTipoPropuestaId = tipoPropuestaId, // Se asocia el identificador del tipo de propuesta.
                    PreInstruccionSubTipoPropuestaId = (listSubtipoPropuestaId != null) ? Convert.ToByte(listSubtipoPropuestaId) : (byte?)null, // Se asocia el identificador del subtipo de propuesta.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                relPropuestaPreInstruccionTipoRepository.Add(relPropuestaPreInstruccionTipoDto); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccionTipo.
                foreach (var id in preInstruccionId) // Se recorre el listado.
                {
                    if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(id)) // La pre-Instrucción se encuentra agrupada.
                    {
                        var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(id); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                        var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                        foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                            IngresarRelPropuestaPreInstruccion(item.PreInstruccionId, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                    }
                    else // Caso contrario.
                        IngresarRelPropuestaPreInstruccion(id, preInstruccionPropuesta.PreInstruccionPropuestaId); // Se ingresa un nuevo registro en la tabla RelPropuestaPreInstruccion.
                }
                return preInstruccionPropuesta;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla RelPropuestaPreInstruccionDto.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        private void IngresarRelPropuestaPreInstruccion(int preInstruccionId, int preInstruccionPropuestaId)
        {
            try
            {
                var relPropuestaPreInstruccionDto = new RelPropuestaPreInstruccionDto // Se crea una instancia del objeto RelPropuestaPreInstruccion.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuestaId, // Se asocia el identificador de la propuesta.
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                relPropuestaPreInstruccionRepository.Add(relPropuestaPreInstruccionDto); // Se ingresa un registro en la tabla RelPropuestaPreInstruccion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación de la propuesta generada a una pre-instrucción.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        private void GenerarNotificacionPropuesta(int preInstruccionPropuestaId, int tipoPropuestaId)
        {
            try
            {
                IPreInstruccionTipoPropuesta preInstruccionTipoPropuestaRepository = new RPreInstruccionTipoPropuesta();
                var descripcion = "Se ha generado una nueva propuesta de pre-instrucción de tipo '" + preInstruccionTipoPropuestaRepository.GetById(tipoPropuestaId).GlosaTipoPropuesta + "'. Para ver el detalle, <a href='" + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaId }) + "'>clic aquí</a>.";
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.PreInstruccionPropuesta, descripcion, preInstruccionPropuestaId); // Se genera la notificación de la asignación de encargados.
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
        /// Método que se encarga de enviar un correo electrónico informando que se ha generado una nueva propuesta de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        /// <param name="tipoPropuestaId">Identificador del tipo de propuesta.</param>
        /// <param name="listSubtipoPropuestaId">Identificador del subtipo de propuesta.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        private void EnviarEmailPropuestaPreInstruccion(int preInstruccionId, int preInstruccionPropuestaId, int tipoPropuestaId, List<int> listSubtipoPropuestaId, string detalle)
        {
            const string subject = "Propuesta de acción con Pre-Instrucción Asignada - SIPROS";
            var sb = new StringBuilder();
            IPreInstruccionTipoPropuesta preInstruccionTipoPropuestaRepository = new RPreInstruccionTipoPropuesta(); // Se crea una instancia al repositorio de la tabla PreInstruccionTipoPropuesta.
            IPreInstruccionSubTipoPropuesta preInstruccionSubTipoPropuestaRepository = new RPreInstruccionSubTipoPropuesta(); // Se crea una instancia al repositorio de la tabla PreInstruccionSubTipoPropuesta.
            var preInstruccion = preInstruccionRepository.Resumen(preInstruccionId); // Se obtiene el resumen de una pre-instrucción.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se ha realizado una propuesta de acción de la siguiente pre-instrucción:</p>");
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
            sb.Append("<p>El detalle de la propuesta generada es el siguiente:</p>");
            sb.Append("<p>Usuario: <b>" + Functions.ObtenerInformacionUsuario().NombreCompleto + "</b>, Fecha Propuesta: <b>" + DateTime.Now.ToShortDateString() + "</b>.</p>");
            sb.Append("<p>Tipo de Propuesta: <b>" + preInstruccionTipoPropuestaRepository.GetById(tipoPropuestaId).GlosaTipoPropuesta + "</b>.</p>");
            sb.Append("<p>Subtipo de Propuesta:");
            if (!listSubtipoPropuestaId.Any() || (listSubtipoPropuestaId.Count == 1 && listSubtipoPropuestaId.First() == 0))
            {
                sb.Append("<b>No Aplica</b>");
            }
            else
            {
                foreach (var subtipoPropuestaId in listSubtipoPropuestaId)
                {
                    var glosaSubTipoPropuesta = preInstruccionSubTipoPropuestaRepository.GetById(subtipoPropuestaId).GlosaSubTipoPropuesta;
                    sb.Append($"<b>{glosaSubTipoPropuesta}</b></br>");
                }
            }
            sb.Append("</p>");
            sb.Append("<p>Detalle: <b>" + detalle.Trim() + "</b>.</p>");
            sb.Append("<p>Para revisar los detalles, ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaId }) + "'>aquí</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtiene una lista de los correos que las personas con perfil jefe.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar la reserva de expediente de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioReservaExpediente(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (preInstruccionReservaExpedienteRepository.ExistsByPreInstruccionId(preInstruccionId)) // Existe ya una reserva asociada a la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Ya existe una reserva de rol sancionatorio asociado a la pre-instrucción, por lo que no es posible realizar nuevamente esta acción.";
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
        /// Función que válida las condiciones mínimos para realizar la reserva de expediente de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="expediente">Expediente del sancionatorio.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioReservaExpediente(int preInstruccionId, string expediente)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (preInstruccionReservaExpedienteRepository.ExisteReservaExpediente(expediente.Trim())) // Existe una reserva asociado al expediente.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El Rol ya se encuentra reservado, favor de internarlo nuevamente.";
                    return proceso;
                }
                if (procesoSancionRepository.ExistsByExpediente(expediente.Trim())) // Existe un sancionatorio asociado al expediente.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El Rol ya se encuentra asignado a un procedimiento sancionatorio, favor de internarlo nuevamente.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="expediente">Expediente del sancionatorio.</param>
        private void ReservaExpedientePreInstruccion(int preInstruccionId, string expediente)
        {
            try
            {
                var preInstruccionReservaExpediente = new PreInstruccionReservaExpedienteDto // Se crea un nuevo objeto PreInstruccionReservaExpedienteDto.
                {
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    Expediente = expediente.Trim(), // Se asocia el expediente del sancionatorio.
                    FechaExpiracion = Diccionario.SumarDiaHabil(DateTime.Now, 5), // Se asocia la fecha de expiración (5 diás habiles).
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                preInstruccionReservaExpedienteRepository.Add(preInstruccionReservaExpediente); // Se ingresa un registro en la tabla PreInstruccionReservaExpediente.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación de la reserva de un rol sancionatorio determinado.
        /// </summary>
        /// <param name="preInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        private void GenerarNotificacionReservaExpediente(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            const string titulo = "Reserva de Rol Sancionatorio"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionReservaExpedienteDto.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha realizado una reserva del rol sancionatorio <b>" + preInstruccionReservaExpedienteDto.Expediente + "</b>, ");
                descripcion.Append("la cual tiene fecha de vencimiento " + Convert.ToDateTime(preInstruccionReservaExpedienteDto.FechaExpiracion).ToShortDateString() + ". ");
                descripcion.Append("Para ver el detalle, <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionReservaExpedienteDto.PreInstruccionId }) + "'> clic aquí </a>.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ReservaRolSancionatorio, titulo, descripcion.ToString(), preInstruccionReservaExpedienteDto.PreInstruccionId); // Se genera la notificación de la asignación de encargados.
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
        /// Función que válida las condiciones mínimos para realizar la liberar la reserva de expediente sancionatorio de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioLiberarExpediente(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (!preInstruccionReservaExpedienteRepository.ExistsByPreInstruccionId(preInstruccionId)) // No existe una reserva asociado a la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existe una reserva de rol sancionatorio asociado a la pre-instrucción. Favor de verificar la información.";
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
        /// Método que libera un expediente sancionatorio asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preinstruccionId">Identificador de la pre-instrucción.</param>
        private void LiberarExpediente(int preinstruccionId)
        {
            try
            {
                if (preInstruccionReservaExpedienteRepository.ExistsByPreInstruccionId(preinstruccionId)) // Existe reserva de expediente sancionatorio.
                {
                    var preInstruccionReservaExpediente = preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(preinstruccionId); // Se obtiene un registro de la tabla PreInstruccionReservaExpediente.
                    preInstruccionReservaExpediente.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                    preInstruccionReservaExpediente.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                    preInstruccionReservaExpedienteRepository.Update(preInstruccionReservaExpediente); // Se actualiza un registro de la tabla PreInstruccionReservaExpediente.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionReservaExpediente.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void ExtenderTiempoReservaExpediente(int preInstruccionId)
        {
            try
            {
                var preInstruccionReservaExpediente = preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionReservaExpediente.
                if (preInstruccionReservaExpediente != null) // Existe el registro.
                {
                    preInstruccionReservaExpediente.FechaExpiracion = Diccionario.SumarDiaHabil(Convert.ToDateTime(preInstruccionReservaExpediente.FechaExpiracion), 5); // Se extiende la fecha de expiración en 5 diás hábiles más.
                    preInstruccionReservaExpediente.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                    preInstruccionReservaExpedienteRepository.Update(preInstruccionReservaExpediente); // Se actualiza un registro de la tabla PreInstruccionReservaExpediente.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación de la extensión de reserva de un rol sancionatorio determinado.
        /// </summary>
        /// <param name="preInstruccionReservaExpedienteDto">Objeto PreInstruccionReservaExpedienteDto.</param>
        private void GenerarNotificacionExtensionReservaExpediente(PreInstruccionReservaExpedienteDto preInstruccionReservaExpedienteDto)
        {
            const string titulo = "Extensión de Reserva de Rol Sancionatorio"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionReservaExpedienteDto.PreInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha extendido el tiempo de reserva del rol sancionatorio <b>" + preInstruccionReservaExpedienteDto.Expediente + "</b> en 5 días hábiles más, ");
                descripcion.Append("por lo que la nueva fecha de vencimiento es: " + Convert.ToDateTime(preInstruccionReservaExpedienteDto.FechaExpiracion).ToShortDateString() + ". ");
                descripcion.Append("Para ver el detalle, <a href = '" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionReservaExpedienteDto.PreInstruccionId }) + "' > clic aquí </ a >.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ExtenderTiempoReservaRol, titulo, descripcion.ToString(), preInstruccionReservaExpedienteDto.PreInstruccionId); // Se genera la notificación de la asignación de encargados.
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
        /// Función que permite obtener el identificador del tipo de sancionatorio a través de un expediente.
        /// </summary>
        /// <param name="expediente">Expediente de un sancionatorio.</param>
        /// <returns></returns>
        private Byte? ObtenerTipoExpedienteId(string expediente)
        {
            try
            {
                switch (expediente.Substring(0, 1))
                {
                    case "A":
                        return (byte)EnumProcesoSancionTipo.Autodenuncia;
                    case "D":
                        return (byte)EnumProcesoSancionTipo.Denuncia;
                    case "F":
                        return (byte)EnumProcesoSancionTipo.Fiscalización;
                    case "P":
                        return (byte)EnumProcesoSancionTipo.ProgramaCumplimiento;
                    default:
                        return null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una propuesta de agrupación de pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Listado que contiene los identificadores de las pre-instrucciones que se propone agrupar.</param>
        /// <param name="instructorId">Identificador del instructor asociado a las pre-instrucciones.</param>
        /// <param name="tecnicoId">Identificador del técnico asociado a las pre-instrucciones.</param>
        /// <param name="detalle">Detalle de la propuesta.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgruparPreInstruccion(IList<int> preInstruccionId, int? instructorId, int? tecnicoId, string detalle)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (preInstruccionId == null || preInstruccionId.Count == 0) // No existen pre-instrucciones en el listado.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de pre-instrucción que agrupar.";
                    return proceso;
                }
                if ((instructorId == null) && (tecnicoId == null)) // No existen encargados en la agrupación.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar un instructor o un técnico obligatoriamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(detalle)) // Se valida el detalle de la propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la propuesta de agrupación de pre-instrucción.";
                    return proceso;
                }
                if (detalle.Trim().Length > 2500) // Se valida el largo de la cadena de texto 'Detalle'.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El detalle de la propuesta de agrupación de pre-instrucción ha superado los caracteres máximos permitidos (2500 caracteres).";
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
        /// Método que genera un xml con los encargados de una pre-instrucción.
        /// </summary>
        /// <param name="encargadoXml">Objeto Encargado que contiene los encargados de la propuesta..</param>
        /// <param name="instructorId">Identificador del instructor asociado a las pre-instrucciones.</param>
        /// <param name="suplenteId">Identificador del instructor suplente asociado a las pre-instrucciones.</param>
        /// <param name="tecnicoId">Identificador del técnico asociado a las pre-instrucciones.</param>
        private void GenerarXmlEncargado(Encargado encargadoXml, int? instructorId, int? suplenteId, int? tecnicoId)
        {
            try
            {
                encargadoXml.TitularId = (instructorId != null) ? Convert.ToString(instructorId) : string.Empty; // Se asocia el identificador del instructor.
                encargadoXml.Titular = (instructorId != null) ? Functions.CambiarPrimeraLetraMayusculaPorPalabra(Functions.ObtenerInformacionUsuario((int)instructorId).NombreCompleto) : string.Empty; // Se asocia el nombre del instructor.
                encargadoXml.SuplenteId = (suplenteId != null) ? Convert.ToString(suplenteId) : string.Empty; // Se asocia el identificador del instructor suplente.
                encargadoXml.Suplente = (suplenteId != null) ? Functions.CambiarPrimeraLetraMayusculaPorPalabra(Functions.ObtenerInformacionUsuario((int)suplenteId).NombreCompleto) : string.Empty; // Se asocia el nombre del instructor suplente.
                encargadoXml.TecnicoId = (tecnicoId != null) ? Convert.ToString(tecnicoId) : string.Empty; // Se asocia el identificador del técnico.
                encargadoXml.Tecnico = (tecnicoId != null) ? Functions.CambiarPrimeraLetraMayusculaPorPalabra(Functions.ObtenerInformacionUsuario((int)tecnicoId).NombreCompleto) : string.Empty; // Se asocia el nombre del técnico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que genera un xml con los antecedentes de las pre-instrucciones.
        /// </summary>
        /// <param name="antecedenteCollection">Colección que contiene las pre-instrucciones.</param>
        /// <param name="preinstruccionId">Lista que contiene los identificadores de las pre-instrucciones asociadas.</param>
        private void GenerarXmlPreInstruccion(AntecedenteCollection antecedenteCollection, IList<int> preinstruccionId)
        {
            try
            {
                IRelPreInstruccionAgrupacion relPreInstruccionAgrupacionRepository = new RRelPreInstruccionAgrupacion(); // Se crea una instancia al repositorio de la tabla RelPreInstruccionAgrupacion.
                foreach (var item in preinstruccionId) // Se recorre el listado.
                {
                    var preinstruccion = preInstruccionRepository.Resumen(item); // Se obtiene un resumen de la pre-instrucción.
                    if (preinstruccion.Antecedentes.Count > 0) // La pre-instrucción cuenta con antecedentes.
                    {
                        foreach (var antecedente in preinstruccion.Antecedentes) // Se recorre el listado.
                        {
                            var antecedenteXml = new Antecedente // Se crea una instancia del objeto Antecedente.
                            {
                                AntecedenteId = Convert.ToString(antecedente.AntecedenteId), // Se asocia el identificador del antecedente.
                                Tipo = antecedente.Tipo, // Se asocia el tipo de antecedente.
                                Expediente = antecedente.Expediente, // Se asocia el expediente del antecedente.
                                Nombre = !string.IsNullOrEmpty(antecedente.Nombre) ? antecedente.Nombre : string.Empty, // Se asocia el nombre del antecedente.
                                FechaRegistro = antecedente.FechaRegistro.ToShortDateString(), // Se asocia la fecha de registro del antecedente.
                                Estado = antecedente.Estado, // Se asocia el estado del antecedente
                                PreInstruccionId = Convert.ToString(item), // Se asocia el identificador de la pre-instrucción.
                                Agrupada = Convert.ToString(relPreInstruccionAgrupacionRepository.Exists(item)) // Se obtiene el flag si la pre-instrucción se encuentra agrupada.
                            };
                            antecedenteCollection.Add(antecedenteXml); // Se ingresa el procedimiento a la colección de éste.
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        /// <param name="encargado">Objeto Encargado.</param>
        /// <param name="antecedenteCollection">Objeto AntecedenteCollection.</param>
        private void IngresarPreInstruccionPropuestaAgrupacion(int preInstruccionPropuestaId, Encargado encargado, AntecedenteCollection antecedenteCollection)
        {
            try
            {
                IPreInstruccionPropuestaAgrupacion preInstruccionPropuestaAgrupacionRepository = new RPreInstruccionPropuestaAgrupacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionPropuestaAgrupacion.
                var preInstruccionPropuestaAgrupacion = new PreInstruccionPropuestaAgrupacionDto // Se crea una instancia del objeto PreInstruccionPropuestaAgrupacion.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuestaId, // Se asocia el identificador de la propuesta de pre-instrucción.
                    EncargadoXml = encargado.GetXml().InnerXml, // Se obtiene el xml con los encargados de la propuesta de agrupación.
                    PropuestaXml = antecedenteCollection.GetXml().InnerXml, // Se obtiene el xml con los antecedentes y pre-isntrucciones de la propuesta de agrupación.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                preInstruccionPropuestaAgrupacionRepository.Add(preInstruccionPropuestaAgrupacion); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuestaAgrupacion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico a la jefatura informando de la propuesta de agrupación de dos o más pre-instrucciones.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <param name="preInstruccionId">Lista que contiene los identificadores de las pre-instrucciones asociadas.</param>
        private void EnviarEmailPropuestaAgrupacion(PreInstruccionPropuestaDto preInstruccionPropuestaDto, IEnumerable<int> preInstruccionId)
        {
            const string subject = "Propuesta de Agrupación de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ha sido propuesta la agrupación de las siguientes pre-instrucciones:</p>");
                sb.Append("<ol>");
                foreach (var item in preInstruccionId) // Se recorre el listado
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
                sb.Append("<p>Analista: <b>" + SmaSeguridad.UserName + "</b></p>");
                sb.Append("<p>Detalle Propuesta: <b>" + preInstruccionPropuestaDto.Detalle + "</b></p>");
                sb.Append("<p>Para revisar los detalles de la propuesta y/o dar una respuesta, ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaDto.PreInstruccionPropuestaId }) + "'>aquí</a>.</p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtienen los destinatarios del correo electrónico.
                var cc = Functions.ObtenerInformacionUsuario().Email; // Se asocian los destinatarios que se copian en el correo.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una formulación de cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioFormularCargos(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.FormulaciónCargos) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Formulación de Cargos aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                if (procesoSancionRepository.ExistsByPreInstruccionId(preInstruccionId)) // Existe un sancionatorio asociado a la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Ya se encuentra asociada la pre-instrucción a un procedimiento sancionatorio.";
                    return proceso;
                }
                if (preInstruccionRepository.Resumen(preInstruccionId).UnidadesFiscalizables.Any() == false) // Se valida que existan unidades fiscalizables asociadas a la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de unidades fiscalizables asociadas a la Pre-Instrucción.";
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
        /// Función que válida las condiciones mínimos para realizar una formulación de cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Listado de documentos enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioFormularCargos(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase[] flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.FormulaciónCargos) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Formulación de Cargos aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                if (procesoSancionRepository.ExistsByExpediente(formCollection["txtExpediente"].Trim())) // Existe un sancionatorio asociado al expediente.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El Rol ya se encuentra asignado a un procedimiento sancionatorio, favor de internarlo nuevamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaFormulacion"])) // Se valida la fecha de formulación de cargos.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha de la formulación de cargos.";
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
                if (string.IsNullOrEmpty(formCollection["hdnPersona"])) // Se valida el titular del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente el titular del proceso sancionatorio.";
                    return proceso;
                }
                var hdnPersona = (int[])formCollection.GetValue("hdnPersona").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del titular.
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
                if (string.IsNullOrEmpty(formCollection["ddlUnidadFiscalizable"])) // Se valida la unidad fiscalizable del sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente la unidad fiscalizable asociada al proceso sancionatorio.";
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
                foreach (var documento in flDocumento) // Se recorre el listado.
                {
                    if (!listadoArchivoPermitido.Contains(Path.GetExtension(documento.FileName).ToLower()))
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = "El documento (" + Path.GetExtension(documento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DSI para solucionar el problema.";
                        return proceso;
                    }
                }
                var hdnTipoDocumento = (int[])formCollection.GetValue("hdnTipoDocumento").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del tipo del documento.
                if (hdnTipoDocumento.Any() == false) // Se valida la existencia de documento(s).
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No se han adjuntado documentos en la formulación de cargos.";
                    return proceso;
                }
                if (hdnTipoDocumento.Any(t => t.Equals((int)EnumProcesoSancionTipoDocumento.FormulaciónCargos)) == false) // Se valida la existencia del documento de formulación de cargos.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Es obligación adjuntar el documento de Formulación de Cargos.";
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
        /// Se ingresa un nuevo registro en la tabla ProcesoSancion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private ProcesoSancionDto IngresarProcesoSancion(int preInstruccionId, FormCollection formCollection)
        {
            try
            {
                var preInstruccionReservaExpediente = preInstruccionReservaExpedienteRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionReservaExpediente.
                return procesoSancionRepository.Add(new ProcesoSancionDto // Se crea una instancia del objeto ProcesoSancionDto.
                {
                    ProcesoSancionTipoId = Convert.ToByte(ObtenerTipoExpedienteId(formCollection["txtExpediente"].Trim())), // Se obtiene el identificador del tipo de sancionatorio.
                    ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.FormulaciónDeCargos, // Se asocia el estado del procedimiento sancionatorio.
                    Expediente = preInstruccionReservaExpediente != null ? preInstruccionReservaExpediente.Expediente : formCollection["txtExpediente"].Trim(), // Se asocia el expediente del procedimiento sancionatorio.
                    FechaInicio = Convert.ToDateTime(formCollection["txtFechaFormulacion"].Trim()), // Se asocia la fecha de la formulación de cargos.
                    FechaRegistro = Convert.ToDateTime(formCollection["txtFechaFormulacion"].Trim()), // Se asocia la fecha de la formulación de cargos.
                    ProcesoPublico = false, // Se asocia el flag de registro público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                }); // Se ingresa un nuevo registro en la tabla ProcesoSancion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionVersion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        private void IngresarProcesoSancionVersion(int procesoSancionId)
        {
            try
            {
                IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion(); // Se crea una instancia al repositorio de la tabla ProcesoSancionVersion.
                procesoSancionVersionRepository.Add(new ProcesoSancionVersionDto // Se crea un nuevo objeto ProcesoSancionVersionDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                    Version = 1, // Se asocia la versión del procedimiento sancionatorio.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                }); // Se ingresa un nuevo registro en la tabla ProcesoSancionVersion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que asocia las pre-instrucciones a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        private void IngresarProcesoSancionPreInstruccion(int procesoSancionId, int preInstruccionId)
        {
            try
            {

                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        IngresarRelProcesoSancionPreInstruccion(procesoSancionId, item.PreInstruccionId); // Se ingresa un nuevo registro en la tabla ProcesoSancionAntecedente.
                }
                else // Caso contrario.
                    IngresarRelProcesoSancionPreInstruccion(procesoSancionId, preInstruccionId); // Se ingresa un nuevo registro en la tabla ProcesoSancionAntecedente.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla RelProcesoSancionPreInstruccion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        private void IngresarRelProcesoSancionPreInstruccion(int procesoSancionId, int preInstruccionId)
        {
            try
            {
                IRelProcesoSancionPreInstruccion relProcesoSancionPreInstruccionRepository = new RRelProcesoSancionPreInstruccion(); // Se crea una instancia al repositorio de la tabla RelProcesoSancionPreInstruccion.
                var relProcesoSancionPreInstruccion = new RelProcesoSancionPreInstruccionDto // Se crea una instancia del objeto RelProcesoSancionPreInstruccionDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                relProcesoSancionPreInstruccionRepository.Add(relProcesoSancionPreInstruccion); // Se ingresa un registro en la tabla RelProcesoSancionPreInstruccion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que asocia los antecedentes a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes asociadas al sancionatorio.</param>
        private void IngresarAntecedenteSancionatorio(int procesoSancionId, List<DataTransferObject.Model.Antecedente> listadoAntecedente)
        {
            foreach (var antecedente in listadoAntecedente)
                switch (antecedente.Tipo)
                {
                    case "DEN": // Denuncia.
                        IngresarProcesoSancionAntecedente(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.Denuncia, antecedente.AntecedenteId);
                        break;
                    case "DFZ": // Proceso de Fiscalización.
                        IngresarProcesoSancionAntecedente(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización, antecedente.AntecedenteId);
                        break;
                    case "MP": // Medida Provisional.
                        IngresarProcesoSancionAntecedente(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.MedidaProvisional, antecedente.AntecedenteId);
                        break;
                    case "SSA": // Reporte de Seguimiento.
                        IngresarProcesoSancionAntecedente(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.ReporteSeguimiento, antecedente.AntecedenteId);
                        break;
                    case "REQ": // Requerimiento Ingreso.
                        IngresarProcesoSancionAntecedente(procesoSancionId, (byte)EnumProcesoSancionTipoAntecedente.RequerimientoIngreso, antecedente.AntecedenteId);
                        break;
                }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionAntecedente.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionTipoAntecedenteId">Identificador del tipo de antecedente.</param>
        /// <param name="antecedenteId">Identificador del antecedente.</param>
        private void IngresarProcesoSancionAntecedente(int procesoSancionId, byte procesoSancionTipoAntecedenteId, int antecedenteId)
        {
            try
            {
                IProcesoSancionAntecedente procesoSancionAntecedenteRepository = new RProcesoSancionAntecedente(); // Se crea una instancia al repositorio de la tabla ProcesoSancionAntecedente.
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
        /// Método que asocia los instructores de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarEncargadoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionInstructor procesoSancionInstructorRepository = new RProcesoSancionInstructor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstructor.
                procesoSancionInstructorRepository.Add(new ProcesoSancionInstructorDto // Se crea una instancia del objeto ProcesoSancionInstructorDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                    InstructorId = Convert.ToInt32(formCollection["ddlInstructor"].Trim()), // Se asocia el instructor de la pre-instrucción.
                    InstructorSuplenteId = Convert.ToInt32(formCollection["ddlSuplente"].Trim()), // Se asocia el instructor suplente de la pre-instrucción.
                    TecnicoId = Convert.ToInt32(formCollection["ddlTecnico"].Trim()), // Se asocia el técnico de la pre-instrucción.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                }); // Se ingresa un nuevo registro en la tabla PreInstruccionInstructor.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que asocia los titulares a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void  IngresarTitularSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersona.
                var hdnPersona = (int[])formCollection.GetValue("hdnPersona").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona.
                var ddlTipoPersonaTamano = (byte[])formCollection.GetValue("ddlTipoPersonaTamano").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador tipo de tamaño.
                var ddlSectorPersona = (byte[])formCollection.GetValue("ddlSectorPersona").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador del sector de la persona.
                for (int i = 0; i < hdnPersona.Length; i++) // Se recorre el arreglo del identificador de persona.
                {
                    var persona = Persona.GetPersonaById(hdnPersona[i]); // Se obtiene la información de la persona.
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
                    procesoSancionPersona = procesoSancionPersonaRepository.Add(procesoSancionPersona); // Se ingresa un nuevo registro en la tabla ProcesoSancionPersona.
                    IngresarProcesoSancionPersonaActividadEconomica(procesoSancionPersona.ProcesoSancionPersonaId, (i+1), formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionPersonaActividadEconomica.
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
        private void IngresarProcesoSancionPersonaActividadEconomica(int procesoSancionPersonaId, int numero, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionPersonaActividadEconomica procesoSancionPersonaActividadEconomicaRepository = new RProcesoSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersonaActividadEconomica.
                var nombreDropDownList = String.Format("ddlActividadEconomica_{0}", numero); // Se obtiene el nombre del input donde se registraron las actividades económicas del titular.
                var ddlActividadEconomica = !string.IsNullOrEmpty(formCollection[nombreDropDownList]) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador de la actividad económica.
                if (ddlActividadEconomica != null) // Existe el registro.
                {
                    foreach (var item in ddlActividadEconomica) // Se recorre el listado.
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
        /// Método que asocia las unidades fiscalizables a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="listadoUnidadFiscalizable">Listado de unidades fiscalizables que se asociarán al procedimiento sancionatorio.</param>
        private void IngresarUnidadFiscalizableSancionatorio(int procesoSancionId, List<DataTransferObject.Model.UnidadFiscalizable> listadoUnidadFiscalizable)
        {
            try
            {
                IProcesoSancionUnidadFiscalizable procesoSancionUnidadFiscalizableRepository = new RProcesoSancionUnidadFiscalizable(); // Se crea una instancia al repositorio de la tabla ProcesoSancionUnidadFiscalizable.
                foreach (var item in listadoUnidadFiscalizable) // Se recorre el listado
                {
                    var unidadFiscalizable = UnidadFiscalizable.GetUnidadFiscalizableById(item.UnidadFiscalizableId); // Se obtiene la información de la unidad fiscalizable.
                    var procesoSancionUnidadFiscalizable = new ProcesoSancionUnidadFiscalizableDto // Se crea una instancia del objeto ProcesoSancionUnidadFiscalizableDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                        UnidadFiscalizableId = unidadFiscalizable.UnidadFiscalizableId, // Se asocia el identificador de la unidad fiscalizable.
                        UnidadFiscalizable = !string.IsNullOrEmpty(unidadFiscalizable.Nombre) ? unidadFiscalizable.Nombre : null, // Se asocia el nombre de la unidad fiscalizable.
                        ComunaId = unidadFiscalizable.ComunaId, // Se asocia el identificador de la comuna.
                        Comuna = (unidadFiscalizable.ComunaId != null) ? unidadFiscalizable.Comuna : null, // Se asocia el nombre de la comuna.
                        RegionId = Convert.ToInt32(unidadFiscalizable.RegionId), // Se asocia el identificador de la región.
                        Region = (unidadFiscalizable.RegionId != null) ? unidadFiscalizable.Region : null, // Se asocia el nombre de la región.
                        Ubicacion = !string.IsNullOrEmpty(unidadFiscalizable.Direccion) ? unidadFiscalizable.Direccion : null, // Se asocia la ubicación de la unidad fiscalizable.
                        SubCategoriaEconomicaId = unidadFiscalizable.SubCategoriaEconomica.Any() ? unidadFiscalizable.SubCategoriaEconomica.Where(u => u.Principal).Select(u => u.SubCategoriaEconomicaId).FirstOrDefault() : (int?)null, // Se asocia el identificador de la subcategoría económica de la unidad fiscalizable.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha de asignación de la pre-instrucción.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    procesoSancionUnidadFiscalizableRepository.Add(procesoSancionUnidadFiscalizable); // Se ingresa un nuevo registro en la tabla ProcesoSancionUnidadFiscalizable.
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
        private void IngresarHechoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                var posInstrumentoSmaId = 0; // Se declara variable que se utilizará para la pocisión de los instrumentos.
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del número asociado al hecho.
                var ddlTipoHecho = (!string.IsNullOrEmpty(formCollection["ddlTipoHecho"])) ? (byte[])formCollection.GetValue("ddlTipoHecho").ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador del tipo de hecho.
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[])); // Se genera un arreglo de string del detalle del hecho.
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la infracción.
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la clasificación.
                var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[])); // Se genera un arreglo de int del identificador del instrumento.
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[])); // Se genera un arreglo de int de la cantidad de instrumentos asociados al hecho.
                for (var i = 0; i < hdnNumero.Length; i++) // Se recorre el listado.
                {
                    var procesoSancionHecho = IngresarProcesoSancionHecho(procesoSancionId, ((ddlTipoHecho != null) ? ddlTipoHecho[i] : (byte?)null), ddlInfraccion[i], ddlClasificacion[i], hdnNumero[i], txtDetalle[i]); // Se ingresa o actualiza un registro de la tabla ProcesoSancionHecho.
                    posInstrumentoSmaId = IngresarProcesoSancionHechoInstrumento(procesoSancionHecho.ProcesoSancionHechoId, hdnInstrumentoSmaId, hdnCantidadInstrumento[i], posInstrumentoSmaId); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoInstrumento.
                    IngresarProcesoSancionHechoCuerpoReceptor(procesoSancionHecho.ProcesoSancionHechoId, ddlClasificacion[i], hdnNumero[i], formCollection); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar o actualizar un hecho asociada a una pre-instrucción determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="tipoHechoId">Identificador del tipo de hecho.</param>
        /// <param name="infraccionId">Identificador de la infracción.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="detalle">Detalle del hecho.</param>
        private ProcesoSancionHechoDto IngresarProcesoSancionHecho(int procesoSancionId, byte? tipoHechoId, byte infraccionId, byte clasificacionInfraccionId, byte numero, string detalle)
        {
            try
            {
                IProcesoSancionHecho procesoSancionHechoRepository = new RProcesoSancionHecho(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHecho.
                var procesoSancionHecho = new ProcesoSancionHechoDto // Se genera una instancia del objeto ProcesoSancionHechoDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    TipoHechoId = (tipoHechoId != null) ? Convert.ToByte(tipoHechoId) : (byte?)null, // Se asocia el tipo de hecho.
                    InfraccionId = infraccionId, // Se asocia la infracción de competencia de la SMA.
                    OrigenHechoId = (byte)EnumOrigenHecho.FormulaciónDeCargos, // Se asocia el origen del hecho sancionatorio.
                    ClasificacionInfraccionId = clasificacionInfraccionId, // Se asocia la clasificación de la infracción.
                    Numero = numero, // Se asocia el número del hecho.
                    Detalle = detalle.Trim(), // Se asocia el detalle del hecho.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                return procesoSancionHechoRepository.Add(procesoSancionHecho); // Se ingresa un nuevo registro en la tabla ProcesoSancionHecho.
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
        private Int32 IngresarProcesoSancionHechoInstrumento(int procesoSancionHechoId, int[] instrumentoSmaId, int cantidadInstrumento, int posInstrumentoSmaId)
        {
            try
            {
                IProcesoSancionHechoInstrumento procesoSancionHechoInstrumentoRepository = new RProcesoSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoInstrumento.
                for (var j = 0; j < cantidadInstrumento; j++) // Se recorre el listado.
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
                    posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
                }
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
        private void IngresarProcesoSancionHechoCuerpoReceptor(int procesoSancionHechoId, byte clasificacionInfraccionId, int numero, FormCollection formCollection)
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
                        foreach (var item in ddlCuerpoReceptor) // Se recorre el listado.
                        {
                            var procesoSancionHechoMateriaReceptorDto = new ProcesoSancionHechoMateriaReceptorDto // Se crea una instancia del objeto ProcesoSancionHechoMateriaReceptorDto.
                            {
                                ProcesoSancionHechoId = procesoSancionHechoId, // Se asocia el identificador del hecho.
                                MateriaAmbientalReceptorId = item, // Se asocia el indentificador del cuerpo receptor.
                                FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                                EstadoRegistroId = true, // Se asocia el flag de registro activo.
                                UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                            };
                            procesoSancionHechoMateriaReceptorRepository.Add(procesoSancionHechoMateriaReceptorDto); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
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
        private void IngresarInstrumentoSancionatorio(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                IProcesoSancionInstrumento procesoSancionInstrumentoRepository = new RProcesoSancionInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionInstrumento.
                var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[])); // Se genera un arreglo de int del identificador del instrumento.
                for (var i = 0; i < hdnInstrumentoSmaId.Length; i++) // Se recorre el listado.
                    procesoSancionInstrumentoRepository.Save(procesoSancionId, hdnInstrumentoSmaId[i], SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla ProcesoSancionInstrumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa los documentos de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expediente">Expediente del procedimiento sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="hdnDocumento">Objeto que contiene los documentos enviados por el formulario.</param>
        private void IngresarDocumentoSancionatorio(int procesoSancionId, string expediente, FormCollection formCollection, HttpPostedFileBase[] hdnDocumento)
        {
            try
            {
                IProcesoSancionDocumento procesoSancionDocumentoRepository = new RProcesoSancionDocumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersona.
                IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion(); // Se crea una instancia al repositorio de la tabla ProcesoSancionVersion.
                var procesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId).ProcesoSancionVersionId; // Se obtiene la versión actual del proceso sancionatorio.
                var posDocumento = 0; // Se declara la posición del arreglo de documentos.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(expediente); // Se genera el path donde se guardará el documento.
                if (!Directory.Exists(procesoSancionDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(procesoSancionDirectory); // Se crea el directorio.
                var hdnDocumentoId = (int[])formCollection.GetValue("hdnDocumentoId").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador del documento.
                var hdnNumeroDocumento = (byte[])formCollection.GetValue("hdnNumeroDocumento").ConvertTo(typeof(byte[])); // Se genera un arreglo de entero del número del documento.
                var hdnTipoDocumento = (byte[])formCollection.GetValue("hdnTipoDocumento").ConvertTo(typeof(byte[])); // Se genera un arreglo de entero del tipo del documento.
                var hdnFechaDocumento = (DateTime[])formCollection.GetValue("hdnFechaDocumento").ConvertTo(typeof(DateTime[])); // Se genera un arreglo de la fecha del documento.
                var hdnNombreDocumento = (string[])formCollection.GetValue("hdnNombreDocumento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del nombre del documento.
                for (var i = 0; i < hdnNumeroDocumento.Length; i++) // Se recorren los documentos.
                {
                    var procesoSancionDocumentoDto = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del procedimiento sancionatorio.
                        ProcesoSancionTipoDocumentoId = hdnTipoDocumento[i], // Se asocia el identificador del tipo de documento.
                        ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                        Orden = hdnNumeroDocumento[i], // Se asocia el orden del documento.
                        FechaDocumento = hdnFechaDocumento[i], // Se asocia la fecha del documento.
                        Nombre = hdnNombreDocumento[i].Trim(), // Se asocia el nombre del documento.
                        InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                        ProgramaCumplimiento = false, // Se asocia el flag de si el documento aplica a programa de cumplimiento.
                        UsuarioIdEdicion = SmaSeguridad.UserId, // Se asocia el identificador del usuario que realizó la acción.
                        FechaRegistroEdicion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        Comprimido = true, // Se asocia el flag de archivo comprimido.
                        Reservado = false, // Se asocia el flag de documento reservado.
                        ProcesoPublico = false, // Se asocia el flag de documento público.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    if (hdnTipoDocumento[i] == (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos) // Documento de Formulación de Cargos.
                    {
                        procesoSancionDocumentoDto.Numero = 1; // Se asocia el número del documento.
                        procesoSancionDocumentoDto.Año = Convert.ToInt16(procesoSancionDocumentoDto.FechaDocumento.Year); // Se asocia el año del documento.
                    }
                    if (hdnDocumentoId[i] > 0) // Documento existente de pre-instrucción.
                    {
                        var preInstruccionDocumento = preInstruccionDocumentoRepository.GetById(hdnDocumentoId[i]); // Se obtiene un registro de la tabla PreInstruccionDocumento.
                        procesoSancionDocumentoDto.ContentType = preInstruccionDocumento.ContentType; // Se asocia el tipo de archivo del documento.
                        procesoSancionDocumentoDto.ContentLength = preInstruccionDocumento.ContentLength; // Se asocia el tamaño del documento.
                        procesoSancionDocumentoDto.ExtensionName = preInstruccionDocumento.ExtensionName; // Se obtiene la extensión del documento.
                        var documentoFilePath = Path.Combine(SmaHelper.ObtenerDirectorioDocumentoPreInstruccion(preInstruccionDocumento.PreInstruccionId), preInstruccionDocumento.InternalFileName); // Se genera la ruta actual del archivo.
                        var pathNewFileName = Path.Combine(pathDocumentoTemp, Functions.GetTimestamp()); // Se genera el path del nombre que tendrá el archivo.
                        if (preInstruccionDocumento.Comprimido)
                        {
                            if (!IonicZip.DescomprimirArchivo(documentoFilePath + ".zip", pathDocumentoTemp)) // Se descomprime el archivo.
                            {
                                TempData["Error"] = "Ha ocurrido un error al subir un documento al sistema."; // Se asigna un mensaje de error personalizado.
                                throw new Exception(String.Format("Ha ocurrido un error al descomprimir el archivo {0}.", preInstruccionDocumento.Nombre)); // Se genera una excepción con un mensaje personalizado del error.
                            }
                            var pathOriginal = Path.Combine(pathDocumentoTemp, preInstruccionDocumento.InternalFileName); // Se genera el path del archivo comprimido.
                            System.IO.File.Move(pathOriginal, pathNewFileName); // Se cambia de nombre el archivo.
                        }
                        else
                        {
                            System.IO.File.Copy(documentoFilePath, pathNewFileName, true);
                        }
                        var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumentoDto.InternalFileName); // Se genera el path temporal del archivo.
                        System.IO.File.Copy(pathNewFileName, pathZip); // Se copia el archivo.
                        if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumentoDto.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                        {
                            TempData["Error"] = "Ha ocurrido un error al subir un documento al sistema."; // Se asigna un mensaje de error personalizado.
                            throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", procesoSancionDocumentoDto.Nombre)); // Se genera una excepción con un mensaje personalizado del error.
                        }
                    }
                    else // Caso contrario
                    {
                        procesoSancionDocumentoDto.ContentType = hdnDocumento[posDocumento].ContentType; // Se asocia el tipo de archivo del documento.
                        procesoSancionDocumentoDto.ContentLength = hdnDocumento[posDocumento].ContentLength; // Se asocia el tamaño del documento.
                        procesoSancionDocumentoDto.ExtensionName = Path.GetExtension(hdnDocumento[posDocumento].FileName).ToLower(); // Se obtiene la extensión del documento.
                        var pathZip = Path.Combine(pathDocumentoTemp, procesoSancionDocumentoDto.InternalFileName); // Se genera el path temporal del archivo.
                        hdnDocumento[posDocumento].SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                        if (!IonicZip.ComprimirArchivo(pathZip, procesoSancionDocumentoDto.InternalFileName, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                        {
                            TempData["Error"] = "Ha ocurrido un error al subir un documento al sistema."; // Se asigna un mensaje de error personalizado.
                            throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", hdnDocumento[posDocumento].FileName)); // Se genera una excepción con un mensaje personalizado del error.
                        }
                        posDocumento++;
                    }
                    procesoSancionDocumentoRepository.Add(procesoSancionDocumentoDto); // Se ingresa un registro en la tabla ProcesoSancionDocumentoDto.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa la fecha de formulación de cargos de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="fechaFormulacionCargo">Fecha de la formulación de cargos.</param>
        private void IngresarFechaSancionatorio(int procesoSancionId, DateTime fechaFormulacionCargo)
        {
            try
            {
                IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion(); // Se crea una instancia al repositorio de la tabla ProcesoSancionVersion.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                IngresarProcesoSancionFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, fechaFormulacionCargo); // Se ingresa la fecha de la formulación de cargos.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador del tipo de fecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del sancionatorio.</param>
        /// <param name="fechaRegistro">Fecha a registrar.</param>
        private void IngresarProcesoSancionFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, DateTime fechaRegistro)
        {
            try
            {
                IProcesoSancionFecha procesoSancionFechaRepository = new RProcesoSancionFecha(); // Se crea una instancia al repositorio de la tabla ProcesoSancionFecha.
                var procesoSancionFecha = new ProcesoSancionFechaDto // Se crea una instancia del objeto ProcesoSancionFechaDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoFechaId = procesoSancionTipoFechaId, // Se asocia el identificador del tipo de fecha.
                    ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del sancionatorio.
                    Fecha = fechaRegistro, // Se asocia la fecha a registrar.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionFechaRepository.Add(procesoSancionFecha); // Se ingresa un registro en la tabla ProcesoSancionFecha.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una bitácora en la pre-instrucción y proceso sancionatorio generado al momento de formular cargos.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="fechaFormulacionCargo">Fecha de la formulación de cargos.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void IngresarBitacoraFormulacionCargos(int preInstruccionId, int procesoSancionId, DateTime fechaFormulacionCargo, string expedienteSancionatorio)
        {
            try
            {
                IngresarBitacoraFormulacionCargosPreInstruccion(preInstruccionId, expedienteSancionatorio); // Se registra bitácora en la pre-instrucción.
                IngresarBitacoraFormulacionCargosProcesoSancion(procesoSancionId, fechaFormulacionCargo, expedienteSancionatorio); // Se registra bitácora en el procedimiento sancionatorio.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una bitácora al momento de formular cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void IngresarBitacoraFormulacionCargosPreInstruccion(int preInstruccionId, string expedienteSancionatorio)
        {
            try
            {
                var mensajeBitacora = String.Format("Se realiza una formulación de cargos, generando el proceso sancionatorio {0}.", expedienteSancionatorio);
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        _preInstruccionService.RegistrarPreInstruccionBitacora(item.PreInstruccionId, mensajeBitacora, SmaSeguridad.UserId); // Se ingresa una bitácora automática en la pre-instrucción.
                }
                else // Caso contrario.
                    _preInstruccionService.RegistrarPreInstruccionBitacora(preInstruccionId, mensajeBitacora, SmaSeguridad.UserId); // Se ingresa una bitácora automática en la pre-instrucción.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una bitácora al momento de formular cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="fechaFormulacionCargo">Fecha de la formulación de cargos.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void IngresarBitacoraFormulacionCargosProcesoSancion(int procesoSancionId, DateTime fechaFormulacionCargo, string expedienteSancionatorio)
        {
            try
            {
                IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora(); // Se crea una instancia al repositorio de la tabla ProcesoSancionBitacora.
                var mensajeBitacora = String.Format("Se realiza una formulación de cargos, generando el proceso sancionatorio {0}.", expedienteSancionatorio);
                var procesoSancionBitacora = new ProcesoSancionBitacoraDto // Se crea una instancia del objeto ProcesoSancionBitacoraDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    FechaRegistro = fechaFormulacionCargo, // Se asocia la fecha y hora actual del sistema.
                    Titulo = "Formulación de Cargos", // Se asocia el título de la bitácora.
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
        /// Función que se encarga de generar una notificación de la formulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionFormulacionCargos(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                try
                {
                    var descripcion = String.Format("Se realiza una formulación de cargos, generando el proceso sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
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
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar una bitácora al momento de formular cargos a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="fechaFormulacionCargos">Fecha de la formulación de cargos.</param>
        private void ActualizarEstadoPreInstruccionEnSancionatorio(int preInstruccionId, DateTime fechaFormulacionCargos)
        {
            try
            {
                if (preInstruccionAgrupacionRepository.ExistsByPreInstruccionId(preInstruccionId)) // La pre-Instrucción se encuentra agrupada.
                {
                    var preInstruccionAgrupacion = preInstruccionAgrupacionRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionAgrupacion.
                    var listadoPreInstruccion = preInstruccionAgrupacionRepository.FetchAllById(preInstruccionAgrupacion.PreInstruccionAgrupacionId); // Se obtiene un listado de pre-instrucciones agrupadas.
                    foreach (var item in listadoPreInstruccion) // Se recorre el listado.
                        ActualizarPreInstruccion(item, (byte)EnumPreInstruccionEstado.PerteneceSancionatorio, fechaFormulacionCargos); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
                }
                else // Caso contrario.
                    ActualizarPreInstruccion(preInstruccionId, (byte)EnumPreInstruccionEstado.PerteneceSancionatorio, fechaFormulacionCargos); // Se actualiza el estado y la fecha de último estado de la pre-instrucción.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de actualizar el estado de las denuncias asociadas a una formulación de cargos. Además, se añade una copia del documento de formulación de cargos en cada uno de los expedientes de las denuncias.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto procesoSancionDto.</param>
        /// <param name="listadoAntecedente">Listado de antecedentes asociadas al sancionatorio.</param>
        private void ActualizarDenunciaAsociadaSancionatorio(ProcesoSancionDto procesoSancionDto, List<DataTransferObject.Model.Antecedente> listadoAntecedente)
        {
            try
            {
                if (listadoAntecedente.Any(a => a.Tipo.Equals("DEN"))) // Existen denuncias asociadas al sancionatorio.
                {
                    var listadoDenuncia = listadoAntecedente.Where(p => p.Tipo.Equals("DEN")).ToList(); // Se obtienen las denuncias que son antecedentes de la formulación de cargos.
                    AsociarDenunciadoPorFormulacionCargos(procesoSancionDto.ProcesoSancionId, listadoDenuncia.Select(a => a.AntecedenteId).ToList()); // Se asocian los titulares al listado de denuncias.
                    SmaHelper.FinalizarDenunciaPorFormulacionCargos(procesoSancionDto, listadoDenuncia.Select(a => a.AntecedenteId).ToList()); // Se cambia el estado de la denuncia a terminado y se guarda el documento de formulación de cargos como respuesta de las denuncias asociadas.
                    EnviarCorreoDenunciasFormulacionCargos(procesoSancionDto.Expediente, listadoDenuncia); // Se envía un correo al equipo de denuncias, informando de las denuncias que se han terminado al formular cargos.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de dar termino a las denuncias asociadas a una formulación de cargos determinada.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="denunciaId">Arreglo que contiene las denuncias asociadas a la formulación de cargos.</param>
        private void AsociarDenunciadoPorFormulacionCargos(int procesoSancionId, List<int> denunciaId)
        {
            try
            {
                ISiden sidenRepository = new RSiden(); // Se crea una instancia al repositorio al webservice de SIDEN.
                IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersona.
                var personaId = procesoSancionPersonaRepository.FetchAll(procesoSancionId).Select(p => p.PersonaId).ToList(); // Se obtienen los titulares asociados al proceso sancionatorio.
                sidenRepository.AsociarDenunciadoPorFormulacionCargos(denunciaId, personaId, SmaSeguridad.UserId); // Se asocian los titulares al listado de denuncias.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico al realizar una formulación de cargos de una pre-instrucción que contenga denuncias.
        /// </summary>
        /// <param name="expediente">Expediente del procedimiento sancionatorio.</param>
        /// <param name="listadoAntecedente">Listado de denuncias asociadas al sancionatorio.</param>
        public void EnviarCorreoDenunciasFormulacionCargos(string expediente, List<DataTransferObject.Model.Antecedente> listadoAntecedente)
        {
            const string subject = "Cambio de Estado de Denuncias Derivadas a Pre-Instrucción al Formular Cargos - SIPROS";
            var sb = new StringBuilder();
            try
            {
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS se ha realizado una formulación de cargos generando el procedimiento sancionatorio <b>" + expediente + "</b>, por lo que las denuncias derivadas a Pre-Instrucción ");
                sb.Append("asociadas al procedimiento sancionatorio han cambiado su estado a 'Terminado'. El listado de denuncias afectadas es el siguiente:</p>");
                foreach (var denuncia in listadoAntecedente) // Se recorre el listado.
                    sb.Append("<b>" + denuncia.Expediente + "</b> - " + denuncia.Nombre + ".<br />");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = SmaHelper.GetCorreoEncargadoDenuncia(); // Se declaran los destinatarios.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to); // Se envía el correo electrónico.
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Método que se encarga de poblar el catastro de unidades fiscalizables con la información ingresada en la formulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarReferenciaCatastroUnidadFiscalizable(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                var hdnPersona = (int[])formCollection.GetValue("hdnPersona").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona.
                // TODO: Asociar unidad fiscalizable con el instrumento seleccionado.
                ActualizarUnidadFiscalizablePersona(hdnPersona, formCollection); // Se actualiza la relación entre un listado de persona y unidades fiscalizables.
                ActualizarPersonaInstrumentoSma(procesoSancionId, hdnPersona); // Se actualiza la relación entre un listado de personas y los instrumentos infringidos de la formulación de cargos.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar la relación de un listado de personas y unidades fiscalizables determinadas.
        /// </summary>
        /// <param name="personaId">Arreglo de enteros que contiene los identificadores de persona.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarUnidadFiscalizablePersona(int[] personaId, FormCollection formCollection)
        {
            try
            {
                var ddlUnidadFiscalizable = (int[])formCollection.GetValue("ddlUnidadFiscalizable").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la unidad fiscalizable.
                var hdnCantidadUnidadFiscalizable = (int[])formCollection.GetValue("hdnCantidadUnidadFiscalizable").ConvertTo(typeof(int[])); // Se genera un arreglo de entero de la cantidad de unidades fiscalizables asociadas a la persona.
                var posUnidadFiscalizable = 0; // Se define una variable que marcará la posición de la unidad fiscalizable.
                for (var i = 0; i < personaId.Length; i++) // Se recorren los titulares.
                {
                    if (hdnCantidadUnidadFiscalizable[i] > 1) // Existe más de una unidad fiscalizable asociada al titular.
                    {
                        for (var j = 0; j < hdnCantidadUnidadFiscalizable[i]; j++) // Se recorren las unidades fiscalizables asociadas al titular.
                        {
                            if (!UnidadFiscalizable.ValidarRelacionUnidadFiscalizablePersona(ddlUnidadFiscalizable[posUnidadFiscalizable], personaId[i])) // No existe relación entre el titular y la unidad fiscalizable.
                                UnidadFiscalizable.AsignarUnidadFiscalizablePersona(ddlUnidadFiscalizable[posUnidadFiscalizable], personaId[i], SmaSeguridad.UserId); // Se vincula la unidad fiscalizable al titular.
                            posUnidadFiscalizable++;
                        }
                    }
                    else // Caso contrario.
                    {
                        if (!UnidadFiscalizable.ValidarRelacionUnidadFiscalizablePersona(ddlUnidadFiscalizable[posUnidadFiscalizable], personaId[i])) // No existe relación entre el titular y la unidad fiscalizable.
                            UnidadFiscalizable.AsignarUnidadFiscalizablePersona(ddlUnidadFiscalizable[posUnidadFiscalizable], personaId[i], SmaSeguridad.UserId); // Se vincula la unidad fiscalizable al titular.
                        posUnidadFiscalizable++;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar la relación de un listado de personas con los instrumentos infringidos en la formulación de cargos.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="personaId">Arreglo de enteros que contiene los identificadores de persona.</param>
        private void ActualizarPersonaInstrumentoSma(int procesoSancionId, int[] personaId)
        {
            try
            {
                IProcesoSancionHechoInstrumento procesoSancionHechoInstrumentoRepository = new RProcesoSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoInstrumento.
                var listadoProcesoSancionHechoInstrumento = procesoSancionHechoInstrumentoRepository.FetchAll(procesoSancionId); // Se obtiene un listado de instrumentos asociados a los hechos del procedimiento sancionatorio.
                foreach (var instrumento in listadoProcesoSancionHechoInstrumento) // Se recorre el listado.
                {
                    var instrumentoSma = Instrumento.GetInstrumentoByInstrumentoSmaId(instrumento.InstrumentoSmaId); // Se obtiene el instrumentoSma.
                    if (instrumentoSma.TipoInstrumentoId != (int) EnumTipoInstrumento.ResoluciónCalificaciónAmbiental && instrumentoSma.TipoInstrumentoId != (int) EnumTipoInstrumento.ProgramaCumplimiento)
                        foreach (var item in personaId) // Se recorre el listado.
                            UnidadFiscalizable.AsignarInstrumentoSma(item, instrumentoSma.InstrumentoSmaId, SmaSeguridad.UserId); // Se asocia la relación entre la persona y el instrumento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla RelPreInstruccionPersona.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="listadoPersona">Identificadores de personas.</param>
        private void IngresarPreInstruccionPersona(int preInstruccionId, IEnumerable<int> listadoPersona)
        {
            try
            {
                IRelPreInstruccionPersona relPreInstruccionPersonaRepository = new RRelPreInstruccionPersona(); // Se crea una instancia al repositorio de la tabla RelPreInstruccionPersona.
                foreach (var personaId in listadoPersona) // Se recorre el listado.
                {
                    if (!relPreInstruccionPersonaRepository.Exists(preInstruccionId, personaId)) // No existe la relación entre pre-instrucción y persona.
                    {
                        var relPreInstruccionPersona = new RelPreInstruccionPersonaDto // Se crea una instancia del objeto RelPreInstruccionPersonaDto.
                        {
                            PreInstruccionId = preInstruccionId, // Se asocia el identificador de la pre-instrucción.
                            PersonaId = personaId, // Se asocia el identificador de la persona.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        relPreInstruccionPersonaRepository.Add(relPreInstruccionPersona); // Se ingresa un registro en la tabla RelPreInstruccionPersona.
                    }
                }
                relPreInstruccionPersonaRepository.Delete(preInstruccionId, listadoPersona, SmaSeguridad.UserId); // Se eliminan los titulares asociados no enviados en el formularios.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar subir un requerimiento de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioRequerimientoInformacion(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.RequerimientoInformación) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Requerimiento de Información aprobada asociada a la Pre-Instrucción.";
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
        /// Función que válida las condiciones mínimos para realizar subir un requerimiento de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioRequerimientoInformacion(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.RequerimientoInformación) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Requerimiento de Información aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                if (formCollection["rdoTipo"] == null) // Se valida el tipo de requerimiento de información.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe indicar si es Solicitud o Respuesta de requerimiento de información.";
                    return proceso;
                }
                if (formCollection["rdoTipo"].Trim() == "1" && string.IsNullOrEmpty(formCollection["ddlDestinatario"])) // Se valida el destinatario del requerimiento de información.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe indicar si es Solicitud o Respuesta de requerimiento de información.";
                    return proceso;
                }
                int validNumbers;
                if ((!int.TryParse(formCollection["txtNumero"], out validNumbers) || !int.TryParse(formCollection["txtAño"], out validNumbers)) && formCollection["rdoTipo"].Trim() == "1") // Se valida el número y año del requerimiento de información.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Tanto el año como el número deben ser números enteros positivos.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento del requerimiento de Información.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida el documento adjunto.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el archivo del requerimiento de información.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle del requerimiento de información.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle del requerimiento de información.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion, PreInstruccionRequerimientoInformacion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarRequerimientoInformacion(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionAccion = _preInstruccionService.RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.RequerimientoInformación, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection["txtDetalle"].Trim(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionAccion.
                var preInstruccionRequerimientoInformacion = new PreInstruccionRequerimientoInformacionDto // Se crea un nuevo objeto PreInstruccionRequerimientoInformacionDto.
                {
                    RequerimientoInformacionTipoId = Convert.ToByte(formCollection["rdoTipo"].Trim()), // Se asocia el tipo de requerimiento de información.
                    RequerimientoInformacionDestinatarioId = formCollection["rdoTipo"].Trim().Equals("1") ? !string.IsNullOrEmpty(formCollection["ddlDestinatario"]) ? Convert.ToByte(formCollection["ddlDestinatario"].Trim()) : (byte?)null : preInstruccionRequerimientoInformacionRepository.ObtenerUltimoRequerimientoDestinatarioId(preInstruccionId), // Se asocia el destinatario del requerimiento de información.
                    PreInstruccionAccionId = preInstruccionAccion.PreInstruccionAccionId, // Se asocia el identificador de la acción de la pre-instrucción.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario.
                };
                preInstruccionRequerimientoInformacionRepository.Add(preInstruccionRequerimientoInformacion); // Se ingresa un registro en la tabla PreInstruccionRequerimientoInformacion.
                _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.RequerimientoInformación, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), SmaSeguridad.UserId); // Se ingresa la fecha del registro del requerimiento de información.
                _preInstruccionService.RegistrarPreInstruccionAccionDocumento(preInstruccionId, ObtenerRequerimientoInformacionTipoDocumentoId(preInstruccionId, preInstruccionRequerimientoInformacion.RequerimientoInformacionTipoId, preInstruccionRequerimientoInformacion.RequerimientoInformacionDestinatarioId), preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el tipo de documento del requerimiento de información a través del tipo y destinatario que éste contenga.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de una pre-instrucción.</param>
        /// <param name="requerimientoInformacionTipoId">Identificador del tipo de requerimiento de información.</param>
        /// <param name="requerimientoInformacionDestinatarioId">Identificador del destinatario del requerimiento de información.</param>
        /// <returns></returns>
        private Byte ObtenerRequerimientoInformacionTipoDocumentoId(int preInstruccionId, byte requerimientoInformacionTipoId, byte? requerimientoInformacionDestinatarioId)
        {
            try
            {
                switch (requerimientoInformacionTipoId)
                {
                    case (byte)EnumRequerimientoInformacionTipo.Solicitud:
                        switch (requerimientoInformacionDestinatarioId)
                        {
                            case (byte)EnumRequerimientoInformacionDestinatario.Regulado:
                                return (byte) EnumPreInstruccionTipoDocumento.RequerimientoInformaciónSujetosRegulados;
                            case (byte)EnumRequerimientoInformacionDestinatario.Servicios:
                                return (byte)EnumPreInstruccionTipoDocumento.RequerimientoInformaciónOrganismosPúblicos;
                            case (byte)EnumRequerimientoInformacionDestinatario.Denunciante:
                                return (byte)EnumPreInstruccionTipoDocumento.RequerimientoInformaciónDenunciante;
                            default:
                                return byte.MinValue;
                        }
                    case (byte)EnumRequerimientoInformacionTipo.Respuesta:
                        switch (preInstruccionRequerimientoInformacionRepository.ObtenerUltimoRequerimientoDestinatarioId(preInstruccionId))
                        {
                            case (byte)EnumRequerimientoInformacionDestinatario.Regulado:
                                return (byte)EnumPreInstruccionTipoDocumento.RespuestaRequerimientoInformaciónSujetosRegulados;
                            case (byte)EnumRequerimientoInformacionDestinatario.Servicios:
                                return (byte)EnumPreInstruccionTipoDocumento.RespuestaRequerimientoInformaciónOrganismosPúblicos;
                            case (byte)EnumRequerimientoInformacionDestinatario.Denunciante:
                                return (byte)EnumPreInstruccionTipoDocumento.RespuestaRequerimientoInformaciónDenunciante;
                            default:
                                return byte.MinValue;
                        }
                    default:
                        return byte.MinValue;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado y fecha de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción.</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado.</param>
        private void ActualizarPreInstruccion(int preInstruccionId, byte preInstruccionEstadoId, DateTime fechaUltimoEstado)
        {
            var preInstruccion = preInstruccionRepository.GetById(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccion.
            if (preInstruccion != null) // Existe el registro
            {
                preInstruccion.PreInstruccionEstadoId = preInstruccionEstadoId; // Se asocia el nuevo estado de la pre-instrucción.
                preInstruccion.FechaRegistro = fechaUltimoEstado; // Se asocia la fecha del último estado de la pre-instrucción.
                preInstruccion.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario.
                preInstruccionRepository.Update(preInstruccion); // Se actualiza un registro de la tabla PreInstruccion.
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado y fecha de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <param name="preInstruccionEstadoId">Identificador del estado de la pre-instrucción.</param>
        /// <param name="fechaUltimoEstado">Fecha del último estado.</param>
        private void ActualizarPreInstruccion(PreInstruccionDto preInstruccionDto, byte preInstruccionEstadoId, DateTime fechaUltimoEstado)
        {
            preInstruccionDto.PreInstruccionEstadoId = preInstruccionEstadoId; // Se asocia el nuevo estado de la pre-instrucción.
            preInstruccionDto.FechaRegistro = fechaUltimoEstado; // Se asocia la fecha del último estado de la pre-instrucción.
            preInstruccionRepository.Update(preInstruccionDto); // Se actualiza un registro de la tabla PreInstruccion.
        }

        /// <summary>
        /// Función que se encarga de generar una notificación del requerimiento de información de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoRequerimientoInformacion">Flag que indica si es solicitud o respuesta.</param>
        private void GenerarNotificacionRequerimientoInformacion(int preInstruccionId, bool tipoRequerimientoInformacion)
        {
            const string titulo = "Requerimiento de Información"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append(String.Format("Se ha ingresado un nuevo requerimiento de información de tipo {0} ", tipoRequerimientoInformacion ? "solicitud" : "respuesta"));
                descripcion.Append("asociada a la pre-instrucción " + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href = '" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "' > clic aquí </ a >.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.RequerimientoInformación, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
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
        /// Función que válida las condiciones mínimos para subir un archivo provisional a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioArchivoProvisional(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.ArchivoProvisional) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Archivo provisional aprobada asociada a la Pre-Instrucción.";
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
        /// Función que válida las condiciones mínimos para realizar subir un archivo provisional de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioArchivoProvisional(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.ArchivoProvisional) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Archivo provisional aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                if (formCollection["rdoDocumento"] == null) // Se valida si se adjunta un documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe indicar si si se adjunta un documento de archivo provisional.";
                    return proceso;
                }
                int validNumbers;
                if ((!int.TryParse(formCollection["txtNumero"], out validNumbers) || !int.TryParse(formCollection["txtAño"], out validNumbers)) && formCollection["rdoDocumento"].Trim() == "1") // Se valida el número y año del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Tanto el año como el número deben ser números enteros positivos.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento del requerimiento de Información.";
                    return proceso;
                }
                if (formCollection["rdoDocumento"].Trim() == "1" && flDocumento == null) // Se valida el documento adjunto.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el documento del archivo provisional.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle del archivo provisional.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle del archivo provisional.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="documentoAdjunto">Bool que indica si se ha adjuntado un documento.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarArchivoProvisional(int preInstruccionId, bool documentoAdjunto, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionAccion = _preInstruccionService.RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.ArchivoProvisional, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, documentoAdjunto ? Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) : DateTime.Now, formCollection["txtDetalle"].Trim(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionAccion.
                _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.ArchivoProvisional, documentoAdjunto ? Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) : DateTime.Now, SmaSeguridad.UserId); // Se ingresa la fecha del registro del archivo provisional.
                if (documentoAdjunto) // Se adjuntó documento.
                    _preInstruccionService.RegistrarPreInstruccionAccionDocumento(preInstruccionId, (byte)EnumPreInstruccionTipoDocumento.ArchivoProvisional, preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir un archivo provisional en una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void GenerarNotificacionArchivoProvisional(int preInstruccionId)
        {
            const string titulo = "Archivo Provisional"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            try
            {
                var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
                var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
                listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
                descripcion.Append("Se ha ingresado un nuevo archivo provisional asociada a la pre-instrucción " + preInstruccionId + ". Para ver el detalle, ");
                descripcion.Append("<a href = '" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "' > clic aquí </ a >.");
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ArchivoProvisional, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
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
        /// Función que válida las condiciones mínimos para subir una solicitud de revisión a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioSolicitudRevision(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.SolicitudRevisión
                    && SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.Derivacion) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Solicitud Revisión de Informe a DFZ aprobada asociada a la Pre-Instrucción.";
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
        /// Función que válida las condiciones mínimos para realizar subir una solicitud de revisión de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioSolicitudRevision(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.SolicitudRevisión
                    && SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.Derivacion) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Solicitud Revisión de Informe a DFZ aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                int validNumbers;
                if (!int.TryParse(formCollection["txtNumero"], out validNumbers) || !int.TryParse(formCollection["txtAño"], out validNumbers)) // Se valida el número y año del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Tanto el año como el número deben ser números enteros positivos.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento del requerimiento de Información.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida el documento adjunto.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el documento obligatoriamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle de la solcitud de revisión de informe.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la solicitud de revisión de informe.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarSolicitudRevision(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionAccion = _preInstruccionService.RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.SolicitudRevisiónInforme, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection["txtDetalle"].Trim(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionAccion.
                _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.SolicitudRevisiónInforme, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), SmaSeguridad.UserId); // Se ingresa la fecha del registro del requerimiento de información.
                _preInstruccionService.RegistrarPreInstruccionAccionDocumento(preInstruccionId, (byte)EnumPreInstruccionTipoDocumento.SolicitudRevisiónInforme, preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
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
        /// <param name="preInstruccionSubTipoPropuestaId">Identificador de la tabla PreInstruccionSubTipoPropuesta.</param>
        /// <param name="descripcion">Motivo de la devolución.</param>
        /// <param name="tipoDevolucionMotivo">Listado que contiene los motivos de la publicación.</param>
        private void PreInstruccionDerivacionParcial(int preInstruccionId, byte? preInstruccionSubTipoPropuestaId, string descripcion, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo)
        {
            try
            {
                var preInstruccionAccion = preInstruccionAccionRepository.Get(preInstruccionId, (byte)EnumPreInstruccionTipoAccion.SolicitudRevisiónInforme); // Se obtiene un registro de la tabla PreInstruccionAccion.
                var preInstruccionDevolucionId = _preInstruccionService.RegistrarPreInstruccionDevolucion(preInstruccionAccion, tipoDevolucionMotivo, SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionDevolucion.
                var listadoProcesoFiscalizacionId = ObtenerProcesoFiscalizacionDisponibleDevolucion(preInstruccionId); // Se obtienen los proceso de fiscalización asociados a una pre-instrucción que no esten devueltos ni publicados en SNIFA.
                var preInstruccionDocumento = preInstruccionDocumentoRepository.ObtenerUltimoDocumento(preInstruccionId);
                IngresarPreInstruccionDevolucionProcesoFiscalizacion(preInstruccionDevolucionId, preInstruccionDocumento.PreInstruccionDocumentoId, listadoProcesoFiscalizacionId, (int)LibreriaBaseSma.Enum.EnumSistemaSma.Sisfa); // Se ingresa un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                SmaHelper.DerivacionProcesoFiscalizacion(preInstruccionDevolucionId, listadoProcesoFiscalizacionId, descripcion, tipoDevolucionMotivo); // Se derivan los procesos de fiscalización.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.
        /// </summary>
        /// <param name="preInstruccionDevolucionId">Identificador de la devolución.</param>
        /// <param name="preInstruccionDocumentoId">Identificador del documento asociado a la devolución.</param>
        /// <param name="listadoProcesoFiscalizacionId">Listado de identificadores de procesos de fiscalización.</param>
        /// <param name="sistemaId">Identificador del sistema de destino.</param>
        private void IngresarPreInstruccionDevolucionProcesoFiscalizacion(int preInstruccionDevolucionId, int preInstruccionDocumentoId, IEnumerable<int> listadoProcesoFiscalizacionId, int sistemaId)
        {
            try
            {
                IPreInstruccionDevolucionProcesoFiscalizacion preInstruccionDevolucionProcesoFiscalizacionRepository = new RPreInstruccionDevolucionProcesoFiscalizacion(); // Se crea una instancia al repositorio de la tabla PreInstruccionDevolucionProcesoFiscalizacion.
                foreach (var procesoFiscalizacionId in listadoProcesoFiscalizacionId) // Se recorre el listado.
                {
                    var preInstruccionDevolucionProcesoFiscalizacion = new PreInstruccionDevolucionProcesoFiscalizacionDto // Se crea una instancia del objeto PreInstruccionDevolucionProcesoFiscalizacionDto.
                    {
                        PreInstruccionDevolucionId = preInstruccionDevolucionId, // Se asocia el identificador de la devolución de la pre-instrucción.
                        PreInstruccionDocumentoId = preInstruccionDocumentoId,
                        ProcesoFiscalizacionId = procesoFiscalizacionId, // Se asocia el identificador del proceso de fiscalización.
                        SistemaId = sistemaId,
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
        /// Función que se encarga de generar una notificación al subir una solicitud de revisión de informe a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void GenerarNotificacionSolicitudRevision(int preInstruccionId)
        {
            const string titulo = "Solicitud de Revisión de Informe"; // Se define el título de la notificación.
            var descripcion = new StringBuilder();
            var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
            var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
            listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
            descripcion.Append("Se ha ingresado una nueva solicitud de revisión de informe a DFZ asociada a la pre-instrucción " + preInstruccionId + ". Para ver el detalle, ");
            descripcion.Append("<a href = '" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "' > clic aquí </ a >.");
            var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.SolicitudRevisiónInforme, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
            notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
            foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una publicación en SNIFA de los procesos de fiscalización asociados a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioPublicacionSnifa(int preInstruccionId)
        {
            var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
            if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                return proceso;
            }
            if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                return proceso;
            }
            var tipoPropuestaPreInstruccionId = SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId);
            if (tipoPropuestaPreInstruccionId != (byte)EnumPreInstruccionTipoPropuesta.DevoluciónDefinitiva && tipoPropuestaPreInstruccionId != (byte)EnumPreInstruccionTipoPropuesta.Publicacion) // Se valida la última propuesta.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "No existen registros de una propuesta de publicación en SNIFA aprobada asociada a la pre-instrucción.";
                return proceso;
            }
            return proceso;
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar subir una devolución definitiva de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado en el formulario.</param>
        /// <param name="flMemoPublicacion">Objeto que contiene el memorándum de publicación enviado en el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioPublicacionSnifa(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento, HttpPostedFileBase flMemoPublicacion)
        {
            var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
            if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                return proceso;
            }
            if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                return proceso;
            }
            if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.Publicacion) // Se valida la última propuesta.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "No existen registros de una propuesta de publicación en SNIFA aprobada asociada a la pre-instrucción.";
                return proceso;
            }
            int validNumbers;
            if (!int.TryParse(formCollection["txtNumero"], out validNumbers) || !int.TryParse(formCollection["txtAño"], out validNumbers)) // Se valida el número y año del documento.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Tanto el año como el número deben ser números enteros positivos.";
                return proceso;
            }
            if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe incorporar la fecha del documento.";
                return proceso;
            }
            if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle de la devolución definitiva.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe incorporar el detalle de la publicación.";
                return proceso;
            }
            if (flDocumento == null) // Se valida el documento adjunto.
            {
                proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                proceso.Mensaje = "Se debe incorporar el documento obligatoriamente.";
                return proceso;
            }

            var denunciasId = formCollection["hdnDenunciaId"].Trim();
            if (!string.IsNullOrEmpty(denunciasId))
            {
                if (string.IsNullOrEmpty(formCollection["ddlTipoArchivo"])) // Se valida el tipo de archivo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar el tipo de archivo de la denuncia.";
                    return proceso;
                }
                if (Convert.ToByte(formCollection["hdnPublicaPF"]) == 1)
                {
                    if (!int.TryParse(formCollection["txtNumero2"], out validNumbers) || !int.TryParse(formCollection["txtAño2"], out validNumbers))
                    {
                        proceso.Respuesta = false;
                        proceso.Mensaje = "Tanto el año como el número del memorándum de publicación deben ser números enteros positivos.";
                        return proceso;
                    }
                    if (string.IsNullOrEmpty(formCollection["txtFechaDocumento2"]))
                    {
                        proceso.Respuesta = false;
                        proceso.Mensaje = "Se debe incorporar la fecha del memorándum de publicación.";
                        return proceso;
                    }
                    if (flMemoPublicacion == null)
                    {
                        proceso.Respuesta = false;
                        proceso.Mensaje = "Se debe incorporar el memorándum de publicación obligatoriamente.";
                        return proceso;
                    }
                }
            }
            return proceso;
        }

        /// <summary>
        /// Función que se encarga de obtener el tipo de devolución motivo de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la pre-instrucción.</param>
        private List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> ObtenerTipoDevolucionMotivoByPreInstruccionId(int id)
        {
            var tipoDevolucionMotivoList = new List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo>();
            var relPropuestaPreInstruccionTipo = relPropuestaPreInstruccionTipoRepository.GetByPropuestaId(preInstruccionPropuestaRepository.ObtenerUltimaPropuestaAprobada(id).PreInstruccionPropuestaId);
            foreach(var item in relPropuestaPreInstruccionTipo)
            {
                var tipoDevolucionId = SmaHelper.GetTipoDevolucionByPreInstruccionTipoPropuestaId(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionTipoPropuestaId).FirstOrDefault());
                var devolucionMotivoId = SmaHelper.GetDevolucionMotivoByPreInstruccionTipoPropuestaId(Convert.ToByte(relPropuestaPreInstruccionTipo.Select(r => r.PreInstruccionSubTipoPropuestaId).FirstOrDefault()));
                var tipoDevolucionMotivo = Diccionario.GetTipoDevolucionMotivo(tipoDevolucionId, devolucionMotivoId);
                if (tipoDevolucionMotivo != null)
                    tipoDevolucionMotivoList.Add(tipoDevolucionMotivo);
            }
            return tipoDevolucionMotivoList;
        }

        /// <summary>
        /// Función que permite obtener los procesos de fiscalización asociados a una pre-instrucción que se encuentran disponibles para realizar una devolución.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private IList<int> ObtenerProcesoFiscalizacionDisponibleDevolucion(int preInstruccionId)
        {
            try
            {
                var listadoEstadoNoDisponible = new List<int> { (int) EnumProcesoFiscalizacionEstado.Devuelto, (int) EnumProcesoFiscalizacionEstado.EnSnifa }; // Se declaran los estados no disponibles para filtrarlos.
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                var listadoAntecedenteId = preInstruccionAntecedenteRepository.ObtenerListadoAntecedenteId(preInstruccionId, (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización); // Se obtienen los procesos de fiscalización asociados a la pre-instrucción.
                var listadoProcesoFiscalizacionId = antecedenteRepository.GetProcesoFiscalizacionById(listadoAntecedenteId.ToList()).Where(e => !listadoEstadoNoDisponible.Contains(e.EstadoId)).Select(e => e.AntecedenteId); // Se obtienen los proceso de fiscalización que no esten devueltos ni publicados en SNIFA.
                return listadoProcesoFiscalizacionId.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<DataTransferObject.Model.Antecedente> ObtenerAntecedenteDisponible(int preInstruccionId, List<int> procesoFiscalizacionIds)
        {
            var listadoEstadoNoDisponible = new List<int> { (int)EnumProcesoFiscalizacionEstado.Devuelto, (int)EnumProcesoFiscalizacionEstado.EnSnifa };

            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente();
                var listadoAntecedenteId = preInstruccionAntecedenteRepository.ObtenerListadoAntecedenteId(preInstruccionId, (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización);

                var listadoAntecedente = antecedenteRepository.GetProcesoFiscalizacionById(listadoAntecedenteId.Intersect(procesoFiscalizacionIds).ToList())
                    .Where(e => !listadoEstadoNoDisponible.Contains(e.EstadoId)).ToList();

                return listadoAntecedente;
            }
            catch (Exception)
            {
                throw;
            }
        }



        /// <summary>
        /// Se filtran los procesos de fiscalziacion que no se encuentran devueltos o ya publicados en snifa
        /// </summary>
        /// <param name="listadoProcesosId"> identificadores  de los  Procesos de Fiscalizacion</param>
        /// <returns></returns>
        private IList<int> ObtenerProcesoFiscalizacionDisponible(List<int> listadoProcesosId)
        {
            try
            {
                var listadoEstadoNoDisponible = new List<int> { (int)EnumProcesoFiscalizacionEstado.Devuelto, (int)EnumProcesoFiscalizacionEstado.EnSnifa }; // Se declaran los estados no disponibles para filtrarlos.
                var listadoProcesoFiscalizacionId = antecedenteRepository.GetProcesoFiscalizacionById(listadoProcesosId.ToList()).Where(e => !listadoEstadoNoDisponible.Contains(e.EstadoId)).Select(e => e.AntecedenteId); // Se obtienen los proceso de fiscalización que no esten devueltos ni publicados en SNIFA.
                return listadoProcesoFiscalizacionId.ToList();
            }
            catch (Exception)
            {
                throw;
            }
}

        /// <summary>
        /// Función que permite generar el objeto Documento que contiene la información del archivo de devolución.
        /// </summary>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        private LibreriaBaseSma.SisfaService.Documento GenerarDocumentoSisfaService(HttpPostedFileBase flDocumento, PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                return new LibreriaBaseSma.SisfaService.Documento()
                {
                    FechaDocumento = preInstruccionDocumentoDto.FechaDocumento,
                    Nombre = flDocumento.FileName,
                    Numero = preInstruccionDocumentoDto.Numero?.ToString(),
                    Año = preInstruccionDocumentoDto.Año != null ? Convert.ToInt32(preInstruccionDocumentoDto.Año) : (int?)null,
                    InternalFileName = preInstruccionDocumentoDto.InternalFileName,
                    ContentType = preInstruccionDocumentoDto.ContentType,
                    ContentLength = preInstruccionDocumentoDto.ContentLength,
                    Extension = preInstruccionDocumentoDto.ExtensionName
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Funcion que publica los procesos de fiscalizacion asociados a una denuncia de una preinstruccion
        /// </summary>
        /// <param name="procesoFiscalizacionIds">listado de identificadores de los procesos de fiscalizacion</param>
        /// <param name="preInstruccionId"> identificador de la pre-instruccion</param>
        /// <returns></returns>
        private async Task PublicarProcesoFiscalizacion(byte tipoPublicacion, List<int> procesoFiscalizacionIds, int preInstruccionId)
        {
            var preInstruccionAccionId = preInstruccionAccionRepository.Get(preInstruccionId, (byte)EnumPreInstruccionTipoAccion.PublicaciónEnSnifa).PreInstruccionAccionId; // Se obtiene un registro de la tabla PreInstruccionAccion.
            var preInstruccionDevolucionId = preInstruccionDevolucionRepository.GetByPreInstruccionAccionId(preInstruccionAccionId).PreInstruccionDevolucionId; // Se obtiene un registro de la tabla PreInstruccionDevolucion.
            var antecedentes = ObtenerAntecedenteDisponible(preInstruccionId, procesoFiscalizacionIds); // Se obtienen los proceso de fiscalización disponibles
            var preInstruccionDocumento = preInstruccionDocumentoRepository.ObtenerUltimoDocumento(preInstruccionId);
            IngresarPreInstruccionDevolucionProcesoFiscalizacion(preInstruccionDevolucionId, preInstruccionDocumento.PreInstruccionDocumentoId, antecedentes.Select(a=>a.AntecedenteId).ToList(), (int)LibreriaBaseSma.Enum.EnumSistemaSma.Snifa); // Se ingresa un registro en la tabla PreInstruccionDevolucionProcesoFiscalizacion.

            await SmaHelper.PublicacionProcesoFiscalizacion(tipoPublicacion, antecedentes, SmaSeguridad.UserId);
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
        /// Método que se encarga registrar la publicación de los procesos de fiscalización asociadas a la pre-instrucción, actualizar el estado de la pre-instrucción y registrar en la bitácora el cambio realizado.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoDevolucionMotivo">Listado que contiene los motivos de la publicación.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private PreInstruccionDocumentoDto PreInstruccionPublicacionEnSnifa(int preInstruccionId, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            PreInstruccionDocumentoDto preInstruccionDocumentoDto = RegistrarPreInstruccionPublicacionEnSnifa(preInstruccionId, tipoDevolucionMotivo, formCollection, flDocumento);
            _preInstruccionService.RegistrarPreInstruccionBitacora(preInstruccionId, "Se publica en SNIFA la documentación y los procesos de fiscalización de la pre-instrucción.", SmaSeguridad.UserId);
            return preInstruccionDocumentoDto;
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion, PreInstruccionDevolucion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="tipoDevolucionMotivo">Listado que contiene los motivos de la publicación.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private PreInstruccionDocumentoDto RegistrarPreInstruccionPublicacionEnSnifa(int preInstruccionId, List<LibreriaBaseSma.DiccionarioService.TipoDevolucionMotivo> tipoDevolucionMotivo, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            var preInstruccionAccion = _preInstruccionService.RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.PublicaciónEnSnifa, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection["txtDetalle"].Trim(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionAccion.
            _preInstruccionService.RegistrarPreInstruccionDevolucion(preInstruccionAccion, tipoDevolucionMotivo, SmaSeguridad.UserId);
            _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.PublicaciónEnSnifa, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), SmaSeguridad.UserId);
            return _preInstruccionService.RegistrarPreInstruccionAccionDocumento(preInstruccionId, (byte)EnumPreInstruccionTipoDocumento.MemorandumPublicacion, preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, SmaSeguridad.UserId, true);
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al subir el informe de anális publicación de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        private void GenerarNotificacionPublicacionEnSnifa(int preInstruccionId)
        {
            const string titulo = "Informe de Análisis de Publicación";
            var descripcion = new StringBuilder();
            var preInstruccionInstructor = preInstruccionInstructorRepository.GetByPreInstruccionId(preInstruccionId); // Se obtiene un registro de la tabla PreInstruccionInstructor.
            var listadoUsuario = SmaSeguridad.ObtenerUsuario(ObtenerListaEncargado(preInstruccionInstructor.InstructorId, preInstruccionInstructor.InstructorSuplenteId, preInstruccionInstructor.TecnicoId)).ToList(); // Se obtienen los identificadores de los encargados.
            listadoUsuario.AddRange(SmaHelper.ObtenerJefatura()); // Se añaden la jefatura para que les aparezca la notificación correspondiente.
            descripcion.Append("Se ha cargado en el sistema el informe de análisis de publicación asociada a la pre-instrucción " + preInstruccionId + ". Para ver el detalle, ");
            descripcion.Append("<a href='" + Functions.ObtenerUrlSistema() + Url.Action("Ficha", "PreInstruccion", new { id = preInstruccionId }) + "'>clic aquí</a>.");
            var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.InformeAnálisisPublicación, titulo, descripcion.ToString(), preInstruccionId); // Se genera la notificación de la asignación de encargados.
            notificacion = notificacionRepository.Add(notificacion); // Se ingresa un nuevo registro en la tabla Notificacion.
            foreach (var item in listadoUsuario.Distinct()) // Se recorre el listado.
                notificacionPersonaRepository.Add(SmaHelper.GenerarNotificacionPersona(notificacion.NotificacionId, item.UsuarioId)); // Se ingresa un nuevo registro en la tabla NotificacionPersona.
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para subir un documento en etapa de asistencia para corrección temprana de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioCorreccionTemprana(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.AsistenciaCorrecciónTemprana) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Asistencia Para Corrección Temprana aprobada asociada a la Pre-Instrucción.";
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
        /// Función que válida las condiciones mínimos para realizar subir una devolución definitiva de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioCorreccionTemprana(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (SmaHelper.UltimaPropuestaPreInstruccion(preInstruccionId) != (byte)EnumPreInstruccionTipoPropuesta.AsistenciaCorrecciónTemprana) // Se valida la última propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de una propuesta de Asistencia Para Corrección Temprana aprobada asociada a la Pre-Instrucción.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["ddlTipoDocumento"])) // Se valida el tipo de documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el tipo de documento obligatoriamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtFechaDocumento"])) // Se valida la fecha del documento.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar la fecha del documento obligatoriamente.";
                    return proceso;
                }
                if (flDocumento == null) // Se valida el documento adjunto.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el documento obligatoriamente.";
                    return proceso;
                }
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle de la devolución definitiva.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle obligatoriamente.";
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
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionAccion, PreInstruccionDevolucion y PreInstruccionDocumento.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarCorreccionTemprana(int preInstruccionId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var preInstruccionAccion = _preInstruccionService.RegistrarPreInstruccionAccion((byte)EnumPreInstruccionTipoAccion.AsistenciaCorrecciónTemprana, relPropuestaPreInstruccionRepository.ObtenerRelacionUltimaPropuestaAprobada(preInstruccionId).RelPropuestaPreInstruccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection["txtDetalle"].Trim(), SmaSeguridad.UserId); // Se ingresa un registro en la tabla PreInstruccionAccion.
                _preInstruccionService.RegistrarPreInstruccionFecha(preInstruccionId, (byte)EnumPreInstruccionTipoFecha.DevoluciónDefinitivaInforme, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), SmaSeguridad.UserId); // Se ingresa la fecha del registro de la devolución definitiva de informe.
                _preInstruccionService.RegistrarPreInstruccionAccionDocumento(preInstruccionId, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), preInstruccionAccion.PreInstruccionAccionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), !string.IsNullOrEmpty(formCollection["txtNumero"]) ? Convert.ToInt32(formCollection["txtNumero"].Trim()) : (int?)null, !string.IsNullOrEmpty(formCollection["txtAño"]) ? Convert.ToInt16(formCollection["txtAño"].Trim()) : (Int16?)null, flDocumento, SmaSeguridad.UserId); // Se ingresa un nuevo registro en la tabla PreInstruccionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para agregar nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgregarAntecedente(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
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
        /// Función que válida las condiciones mínimos para agregar nuevos antecedentes a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="denunciaId">Listado que contiene las denuncias a asociar.</param>
        /// <param name="fiscalizacionId">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="medidaProvisionalId">Listado que contiene las medidas provisionales a asociar.</param>
        /// <param name="detallePropuesta">Detalle de la propuesta.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioAgregarAntecedente(int preInstruccionId, IList<int> denunciaId, IList<int> fiscalizacionId, IList<int> medidaProvisionalId, IList<int> reporteSeguimientoId, string detallePropuesta)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (denunciaId == null && fiscalizacionId == null && medidaProvisionalId == null && reporteSeguimientoId == null) // No viene ningún antecedente para vincular a la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe añadir al menos un nuevo antecedente para asociarlo a la pre-instrucción,";
                    return proceso;
                }
                if (string.IsNullOrEmpty(detallePropuesta)) // Se valida el detalle de la propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la propuesta obligatoriamente.";
                    return proceso;
                }
                if (detallePropuesta.Trim().Length > 2500) // Se valida el largo de la cadena de texto 'Detalle'.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El detalle de la propuesta ha superado los caracteres máximos permitidos (2500 caracteres).";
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
        /// Método que genera un xml con los antecedentes de las pre-instrucciones.
        /// </summary>
        /// <param name="antecedenteCollection">Colección que contiene las pre-instrucciones.</param>
        /// <param name="antecedente">Objeto Antecedente.</param>
        private void GenerarXmlAntecedente(AntecedenteCollection antecedenteCollection, DataTransferObject.Model.Antecedente antecedente)
        {
            try
            {
                if (antecedente != null)
                {
                    Antecedente antecedenteXml = new Antecedente // Se crea una instancia del objeto Antecedente.
                    {
                        AntecedenteId = Convert.ToString(antecedente.AntecedenteId), // Se asocia el identificador del antecedente.
                        Tipo = antecedente.Tipo, // Se asocia el tipo de antecedente.
                        Detalle = antecedente.Detalle, // se asocia el detalle del Reporte si es de SSA se especififa el tipo de reporte de Seguimiento Ambiental
                        Expediente = antecedente.Expediente, // Se asocia el expediente del antecedente.
                        Nombre = Functions.GetValorString(antecedente.Nombre), // Se asocia el nombre del antecedente.
                        FechaRegistro = antecedente.FechaRegistro.ToShortDateString(), // Se asocia la fecha de registro del antecedente.
                        Estado = antecedente.Estado, // Se asocia el estado del antecedente.
                    };

                    antecedenteCollection.Add(antecedenteXml); // Se ingresa el antecedente a la colección de éste.
                }
                else
                {
                    throw new Exception($"No fue posible encontrar el antecedente.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuestaAntecedente.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        /// <param name="antecedenteCollection">Objeto AntecedenteCollection.</param>
        /// <param name="asociarAntecedente">Flag que indica la acción de la propuesta.</param>
        private void IngresarPreInstruccionPropuestaAntecedente(int preInstruccionPropuestaId, AntecedenteCollection antecedenteCollection, bool asociarAntecedente)
        {
            try
            {
                IPreInstruccionPropuestaAntecedente preInstruccionPropuestaAntecedenteRepository = new RPreInstruccionPropuestaAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionPropuestaAntecedente.
                var preInstruccionPropuestaAntecedente = new PreInstruccionPropuestaAntecedenteDto // Se crea una instancia del objeto PreInstruccionPropuestaAntecedenteDo.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuestaId, // Se asocia el identificador de la propuesta de pre-instrucción.
                    PropuestaXml = antecedenteCollection.GetXml().InnerXml, // Se obtiene el xml con los antecedentes y pre-instrucciones de la propuesta de antecedentes.
                    Asociar = asociarAntecedente, // Se asocia el flag de acción de la propuesta.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                preInstruccionPropuestaAntecedenteRepository.Add(preInstruccionPropuestaAntecedente); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuestaAntecedente.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para eliminar antecedentes asociados a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioEliminarAntecedente(int preInstruccionId)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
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
        /// Función que válida las condiciones mínimos para eliminar antecedentes asociados a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="denunciaId">Listado que contiene las denuncias a asociar.</param>
        /// <param name="fiscalizacionId">Listado que contiene los procesos de fiscalización a asociar.</param>
        /// <param name="medidaProvisionalId">Listado que contiene las medidas provisionales a asociar.</param>
        /// <param name="detallePropuesta">Detalle de la propuesta.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioEliminarAntecedente(int preInstruccionId, IList<int> denunciaId, IList<int> fiscalizacionId, IList<int> medidaProvisionalId, string detallePropuesta)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                if (denunciaId == null && fiscalizacionId == null && medidaProvisionalId == null) // No viene ningún antecedente a eliminar de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Debe seleccionar al menos un antecedente para eliminarlo de la pre-instrucción,";
                    return proceso;
                }
                if (string.IsNullOrEmpty(detallePropuesta)) // Se valida el detalle de la propuesta.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar el detalle de la propuesta obligatoriamente.";
                    return proceso;
                }
                if (detallePropuesta.Trim().Length > 2500) // Se valida el largo de la cadena de texto 'Detalle'.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El detalle de la propuesta ha superado los caracteres máximos permitidos (2500 caracteres).";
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
        /// Función que válida las condiciones mínimos para realizar subir una solicitud de revisión de informe a DFZ de una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioInfraccion(int preInstruccionId, FormCollection formCollection)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                if (!preInstruccionRepository.Exists(preInstruccionId)) // No existe la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "No existen registros de la Pre-Instrucción en el sistema.";
                    return proceso;
                }
                if (!SmaHelper.ValidarAccesoPreInstruccion(preInstruccionId)) // Se valida que el usuario este asociado al caso.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El usuario no está asignado como encargado de la Pre-Instrucción, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                var posInstrumentoSmaId = 0; // Se declara variable que se utilizará para la pocisión de los instrumentos.
                if (string.IsNullOrEmpty(formCollection["hdnNumero"])) // Se valida el número del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente un hecho infraccional a la Pre-Instrucción.";
                    return proceso;
                }
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del número asociado al hecho.
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle del hecho de la Pre-Instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente el detalle del hecho a la Pre-Instrucción.";
                    return proceso;
                }
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[])); // Se genera un arreglo de string del detalle del hecho.
                if (string.IsNullOrEmpty(formCollection["ddlInfraccion"])) // Se valida la infracción del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la infracción a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la infracción.
                if (string.IsNullOrEmpty(formCollection["ddlClasificacion"])) // Se valida la clasificación de la infracción del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la clasificación de la infracción a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la clasificación.
                if (string.IsNullOrEmpty(formCollection["hdnInstrumentoSmaId"]) || string.IsNullOrEmpty(formCollection["hdnCantidadInstrumento"])) // Se validan los instrumentos del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente al menos un instrumento a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var hdnInstrumentoSmaId = (string[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(string[])); // Se genera un arreglo de int del identificador del instrumento.
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[])); // Se genera un arreglo de int de la cantidad de instrumentos asociados al hecho.
                for (var i = 0; i < hdnNumero.Length; i++) // Se recorre el listado.
                {
                    if (string.IsNullOrEmpty(txtDetalle[i])) // Se valida el hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar el detalle del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlInfraccion[i] == 0) // Se valida la infracción del hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlClasificacion[i] == 0) // Se valida la clasificación de la infracción del hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la clasificación de la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (hdnCantidadInstrumento[i] == 0) // Se valida el instrumento asociado hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar al menos un instrumento al hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    for (var j = 0; j < hdnCantidadInstrumento[i]; j++) // Se recorre el listado de instrumentos.
                    {
                        int validNumbers;
                        if ((!int.TryParse(hdnInstrumentoSmaId[posInstrumentoSmaId], out validNumbers))) // Se valida el intrumento asociado al hecho.
                        {
                            proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                            proceso.Mensaje = String.Format("Instrumento inválido asociado al hecho n°{0}.", hdnNumero[i]);
                            return proceso;
                        }
                        posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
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
        /// Método que se encarga de ingresar las infracciones a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void IngresarInfraccionPreInstruccion(int preInstruccionId, FormCollection formCollection)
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
                preInstruccionHechoRepository.Delete(preInstruccionId, hdnHechoId, SmaSeguridad.UserId); // Se eliminan los hechos que no vienen en el formulario.
                for (var i = 0; i < hdnHechoId.Length; i++) // Se recorre el listado.
                {
                    var preInstruccionHecho = RegistrarPreInstruccionHecho(preInstruccionId, hdnHechoId[i], ((ddlTipoHecho != null) ? ddlTipoHecho[i] : (byte?)null), ddlInfraccion[i], ddlClasificacion[i], hdnNumero[i], txtDetalle[i]); // Se ingresa o actualiza un registro de la tabla PreInstruccionHecho.
                    posInstrumentoSmaId = RegistrarPreInstruccionHechoInstrumento(preInstruccionHecho.PreInstruccionHechoId, hdnInstrumentoSmaId, hdnCantidadInstrumento[i], posInstrumentoSmaId); // Se ingresa un nuevo registro en la tabla PreInstruccionHechoInstrumento.
                    RegistrarPreInstruccionHechoCuerpoReceptor(preInstruccionHecho.PreInstruccionHechoId, ddlClasificacion[i], hdnNumero[i], formCollection); // Se ingresa un nuevo registro en la tabla NombrePorConfirmar.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar o actualizar un hecho asociada a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionHechoId">dentificador del hecho.</param>
        /// <param name="tipoHechoId">Identificador del tipo de hecho.</param>
        /// <param name="infraccionId">Identificador de la infracción.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="detalle">Detalle del hecho.</param>
        private PreInstruccionHechoDto RegistrarPreInstruccionHecho(int preInstruccionId, int preInstruccionHechoId, byte? tipoHechoId, byte infraccionId, byte clasificacionInfraccionId, byte numero, string detalle)
        {
            try
            {
                var preInstruccionHecho = new PreInstruccionHechoDto(); // Se genera una instancia del objeto PreInstruccionHechoDto.
                if (preInstruccionHechoId > 0) // Contiene datos.
                {
                    if (preInstruccionHechoRepository.Exists(preInstruccionHechoId)) // Existe el registro.
                        preInstruccionHecho = preInstruccionHechoRepository.GetById(preInstruccionHechoId); // Se obtiene un registro de la tabla PreInstruccionHecho.
                    else
                        preInstruccionHecho = new PreInstruccionHechoDto(); // Se genera una instancia del objeto PreInstruccionHechoDto.
                }
                else // Caso contrario.
                    preInstruccionHecho = new PreInstruccionHechoDto(); // Se genera una instancia del objeto PreInstruccionHechoDto.
                preInstruccionHecho.PreInstruccionId = preInstruccionId; // Se asocia el identificador de la pre-instrucción.
                preInstruccionHecho.TipoHechoId = (tipoHechoId != null) ? Convert.ToByte(tipoHechoId) : (byte?)null; // Se asocia el tipo de hecho.
                preInstruccionHecho.InfraccionId = infraccionId; // Se asocia la infracción de competencia de la SMA.
                preInstruccionHecho.ClasificacionInfraccionId = clasificacionInfraccionId; // Se asocia la clasificación de la infracción.
                preInstruccionHecho.Numero = numero; // Se asocia el número del hecho.
                preInstruccionHecho.Detalle = detalle.Trim(); // Se asocia el detalle del hecho.
                preInstruccionHecho.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                preInstruccionHecho.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                preInstruccionHecho.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (preInstruccionHecho.PreInstruccionHechoId > 0) // Existe el registro.
                    preInstruccionHecho = preInstruccionHechoRepository.Update(preInstruccionHecho); // Se actualiza un registro de la tabla PreInstruccionHecho.
                else // Caso contrario.
                    preInstruccionHecho = preInstruccionHechoRepository.Add(preInstruccionHecho); // Se ingresa un nuevo registro en la tabla PreInstruccionHecho.
                return preInstruccionHecho; // Se retorna el objeto.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un instrumento a un hecho determinado.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador del hecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="cantidadInstrumento">Cantidad de instrumentos asociados al hecho.</param>
        /// <param name="posInstrumentoSmaId">Posición del arreglo de instrumentos.</param>
        private Int32 RegistrarPreInstruccionHechoInstrumento(int preInstruccionHechoId, int[] instrumentoSmaId, int cantidadInstrumento, int posInstrumentoSmaId)
        {
            try
            {
                IPreInstruccionHechoInstrumento preInstruccionHechoInstrumentoRepository = new RPreInstruccionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla PreInstruccionHechoInstrumento.
                var listadoInstrumentoSma = new List<int>(); // Se declara un listado de entero que registrará los instrumentos del hecho.
                for (var j = 0; j < cantidadInstrumento; j++) // Se recorre el listado.
                {
                    if (!preInstruccionHechoInstrumentoRepository.Exists(preInstruccionHechoId, instrumentoSmaId[posInstrumentoSmaId])) // No existe el registro.
                    {
                        var preInstruccionHechoInstrumento = new PreInstruccionHechoInstrumentoDto // Se crea una instancia del objeto PreInstruccionHechoInstrumentoDto.
                        {
                            PreInstruccionHechoId = preInstruccionHechoId, // Se asocia el identificador del hecho.
                            InstrumentoSmaId = instrumentoSmaId[posInstrumentoSmaId], // Se asocia el indentificador del instrumento.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                        };
                        preInstruccionHechoInstrumentoRepository.Add(preInstruccionHechoInstrumento); // Se ingresa un nuevo registro en la tabla PreInstruccionHechoInstrumento.
                    }
                    listadoInstrumentoSma.Add(instrumentoSmaId[posInstrumentoSmaId]); // Se añade al listado el instrumento.
                    posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
                }
                preInstruccionHechoInstrumentoRepository.Delete(preInstruccionHechoId, listadoInstrumentoSma, SmaSeguridad.UserId); // Se eliminan los instrumentos que no vienen en el formulario.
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
        /// <param name="preInstruccionHechoId">Identificador del hecho.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarPreInstruccionHechoCuerpoReceptor(int preInstruccionHechoId, byte clasificacionInfraccionId, int numero, FormCollection formCollection)
        {
            try
            {
                var cuerpoReceptor = new byte[] { 1, 2, 8, 9/*, 16*/ };
                var nombreDropDownList = String.Format("ddlCuerpoReceptor{0}", numero); // Se obtiene el nombre del input donde se registraron los cuerpos receptores del hecho.
                IPreInstruccionHechoMateriaReceptor preInstruccionHechoMateriaReceptorRepository = new RPreInstruccionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla PreInstruccionHechoMateriaReceptor.
                if (cuerpoReceptor.Contains(clasificacionInfraccionId)) // La clasificación de la infracción incluye cuerpo receptor.
                {
                    var ddlCuerpoReceptor = !string.IsNullOrEmpty(nombreDropDownList) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador del cuerpo receptor.
                    if (ddlCuerpoReceptor != null) // Existe el registro.
                    {
                        preInstruccionHechoMateriaReceptorRepository.Delete(preInstruccionHechoId, ddlCuerpoReceptor, SmaSeguridad.UserId); // Se eliminan los cuerpos receptores que no vienen en el formulario.
                        foreach (var item in ddlCuerpoReceptor) // Se recorre el listado.
                        {
                            if (!preInstruccionHechoMateriaReceptorRepository.Exists(preInstruccionHechoId, item)) // No existe el registro.
                            {
                                var preInstruccionHechoMateriaReceptorDto = new PreInstruccionHechoMateriaReceptorDto // Se crea una instancia del objeto PreInstruccionHechoMateriaReceptorDto.
                                {
                                    PreInstruccionHechoId = preInstruccionHechoId, // Se asocia el identificador del hecho.
                                    MateriaAmbientalReceptorId = item, // Se asocia el indentificador del cuerpo receptor.
                                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                                    UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                                };
                                preInstruccionHechoMateriaReceptorRepository.Add(preInstruccionHechoMateriaReceptorDto); // Se ingresa un nuevo registro en la tabla PreInstruccionHechoMateriaReceptor.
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
        /// Método que se encarga de actualizar el estado de los procesos de fiscalización asociados a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la pre-instrucción.</param>
        /// <param name="estadoGeneralId">Identificador del estado.</param>
        private void ActualizarEstadoProcesoFiscalizacion(int preInstruccionId, int estadoGeneralId)
        {
            try
            {
                IPreInstruccionAntecedente preInstruccionAntecedenteRepository = new RPreInstruccionAntecedente(); // Se crea una instancia al repositorio de la tabla PreInstruccionAntecedente.
                var listadoProcesoFiscalizacionId = preInstruccionAntecedenteRepository.ObtenerListadoAntecedenteId(preInstruccionId, (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización); // Se obtienen los procesos de fiscalización asociados al proceso sancionatorio.
                SmaHelper.ActualizarEstadoProcesoFiscalizacion(listadoProcesoFiscalizacionId, estadoGeneralId); // Se actualizan los estados de los procesos de fiscalización.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna la jefatura y el subrogrante de un elemento determinado para cargarse en un dropdownlist.
        /// </summary>
        /// <param name="organigramaElementoId">Identificador del elemento del organigrama.</param>
        /// <returns></returns>
        public static IList<SelectListItem> ObtenerListadoJefaturaDivision(int organigramaElementoId)
        {
            try
            {
                var listadoSelectListItem = new List<SelectListItem>();
                var organigramaElemento = Organigrama.ObtenerOrganigramaEstructuraPorId(organigramaElementoId);
                if (organigramaElemento == null)
                    return listadoSelectListItem;
                listadoSelectListItem.Add(organigramaElemento.Funcionarios.Select(i => new SelectListItem
                {
                    Value = "Titular",
                    Text = i.NombreCompleto2
                }).FirstOrDefault());
                listadoSelectListItem.Add(organigramaElemento.Funcionarios.Select(i => new SelectListItem
                {
                    Value = "Subrogante",
                    Text = i.SubroganteNombreCompleto2
                }).FirstOrDefault());
                return listadoSelectListItem;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para realizar una propuesta masiva de devolución o carta de advertencia.
        /// TODO: Añadir validaciones.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioPropuestaMasiva(FormCollection formCollection)
        {
            try
            {
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                /*if (string.IsNullOrEmpty(formCollection["hdnNumero"])) // Se valida el número del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente un hecho infraccional a la Pre-Instrucción.";
                    return proceso;
                }
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del número asociado al hecho.
                if (string.IsNullOrEmpty(formCollection["txtDetalle"])) // Se valida el detalle del hecho de la Pre-Instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente el detalle del hecho a la Pre-Instrucción.";
                    return proceso;
                }
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[])); // Se genera un arreglo de string del detalle del hecho.
                if (string.IsNullOrEmpty(formCollection["ddlInfraccion"])) // Se valida la infracción del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la infracción a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la infracción.
                if (string.IsNullOrEmpty(formCollection["ddlClasificacion"])) // Se valida la clasificación de la infracción del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe seleccionar obligatoriamente la clasificación de la infracción a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la clasificación.
                if (string.IsNullOrEmpty(formCollection["hdnInstrumentoSmaId"]) || string.IsNullOrEmpty(formCollection["hdnCantidadInstrumento"])) // Se validan los instrumentos del hecho de la pre-instrucción.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Se debe incorporar obligatoriamente al menos un instrumento a todos los hechos de la Pre-Instrucción.";
                    return proceso;
                }
                var hdnInstrumentoSmaId = (string[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(string[])); // Se genera un arreglo de int del identificador del instrumento.
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[])); // Se genera un arreglo de int de la cantidad de instrumentos asociados al hecho.
                for (var i = 0; i < hdnNumero.Length; i++) // Se recorre el listado.
                {
                    if (string.IsNullOrEmpty(txtDetalle[i])) // Se valida el hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar el detalle del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlInfraccion[i] == 0) // Se valida la infracción del hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (ddlClasificacion[i] == 0) // Se valida la clasificación de la infracción del hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe seleccionar la clasificación de la infracción del hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                    if (hdnCantidadInstrumento[i] == 0) // Se valida el instrumento asociado hecho.
                    {
                        proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                        proceso.Mensaje = String.Format("Se debe ingresar al menos un instrumento al hecho n°{0}.", hdnNumero[i]);
                        return proceso;
                    }
                }*/
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de realizar una propuesta masiva de devolución de procesos de fiscalización.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void GenerarPropuestaMasivaDevolucion(FormCollection formCollection)
        {
            try
            {
                var encabezadoXml = new EncabezadoMemorandum(); // Se crea una instancia de la clase EncabezadoMemorandum.
                var parrafosXml = new ParrafoMemorandumCollection(); // Se crea una instancia de la colección ParrafoMemorandum.
                var destinatario = ObtenerPersonaMemorandum((int)EnumOrganigramaElemento.DivisiónFiscalización, formCollection["hdnDestinatario"].Trim()); // Se obtiene la información del destinatario.
                var remitente = ObtenerPersonaMemorandum((int)EnumOrganigramaElemento.DivisiónSanciónCumplimiento, formCollection["hdnRemitente"].Trim()); // Se obtiene la información del remitente.
                var preInstruccionId = ((int[])formCollection.GetValue("hdnPreInstruccion").ConvertTo(typeof(int[]))).ToList(); // Se obtiene un listado de los identificadores de las pre-instrucciones asociadas.
                var listSubtipoPropuestaId = ((int[])formCollection.GetValue("ddlSubtipoPropuesta").ConvertTo(typeof(int[]))).ToList();
                GenerarXmlEncabezadoMemorandum(encabezadoXml, formCollection["hdnMateriaDevolucion"].Trim(), destinatario, remitente); // Se genera el objeto que contiene el encabezado del memorándum.
                GenerarXmlParrafoMemorandum(parrafosXml, formCollection); // Se genera la colección con los parrafos del memorándum.
                var preInstruccionPropuesta = IngresarPreInstruccionPropuesta(preInstruccionId, (byte)EnumPreInstruccionTipoPropuesta.Publicacion, listSubtipoPropuestaId, formCollection["txtDetalle"]); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuesta.
                IngresarPreInstruccionPropuestaDevolucion(preInstruccionPropuesta.PreInstruccionPropuestaId, encabezadoXml, parrafosXml); // Se ingresa un registro en la tabla PreInstruccionPropuestaDevolucion.
                GenerarNotificacionPropuesta(preInstruccionPropuesta.PreInstruccionPropuestaId, (byte)EnumPreInstruccionTipoPropuesta.Publicacion); // Se genera la notificación a jefatura de la propuesta.
                EnviarEmailPropuestaMasivaDevolucion(preInstruccionPropuesta, preInstruccionId); // Se envía un correo electrónico informado a la jefatura que se ha generado una nueva propuesta masiva de devolución.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que genera un objeto PersonaMemorandum con información del titular o subrogante de una división determinada.
        /// </summary>
        /// <param name="organigramaElementoId">Identificador del elemento del organigrama.</param>
        /// <param name="valor">Titular o Subrogante</param>
        /// <returns></returns>
        private PersonaMemorandum ObtenerPersonaMemorandum(int organigramaElementoId, string valor)
        {
            try
            {
                var personaMemorandum = new PersonaMemorandum(); // Se crea el objeto PersonaMemorandum.
                var funcionarioElemento = Organigrama.ObtenerOrganigramaEstructuraPorId(organigramaElementoId).Funcionarios.FirstOrDefault(); ; // Se obtiene el funcionario asociado al elemento.
                if (valor.Equals("Titular")) // Titular
                {
                    personaMemorandum.Nombre = funcionarioElemento.NombreCompleto2.ToUpper(); // Se obtiene el nombre del jefe de DFZ.
                    personaMemorandum.Cargo = funcionarioElemento.CargoNombre.ToUpper(); // Se obtiene el nombre del cargo del jefe de DFZ.
                }
                else // Subrogante
                {
                    personaMemorandum.Nombre = funcionarioElemento.SubroganteNombreCompleto2.ToUpper(); // Se obtiene el nombre subrogante del jefe de la división.
                    personaMemorandum.Cargo = funcionarioElemento.CargoNombre.ToUpper() + " (S)"; // Se obtiene el nombre del cargo del jefe de la división (subrogante).
                }
                return personaMemorandum;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que genera un xml con el encabezado de un memorándum.
        /// </summary>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <param name="materiaMemoranum">Materia del memorándum.</param>
        /// <param name="destinatarioMemorandum">Objeto PersonaMemorandum.</param>
        /// <param name="remitenteDestinatario">Objeto PersonaMemorandum.</param>
        private void GenerarXmlEncabezadoMemorandum(EncabezadoMemorandum encabezadoMemorandum, string materiaMemoranum, PersonaMemorandum destinatarioMemorandum, PersonaMemorandum remitenteDestinatario)
        {
            try
            {
                encabezadoMemorandum.Materia = materiaMemoranum; // Se asocia la materia del documento.
                encabezadoMemorandum.Destinatario = destinatarioMemorandum.Nombre; // Se asocia el nombre del destinatario.
                encabezadoMemorandum.CargoDestinatario = destinatarioMemorandum.Cargo; // Se asocia el cargo del destinatario.
                encabezadoMemorandum.Remitente = remitenteDestinatario.Nombre; // Se asocia el nombre del remitente.
                encabezadoMemorandum.CargoRemitente = remitenteDestinatario.Cargo; // Se asocia el cargo del remitente.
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
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void GenerarXmlParrafoMemorandum(ParrafoMemorandumCollection parrafoMemorandumCollection, FormCollection formCollection)
        {
            try
            {
                for (var numeroParrafo = 1; numeroParrafo <= 4; numeroParrafo++) // 4 parrafos por defecto.
                {
                    var hdnParrafo = !string.IsNullOrEmpty(formCollection["hdnParrafo_" + numeroParrafo]) ? formCollection["hdnParrafo_" + numeroParrafo].Trim() : null; // Se obtiene el parrafo del memorándum.
                    if (string.IsNullOrEmpty(hdnParrafo)) // No existe el parrafo.
                        continue;
                    var parrafoMemorandum = new ParrafoMemorandum // Se crea una instancia del objeto ParrafoMemorandum.
                    {
                        Numero = numeroParrafo.ToString(), // Se asocia el número de parrafo.
                        Texto = hdnParrafo.Trim(), // Se asocia el texto del parrafo.
                        Tipo = (numeroParrafo == 2) ? "L" : "P" // Se asocia el tipo de parrafo.
                    };
                    parrafoMemorandumCollection.Add(parrafoMemorandum); // Se ingresa el parrafo a la colección de éste.
                }
                var motivoMemorandum = new ParrafoMemorandum // Se crea una instancia del objeto ParrafoMemorandum.
                {
                    Texto = formCollection["hdnMotivoDevolucion"].Trim(), // Se asocia el texto del parrafo.
                    Tipo = "M" // Se asocia el tipo de parrafo.
                };
                parrafoMemorandumCollection.Add(motivoMemorandum); // Se ingresa el motivo de la devolución a la colección de éste.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla PreInstruccionPropuestaAgrupacion.
        /// </summary>
        /// <param name="preInstruccionPropuestaId">Identificador de la propuesta.</param>
        /// <param name="encabezadoMemorandum">Objeto EncabezadoMemorandum.</param>
        /// <param name="parrafoMemorandumCollection">Objeto ParrafoMemorandumCollection.</param>
        private void IngresarPreInstruccionPropuestaDevolucion(int preInstruccionPropuestaId, EncabezadoMemorandum encabezadoMemorandum, ParrafoMemorandumCollection parrafoMemorandumCollection)
        {
            try
            {
                IPreInstruccionPropuestaDevolucion preInstruccionPropuestaDevolucionRepository = new RPreInstruccionPropuestaDevolucion(); // Se crea una instancia al repositorio de la tabla PreInstruccionPropuestaDevolucion.
                var preInstruccionPropuestaDevolucion = new PreInstruccionPropuestaDevolucionDto // Se crea una instancia del objeto PreInstruccionPropuestaDevolucion.
                {
                    PreInstruccionPropuestaId = preInstruccionPropuestaId, // Se asocia el identificador de la propuesta de pre-instrucción.
                    EncabezadoXml = encabezadoMemorandum.GetXml().InnerXml, // Se obtiene el xml con el encabezado del documento.
                    ParrafoXml = parrafoMemorandumCollection.GetXml().InnerXml, // Se obtiene el xml con los parrafos del documento.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                preInstruccionPropuestaDevolucionRepository.Add(preInstruccionPropuestaDevolucion); // Se ingresa un nuevo registro en la tabla PreInstruccionPropuestaDevolucion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico a la jefatura informando de la propuesta de devolución masiva.
        /// </summary>
        /// <param name="preInstruccionPropuestaDto">Objeto PreInstruccionPropuestaDto.</param>
        /// <param name="preInstruccionId">Lista que contiene los identificadores de las pre-instrucciones asociadas.</param>
        private void EnviarEmailPropuestaMasivaDevolucion(PreInstruccionPropuestaDto preInstruccionPropuestaDto, IEnumerable<int> preInstruccionId)
        {
            const string subject = "Propuesta de Devolución Masiva - SIPROS";
            var sb = new StringBuilder();
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS ha sido propuesta la devolución masiva de las siguientes pre-instrucciones:</p>");
            sb.Append("<ol>");
            foreach (var item in preInstruccionId) // Se recorre el listado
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
            sb.Append("<p>Analista: <b>" + SmaSeguridad.UserName + "</b></p>");
            sb.Append("<p>Detalle Propuesta: <b>" + preInstruccionPropuestaDto.Detalle + "</b></p>");
            sb.Append("<p>Para revisar los detalles de la propuesta y/o dar una respuesta, ingrese <a href='" + Functions.ObtenerUrlSistema() + Url.Action("Detalle", "Propuesta", new { id = preInstruccionPropuestaDto.PreInstruccionPropuestaId }) + "'>aquí</a>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtienen los destinatarios del correo electrónico.
            var cc = Functions.ObtenerInformacionUsuario().Email; // Se asocian los destinatarios que se copian en el correo.
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        private void EnviarEmailEliminacionPreInstruccion(DataTransferObject.Model.DatoPreInstruccion preInstruccion, string to, string observacion)
        {
            const string subject = "Eliminacion de Pre-Instrucción - SIPROS";
            var sb = new StringBuilder();
            IPreInstruccionTipoPropuesta preInstruccionTipoPropuestaRepository = new RPreInstruccionTipoPropuesta(); // Se crea una instancia al repositorio de la tabla PreInstruccionTipoPropuesta.
            IPreInstruccionSubTipoPropuesta preInstruccionSubTipoPropuestaRepository = new RPreInstruccionSubTipoPropuesta(); // Se crea una instancia al repositorio de la tabla PreInstruccionSubTipoPropuesta.
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se ha eliminado la siguiente pre-instrucción:</p>");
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
                        sb.Append(String.Format("<li><b>{0}</b></li>", reporteSeguimiento.Nombre));
                    sb.Append("</ul></li>");
                }
                sb.Append("</ul></li>");
            }
            sb.Append("</ul>");
            sb.Append("<p>Información de la acción:</p>");
            sb.Append("<p>Eliminado por: <b>" + Functions.ObtenerInformacionUsuario().NombreCompleto + "</b>.</p>");
            sb.Append("<p>Fecha Eliminación: <b>" + DateTime.Now.ToShortDateString() + "</b>.</p>");
            sb.Append("<p>Motivo: <b>" + observacion.Trim() + "</b>.</p>");
            sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
            sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
            sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
            sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
            var cc = SmaHelper.ObtenerCorreoJefatura();
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc); // Se envía el correo electrónico.
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando que se ha generado una nueva propuesta.
        /// </summary>
        /// <param name="propuestaId">Identificador de la propuesta</param>
        /// <param name="propuestaXml">Objeto PropuestaDetalle</param>
        private void EnviarEmailPropuestaDetalle(int propuestaId, Models.Xml.PropuestaDetalle propuestaXml, int tipoPropuesta)
        {
            var unidadesFiscalizables = propuestaXml.UnidadesFiscalizables;
            var antecedentesSolicitud = propuestaXml.Antecedentes;
            var propuestaTipo = propuestaRepository.ObtenerPropuestasTipoById(tipoPropuesta);
            string subject = propuestaTipo.GlosaPropuestaTipo + " - SIPROS";
            var sb = new StringBuilder();

            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append("<p>Desde SIPROS se ha creado una <b>" + propuestaTipo.GlosaPropuestaTipo + "</b>. El contenido de la propuesta es la siguiente:</p>");
            sb.Append(String.Format("<b>Propuesta Id: {0}</b>", propuestaId));
            sb.Append("<li>Encargados<ul>");
            sb.Append(String.Format("<li>Fiscal Instructor: <b>{0}</b></li>", propuestaXml.Titular ?? "Sin Información"));
            sb.Append(String.Format("<li>Fiscal Instructor Suplente: <b>{0}</b></li>", propuestaXml.Suplente ?? "Sin Información"));
            sb.Append(String.Format("<li>Profesional de las Ciencias: <b>{0}</b></li>", propuestaXml.Tecnico ?? "Sin Información"));
            sb.Append("</ul></li>");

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
            sb.Append("<p>El detalle de la propuesta generada es el siguiente:</p>");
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

        /// <summary>
        /// Función que mapea un objeto de tipo RequerimientoIngreso a un objeto Antecedente.
        /// </summary>
        /// <param name="requerimientoIngreso">Objeto RequerimientoIngreso</param>
        /// <returns></returns>
        public DataTransferObject.Model.Antecedente MapperRequerimientoIngresoToAntecedente(RequerimientoIngreso requerimientoIngreso)
        {
            if (requerimientoIngreso != null)
            {
                return new DataTransferObject.Model.Antecedente()
                {
                    AntecedenteId = requerimientoIngreso.RequerimientoIngresoId,
                    Tipo = "REQ",
                    Detalle = string.Empty,
                    Expediente = requerimientoIngreso.Expediente,
                    Nombre = string.Empty,
                    FechaRegistro = requerimientoIngreso.FechaRegistro,
                    EstadoId = 0,
                    Estado = string.Empty,
                    ProcesoPublico = requerimientoIngreso.ProcesoPublico
                };
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Función que obtiene otros antecedentes asociados a las unidades fiscalizables y separa de los antecedentes ya asociados.
        /// </summary>
        /// <param name="unidadFiscalizableId">Colección de identificadores de unidades fiscalizables</param>
        /// <param name="antecedentesAsociados">Colección diccionario de antecedentes y su tipo para descartar del listado de retorno</param>
        /// <returns></returns>
        public List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> ObtenerOtrosAntecedentes(IEnumerable<int> unidadFiscalizableId, IDictionary<int, string> antecedentesAsociados)
        {
            List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto> otrosAntecedentes = new List<SPS_BuscarAntecedenteByUnidadFiscalizableId_ResultDto>();
            if (unidadFiscalizableId.Count() > 0)
            {
                foreach (var ufId in unidadFiscalizableId)
                {
                    var antecedentesUF = antecedenteRepository.GetAntecedenteByUnidadFiscalizableId(ufId);
                    foreach (var item in antecedentesUF)
                    {
                        var antecedente = antecedentesAsociados.FirstOrDefault(a => a.Key == item.AntecedenteId && a.Value == item.Tipo);
                        if (antecedente.Key == 0)
                        {
                            otrosAntecedentes.Add(item);
                        }

                    }
                }
            }
            return otrosAntecedentes;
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
            IProcesoSancionBitacora procesoSancionBitacoraRepository = new RProcesoSancionBitacora();
            var procesoSancionBitacora = new ProcesoSancionBitacoraDto
            {
                ProcesoSancionId = procesoSancionId,
                FechaRegistro = fecha,
                Titulo = !string.IsNullOrEmpty(titulo) ? titulo.Trim() : null,
                Detalle = detalle,
                Hito = hito,
                EstadoRegistroId = true,
                UsuarioId = SmaSeguridad.UserId
            };
            procesoSancionBitacoraRepository.Add(procesoSancionBitacora);
        }

        /// <summary>
        /// Método que calcula y registra el plazo para elaborar el dictamen desde la formulación de cargos
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del proceso sancionatorio</param>
        /// <param name="fechaFomulacionCargos">Fecha de la formulación de cargos</param>
        private void CalcularPlazoDictamen(int procesoSancionId, int procesoSancionVersionId, DateTime fechaFomulacionCargos)
        {
            var fechaLimiteDictamen = SmaHelper.CalcularFechaLimiteProcesoSancion((byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, fechaFomulacionCargos);
            IngresarProcesoSancionFecha(procesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, procesoSancionVersionId, fechaLimiteDictamen);
            IngresarBitacoraProcesoSancion(procesoSancionId, fechaLimiteDictamen, "Fecha Límite Dictamen", "Fecha límite que tiene DSC para derivar el dictamen a Fiscalía.", true);
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro en la tabla ProcesoSancionAmpliacionPlazo
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio</param>
        /// <param name="procesoSancionAmpliacionPlazoTipoId">Identificador del tipo de ampliación de plazo</param>
        /// <param name="diasAmpliacionPdc">Días de ampliación PdC</param>
        /// <param name="diasAmpliacionDescargos">Días de ampliación descargos</param>
        private void IngresarProcesoSancionAmpliacionPlazo(int procesoSancionId, byte procesoSancionAmpliacionPlazoTipoId, byte? diasAmpliacionPdc, byte? diasAmpliacionDescargos)
        {
            var procesoSancionAmpliacionPlazoDto = new ProcesoSancionAmpliacionPlazoDto
            {
                ProcesoSancionAmpliacionPlazoTipoId = procesoSancionAmpliacionPlazoTipoId,
                ProcesoSancionId = procesoSancionId,
                DiasAmpliacionPdc = diasAmpliacionPdc,
                DiasAmpliacionDescargos = diasAmpliacionDescargos,
                EstadoRegistro = true,
                FechaRegistro = DateTime.Now,
                UsuarioId = SmaSeguridad.UserId
            };
            procesoSancionAmpliacionPlazoRepository.Add(procesoSancionAmpliacionPlazoDto);
        }

        // US04: registra ampliación automática y días seleccionados al formular cargos
        private void AmpliacionPlazoPdcAutomatica(int procesoSancionId, int[] hdnInstrumentoSmaId, bool ampliacionPlazoPdc, string diasAmpliacionPdc, string diasAmpliacionDescargos)
        {
            if (!ampliacionPlazoPdc)
                return;

            byte? diasPdc = ObtenerDiasAmpliacionValidos(diasAmpliacionPdc, 5);
            byte? diasDescargos = ObtenerDiasAmpliacionValidos(diasAmpliacionDescargos, 7);
            IngresarProcesoSancionAmpliacionPlazo(procesoSancionId, (int)EnumProcesoSancionAmpliacionPlazoTipo.AmpliacionAutomaticaPDCYDescargos, diasPdc, diasDescargos);
        }

        // US04: valida días de ampliación (1-20) o retorna default
        private byte ObtenerDiasAmpliacionValidos(string valor, byte valorDefault)
        {
            byte dias;
            if (byte.TryParse(valor, out dias) && dias >= 1 && dias <= 20)
                return dias;
            return valorDefault;
        }
        #endregion
    }
}