using System;
using System.IO;
using System.Web;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using iTextSharp.text;
using AutenticacionSma;
using Sipros.Models.Enum;
using System.Diagnostics;
using iTextSharp.text.pdf;
using System.Configuration;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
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
        private ISpdc servicioSpdc = new RSpdc();
        private ISancion sancionRepostory = new RSancion();
        private INotificacion notificacionRepository = new RNotificacion();
        private IModeloSancion modeloSancionRepository = new RModeloSancion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private ICategoriaAfectacion categoriaAfectacionRepository = new RCategoriaAfectacion();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        private IProcesoSancionHecho procesoSancionHechoRepository = new RProcesoSancionHecho();
        private IProcesoSancionFecha procesoSancionFechaRepository = new RProcesoSancionFecha();
        private IProcesoSancionEstado procesoSancionEstadoRepository = new RProcesoSancionEstado();
        private IProcesoSancionVersion procesoSancionVersionRepository = new RProcesoSancionVersion();
        private IProcesoSancionDocumento procesoSancionDocumentoRepository = new RProcesoSancionDocumento();
        private IProcesoSancionAntecedente procesoSancionAntecedenteRepository = new RProcesoSancionAntecedente();
        private ICircunstanciaValorSeriedad circunstanciaValorSeriedadRepository = new RCircunstanciaValorSeriedad();
        private IBeneficioEconomicoCategoria beneficioEconomicoCategoriaRepository = new RBeneficioEconomicoCategoria();
        private IProcesoSancionTipoDocumento procesoSancionTipoDocumentoRepository = new RProcesoSancionTipoDocumento();
        private IProcesoSancionTipoNotificacion procesoSancionTipoNotificacion = new RProcesoSancionTipoNotificacion();

        #endregion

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
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.txtFiscalizacion = buscadorFiscalizacion; // Se asocia el expediente de fiscalización.
                ViewBag.txtSancionatorio = buscadorSancionatorio; // Se asocia el expediente del sancionatorio.
                return View(procesoSancionRepository.BuscarProcesoSancion(buscadorNombre, buscadorInstrumento, buscadorRegion, buscadorComuna, buscadorCategoria, buscadorEstado, buscadorFiscalizacion, buscadorSancionatorio));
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
        public ActionResult Ficha(int id = 0)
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
                ViewBag.ModeloSancionatorio = modeloSancionRepository.Resumen(id); // Se obtiene el modelo sancionatorio asociado al proceso sancionatorio.
                ViewBag.ValorUta = Diccionario.ObtenerValorUta(DateTime.Now.Year, DateTime.Now.Month); // Se obtiene el valor en CLP de la UTA.
                ViewBag.ProgramaCumplimiento = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(id); // Se obtiene un registro de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancion = procesoSancionRepository.GetById(id); // Se obtiene un registro de la tabla ProcesoSancion.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                var modeloSancion = modeloSancionRepository.Get(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                ViewBag.ModeloSancionEstadoId = (modeloSancion != null) ? modeloSancion.ModeloSancionEstadoId : (byte?)null; // Se asocia el estado del modelo sancionatorio.
                ViewBag.ListadoAccionMeta = servicioSpdc.GetAccionMetaByProcesoSancionId(id);
                var fechaNotificacionFdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la fecha de notificación de formulación de cargos.
                ViewBag.FechaNotificacionFdC = fechaNotificacionFdC; // Se asocia la fecha de notificación de formulación de cargos.
                if (SmaHelper.ValidarAccesoProcesoSancion(id) && procesoSancion.ProcesoSancionEstadoId == (byte) EnumProcesoSancionEstado.FormulaciónDeCargos) // Se valida que el usuario pueda interactuar en el sancionatorio en estado formulación de cargos.
                {
                    var fechaFdC = procesoSancionFechaRepository.ObtenerFecha(procesoSancion.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la última fecha de formulación de cargos.
                    if (fechaNotificacionFdC == null && (Diccionario.GetDiaHabil(Convert.ToDateTime(fechaFdC), DateTime.Now, 0) > 2))   // Se verificar que no exista fecha de notificacion formulación de cargos y hayan transcurridos 2 días habiles desde la formulación de cargos.
                    {
                        TempData["ModalNotificacionFdC"] = true; // Se muestra modal que pregunta la existencia del documento de notificación de formulación de cargos.
                        ViewBag.selTipoNotificacionPS = new SelectList(procesoSancionTipoNotificacion.GetAllActive(), "ProcesoSancionTipoNotificacionId", "GlosaTipoNotificacionFdC"); // Se cargan los tipos de notificacion.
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
                return View(procesoSancionRepository.ResumenCompleto(id)); // Se obtiene un resumen completo del procedimiento sancionatorio.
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
                ViewBag.selTipoNotificacionPS = new SelectList(procesoSancionTipoNotificacion.GetAllActive(), "ProcesoSancionTipoNotificacionId", "GlosaTipoNotificacionFdC"); // Se cargan los tipos de notificacion.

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
        public ActionResult AgregarDocumento(FormCollection formCollection, HttpPostedFileBase flDocumento)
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
                CambiarEstadoSancionatorio(procesoSancion, Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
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
        public ActionResult EditarDocumento(int id = 0)
        {
            try
            {
                var procesoSancionDocumento = procesoSancionDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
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
        public ActionResult EditarDocumento(int hdnProcesoSancionDocumento, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var proceso = ValidarFormularioEditarDocumento(hdnProcesoSancionDocumento, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancionDocumento = procesoSancionDocumentoRepository.GetById(hdnProcesoSancionDocumento); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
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
        public ActionResult Publicar(int hdnProcesoSancion)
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
                PublicarProcesoFiscalizacion(resumenProcesoSancion); // Se publican en SNIFA los procesos de fiscalización asociados al proceso sancionatorio.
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
        /// Función que retorna un formulario para realizar una reformulación de cargos a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        public ActionResult ReformularCargos(int id = 0)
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
                ViewBag.ListadoInfraccion = SmaHelper.ObtenerInfracciones(); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ddlTipoDocumento = new SelectList(procesoSancionTipoDocumentoRepository.FetchAll(new List<Byte> { (byte)EnumProcesoSancionTipoDocumento.ReformulaciónCargos, (byte)EnumProcesoSancionTipoDocumento.Otros }), "ProcesoSancionTipoDocumentoId", "GlosaTipoDocumento"); // Se genera un dropdownlist de los tipos de documentos.
                ViewBag.ListadoClasificacion = SmaHelper.ObtenerClasificacionInfraccion(); // Se genera un dropdownlist de la clasificación de la infracción.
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
                ActualizarProcesoSancion(hdnProcesoSancion, formCollection); // Se actualiza un registro de la tabla ProcesoSancion.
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
                    IngresarProcesoSancionAntecedente(hdnProcesoSancion, (byte)EnumPreInstruccionAntecedenteTipo.Denuncia, hdnDenuncia); // Se asocia el antecedente al proceso sancionatorio.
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
                modeloSancionRepository.DesactivarModeloSancion(procesoSancion.ProcesoSancionId, procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId).ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el modelo sancionatorio en caso de existir.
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
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Archivar(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var procesoSancionId = Convert.ToInt32(formCollection["hdnProcesoSancion"].Trim()); // Se obtiene el identificador del proceso sancionatorio.
                var proceso = ValidarFormularioArchivar(procesoSancionId, formCollection, flDocumento); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                IngresarProcesoSancionDocumento(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.ResoluciónFinalArchivado, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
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
        public ActionResult DeterminarSancion(int id = 0)
        {
            try
            {
                var proceso = ValidarAccesoDeterminarSancion(id); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                IModeloSancionTipoIncumplimientoPdc modeloSancionTipoIncumplimientoPdcRepository = new RModeloSancionTipoIncumplimientoPdc();
                ViewBag.ListadoTipoIncumplimientoPdc = new SelectList(modeloSancionTipoIncumplimientoPdcRepository.FetchAll(), "ModeloSancionTipoIncumplimientoPdcId", "GlosaTipoIncumplimientoPdc");
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(id); // Se obtiene la ultima versión del proceso sancionatorio.
                ViewBag.ValorUta = Diccionario.ObtenerValorUta(DateTime.Now.Year, DateTime.Now.Month); // Se obtiene el valor en CLP de la UTA.
                ViewBag.ListadoInfraccion = SmaHelper.ObtenerInfracciones(); // Se genera un dropdownlist de los tipos de sancionatorios.
                ViewBag.ListadoClasificacion = SmaHelper.ObtenerClasificacionInfraccion(); // Se genera un dropdownlist de la clasificación de la infracción.
                ViewBag.ListadoCategoriaBeneficioEconomico = beneficioEconomicoCategoriaRepository.FetchAll(); // Se obtiene un listado de las categorías del beneficio económico.
                ViewBag.ListadoSancion = sancionRepostory.FetchAll(); // Se obtiene un listado de las sanciones de la SMA.
                ViewBag.ListadoMateriaAmbiente = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioAmbiente); // Se genera un dropdownlist de materia ambiental receptor ambiente.
                ViewBag.ListadoMateriaHumano = SmaHelper.ObtenerMateriaReceptor((byte)EnumTipoReceptorAfectado.MedioHumano); // Se genera un dropdownlist de materia ambiental receptor humano.
                ViewBag.ListadoSectorPersona = new SelectList(LibreriaBaseSma.Servicios.Persona.FetchAllSectorPersona(), "SectorPersonaId", "Nombre"); // Se genera un dropdownlist del sector de la persona.
                ViewBag.ListadoCategoriaAfectacion = categoriaAfectacionRepository.FetchAll(); // Se obtiene un listado de las categorías de afectación.
                ViewBag.ListadoActividadEconomica = SmaHelper.ObtenerActividadEconomica(); // Se genera un dropdownlist de la actividad económica.
                ViewBag.ListadoTipoPersonaTamano = LibreriaBaseSma.Servicios.Persona.FetchAllTipoPersonaTamano(); // Se genera un dropdownlist del tamaño de persona.
                ViewBag.ListadoCircunstanciaValorSeriedad = circunstanciaValorSeriedadRepository.FetchAll(); // Se obtiene un listado de las circunstancias que configuran el valor de seriedad.
                ViewBag.ListadoAccionMeta = servicioSpdc.GetAccionMetaByProcesoSancionId(id);
                if (modeloSancionRepository.Exists(id, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo sancionatorio.
                    return View(modeloSancionRepository.ResumenCompleto(id, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene un resumen del modelo sancionatorio.
                else
                    return View((ModeloSancion)procesoSancionRepository.ResumenCompleto(id)); // Se obtiene un resumen del modelo sancionatorio.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Se crea o actualiza un modelo sancionatorio asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="hdnProcesoSancion">Identificador del proceso sancionatorio.</param>
        /// <param name="hdnProceso">Flag que indica si guardar o finalizar la edición del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeterminarSancion(int hdnProcesoSancion, bool hdnProceso, FormCollection formCollection)
        {
            try
            {
                var proceso = ValidarFormularioDeterminarSancion(hdnProcesoSancion, formCollection);
                if (!proceso.Respuesta)
                {
                    TempData["Error"] = proceso.Mensaje;
                    return View("Error");
                }
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(hdnProcesoSancion);
                var existeModeloSancion = modeloSancionRepository.Exists(hdnProcesoSancion, procesoSancionVersion.ProcesoSancionVersionId);
                var modeloSancionDto = ObtenerModeloSancionatorio(hdnProcesoSancion, procesoSancionVersion.ProcesoSancionVersionId);
                ActualizarTitularModeloSancionatorio(modeloSancionDto.ModeloSancionId, formCollection);
                ActualizarHechoModeloSancionatorio(modeloSancionDto.ModeloSancionId, formCollection);
                ActualizarComponenteAfectacion(modeloSancionDto.ModeloSancionId, formCollection);
                ActualizarBeneficioEconomico(modeloSancionDto.ModeloSancionId, formCollection);
                ActualizarIncumplimientoProgramaCumplimiento(modeloSancionDto.ModeloSancionId, formCollection);
                ActualizarEstadoModeloSancionatorio(modeloSancionDto, hdnProceso, existeModeloSancion);
                if (hdnProceso)
                    return RedirectToAction("Ficha", new { id = modeloSancionDto.ProcesoSancionId });
                else
                    return RedirectToAction("DeterminarSancion", new { id = hdnProcesoSancion });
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
        /// <param name="hdnFechaNotificacionFdC">Fecha actual de notificación de formulación de cargos.</param>
        /// <param name="txtEditarFechaNotificacionFdC">Nueva fecha de notificación de formulación de cargos.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ActualizarFechaNotificacionFdC(int hdnProcesoSancion, DateTime hdnFechaNotificacionFdC, DateTime txtEditarFechaNotificacionFdC)
        {
            try
            {
                var proceso = ValidarActualizarFechaNotificacionFdC(hdnProcesoSancion, hdnFechaNotificacionFdC, txtEditarFechaNotificacionFdC); // Se validan las condiciones mínimas para realizar la acción.
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(hdnProcesoSancion); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                procesoSancionFechaRepository.Delete(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de notificación de formulación de cargos.
                procesoSancionFechaRepository.Delete(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha límite de presentación de programa de cumplimiento.
                procesoSancionFechaRepository.Delete(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha límite para presentar descargos.
                IngresarProcesoSancionFecha(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, txtEditarFechaNotificacionFdC); // Se ingresa la nueva fecha de notificación de la formulación de cargos.
                IngresarBitacoraProcesoSancion(hdnProcesoSancion, txtEditarFechaNotificacionFdC, "Notificación Formulación de Cargos", "Se modifica la fecha de la notificación de la formulación de cargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                var fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(txtEditarFechaNotificacionFdC, 10); // Se genera la fecha límite de presentación del programa de cumplimiento.
                IngresarProcesoSancionFecha(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                IngresarBitacoraProcesoSancion(hdnProcesoSancion, fechaLimitePresentacionPdC, "Fecha Límite Presentación PdC", "Se modifica la fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                var fechaLimiteDescargos = Diccionario.SumarDiaHabil(txtEditarFechaNotificacionFdC, 15); // Se genera la fecha límite de presentación de descargos.
                IngresarProcesoSancionFecha(hdnProcesoSancion, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la fecha límite de descargos.
                IngresarBitacoraProcesoSancion(hdnProcesoSancion, fechaLimiteDescargos, "Fecha Límite Descargos", "Se modifica la fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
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
        public ActionResult ConfirmaEntregaNotificacionFdC(int hdnProcesoSancion, FormCollection formCollection, HttpPostedFileBase flDocumentoNotificacionFdC)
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
                CambiarEstadoSancionatorio(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos, Convert.ToDateTime(formCollection["txtFechaNotificacionFdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                ViewBag.selTipoNotificacionPS = new SelectList(procesoSancionTipoNotificacion.GetAllActive(), "ProcesoSancionTipoNotificacionId", "GlosaTipoNotificacionFdC"); // Se cargan los tipos de notificacion.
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
        public ActionResult ConfirmaEntregaDocumentoPdc(int hdnProcesoSancion, byte rdoEntregaDocumentoPdC, FormCollection formCollection, HttpPostedFileBase flDocumentoAmpliacionPlazoPdC = null, HttpPostedFileBase flDocumentoEntregaPdC = null)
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
                        CambiarEstadoSancionatorio(procesoSancion, Convert.ToByte(formCollection["ddlTipoDocumentoAmpliacionPlazoPdc"].Trim()), Convert.ToDateTime(formCollection["txtFechaAmpliacionPlazoPdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
                        break;
                    case 2: // Entrega de documento de programa de cumplimiento.
                        IngresarProcesoSancionDocumento(procesoSancion, (byte) EnumProcesoSancionTipoDocumento.PresentaciónPdC, Convert.ToDateTime(formCollection["txtFechaEntregaPdC"].Trim()), formCollection["txtNombreEntregaPdC"].Trim(), null, null, flDocumentoEntregaPdC); // Se ingresa un nuevo registro en la tabla ProcesoSancionDocumento.
                        CambiarEstadoSancionatorio(procesoSancion, (byte)EnumProcesoSancionTipoDocumento.PresentaciónPdC, Convert.ToDateTime(formCollection["txtFechaEntregaPdC"].Trim()), formCollection); // Se cambia el estado del sancionatorio según corresponda.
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
            try
            {
                var emailList = listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct(); // Se genera una lista de correos destinatarios.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS ud. ha sido asignado(a) Instructor Titular, Instructor Suplente o Técnico del procedimiento sancionatorio <b>" + procesoSancion.ProcesoSancion.Expediente + "</b>.</p>");
                sb.Append("<p>");
                sb.Append("Como Instructor Titular ha sido asignado(a) " + Functions.CambiarPrimeraLetraMayusculaPorPalabra(procesoSancion.EncargadoSancion.Titular)  + ".<br />");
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
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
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
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.PdcEjecución:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                            {
                                (byte) EnumProcesoSancionTipoDocumento.NotificaciónAprobaciónPdC,
                                (byte) EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC,
                                (byte) EnumProcesoSancionTipoDocumento.ReiniciaSancionatorio,
                                (byte) EnumProcesoSancionTipoDocumento.PdcRefundido,
                                (byte) EnumProcesoSancionTipoDocumento.Otros
                            });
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
                        break;
                    case (byte)EnumProcesoSancionEstado.DictamenPendiente:
                        listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Otros); // Se añade el tipo de documento.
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
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        break;
                    case (byte)EnumProcesoSancionEstado.TerminoProbatorioConcluido:
                        listadoTipoDocumento.AddRange(new List<Byte>()
                        {
                            (byte) EnumProcesoSancionTipoDocumento.TérminoInvestigación,
                            (byte) EnumProcesoSancionTipoDocumento.Otros
                        });
                        if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId)) // Existe modelo de sanción asociado al sancionatorio.
                        {
                            var modeloSancion = modeloSancionRepository.Get(procesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                            if (modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado && ((procesoSancionInstructor.InstructorId == SmaSeguridad.UserId || procesoSancionInstructor.InstructorSuplenteId == SmaSeguridad.UserId) || esJefatura)) // Modelo de sanción terminado e instructores del caso.
                                listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Dictamen); // Se añade el tipo de documento.
                        }
                        break;
                    case (byte)EnumProcesoSancionEstado.TérminoInvestigación:
                        listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Otros); // Se añade el tipo de documento.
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
                    default:
                        listadoTipoDocumento.Add((byte)EnumProcesoSancionTipoDocumento.Otros);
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
        /// Método que se encarga de registrar una notificación de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionEstadoId">Identificador del estado del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoNotificacionId">Identificador del tipo de notificación.</param>
        /// <param name="fechaNotificacion">Fecha de notificación.</param>
        private void RegistrarProcesoSancionNotificacion(int procesoSancionId, byte procesoSancionEstadoId, byte procesoSancionTipoNotificacionId, DateTime fechaNotificacion)
        {
            try
            {
                IProcesoSancionNotificacion procesoSancionNotificacionRepository = new RProcesoSancionNotificacion();
                var procesoSancionNotificacion = new ProcesoSancionNotificacionDto
                {
                    ProcesoSancionId = procesoSancionId,
                    ProcesoSancionEstadoId = procesoSancionEstadoId,
                    ProcesoSancionTipoNotificacionId = procesoSancionTipoNotificacionId,
                    Fecha = fechaNotificacion,
                    EstadoRegistro = true,
                    UsuarioId = SmaSeguridad.UserId
                };
                procesoSancionNotificacionRepository.Add(procesoSancionNotificacion);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar un estado de un proceso sancionatorio al subir un documento que marque un hito en el mismo.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        /// <param name="procesoSancionTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="fechaDocumento">Fecha del documento.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void CambiarEstadoSancionatorio(ProcesoSancionDto procesoSancionDto, byte procesoSancionTipoDocumentoId, DateTime fechaDocumento, FormCollection formCollection)
        {
            try
            {
                bool actualizarSancionatorio = true; // Se declara variable que indica actualizar un proceso sancionatorio.
                DateTime fechalimite, fechaLimitePresentacionPdC, fechaLimiteDescargos; // Se declaran variables de fechas a utilizar.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                switch (procesoSancionTipoDocumentoId) // Se valida el tipo de documento.
                {
                    case (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos:
                        var fechaNotificacionFdC = fechaDocumento; // Se declara la fecha de notificación de la formulación de cargos.
                        var tipoNotificacionFdC = Convert.ToByte(formCollection["selTipoNotificacionPS"].Trim()); // Se asocia el tipo de notificación de formulación de cargos.
                        if (tipoNotificacionFdC == 2) // Notificación Carta Certificada.
                            fechaNotificacionFdC = Diccionario.SumarDiaHabil(fechaDocumento, 3); // Al ser carta certificada, se añaden 3 días habiles adicionales.
                        if(tipoNotificacionFdC == 3 || tipoNotificacionFdC == 4) // Notificación Diario oficial o Correo electronico
                            fechaNotificacionFdC = Diccionario.SumarDiaHabil(fechaDocumento, 1); // Al ser carta certificada, se añaden 3 días habiles adicionales.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, fechaNotificacionFdC); // Se ingresa la fecha de la notificación de la formulación de cargos.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaNotificacionFdC, "Notificación Formulación de Cargos", DetalleTipoNotifBitacoraSancion(tipoNotificacionFdC), true); // Se genera una bitácora en el proceso sancionatorio.
                        fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 10); // Se genera la fecha límite de presentación del programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Fecha Límite Presentación PdC", "Fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        fechaLimiteDescargos = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 15); // Se genera la fecha límite de presentación de descargos.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la fecha límite de descargos.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Fecha Límite Descargos", "Fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        var fechaLimiteDictamen = Diccionario.SumarDiaHabil(fechaNotificacionFdC, 169); // Se genera la fecha límite del dictamen al subir documento de notificacion Formulacion de Cargos
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDictamen, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDictamen); // Se ingresa la fecha límite dictamen.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDictamen, "Fecha Límite Dictamen", " Fecha límite que tiene DSC para derivar el dictamen a Fiscalía.", true); // Se genera una bitácora en el proceso sancionatorio.
                        RegistrarProcesoSancionNotificacion(procesoSancionDto.ProcesoSancionId, procesoSancionDto.ProcesoSancionEstadoId, tipoNotificacionFdC, fechaNotificacionFdC);
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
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
                        fechalimite = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                        fechaLimiteDescargos = Diccionario.SumarDiaHabil(fechalimite, 7); // Se genera la nueva fecha límite de descargos.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la nueva fecha límite.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo de Descargos", "Se amplía el plazo para que el titular presente sus descargos asociados al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Nueva Fecha Límite Descargos", "Se actualiza la fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                        var fechaLimiteActualPresentacionPdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha límite.
                        procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de fecha límite.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.AmpliaciónPlazoPresentaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de solicitud de ampliación de plazo.
                        fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(fechaLimiteActualPresentacionPdC, 5); // Se genera la nueva fecha límite de presentación del programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ampliación de Plazo Presentación de PdC", "Se amplía el plazo para que el titular presente el programa de cumplimiento asociado al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Nueva Fecha Límite Presentación PdC", "Se actualiza la fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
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
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónAprobaciónPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de la aprobación del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Fecha de Notificación Aprobación PdC", "Se sube documento que acredita el envío y recepción de la notificación de la aprobación del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                        actualizarSancionatorio = false; // No actualiza el proceso sancionatorio.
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
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.EjecuciónSatisfactoriaPdC:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.PdcEjecutado; // Se cambia el estado del proceso sancionatorio.
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.EjecuciónSatisfactoriaPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaDocumento); // Se ingresa la fecha de ejecución satisfactoria del programa de cumplimiento.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.TerminoEjecuciónProgramaCumplimiento, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaTerminoEjecucionPdC"].Trim())); // Se ingresa la fecha de termino del programa de cumplimiento.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Ejecución Satisfactoria de PdC", "Se informa a Fiscalía la ejecución satisfactoria del programa de cumplimiento, con objeto de dictar la Resolución Final correspondiente.", true); // Se genera una bitácora en el proceso sancionatorio.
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
                        GenerarMemoDerivacionDictamenFiscalia(procesoSancionDto); // Se genera el memo de derivación del dictamen.
                        EnviarCorreoElectronicoDictamen(procesoSancionDto.ProcesoSancionId); // Se envía un correo electrónico a Fiscalía informando la aprobación del programa de cumplimiento.
                        break;
                    case (byte)EnumProcesoSancionTipoDocumento.ReabreProcedimientoSuspendido:
                        procesoSancionDto.ProcesoSancionEstadoId = (byte)EnumProcesoSancionEstado.DictamenProceso;
                        procesoSancionDto.FechaRegistro = fechaDocumento; // Se asocia la fecha del documento.
                        ReiniciarHechoInstrumentoProcesoSancion(procesoSancionDto.ProcesoSancionId); // Se reinician los hechos asociados al proceso sancionatorio.
                        modeloSancionRepository.DesactivarModeloSancion(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el modelo sancionatorio en caso de existir.
                        IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.ReabreProcedimientoSuspendido, procesoSancionVersion.ProcesoSancionVersionId, procesoSancionDto.FechaRegistro); // Se ingresa la fecha del reinicio del proceso sancionatorio.
                        IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaDocumento, "Reabre Procedimiento Sancionatorio Suspendido", "Se reabre el procedimiento sancionatorio suspendido.", true); // Se genera una bitácora en el proceso sancionatorio.
                        SmaHelper.ActualizarEstadoProcesoFiscalizacion(procesoSancionDto.ProcesoSancionId, (int)EnumEstadoProcesoFiscalizacion.SancionatorioEnCurso); // Se actualiza el estado de los procesos de fiscalización asociados al proceso sancionatorio.

                        RecalcularFechaLimiteBitacora(procesoSancionDto.ProcesoSancionId, "Fecha Límite Dictamen", RecalcularFechaLimiteDictamen(procesoSancionDto.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId, (byte)EnumProcesoSancionTipoFecha.Suspensión, (byte)EnumProcesoSancionTipoFecha.ReabreProcedimientoSuspendido));// recalcula fechas limite dictamen (presentacion pdc y reinicia pdc)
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
            catch (Exception ex)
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
                procesoSancionBitacora.update(procesoSancionBitacoraDto);
            }
            catch(Exception ex)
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
                    throw new Exception("Ha ocurrido un error al bifurcar el procedimiento sancionatorio. Contacte a DGI.");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionFecha.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="procesoSancionTipoFechaId">Identificador del tipo de fecha.</param>
        /// <param name="procesoSancionVersionId">Identificador de la versión del sancionatorio.</param>
        /// <param name="fechaRegistro">Fecha a registrar.</param>
        private void IngresarProcesoSancionFecha(int procesoSancionId, byte procesoSancionTipoFechaId, int procesoSancionVersionId, DateTime fechaRegistro)
        {
            try
            {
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
        /// Método que ingresa un nuevo registro en la tabla ProcesoSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <param name="asistenciaTitular">Booleano que indica la existencia de asistencia al titular.</param>
        private void IngresarProcesoSancionProgramaCumplimiento(int procesoSancionId, int procesoSancionDocumentoId, bool asistenciaTitular)
        {
            try
            {
                IProcesoSancionProgramaCumplimiento procesoSancionProgramaCumplimientoRepository = new RProcesoSancionProgramaCumplimiento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionProgramaCumplimiento.
                var procesoSancionProgramaCumplimiento = new ProcesoSancionProgramaCumplimientoDto // Se crea una instancia del objeto ProcesoSancionProgramaCumplimientoDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    DocumentoId = procesoSancionDocumentoId, // Se asocia el identificador del documento.
                    AsistenciaTitular = asistenciaTitular, // Se asocia el flag que indica si existe asistencia al titular en el programa de cumplimiento.
                    ProcesoPublico = false, // Se asocia el flag de registro publico.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                procesoSancionProgramaCumplimientoRepository.Add(procesoSancionProgramaCumplimiento); // Se ingresa un registro en la tabla ProcesoSancionProgramaCumplimiento.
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
                if (procesoSancionProgramaCumplimiento.DocumentoId != procesoSancionDocumentoId || procesoSancionProgramaCumplimiento.AsistenciaTitular != asistenciaTitular) // Existen cambios en el registro.
                {
                    procesoSancionProgramaCumplimiento.DocumentoId = procesoSancionDocumentoId; // Se asocia el identificador del documento.
                    procesoSancionProgramaCumplimiento.AsistenciaTitular = asistenciaTitular; // Se asocia el flag que indica si existe asistencia al titular en el programa de cumplimiento.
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
            try
            {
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
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de generar un memo en formato pdf y de registrarlo en un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDto">Objeto ProcesoSancionDto.</param>
        private void GenerarMemoDerivacionDictamenFiscalia(ProcesoSancionDto procesoSancionDto)
        {
            try
            {
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                var nombreInternoDocumento = Guid.NewGuid().ToString(); // Se asocia el nombre interno que tendrá el archivo.
                var rutaDocumento = Path.Combine(pathDocumentoTemp, nombreInternoDocumento); // Se obtiene la ruta del archivo.
                var procesoSancionDirectory = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancionDto.Expediente); // Se genera el path donde se guardará el documento.
                var numeroMemo = procesoSancionDocumentoRepository.ObtenerProximoNumeroMemoDsc(); // Se obtiene el número del memo a asignar al documento.
                GenerarDocumentoMemoDictamen(procesoSancionDto.ProcesoSancionId, rutaDocumento, numeroMemo); // Se genera el memo del dictamen en formato pdf.
                var procesoSancionDocumento = new ProcesoSancionDocumentoDto // Se crea una instancia del objeto ProcesoSancionDocumentoDto.
                {
                    ProcesoSancionId = procesoSancionDto.ProcesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    ProcesoSancionTipoDocumentoId = (byte)EnumProcesoSancionTipoDocumento.MemoDsc, // Se asocia el identificador del tipo de documento.
                    ProcesoSancionVersionId = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId).ProcesoSancionVersionId, // Se asocia la versión actual del proceso sancionatorio.
                    Orden = procesoSancionDocumentoRepository.ObtenerProximoOrden(procesoSancionDto.ProcesoSancionId), // Se asocia el orden del documento.
                    FechaDocumento = DateTime.Today, // Se asocia la fecha del documento.
                    Nombre = "MEMO DERIVACIÓN DICTAMEN A SUPERINTENDENTE", // Se asocia el nombre del documento.
                    Numero = numeroMemo, // Se asocia el número del documento.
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
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                if (!IonicZip.ComprimirArchivo(rutaDocumento, nombreInternoDocumento, procesoSancionDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = String.Format("Ha ocurrido un error al comprimir el archivo {0}.", procesoSancionDocumento.Nombre); // Se asigna un mensaje de error personalizado.
                    throw new Exception(TempData["Error"].ToString()); // Se genera una excepción con un mensaje personalizado del error.
                }
                procesoSancionDocumentoRepository.Add(procesoSancionDocumento); // Se ingresa un registro en la tabla ProcesoSancionDocumento.
            }
            catch (Exception)
            {
                throw;
            }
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
                var descripcion = String.Format("Se ha subido el dictamen asociado al proceso sancionatorio {0}, por lo que ha sido derivado a la División de Fiscalía. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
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
        /// Método que genera el memo derivación DSC a Fiscalia entrega Dictamen.
        /// TODO: Hay que cambiar dicha función a la que se dispuso en liberria base sma.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="rutaDocumento">Ruta del documento a generar.</param>
        /// <param name="numeroMemo">Número del memo.</param>
        public void GenerarDocumentoMemoDictamen(int procesoSancionId, string rutaDocumento, short numeroMemo)
        {
            try
            {
                #region Declaración de Variables
                var rutaLogoSma = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "logoSMA_memo.png"); // Se obtiene la ruta de la imagen del logo de la sma.
                var rutaLogoGobierno = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "logo-gob_memo.png"); // Se obtiene la ruta de la imagen del logo del gobierno.
                var rutaLogoTimbre = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["RutaImagenes"]), "sello-enviado-dsc.png"); // Se obtiene la ruta de la imagen del logo de timbre enviado.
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
                PdfWriter.GetInstance(documentoMemo, new FileStream(rutaDocumento, FileMode.Create)); // Se crea la instancia del documento.
                documentoMemo.Open(); // Se abre el documento.
                #endregion

                #region Logo Sma
                Image logoSma = Image.GetInstance(rutaLogoSma); // Se crea la instancia de la imagen.
                logoSma.SetAbsolutePosition(40, ((procesoSancion.Personas.Count > 1) ? 735 : 685)); // Se define la posición del logo.
                logoSma.ScaleToFit(65, 65); // Se define el tamaño del logo
                documentoMemo.Add(logoSma); // Se ingresa el logo al documento.
                #endregion

                #region Cabecera
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                Paragraph logoSma_1 = new Paragraph(new Chunk("Superintendencia", verdana));
                logoSma_1.IndentationLeft = 80;
                logoSma_1.Leading = 7;
                documentoMemo.Add(logoSma_1); // Se añade el párrafo al documento.
                Paragraph logoSma_2 = new Paragraph(new Chunk("del Medio Ambiente", verdana));
                logoSma_2.IndentationLeft = 80;
                logoSma_2.Leading = 12;
                documentoMemo.Add(logoSma_2); // Se añade el párrafo al documento.
                Paragraph logoSma_3 = new Paragraph(new Chunk("Gobierno de Chile", verdana));
                logoSma_3.IndentationLeft = 80;
                logoSma_3.Leading = 12;
                documentoMemo.Add(logoSma_3); // Se añade el párrafo al documento.
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                #endregion

                #region Logo Gobierno
                Image logoGob = Image.GetInstance(rutaLogoGobierno); // Se crea la instancia de la imagen.
                logoGob.SetAbsolutePosition(511, ((procesoSancion.Personas.Count > 1) ? 735 : 685)); // Se define la posición del logo.
                logoGob.ScaleToFit(60, 60); // Se define el tamaño del logo
                documentoMemo.Add(logoGob); // Se ingresa el logo al documento.
                #endregion

                #region Título
                Paragraph titulo = new Paragraph(new Chunk(" MEMORANDUM D.S.C. - Dictamen Nº " + String.Format("{0} / {1}", numeroMemo, DateTime.Today.Year), arial));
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
                cell4.AddElement(new Paragraph(new Chunk("FISCAL INSTRUCTOR(A)", arialNegrita)));
                cell4.AddElement(new Paragraph(new Chunk("DIVISIÓN DE SANCIÓN Y CUMPLIMIENTO", arialNegrita)));
                cell4.HorizontalAlignment = 0; // Se define el alineamiento a la izquierda.
                cell4.PaddingTop = 4f; // Se define el padding top de la celda.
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
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                #endregion

                #region Cuerpo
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
                            unidadFiscalizable = listadoUnidadFiscalizable[0].Nombre;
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
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                #endregion

                #region Logo Timbre
                Image logoTimbre = Image.GetInstance(rutaLogoTimbre); // Se crea la instancia de la imagen.
                logoTimbre.SetAbsolutePosition(260, ((procesoSancion.Personas.Count > 1) ? 218 : 290)); // Se define la posición del logo.
                logoTimbre.ScaleToFit(80, 80); // Se define el tamaño del logo
                documentoMemo.Add(logoTimbre); // Se ingresa el logo al documento.
                #endregion

                #region Tabla Firma
                if (procesoSancion.Personas.Count > 1)
                {
                    documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                    documentoMemo.Add(new Paragraph(" ")); // Se añade un salto de línea.
                }
                PdfPTable firma = new PdfPTable(1); // Se genera una tabla con 1 columna.
                firma.TotalWidth = 300f; // Se define el ancho de la tabla.
                firma.LockedWidth = true; // Para que tome el cambio anterior.

                PdfPCell cellfirma1 = new PdfPCell(new Paragraph(new Chunk(ObtenerNombreInstructorMemoDictamen(procesoSancion.EncargadoSancion).ToUpper(), arialNormal)));
                cellfirma1.HorizontalAlignment = 50; // Se define el alineamiento al centro.
                cellfirma1.PaddingTop = 4f; // Se define el padding top de la celda.
                cellfirma1.PaddingBottom = 5f; // Se define el padding bottom de la celda.
                cellfirma1.Border = 0;
                cellfirma1.HorizontalAlignment = Element.ALIGN_CENTER;
                firma.AddCell(cellfirma1); // Se añade la celda a la tabla.

                PdfPCell cellfirma2 = new PdfPCell(new Paragraph(new Chunk("FISCAL INSTRUCTOR(A)", arialNormal)));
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
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a fiscalía de la derivación de un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoDictamen(int procesoSancionId)
        {
            const string subject = "Derivación de Procedimiento Sancionatorio a Fiscalía - SIPROS";
            var sb = new StringBuilder();
            try
            {
                var procesoSancion = procesoSancionRepository.Resumen(procesoSancionId); // Se obtiene un resumen de un proceso sancionatorio.
                sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
                sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
                sb.Append("<p>Desde SIPROS se comunica que se ha subido el dictamen a un procedimiento sancionatorio, por lo que ha sido derivado a la División de Fiscalía. ");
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
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de publicar en SNIFA los procesos de fiscalización asociados a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="resumenProcesoSancion">Objeto DatoProcesoSancion.</param>
        private void PublicarProcesoFiscalizacion(DatoProcesoSancion resumenProcesoSancion)
        {
            try
            {
                ISisfa sisfaRepository = new RSisfa(); // Se crea una instancia al repositorio del servicio Sisfa.
                if (resumenProcesoSancion.Antecedentes.Any(a => a.Tipo.Equals("DFZ"))) // Existen procesos de fiscalización asociados al sancionatorio.
                    foreach (var procesoFiscalizacion in resumenProcesoSancion.Antecedentes.Where(a => a.Tipo.Equals("DFZ"))) // Se recorre el listado.
                        if (!procesoFiscalizacion.ProcesoPublico) // No está publicado.
                        {
                            var proceso = sisfaRepository.PublicarProcesoFiscalizacion(procesoFiscalizacion.AntecedenteId, SmaSeguridad.UserId); // Se publica el proceso de fiscalización.
                            if (!proceso.Respuesta) // Ocurrió un error.
                            {
                                TempData["Error"] = proceso.Mensaje; // Se asocia el mensaje de error del servicio.
                                throw new Exception(proceso.Mensaje); // Se levanta la excepción.
                            }
                        }
            }
            catch (Exception)
            {
                throw;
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
                            if ((procesoSancionDocumento.ProcesoSancionTipoDocumentoId == (byte) EnumProcesoSancionTipoDocumento.Dictamen)) // Documento es Dictamen.
                            {
                                if (procesoSancionDocumento.Reservado == false) // Dictamen ya no es reservado.
                                {
                                    if (procesoSancionDocumento.ProcesoPublico == false) // Documento no publicado.
                                    {
                                        procesoSancionDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                                        procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                                        procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                                        IngresarHistorialPublicacionDocumento(procesoSancionDocumento.ProcesoSancionDocumentoId); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
                                    }
                                }
                            }
                            else // Caso contrario.
                            {
                                if (procesoSancionDocumento.ProcesoPublico == false) // Documento no publicado.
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
                        if (procesoSancionDocumento.ProcesoPublico == false) // Documento no publicado.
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
            try
            {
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
                sb.Append("<p>Para revisar la información publicada en SNIFA ingrese al siguiente <a href='http://snifa.sma.gob.cl/v2/Sancionatorio'>link</a>.</p>");
                sb.Append("<p>Saludos Cordiales, SMA.</p></td></tr>");
                sb.Append("<tr><td><table border='0' cellpadding='0' cellspacing='0' width='100%'><tr><td width='260' valign='top'>");
                sb.Append("<table border='0' cellpadding='0' cellspacing='0' width='100%'><tr></tr></table></td><td style='font-size: 0; line-height: 0;' width='20'>&nbsp;");
                sb.Append("</td><td width='260' valign='top'><table border='0' cellpadding='0' cellspacing='0' width='100%'></table></td></tr></table></td></tr>");
                var to = SmaHelper.ObtenerCorreoJefatura(); // Se obtienen los destinatarios del correo electrónico.
                var cc = string.Join(",", listadoUsuario.Where(u => u.Email != null).Select(u => u.Email).Distinct()); // Se asocian los destinatarios que se copian en el correo.
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
                IEliminar eliminarRepository = new REliminar(); // Se crea una instancia al repositorio de funciones próximas a eliminar.
                sb.Append("<p>Se añaden los siguientes antecedentes al procedimiento sancionatorio:</p>");
                if (denunciaId != null && denunciaId.Count > 0) // Existen denuncias que se agregaron.
                {
                    var stringDenuncia = string.Empty; // Se declara variable de las denuncias.
                    foreach (var item in denunciaId) // Se recorre el listado.
                    {
                        var denuncia = eliminarRepository.GetDenunciaById(item); // Se obtiene la información de la denuncia.
                        stringDenuncia += String.Format("{0},", denuncia.Expediente);
                    }
                    sb.Append(String.Format("<p>- Denuncias: {0}.</p>", stringDenuncia.Substring(0, stringDenuncia.Length - 1))); // Se añade el listado de denuncias.
                }
                if (fiscalizacionId != null && fiscalizacionId.Count > 0) // Existen procesos de fiscalización que se agregaron.
                {
                    var stringProcesoFiscalizacion = string.Empty; // Se declara variable de los procesos de fiscalización.
                    foreach (var item in fiscalizacionId) // Se recorre el listado.
                    {
                        var procesoFiscalizacion = eliminarRepository.GetProcesoFiscalizacionById(item); // Se obtiene la información del proceso de fiscalización.
                        stringProcesoFiscalizacion += String.Format("{0},", procesoFiscalizacion.Expediente);
                    }
                    sb.Append(String.Format("<p>- Procesos de Fiscalización: {0}.</p>", stringProcesoFiscalizacion.Substring(0, stringProcesoFiscalizacion.Length - 1))); // Se añade el listado de los procesos de fiscalización.
                }
                if (medidaProvisionalId != null && medidaProvisionalId.Count > 0) // Existen medidas provisionales que se agregaron.
                {
                    var stringMedidaProvisional = string.Empty; // Se declara variable de las medidas provisionales.
                    foreach (var item in medidaProvisionalId) // Se recorre el listado.
                    {
                        var medidaProvisional = eliminarRepository.GetMedidaProvisionalById(item); // Se obtiene la información de la medida provisional.
                        stringMedidaProvisional += String.Format("{0},", medidaProvisional.Expediente);
                    }
                    sb.Append(String.Format("<p>- Medidas Provisionales: {0}.</p>", stringMedidaProvisional.Substring(0, stringMedidaProvisional.Length - 1))); // Se añade el listado de las medidas provisionales.
                }
                if (reporteSeguimientoId != null && reporteSeguimientoId.Count > 0) // Existen medidas provisionales que se agregaron.
                {
                    var stringReporteSeguimiento = string.Empty; // Se declara variable de los Reporte Seguimiento.
                    foreach (var item in reporteSeguimientoId) // Se recorre el listado.
                    {
                        var reporteSeguimiento = eliminarRepository.GetReporteSeguimientoById(item); // Se obtiene la información de la medida provisional.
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
                        proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento[i].FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
        /// Se desactivan todos los registros del proceso sancionatorio (Fechas, encargados físcalía, etc).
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
        /// Se actualiza un registro de la tabla ProcesoSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarProcesoSancion(int procesoSancionId, FormCollection formCollection)
        {
            try
            {
                var procesoSancionDto = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                procesoSancionDto.ProcesoSancionEstadoId = (byte) EnumProcesoSancionEstado.FormulaciónDeCargos; // Se asocia el estado del proceso sancionatorio.
                procesoSancionDto.FechaRegistro = ObtenerFechaReformulacionCargos(formCollection); // Se asocia la fecha de reformulación de cargos.
                procesoSancionDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                procesoSancionRepository.Update(procesoSancionDto); // Se actualiza un registro de la tabla ProcesoSancion.
            }
            catch (Exception)
            {
                throw;
            }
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
            try
            {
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
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de enviar un correo electrónico informando a DFZ la actualización de un programa de cumplimiento determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void EnviarCorreoElectronicoPdcRefundido(int procesoSancionId)
        {
            var sb = new StringBuilder();
            try
            {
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
                var bcc = Functions.ObtenerCorreoDesarrolladorSistema(); // Se obtienen los destinatarios con copia oculta del correo electrónico.
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, cc, bcc); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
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
            try
            {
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
                Functions.EnviarCorreoElectronico(subject, sb.ToString(), to, null, null); // Se envía el correo electrónico.
            }
            catch (Exception)
            {
                throw;
            }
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
                        ViewBag.AsistenciaTitular = procesoSancionProgramaCumplimientoRepository.GetByProcesoSancionId(procesoSancionId).AsistenciaTitular;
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
        private Proceso ValidarFormularioEditarDocumento(int procesoSancionDocumentoId, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.
                var procesoSancionDocumento = procesoSancionDocumentoRepository.GetById(procesoSancionDocumentoId); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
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
                        proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancionDto.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                switch (Convert.ToByte(formCollection["ddlTipoDocumento"].Trim())) // Se valida el tipo de documento.
                {
                    case (byte)EnumProcesoSancionTipoDocumento.FormulaciónCargos:
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId))) // La fecha de formulación de cargos es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de formulación de cargos.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha de formulación de cargos.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Formulación de Cargos", "Se modifica la fecha de la formulación de cargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                            procesoSancionDto.FechaInicio = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()); // Se actualiza la fecha de inicio del procedimiento sancionatorio.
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
                    case (byte)EnumProcesoSancionTipoDocumento.NotificaciónFormulaciónCargos:
                        var fechaNotificacionFdC = Convert.ToDateTime(procesoSancionFechaRepository.ObtenerFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId)); // Se obtiene la fecha de notificación de formulación de cargos.
                        if (Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()) != fechaNotificacionFdC) // La fecha de notificación es distinta a la registrada en el sistema.
                        {
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de notificación de formulación de cargos.
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha límite de presentación de programa de cumplimiento.
                            procesoSancionFechaRepository.Delete(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, SmaSeguridad.UserId); // Se desactiva el registro actual de la fecha límite para presentar descargos.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.NotificaciónFormulaciónCargos, procesoSancionVersion.ProcesoSancionVersionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim())); // Se ingresa la nueva fecha de notificación de la formulación de cargos.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Notificación Formulación de Cargos", "Se modifica la fecha de la notificación de la formulación de cargos.", true); // Se genera una bitácora en el proceso sancionatorio.
                            var fechaLimitePresentacionPdC = Diccionario.SumarDiaHabil(Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), 10); // Se genera la fecha límite de presentación del programa de cumplimiento.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímitePresentacionPdC, procesoSancionVersion.ProcesoSancionVersionId, fechaLimitePresentacionPdC); // Se ingresa la fecha límite de presentación de pdc.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimitePresentacionPdC, "Fecha Límite Presentación PdC", "Se modifica la fecha límite que tiene el titular para presentar el programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
                            var fechaLimiteDescargos = Diccionario.SumarDiaHabil(Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), 15); // Se genera la fecha límite de presentación de descargos.
                            IngresarProcesoSancionFecha(procesoSancionDto.ProcesoSancionId, (byte)EnumProcesoSancionTipoFecha.FechaLímiteDescargos, procesoSancionVersion.ProcesoSancionVersionId, fechaLimiteDescargos); // Se ingresa la fecha límite de descargos.
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, fechaLimiteDescargos, "Fecha Límite Descargos", "Se modifica la fecha límite que tiene el titular para presentar sus descargos.", true); // Se genera una bitácora en el proceso sancionatorio.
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
                            IngresarBitacoraProcesoSancion(procesoSancionDto.ProcesoSancionId, Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), "Presentación de PdC", "Se modifica la fecha de la presentación del programa de cumplimiento.", true); // Se genera una bitácora en el proceso sancionatorio.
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
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que válida las condiciones mínimos para generar un modelo sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        private Proceso ValidarAccesoDeterminarSancion(int procesoSancionId)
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
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                var procesoSancionVersion = procesoSancionVersionRepository.GetByProcesoSancionId(procesoSancion.ProcesoSancionId); // Se obtiene un registro de la tabla ProcesoSancionVersion.
                var modeloSancion = modeloSancionRepository.Get(procesoSancion.ProcesoSancionId, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                if (modeloSancion != null && modeloSancion.ModeloSancionEstadoId == (byte)EnumModeloSancionEstado.Terminado) // Se valida el estado de termino del modelo sancionatorio.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El estado del modelo sancionatorio no es válido para ejecutar la funcionalidad (ya que se encuentra terminado), por lo que no es posible visualizar la página.";
                    return proceso;
                }
                var listadoEstadoPosible = new List<byte>() { (byte)EnumProcesoSancionEstado.DictamenPendiente, (byte)EnumProcesoSancionEstado.DictamenProceso, (byte)EnumProcesoSancionEstado.TérminoInvestigación, (byte)EnumProcesoSancionEstado.TerminoProbatorioConcluido }; // Se genera un listado de estados que permiten ejecutar dicha funcionalidad.
                if (modeloSancion == null && !listadoEstadoPosible.Contains(procesoSancion.ProcesoSancionEstadoId) && SmaHelper.ObtenerListadoEstadoDsc().Contains(procesoSancion.ProcesoSancionEstadoId)) // Se valida el estado del proceso sancionatorio. // TODO: se añaden los estados de fiscalía para los casos viejos que pasaron a fiscalía sin el modelo.
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El estado del procedimiento sancionatorio no es válido para ejecutar la funcionalidad, por lo que no es posible visualizar la página.";
                    return proceso;
                }
                // TODO: se añade la siguiente condición de la resolución sancionatoria para los casos viejos que pasaron a fiscalía sin el modelo.
                /*var procesoSancionFecha = procesoSancionFechaRepository.Get(procesoSancionId, (byte) EnumProcesoSancionTipoFecha.Dictamen, procesoSancionVersion.ProcesoSancionVersionId); // Se obtiene la fecha del dictamen.
                if (!SmaHelper.ObtenerListadoEstadoDsc().Contains(procesoSancion.ProcesoSancionEstadoId) && (procesoSancionFecha != null && Convert.ToDateTime(procesoSancionFecha.FechaRegistro) >= new DateTime(2018, 03, 22)))
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "El estado del procedimiento sancionatorio no es válido para ejecutar la funcionalidad, por lo que no es posible visualizar la página.";
                    return proceso;
                }*/

                /******************************************** Eliminar proximamente ************************************************************/
                IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona();
                if (procesoSancionPersonaRepository.FetchAll(procesoSancionId).Count > 1)
                {
                    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                    proceso.Mensaje = "Ha ocurrido un error al cargar la página. Si el problema persiste, contacte a DGI.";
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
        /// Función que válida las condiciones mínimos para generar un modelo sancionatorio.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Proceso ValidarFormularioDeterminarSancion(int procesoSancionId, FormCollection formCollection)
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
                //if (string.IsNullOrEmpty(formCollection["qwerty"])) // Se valida el nombre del documento.
                //{
                //    proceso.Respuesta = false; // Se cambia el flag al encontrar un error que imposibilita continuar.
                //    proceso.Mensaje = "Se debe escribir obligatoriamente el nombre del documento.";
                //    return proceso;
                //}
                return proceso;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Se obtiene o genera un registro de la tabla ModeloSancion.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionVersionId">Identificador de la tabla ProcesoSancionVersion.</param>
        /// <returns></returns>
        private ModeloSancionDto ObtenerModeloSancionatorio(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                ModeloSancionDto modeloSancionDto = new ModeloSancionDto(); // Se crea una instancia del objeto ModeloSancionDto.
                if (modeloSancionRepository.Exists(procesoSancionId, procesoSancionVersionId)) // Se valida si existe ya un modelo sancionatorio.
                    return modeloSancionRepository.Get(procesoSancionId, procesoSancionVersionId); // Se obtiene un registro de la tabla ModeloSancion.
                else // Caso contrario.
                {
                    modeloSancionDto = new ModeloSancionDto // Se crea una instancia del objeto ModeloSancionDto.
                    {
                        ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                        ProcesoSancionVersionId = procesoSancionVersionId, // Se asocia el identificador de la versión del proceso sancionatorio.
                        ModeloSancionEstadoId = (byte)EnumModeloSancionEstado.Nuevo, // Se asocia el estado inicial del modelo sancionatorio.
                        Version = 1, // Se asocia la versión inicial del modelo sancionatorio.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                    };
                    modeloSancionDto = modeloSancionRepository.Add(modeloSancionDto); // Se ingresa un nuevo registro en la tabla ModeloSancion.
                    return modeloSancionDto; // Retorna el objeto ingresado a la base de datos.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza la información de los titulares asociados a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarTitularModeloSancionatorio(int modeloSancionId, FormCollection formCollection)
        {
            try
            {
                IModeloSancionPersona modeloSancionPersonaRepository = new RModeloSancionPersona(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersona.
                var hdnPersona = (int[])formCollection.GetValue("hdnPersona").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona.
                var ddlTipoPersonaTamano = (byte[])formCollection.GetValue("ddlTipoPersonaTamano").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador tipo de tamaño.
                var ddlSectorPersona = (byte[])formCollection.GetValue("ddlSectorPersona").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador del sector de la persona.
                var txtFactorTamanoEconomico = ((string[])formCollection.GetValue("txtFactorTamanoEconomico").ConvertTo(typeof(string[]))).Select(x => x.Replace(".", ",")).Select(decimal.Parse).ToArray(); // Se genera un arreglo de decimal del porcentaje del factor de tamaño económico del titular.
                var txtTasaDescuento = ((string[])formCollection.GetValue("txtTasaDescuento").ConvertTo(typeof(string[]))).Select(x => x.Replace(".", ",")).Select(decimal.Parse).ToArray(); // Se genera un arreglo de decimal de la tasa de descuento asociada al titular.
                for (int i = 0; i < hdnPersona.Length; i++) // Se recorre el arreglo del identificador de persona.
                {
                    var modeloSancionPersona = modeloSancionPersonaRepository.Get(modeloSancionId, hdnPersona[i]); // Se obtiene un registro de la tabla ModeloSancionPersona.
                    if (modeloSancionPersona == null) // No existe registro.
                        modeloSancionPersona = new ModeloSancionPersonaDto // Se crea una instancia del objeto ModeloSancionPersona.
                        {
                            ModeloSancionId = modeloSancionId, // Se asocia el identificador del modelo sancionatorio.
                            PersonaId = hdnPersona[i], // Se asocia el identificador de la persona.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        };
                    if ((modeloSancionPersona.ModeloSancionPersonaId == 0) || ((modeloSancionPersona.SectorPersonaId != ddlSectorPersona[i]) || (modeloSancionPersona.TipoPersonaTamanoId != ddlTipoPersonaTamano[i]) || (modeloSancionPersona.PctFactorTamañoEconomico != (txtFactorTamanoEconomico[i] / 100)) || (modeloSancionPersona.PctTasaDescuento != (txtTasaDescuento[i] / 100)))) // Se ha modificado algún registro del formulario de la persona.
                    {
                        modeloSancionPersona.TipoPersonaTamanoId = ddlTipoPersonaTamano[i]; // Se asocia el tamaño de la persona.
                        modeloSancionPersona.SectorPersonaId = ddlSectorPersona[i]; // Se asocia el identificador del sector de la persona.
                        modeloSancionPersona.PctFactorTamañoEconomico = (txtFactorTamanoEconomico[i] / 100); // Se asocia el porcentaje del factor del tamaño económico.
                        modeloSancionPersona.PctTasaDescuento = (txtTasaDescuento[i] / 100); // Se asocia la tasa de descuento aplicada al titular.
                        modeloSancionPersona.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        modeloSancionPersona.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        if (modeloSancionPersona.ModeloSancionPersonaId > 0) // Existe el registro.
                            modeloSancionPersona = modeloSancionPersonaRepository.Update(modeloSancionPersona); // Se actualiza un registro de la tabla ModeloSancionPersona.
                        else // Caso contrario.
                            modeloSancionPersona = modeloSancionPersonaRepository.Add(modeloSancionPersona); // Se ingresa un nuevo registro en la tabla ModeloSancionPersona.
                    }
                    ActualizarModeloSancionPersonaActividadEconomica(modeloSancionPersona.ModeloSancionPersonaId, (i + 1), formCollection); // Se actualiza un registro de la tabla ModeloSancionPersonaActividadEconomica.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar un registro en la tabla ModeloSancionPersonaActividadEconomica.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="numero">Número del titular.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarModeloSancionPersonaActividadEconomica(int modeloSancionPersonaId, int numero, FormCollection formCollection)
        {
            try
            {
                IModeloSancionPersonaActividadEconomica modeloSancionPersonaActividadEconomicaRepository = new RModeloSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersonaActividadEconomica.
                var nombreDropDownList = String.Format("ddlActividadEconomica_{0}", numero); // Se obtiene el nombre del input donde se registraron las actividades económicas del titular.
                var ddlActividadEconomica = !string.IsNullOrEmpty(formCollection[nombreDropDownList]) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador de la actividad económica.
                if (ddlActividadEconomica != null) // Existe el registro.
                {
                    var listadoActividadEconomicaAsociado = modeloSancionPersonaActividadEconomicaRepository.FetchAll(modeloSancionPersonaId); // Se obtienen todas las actividades económicas asociadas a la persona.
                    AgregarRelacionModeloPersonaActividadEconomica(modeloSancionPersonaId, listadoActividadEconomicaAsociado, ddlActividadEconomica); // Se agrega la relación de la persona con las actividades económicas.
                    EliminarRelacionModeloPersonaActividadEconomica(modeloSancionPersonaId, listadoActividadEconomicaAsociado, ddlActividadEconomica); // Se elimina la relación de la persona con la actividades económicas.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de agregar una relación de una o más actividades económicas asociadas a una persona de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="listadoActividadEconomicaAsociado">Listado de actividad económica asociado a una persona de un modelo sancionatorio determinado.</param>
        /// <param name="actividadEconomicaSeleccionado">Listado de la actividad económica seleccionado en el formulario.</param>
        private void AgregarRelacionModeloPersonaActividadEconomica(int modeloSancionPersonaId, IList<ModeloSancionPersonaActividadEconomicaDto> listadoActividadEconomicaAsociado, byte[] actividadEconomicaSeleccionado)
        {
            try
            {
                IModeloSancionPersonaActividadEconomica modeloSancionPersonaActividadEconomicaRepository = new RModeloSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersonaActividadEconomica.
                var listadoActividadEconomica = actividadEconomicaSeleccionado.Except(listadoActividadEconomicaAsociado.Select(l => l.ActividadEconomicaSubCategoriaId)).ToList(); // Se obtiene las actividades económicas a asociar a la persona.
                if (listadoActividadEconomica.Any()) // Existe algun registro.
                {
                    foreach (var item in listadoActividadEconomica) // Se recorre el listado.
                    {
                        var modeloSancionPersonaActividadEconomica = new ModeloSancionPersonaActividadEconomicaDto // Se crea una instancia del objeto ModeloSancionPersonaActividadEconomicaDto.
                        {
                            ModeloSancionPersonaId = modeloSancionPersonaId, // Se asocia el identificador de la tabla ModeloSancionPersona.
                            ActividadEconomicaSubCategoriaId = item, // Se asocia la subcategoría de la actividad económica de la persona.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                        };
                        modeloSancionPersonaActividadEconomicaRepository.Add(modeloSancionPersonaActividadEconomica); // Se ingresa un nuevo registro en la tabla ModeloSancionPersonaActividadEconomica.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de eliminar la relación de una o más actividades económicas asociadas a una persona de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        /// <param name="listadoActividadEconomicaAsociado">Listado de actividad económica asociado a una persona de un proceso sancionatorio determinado.</param>
        /// <param name="actividadEconomicaSeleccionado">Listado de la actividad económica seleccionado en el formulario.</param>
        private void EliminarRelacionModeloPersonaActividadEconomica(int modeloSancionPersonaId, IList<ModeloSancionPersonaActividadEconomicaDto> listadoActividadEconomicaAsociado, byte[] actividadEconomicaSeleccionado)
        {
            try
            {
                IModeloSancionPersonaActividadEconomica modeloSancionPersonaActividadEconomicaRepository = new RModeloSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersonaActividadEconomica.
                var eliminarListadoActividadEconomica = listadoActividadEconomicaAsociado.Select(l => l.ActividadEconomicaSubCategoriaId).Except(actividadEconomicaSeleccionado).ToList(); // Se obtiene un listado de actividades económicas a eliminar.
                if (eliminarListadoActividadEconomica.Any()) // Existe algun registro.
                {
                    foreach (var item in eliminarListadoActividadEconomica) // Se recorre el listado.
                    {
                        var modeloSancionPersonaActividadEconomica = modeloSancionPersonaActividadEconomicaRepository.Get(modeloSancionPersonaId, item); // Se obtiene un registro de la tabla ModeloSancionPersonaActividadEconomica.
                        modeloSancionPersonaActividadEconomica.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        modeloSancionPersonaActividadEconomica.EstadoRegistroId = false; // Se asocia el flag de registro inactivo.
                        modeloSancionPersonaActividadEconomica.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        modeloSancionPersonaActividadEconomicaRepository.Update(modeloSancionPersonaActividadEconomica); // Se actualiza un registro de la tabla ModeloSancionPersonaActividadEconomica.
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar las infracciones a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarHechoModeloSancionatorio(int modeloSancionId, FormCollection formCollection)
        {
            try
            {
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho();
                var posInstrumentoSmaId = 0; // Se declara variable que se utilizará para la pocisión de los instrumentos.
                var hdnHechoId = (int[])formCollection.GetValue("hdnHechoId").ConvertTo(typeof(int[]));
                var hdnProcesoSancionHechoId = (int[])formCollection.GetValue("hdnProcesoSancionHechoId").ConvertTo(typeof(int[]));
                var hdnNumero = (byte[])formCollection.GetValue("hdnNumero").ConvertTo(typeof(byte[]));
                var ddlTipoHecho = (!string.IsNullOrEmpty(formCollection["ddlTipoHecho"])) ? (byte[])formCollection.GetValue("ddlTipoHecho").ConvertTo(typeof(byte[])) : null;
                var txtDetalle = (string[])formCollection.GetValue("txtDetalle").ConvertTo(typeof(string[]));
                var ddlInfraccion = (byte[])formCollection.GetValue("ddlInfraccion").ConvertTo(typeof(byte[]));
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[]));
                var ddlSancion = (byte[])formCollection.GetValue("ddlSancion").ConvertTo(typeof(byte[]));
                var txtDetalleSancion = (string[])formCollection.GetValue("txtDetalleSancion").ConvertTo(typeof(string[]));
                var hdnInstrumentoSmaId = (int[])formCollection.GetValue("hdnInstrumentoSmaId").ConvertTo(typeof(int[]));
                var hdnCantidadInstrumento = (int[])formCollection.GetValue("hdnCantidadInstrumento").ConvertTo(typeof(int[]));
                modeloSancionHechoRepository.Delete(modeloSancionId, hdnHechoId, SmaSeguridad.UserId);
                for (var i = 0; i < hdnHechoId.Length; i++)
                {
                    var modeloSancionHecho = RegistrarModeloSancionHecho(modeloSancionId, hdnHechoId[i], hdnProcesoSancionHechoId[i], ((ddlTipoHecho != null) ? ddlTipoHecho[i] : (byte?)null), ddlInfraccion[i], ddlClasificacion[i], ddlSancion[i], hdnNumero[i], txtDetalle[i], txtDetalleSancion[i], formCollection);
                    posInstrumentoSmaId = RegistrarModeloSancionHechoInstrumento(modeloSancionHecho.ModeloSancionHechoId, hdnInstrumentoSmaId, hdnCantidadInstrumento[i], posInstrumentoSmaId);
                    RegistrarModeloSancionHechoCuerpoReceptor(modeloSancionHecho.ModeloSancionHechoId, ddlClasificacion[i], hdnNumero[i], formCollection);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar o actualizar un hecho asociado a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="modeloSancionHechoId">Identificador del hecho.</param>
        /// <param name="procesoSancionHechoId">Identificador del hecho asociado al proceso sancionatorio.</param>
        /// <param name="tipoHechoId">Identificador del tipo de hecho.</param>
        /// <param name="infraccionId">Identificador de la infracción.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="sancionId">Identificador de la sanción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="detalle">Detalle del hecho.</param>
        /// <param name="detalleSancion">Detalle de la sanción.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private ModeloSancionHechoDto RegistrarModeloSancionHecho(int modeloSancionId, int modeloSancionHechoId, int procesoSancionHechoId, byte? tipoHechoId, byte infraccionId, byte clasificacionInfraccionId, byte sancionId, byte numero, string detalle, string detalleSancion, FormCollection formCollection)
        {
            try
            {
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho();
                var modeloSancionHecho = new ModeloSancionHechoDto();
                if (modeloSancionHechoId > 0)
                {
                    if (modeloSancionHechoRepository.Exists(modeloSancionHechoId))
                        modeloSancionHecho = modeloSancionHechoRepository.GetById(modeloSancionHechoId);
                    else
                        modeloSancionHecho = new ModeloSancionHechoDto();
                }
                else
                    modeloSancionHecho = new ModeloSancionHechoDto();
                modeloSancionHecho.ModeloSancionId = modeloSancionId;
                modeloSancionHecho.ProcesoSancionHechoId = procesoSancionHechoId;
                modeloSancionHecho.TipoHechoId = (tipoHechoId != null) ? Convert.ToByte(tipoHechoId) : (byte?)null;
                modeloSancionHecho.SancionId = sancionId;
                modeloSancionHecho.InfraccionId = infraccionId;
                modeloSancionHecho.ClasificacionInfraccionId = clasificacionInfraccionId;
                modeloSancionHecho.Numero = numero;
                modeloSancionHecho.Detalle = detalle.Trim();
                modeloSancionHecho.DetalleSancion = (sancionId != (byte) EnumSancion.MultaEnUta) ? detalleSancion : null;
                modeloSancionHecho.MontoUta = (sancionId == (byte)EnumSancion.MultaEnUta) ? CalcularMultaUtaHecho(modeloSancionId, (numero-1), formCollection) : (double?)null;
                modeloSancionHecho.FechaRegistro = DateTime.Now;
                modeloSancionHecho.EstadoRegistroId = true;
                modeloSancionHecho.UsuarioId = SmaSeguridad.UserId;
                if (modeloSancionHecho.ModeloSancionHechoId > 0)
                    modeloSancionHecho = modeloSancionHechoRepository.Update(modeloSancionHecho);
                else
                    modeloSancionHecho = modeloSancionHechoRepository.Add(modeloSancionHecho);
                return modeloSancionHecho;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un instrumento a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador del hecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <param name="cantidadInstrumento">Cantidad de instrumentos asociados al hecho.</param>
        /// <param name="posInstrumentoSmaId">Posición del arreglo de instrumentos.</param>
        private Int32 RegistrarModeloSancionHechoInstrumento(int modeloSancionHechoId, int[] instrumentoSmaId, int cantidadInstrumento, int posInstrumentoSmaId)
        {
            try
            {
                IModeloSancionHechoInstrumento modeloSancionHechoInstrumentoRepository = new RModeloSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ModeloSancionHechoInstrumento.
                var listadoInstrumentoSma = new List<int>(); // Se declara un listado de entero que registrará los instrumentos del hecho.
                for (var j = 0; j < cantidadInstrumento; j++) // Se recorre el listado.
                {
                    if (!modeloSancionHechoInstrumentoRepository.Exists(modeloSancionHechoId, instrumentoSmaId[posInstrumentoSmaId])) // No existe el registro.
                    {
                        var modeloSancionHechoInstrumento = new ModeloSancionHechoInstrumentoDto // Se crea una instancia del objeto ModeloSancionHechoInstrumentoDto.
                        {
                            ModeloSancionHechoId = modeloSancionHechoId, // Se asocia el identificador del hecho.
                            InstrumentoSmaId = instrumentoSmaId[posInstrumentoSmaId], // Se asocia el indentificador del instrumento.
                            FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                            EstadoRegistroId = true, // Se asocia el flag de registro activo.
                            UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                        };
                        modeloSancionHechoInstrumentoRepository.Add(modeloSancionHechoInstrumento); // Se ingresa un nuevo registro en la tabla ModeloSancionHechoInstrumento.
                    }
                    listadoInstrumentoSma.Add(instrumentoSmaId[posInstrumentoSmaId]); // Se añade al listado el instrumento.
                    posInstrumentoSmaId++; // Se incrementa la posición del instrumento.
                }
                modeloSancionHechoInstrumentoRepository.Delete(modeloSancionHechoId, listadoInstrumentoSma, SmaSeguridad.UserId); // Se eliminan los instrumentos que no vienen en el formulario.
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
        /// <param name="modeloSancionHechoId">Identificador del hecho.</param>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="numero">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarModeloSancionHechoCuerpoReceptor(int modeloSancionHechoId, byte clasificacionInfraccionId, int numero, FormCollection formCollection)
        {
            try
            {
                var cuerpoReceptor = new byte[] { 1, 2, 8, 9/*, 16*/ };
                var nombreDropDownList = String.Format("ddlCuerpoReceptor{0}", numero); // Se obtiene el nombre del input donde se registraron los cuerpos receptores del hecho.
                IModeloSancionHechoMateriaReceptor modeloSancionHechoMateriaReceptorRepository = new RModeloSancionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla ModeloSancionHechoMateriaReceptor.
                if (cuerpoReceptor.Contains(clasificacionInfraccionId)) // La clasificación de la infracción incluye cuerpo receptor.
                {
                    var ddlCuerpoReceptor = !string.IsNullOrEmpty(nombreDropDownList) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador del cuerpo receptor.
                    if (ddlCuerpoReceptor != null) // Existe el registro.
                    {
                        modeloSancionHechoMateriaReceptorRepository.Delete(modeloSancionHechoId, ddlCuerpoReceptor, SmaSeguridad.UserId); // Se eliminan los cuerpos receptores que no vienen en el formulario.
                        foreach (var item in ddlCuerpoReceptor) // Se recorre el listado.
                        {
                            if (!modeloSancionHechoMateriaReceptorRepository.Exists(modeloSancionHechoId, item)) // No existe el registro.
                            {
                                var procesoSancionHechoMateriaReceptor = new ModeloSancionHechoMateriaReceptorDto // Se crea una instancia del objeto ModeloSancionHechoMateriaReceptorDto.
                                {
                                    ModeloSancionHechoId = modeloSancionHechoId, // Se asocia el identificador del hecho.
                                    MateriaAmbientalReceptorId = item, // Se asocia el indentificador del cuerpo receptor.
                                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                                    UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                                };
                                modeloSancionHechoMateriaReceptorRepository.Add(procesoSancionHechoMateriaReceptor); // Se ingresa un nuevo registro en la tabla ModeloSancionHechoMateriaReceptor.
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
        /// Método que se encarga de ingresar el componente de afectación de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarComponenteAfectacion(int modeloSancionId, FormCollection formCollection)
        {
            try
            {
                IModeloSancionPersona modeloSancionPersonaRepository = new RModeloSancionPersona(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersona.
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho(); // Se crea una instancia al repositorio de la tabla ModeloSancionHecho.
                var listadoPersona = modeloSancionPersonaRepository.FetchAll(modeloSancionId); // Se obtiene un listado de las personas asociadas al modelo sancionatorio.
                var listadoHecho = modeloSancionHechoRepository.FetchAll(modeloSancionId); // Se obtiene un listado de los hechos del modelo sancionatorio.
                var ddlHechoPersonaId = (int[])formCollection.GetValue("ddlHechoPersonaId").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona asociada a cada hecho.
                var ddlCategoriaAfectacion = (string[])formCollection.GetValue("ddlCategoriaAfectacion").ConvertTo(typeof(string[])); // Se genera un arreglo de string del identificador de la categoría de afectación.
                var txtPuntajeSeriedad = (string[])formCollection.GetValue("txtPuntajeSeriedad").ConvertTo(typeof(string[])); // Se genera un arreglo de string del puntaje de seriedad.
                var txtFundamentacion = (string[])formCollection.GetValue("txtFundamentacion").ConvertTo(typeof(string[])); // Se genera un arreglo de string de la fundamentación del hecho.
                var txtCooperacionEficaz = (string[])formCollection.GetValue("txtCooperacionEficaz").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a cooperación eficaz.
                var txtMedidaCorrectiva = (string[])formCollection.GetValue("txtMedidaCorrectiva").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a medida correctiva.
                var txtAutodenuncia = (string[])formCollection.GetValue("txtAutodenuncia").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a autodenuncia.
                var txtIrrepConductaAnterior = (string[])formCollection.GetValue("txtIrrepConductaAnterior").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a irreprochable conducta anterior.
                var txtGradoParticipacion = (string[])formCollection.GetValue("txtGradoParticipacion").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a grado de participación.
                var txtOtroDisminucion = (string[])formCollection.GetValue("txtOtroDisminucion").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a irreprochable conducta anterior.
                var txtConductaAnteriorNegativa = (string[])formCollection.GetValue("txtConductaAnteriorNegativa").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a conducta anterior negativa.
                var txtObstaculizacionProcedimiento = (string[])formCollection.GetValue("txtObstaculizacionProcedimiento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a obstaculización del procedimiento.
                var txtIntencionalidad = (string[])formCollection.GetValue("txtIntencionalidad").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a intencionalidad.
                var txtOtroIncremento = (string[])formCollection.GetValue("txtOtroIncremento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a otro incremento.
                for (var i = 0; i < listadoHecho.Count; i++) // Se recorre el listado.
                {
                    if (listadoHecho[i].SancionId == (byte) EnumSancion.Absolución) // La sanción corresponde a una absolución.
                        continue;
                    var totalFactorDisminucion = CalcularTotalFactorDisminucion(txtCooperacionEficaz[i], txtMedidaCorrectiva[i], txtAutodenuncia[i], txtIrrepConductaAnterior[i], txtGradoParticipacion[i], txtOtroDisminucion[i]); // Se calcula el total de factor de disminución.
                    var totalFactorIncremento = CalcularTotalFactorIncremento(txtConductaAnteriorNegativa[i], txtObstaculizacionProcedimiento[i], txtIntencionalidad[i], txtOtroIncremento[i]); // Se calcula el total de factor de incremento.
                    var factorTamañoEconomico = Convert.ToDecimal(listadoPersona.Where(p => p.PersonaId == ddlHechoPersonaId[i]).Select(p => p.PctFactorTamañoEconomico).FirstOrDefault()); // Obtiene el porcentaje de factor de tamaño económico de la persona.
                    var modeloSancionComponenteAfectacion = RegistrarModeloSancionComponenteAfectacion(listadoHecho[i].ModeloSancionHechoId, Convert.ToByte(ddlCategoriaAfectacion[i]), Convert.ToDouble(txtPuntajeSeriedad[i].Replace(".", ",")), txtFundamentacion[i], totalFactorIncremento, totalFactorDisminucion, factorTamañoEconomico); // Se registra el componente de afectación.
                    RegistrarModeloSancionComponenteAfectacionCircunstancia(modeloSancionComponenteAfectacion.ModeloSancionComponenteAfectacionId, listadoHecho[i].Numero, formCollection); // Se ingresan/modifican las cincunstancias que configuran el valor de seriedad.
                    RegistrarModeloSancionFactorDisminucion(modeloSancionComponenteAfectacion.ModeloSancionComponenteAfectacionId, Convert.ToDecimal(txtCooperacionEficaz[i].Replace(".", ",")), Convert.ToDecimal(txtMedidaCorrectiva[i].Replace(".", ",")), Convert.ToDecimal(txtAutodenuncia[i].Replace(".", ",")), Convert.ToDecimal(txtIrrepConductaAnterior[i].Replace(".", ",")), Convert.ToDecimal(txtGradoParticipacion[i].Replace(".", ",")), Convert.ToDecimal(txtOtroDisminucion[i].Replace(".", ",")), totalFactorDisminucion); // Se registra el factor de disminución de la categoría de afectación.
                    RegistrarModeloSancionFactorIncremento(modeloSancionComponenteAfectacion.ModeloSancionComponenteAfectacionId, Convert.ToDecimal(txtConductaAnteriorNegativa[i].Replace(".", ",")), Convert.ToDecimal(txtObstaculizacionProcedimiento[i].Replace(".", ",")), Convert.ToDecimal(txtIntencionalidad[i].Replace(".", ",")), Convert.ToDecimal(txtOtroIncremento[i].Replace(".", ",")), totalFactorIncremento); // Se registra el factor de incremento de la categoría de afectación.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular el tota del factor de disminución.
        /// </summary>
        /// <param name="cooperacionEficaz">Porcentaje de cooperación eficaz.</param>
        /// <param name="medidaCorrectiva">Porcentaje de medida correctiva.</param>
        /// <param name="autodenuncia">Porcentaje de autodenuncia.</param>
        /// <param name="irrepConductaAnterior">Porcentaje de irreprochable conducta anterior.</param>
        /// <param name="gradoParticipacion">Porcentaje de grado de participación.</param>
        /// <param name="otroDisminucion">Porcentaje de otros disminución.</param>
        /// <returns></returns>
        private Decimal CalcularTotalFactorDisminucion(string cooperacionEficaz, string medidaCorrectiva, string autodenuncia, string irrepConductaAnterior, string gradoParticipacion, string otroDisminucion)
        {
            try
            {
                var totalFactorDisminucion = Convert.ToDecimal(cooperacionEficaz.Replace(".", ",")) + Convert.ToDecimal(medidaCorrectiva.Replace(".", ",")) + Convert.ToDecimal(autodenuncia.Replace(".", ",")) + Convert.ToDecimal(irrepConductaAnterior.Replace(".", ",")) + Convert.ToDecimal(gradoParticipacion.Replace(".", ",")) + Convert.ToDecimal(otroDisminucion.Replace(".", ",")); // Se calcula el total de factor de disminución.
                return (totalFactorDisminucion <= 50) ? totalFactorDisminucion : 50; // Se valida el valor máximo del factor de disminución.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular el tota del factor de incremento.
        /// </summary>
        /// <param name="conductaAnteriorNegativa">Porcentaje de conducta anterior negativa.</param>
        /// <param name="obstaculizacionProcedimiento">Porcentaje de obstaculización del procedimiento.</param>
        /// <param name="intencionalidad">Porcentaje de intencionalidad.</param>
        /// <param name="otroIncremento">Porcentaje de otros incrementos.</param>
        /// <returns></returns>
        private Decimal CalcularTotalFactorIncremento(string conductaAnteriorNegativa, string obstaculizacionProcedimiento, string intencionalidad, string otroIncremento)
        {
            try
            {
                var totalFactorIncremento = Convert.ToDecimal(conductaAnteriorNegativa.Replace(".", ",")) + Convert.ToDecimal(obstaculizacionProcedimiento.Replace(".", ",")) + Convert.ToDecimal(intencionalidad.Replace(".", ",")) + Convert.ToDecimal(otroIncremento.Replace(".", ",")); // Se calcula el total de factor de incremento.
                return (totalFactorIncremento <= 100) ? totalFactorIncremento : 100; // Se valida el valor máximo del factor de incremento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de validar y calcular el valor de seriedad.
        /// </summary>
        /// <param name="categoriaAfectacionId">Identificador de la categoría de afectación.</param>
        /// <param name="puntajeSeriedad">Puntaje de seriedad.</param>
        /// <returns></returns>
        private Double DeterminarValorSeriedad(byte categoriaAfectacionId, double puntajeSeriedad)
        {
            try
            {
                double valorSeriedad = 0;
                switch (categoriaAfectacionId)
                {
                    case 1: // Categoría 1.
                        if (puntajeSeriedad >= 1 && puntajeSeriedad <= 15)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 0.827586207, 0.172413793);
                        break;
                    case 2: // Categoría 2.
                        if (puntajeSeriedad >= 15 && puntajeSeriedad <= 30)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 0.827586207, 0.172413793);
                        else if (puntajeSeriedad >= 30 && puntajeSeriedad <= 40)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 2.5, -50);
                        else if (puntajeSeriedad >= 40 && puntajeSeriedad <= 50)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 7.5, -250);
                        else if (puntajeSeriedad >= 50 && puntajeSeriedad <= 60)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 12.5, -500);
                        else if (puntajeSeriedad >= 60 && puntajeSeriedad <= 70)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 25, -1250);
                        break;
                    case 3: // Categoría 3.
                        if (puntajeSeriedad >= 70 && puntajeSeriedad <= 80)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 50, -3000);
                        else if (puntajeSeriedad >= 80 && puntajeSeriedad <= 87)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 142.8571429, -10428.57143);
                        else if (puntajeSeriedad >= 87 && puntajeSeriedad <= 91)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 250, -19750);
                        else if (puntajeSeriedad >= 91 && puntajeSeriedad <= 94)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 333.3333333, -27333.33333);
                        else if (puntajeSeriedad >= 94 && puntajeSeriedad <= 96)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 500, -43000);
                        else if (puntajeSeriedad >= 96 && puntajeSeriedad <= 98)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 1000, -91000);
                        else if (puntajeSeriedad >= 98 && puntajeSeriedad <= 100)
                            valorSeriedad = CalcularValorSeriedad(puntajeSeriedad, 1500, -140000);
                        break;
                }
                return valorSeriedad;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que calcula el valor de seriedad.
        /// </summary>
        /// <param name="puntajeSeriedad">Puntaje de seriedad</param>
        /// <param name="m">Pendiente de la recta.</param>
        /// <param name="n">Ordenada en el origen.</param>
        /// <returns></returns>
        private Double CalcularValorSeriedad(double puntajeSeriedad, double m, double n)
        {
            try
            {
                return ((puntajeSeriedad * m) + n);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular el componente de afectación de una infracción determinada.
        /// </summary>
        /// <param name="valorSeriedad">Valor de Seriedad</param>
        /// <param name="factorIncremento">Total de factores de incremento.</param>
        /// <param name="factorDisminucion">Total de factores de disminución.</param>
        /// <param name="tamañoEconomico">Factor de tamaño económico del titular.</param>
        /// <returns></returns>
        private Double CalcularComponenteAfectacion(double valorSeriedad, decimal factorIncremento, decimal factorDisminucion, decimal tamañoEconomico)
        {
            try
            {
                var componenteAfectacion = ((valorSeriedad * (1 + Convert.ToDouble(factorIncremento / 100) - (Convert.ToDouble(factorDisminucion / 100)))) * Convert.ToDouble(tamañoEconomico));
                return (componenteAfectacion < 0.5 ? 0.5 : componenteAfectacion);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Se ingresa o modifica un registro en la tabla ModeloSancionComponenteAfectacion.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador del hecho.</param>
        /// <param name="categoriaAfectacionId">Identificador de la categoría de afectación.</param>
        /// <param name="puntajeSeriedad">Puntaje de seriedad.</param>
        /// <param name="fundamentacion">Fundamentación del valor de seriedad.</param>
        /// <param name="totalFactorIncremento">Total del factor de incremento.</param>
        /// <param name="totalFactorDisminucion">Total del factor de disminución.</param>
        /// <param name="factorTamañoEconomico">Factor de tamaño económico.</param>
        /// <returns></returns>
        private ModeloSancionComponenteAfectacionDto RegistrarModeloSancionComponenteAfectacion(int modeloSancionHechoId, byte categoriaAfectacionId, double puntajeSeriedad, string fundamentacion, decimal totalFactorIncremento, decimal totalFactorDisminucion, decimal factorTamañoEconomico)
        {
            try
            {
                IModeloSancionComponenteAfectacion modeloSancionComponenteAfectacionRepository = new RModeloSancionComponenteAfectacion(); // Se crea una instancia al repositorio de la tabla ModeloSancionComponenteAfectacion.
                var modeloSancionComponenteAfectacion = new ModeloSancionComponenteAfectacionDto(); // Se genera una instancia del objeto ModeloSancionHechoDto.
                if (modeloSancionComponenteAfectacionRepository.ExistsByModeloSancionHechoId(modeloSancionHechoId)) // Se valida si existe ya un un registro asociado al hecho.
                    modeloSancionComponenteAfectacion = modeloSancionComponenteAfectacionRepository.GetByModeloSancionHechoId(modeloSancionHechoId); // Se obtiene un registro de la tabla ModeloSancionComponenteAfectacion.
                else
                    modeloSancionComponenteAfectacion = new ModeloSancionComponenteAfectacionDto // Se crea una instancia del objeto ModeloSancionComponenteAfectacionDto.
                    {
                        ModeloSancionHechoId = modeloSancionHechoId, // Se asocia el identificador del hecho del modelo sancionatorio.
                    };
                var valorSeriedad = DeterminarValorSeriedad(categoriaAfectacionId, puntajeSeriedad); // Se calcula el valor de seriedad.
                modeloSancionComponenteAfectacion.CategoriaAfectacionId = categoriaAfectacionId; // Se asocia el identificador de la categoría de afectación.
                modeloSancionComponenteAfectacion.PuntajeSeriedad = puntajeSeriedad; // Se asocia el puntaje de seriedad.
                modeloSancionComponenteAfectacion.ValorSeriedad = valorSeriedad; // Se asocia el valor de seriedad.
                modeloSancionComponenteAfectacion.Fundamentacion = fundamentacion; // Se asocia la fudamentación.
                modeloSancionComponenteAfectacion.MontoUta = CalcularComponenteAfectacion(valorSeriedad, totalFactorIncremento, totalFactorDisminucion, factorTamañoEconomico); // Se asocia el componente de afectación de la infracción.
                modeloSancionComponenteAfectacion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionComponenteAfectacion.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                modeloSancionComponenteAfectacion.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (modeloSancionComponenteAfectacion.ModeloSancionComponenteAfectacionId > 0) // Existe el registro.
                    modeloSancionComponenteAfectacionRepository.Update(modeloSancionComponenteAfectacion); // Se actualiza un registo de la tabla ModeloSancionComponenteAfectacion.
                else // Caso contrario.
                    modeloSancionComponenteAfectacion = modeloSancionComponenteAfectacionRepository.Add(modeloSancionComponenteAfectacion); // Se ingresa un nuevo registo en la tabla ModeloSancionComponenteAfectacion.
                return modeloSancionComponenteAfectacion; // Retorna el objeto.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar las circustancias que configuran el valor de seriedad a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="numeroHecho">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarModeloSancionComponenteAfectacionCircunstancia(int modeloSancionComponenteAfectacionId, int numeroHecho, FormCollection formCollection)
        {
            try
            {
                IModeloSancionComponenteAfectacionCircunstancia modeloSancionComponenteAfectacionCircunstanciaRepository = new RModeloSancionComponenteAfectacionCircunstancia(); // Se crea una instancia al repositorio de la tabla ModeloSancionComponenteAfectacionCircunstancia.
                var nombreDropDownList = String.Format("ddlCircunstanciaValorSeriedad_{0}", numeroHecho); // Se obtiene el nombre del input donde se registraron las circunstancias del valor de seriedad del hecho.
                var ddlCircunstanciaValorSeriedad = (!string.IsNullOrEmpty(formCollection[nombreDropDownList])) ? (byte[])formCollection.GetValue(nombreDropDownList).ConvertTo(typeof(byte[])) : null; // Se genera un arreglo de byte del identificador de las circunstancias del valor de seriedad.
                if (ddlCircunstanciaValorSeriedad != null && ddlCircunstanciaValorSeriedad.Any()) // Existe el registro.
                {
                    modeloSancionComponenteAfectacionCircunstanciaRepository.Delete(modeloSancionComponenteAfectacionId, ddlCircunstanciaValorSeriedad, SmaSeguridad.UserId); // Se eliminan las circunstancias del valor de seriedad que no vienen en el formulario.
                    foreach (var item in ddlCircunstanciaValorSeriedad) // Se recorre el listado.
                    {
                        if (!modeloSancionComponenteAfectacionCircunstanciaRepository.Exists(modeloSancionComponenteAfectacionId, item)) // No existe el registro.
                        {
                            var modeloSancionComponenteAfectacionCircunstancia = new ModeloSancionComponenteAfectacionCircunstanciaDto // Se crea una instancia del objeto ModeloSancionComponenteAfectacionCircunstanciaDto.
                            {
                                ModeloSancionComponenteAfectacionId = modeloSancionComponenteAfectacionId, // Se asocia el identificador del componente de afectación.
                                CircunstanciaValorSeriedadId = item, // Se asocia el indentificador de la circunstancia del valor de seriedad.
                                FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                                EstadoRegistroId = true, // Se asocia el flag de registro activo.
                                UsuarioId = SmaSeguridad.UserId, // Se asocia el id del usuario que realizó la acción.
                            };
                            modeloSancionComponenteAfectacionCircunstanciaRepository.Add(modeloSancionComponenteAfectacionCircunstancia); // Se ingresa un nuevo registro en la tabla ModeloSancionComponenteAfectacionCircunstancia.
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
        /// Se ingresa o modifica un registro en la tabla ModeloSancionFactorDisminucion.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="cooperacionEficaz">Porcentaje de cooperación eficaz.</param>
        /// <param name="medidaCorrectiva">Porcentaje de medida correctiva.</param>
        /// <param name="autodenuncia">Porcentaje de autodenuncia.</param>
        /// <param name="irrepConductaAnterior">Porcentaje de irreprochable conducta anterior.</param>
        /// <param name="gradoParticipacion">Porcentaje de grado de participación.</param>
        /// <param name="otroDisminucion">Porcentaje de otros disminución.</param>
        /// <param name="totalFactorDisminucion">Porcentaje total de factor de disminución.</param>
        private void RegistrarModeloSancionFactorDisminucion(int modeloSancionComponenteAfectacionId, decimal cooperacionEficaz, decimal medidaCorrectiva, decimal autodenuncia, decimal irrepConductaAnterior, decimal gradoParticipacion, decimal otroDisminucion, decimal totalFactorDisminucion)
        {
            try
            {
                IModeloSancionFactorDisminucion modeloSancionFactorDisminucionRepository = new RModeloSancionFactorDisminucion(); // Se crea una instancia al repositorio de la tabla ModeloSancionFactorDisminucion.
                var modeloSancionFactorDisminucion = new ModeloSancionFactorDisminucionDto(); // Se genera una instancia del objeto ModeloSancionFactorDisminucionDto.
                if (modeloSancionFactorDisminucionRepository.ExistsByModeloSancionComponenteAfectacionId(modeloSancionComponenteAfectacionId)) // Se valida si existe ya un un registro asociado.
                    modeloSancionFactorDisminucion = modeloSancionFactorDisminucionRepository.GetByModeloSancionComponenteAfectacionId(modeloSancionComponenteAfectacionId); // Se obtiene un registro de la tabla ModeloSancionFactorDisminucion.
                else
                    modeloSancionFactorDisminucion = new ModeloSancionFactorDisminucionDto // Se crea una instancia del objeto ModeloSancionFactorDisminucionDto.
                    {
                        ModeloSancionComponenteAfectacionId = modeloSancionComponenteAfectacionId, // Se asocia el identificador del componente de afectación.
                    };
                modeloSancionFactorDisminucion.PctCooperacionEficaz = (cooperacionEficaz / 100); // Se asocia el porcentaje de cooperación eficaz.
                modeloSancionFactorDisminucion.PctMedidaCorrectiva = (medidaCorrectiva / 100); // Se asocia el porcentaje de medida correctiva.
                modeloSancionFactorDisminucion.PctAutodenuncia = (autodenuncia / 100); // Se asocia el porcentaje de autodenuncia.
                modeloSancionFactorDisminucion.PctIrrepConductaAnterior = (irrepConductaAnterior / 100); // Se asocia el porcentaje de irreprochable conducta anterior
                modeloSancionFactorDisminucion.PctGradoParticipacion = (gradoParticipacion / 100); // Se asocia el porcentaje de grado de participación.
                modeloSancionFactorDisminucion.PctOtrosDisminucion = (otroDisminucion / 100); // Se asocia el porcentaje de otros disminución.
                modeloSancionFactorDisminucion.PctTotal = (totalFactorDisminucion / 100); // Se asocia el porcentaje total del factor de disminución.
                modeloSancionFactorDisminucion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionFactorDisminucion.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                modeloSancionFactorDisminucion.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (modeloSancionFactorDisminucion.ModeloSancionFactorDisminucionId > 0) // Existe el registro.
                    modeloSancionFactorDisminucionRepository.Update(modeloSancionFactorDisminucion); // Se actualiza un registo de la tabla ModeloSancionFactorDisminucion.
                else // Caso contrario.
                    modeloSancionFactorDisminucionRepository.Add(modeloSancionFactorDisminucion); // Se ingresa un nuevo registo en la tabla ModeloSancionFactorDisminucion.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Se ingresa o modifica un registro en la tabla ModeloSancionFactorIncremento.
        /// </summary>
        /// <param name="modeloSancionComponenteAfectacionId">Identificador de la tabla ModeloSancionComponenteAfectacion.</param>
        /// <param name="conductaAnteriorNegativa">Porcentaje de conducta anterior negativa.</param>
        /// <param name="obstaculizacionProcedimiento">Porcentaje de obstaculización del procedimiento.</param>
        /// <param name="intencionalidad">Porcentaje de intencionalidad.</param>
        /// <param name="otroIncremento">Porcentaje de otros incrementos.</param>
        /// <param name="totalFactorIncremento">Porcentaje total del factor de incremento.</param>
        private void RegistrarModeloSancionFactorIncremento(int modeloSancionComponenteAfectacionId, decimal conductaAnteriorNegativa, decimal obstaculizacionProcedimiento, decimal intencionalidad, decimal otroIncremento, decimal totalFactorIncremento)
        {
            try
            {
                IModeloSancionFactorIncremento modeloSancionFactorIncrementoRepository = new RModeloSancionFactorIncremento(); // Se crea una instancia al repositorio de la tabla ModeloSancionFactorIncremento.
                var modeloSancionFactorIncremento = new ModeloSancionFactorIncrementoDto(); // Se genera una instancia del objeto ModeloSancionFactorIncrementoDto.
                if (modeloSancionFactorIncrementoRepository.ExistsByModeloSancionComponenteAfectacionId(modeloSancionComponenteAfectacionId)) // Se valida si existe ya un un registro asociado.
                    modeloSancionFactorIncremento = modeloSancionFactorIncrementoRepository.GetByModeloSancionComponenteAfectacionId(modeloSancionComponenteAfectacionId); // Se obtiene un registro de la tabla ModeloSancionFactorIncremento.
                else
                    modeloSancionFactorIncremento = new ModeloSancionFactorIncrementoDto // Se crea una instancia del objeto ModeloSancionFactorIncrementoDto.
                    {
                        ModeloSancionComponenteAfectacionId = modeloSancionComponenteAfectacionId, // Se asocia el identificador del componente de afectación.
                    };
                modeloSancionFactorIncremento.PctConductaAnteriorNegativa = (conductaAnteriorNegativa / 100); // Se asocia el porcentaje de conducta anterior negativa.
                modeloSancionFactorIncremento.PctObstaculizacionProcedimiento = (obstaculizacionProcedimiento / 100); // Se asocia el porcentaje de obstaculización del procedimiento.
                modeloSancionFactorIncremento.PctIntencionalidad = (intencionalidad / 100); // Se asocia el porcentaje de intencionalidad.
                modeloSancionFactorIncremento.PctOtrosIncremento = (otroIncremento / 100); // Se asocia el porcentaje de otros incrementos.
                modeloSancionFactorIncremento.PctTotal = (totalFactorIncremento / 100); // Se asocia el porcentaje total del factor de incremento.
                modeloSancionFactorIncremento.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionFactorIncremento.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                modeloSancionFactorIncremento.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (modeloSancionFactorIncremento.ModeloSancionFactorIncrementoId > 0) // Existe el registro.
                    modeloSancionFactorIncrementoRepository.Update(modeloSancionFactorIncremento); // Se actualiza un registo de la tabla ModeloSancionFactorIncremento.
                else // Caso contrario.
                    modeloSancionFactorIncrementoRepository.Add(modeloSancionFactorIncremento); // Se ingresa un nuevo registo en la tabla ModeloSancionFactorIncremento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar el beneficio económico de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarBeneficioEconomico(int modeloSancionId, FormCollection formCollection)
        {
            try
            {
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho(); // Se crea una instancia al repositorio de la tabla ModeloSancionHecho.
                var listadoHecho = modeloSancionHechoRepository.FetchAll(modeloSancionId); // Se obtiene un listado de los hechos del modelo sancionatorio.
                var ddlBeneficioEconomico = (string[])formCollection.GetValue("ddlBeneficioEconomico").ConvertTo(typeof(string[])); // Se genera un arreglo de string del identificador de la categoría del beneficio económico.
                for (var i = 0; i < listadoHecho.Count; i++) // Se recorre el listado.
                {
                    if (listadoHecho[i].SancionId == (byte) EnumSancion.Absolución) // La sanción corresponde a una absolución.
                    {
                        DesactivarBeneficioEconomico(listadoHecho[i].ModeloSancionHechoId); // Se desactiva el beneficio económico (si tuviese).
                        continue;
                    }
                    RegistrarModeloSancionBeneficioEconomico(listadoHecho[i].ModeloSancionHechoId, Convert.ToByte(ddlBeneficioEconomico[i]), listadoHecho[i].Numero, formCollection); // Se registra el beneficio económico asociado al hecho.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva el beneficio ecoómico asociado a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        private void DesactivarBeneficioEconomico(int modeloSancionHechoId)
        {
            try
            {
                IModeloSancionBeneficioEconomico modeloSancionBeneficioEconomicoRepository = new RModeloSancionBeneficioEconomico(); // Se crea una instancia al repositorio de la tabla ModeloSancionBeneficioEconomico.
                modeloSancionBeneficioEconomicoRepository.Delete(modeloSancionHechoId); // Se elimina el beneficio económico asociado al hecho.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar el beneficio económico de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="beneficioEconomicoCategoriaId">Identificador de la tabla BeneficioEconomicoCategoria.</param>
        /// <param name="numeroHecho">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarModeloSancionBeneficioEconomico(int modeloSancionHechoId, byte beneficioEconomicoCategoriaId, int numeroHecho, FormCollection formCollection)
        {
            try
            {
                IModeloSancionBeneficioEconomico modeloSancionBeneficioEconomicoRepository = new RModeloSancionBeneficioEconomico(); // Se crea una instancia al repositorio de la tabla ModeloSancionBeneficioEconomico.
                var modeloSancionBeneficioEconomico = new ModeloSancionBeneficioEconomicoDto(); // Se genera una instancia del objeto ModeloSancionBeneficioEconomicoDto.
                if (modeloSancionBeneficioEconomicoRepository.ExistsByModeloSancionHechoId(modeloSancionHechoId)) // Se valida si existe ya un un registro asociado al hecho.
                    modeloSancionBeneficioEconomico = modeloSancionBeneficioEconomicoRepository.GetByModeloSancionHechoId(modeloSancionHechoId); // Se obtiene un registro de la tabla ModeloSancionBeneficioEconomico.
                else
                    modeloSancionBeneficioEconomico = new ModeloSancionBeneficioEconomicoDto // Se crea una instancia del objeto ModeloSancionBeneficioEconomicoDto.
                    {
                        ModeloSancionHechoId = modeloSancionHechoId // Se asocia el identificador del hecho del modelo sancionatorio.
                    };
                modeloSancionBeneficioEconomico.BeneficioEconomicoCategoriaId = beneficioEconomicoCategoriaId; // Se asocia el identificador de la categoría del beneficio económico.
                modeloSancionBeneficioEconomico.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionBeneficioEconomico.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                modeloSancionBeneficioEconomico.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                if (beneficioEconomicoCategoriaId != (byte)EnumBeneficioEconomicoCategoria.SiConfigura) // No se registra el beneficio económico.
                {
                    modeloSancionBeneficioEconomico.MontoUta = (double?)null; // Se setea a nulo el monto del beneficio económico al no configurarse.
                    if (modeloSancionBeneficioEconomico.ModeloSancionBeneficioEconomicoId > 0) // Existe el registro.
                    {
                        EliminarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomico.ModeloSancionBeneficioEconomicoId); // Se eliminar los costos y ganancias asociadas al beneficio económico del hecho.
                        modeloSancionBeneficioEconomicoRepository.Update(modeloSancionBeneficioEconomico); // Se actualiza un registro de la tabla ModeloSancionBeneficioEconomico.
                    }
                    else
                        modeloSancionBeneficioEconomicoRepository.Add(modeloSancionBeneficioEconomico); // Se ingresa un nuevo registro en la tabla ModeloSancionBeneficioEconomico.
                }
                else // Caso contrario.
                {
                    modeloSancionBeneficioEconomico.MontoUta = CalcularBeneficioEconomicoHecho((numeroHecho - 1), formCollection); // Se setea a nulo el monto del beneficio económico al no configurarse.
                    if (modeloSancionBeneficioEconomico.ModeloSancionBeneficioEconomicoId > 0) // Existe el registro.
                        modeloSancionBeneficioEconomico = modeloSancionBeneficioEconomicoRepository.Update(modeloSancionBeneficioEconomico); // Se actualiza un registro de la tabla ModeloSancionBeneficioEconomico.
                    else
                        modeloSancionBeneficioEconomico = modeloSancionBeneficioEconomicoRepository.Add(modeloSancionBeneficioEconomico); // Se ingresa un nuevo registro en la tabla ModeloSancionBeneficioEconomico.
                    RegistrarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomico.ModeloSancionBeneficioEconomicoId, numeroHecho, formCollection); // Se registra el detalle del beneficio económico.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de eliminar los costos y ganancias asociadas al beneficio económico de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        private void EliminarModeloSancionBeneficioEconomicoDetalle(int modeloSancionBeneficioEconomicoId)
        {
            try
            {
                IModeloSancionBeneficioEconomicoDetalle modeloSancionBeneficioEconomicoDetalleRepository = new RModeloSancionBeneficioEconomicoDetalle(); // Se crea una instancia al repositorio de la tabla ModeloSancionBeneficioEconomico.
                modeloSancionBeneficioEconomicoDetalleRepository.Delete(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.CostoEvitado); // Se elimina el costo evitado del beneficio económico.
                modeloSancionBeneficioEconomicoDetalleRepository.Delete(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.CostoRetrasado); // Se elimina el costo retrasado del beneficio económico.
                modeloSancionBeneficioEconomicoDetalleRepository.Delete(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.GananciaIlicitaAnticipada); // Se elimina la ganancia ilicita anticipada del beneficio económico.
                modeloSancionBeneficioEconomicoDetalleRepository.Delete(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.GananciaIlicitaAdicional); // Se elimina la ganancia ilicita adicional del beneficio económico.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar el detalle beneficio económico de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="numeroHecho">Número del hecho.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void RegistrarModeloSancionBeneficioEconomicoDetalle(int modeloSancionBeneficioEconomicoId, int numeroHecho, FormCollection formCollection)
        {
            try
            {
                var txtMotivoCostoEvitado = (string[])formCollection.GetValue("txtMotivoCostoEvitado").ConvertTo(typeof(string[])); // Se genera un arreglo de string del motivo del costo evitado.
                var txtMultaCostoEvitado = (string[])formCollection.GetValue("txtMultaCostoEvitado").ConvertTo(typeof(string[])); // Se genera un arreglo de string del costo evitado en UTA.
                var txtMotivoCostoRetrasado = (string[])formCollection.GetValue("txtMotivoCostoRetrasado").ConvertTo(typeof(string[])); // Se genera un arreglo de string del motivo del costo retrasado.
                var txtMultaCostoRetrasado = (string[])formCollection.GetValue("txtMultaCostoRetrasado").ConvertTo(typeof(string[])); // Se genera un arreglo de string del costo retrasado en UTA.
                var txtMotivoGananciaAnticipada = (string[])formCollection.GetValue("txtMotivoGananciaAnticipada").ConvertTo(typeof(string[])); // Se genera un arreglo de string del motivo de la ganancia anticipada.
                var txtMultaGananciaAnticipada = (string[])formCollection.GetValue("txtMultaGananciaAnticipada").ConvertTo(typeof(string[])); // Se genera un arreglo de string de la ganancia anticipada en UTA.
                var txtMotivoGananciaAdicional = (string[])formCollection.GetValue("txtMotivoGananciaAdicional").ConvertTo(typeof(string[])); // Se genera un arreglo de string del motivo de la ganancia adicional.
                var txtMultaGananciaAdicional = (string[])formCollection.GetValue("txtMultaGananciaAdicional").ConvertTo(typeof(string[])); // Se genera un arreglo de string de la ganancia adicional en UTA.
                var chbCostoEvitado = String.Format("chbCostoEvitado_{0}", numeroHecho); // Se obtiene el nombre del input donde se determinó si hubo costo evitado.
                var chbCostoRetrasado = String.Format("chbCostoRetrasado_{0}", numeroHecho); // Se obtiene el nombre del input donde se determinó si hubo costo retrasado.
                var chbGananciaIlicitaAnticipada = String.Format("chbGananciaIlicitaAnticipada_{0}", numeroHecho); // Se obtiene el nombre del input donde se determinó si hubo ganancia ilicitada anticipada.
                var chbGananciaIlicitaAdicional = String.Format("chbGananciaIlicitaAdicional_{0}", numeroHecho); // Se obtiene el nombre del input donde se determinó si hubo ganancia ilicitada anticipada o adicional.
                if (!string.IsNullOrEmpty(formCollection[chbCostoEvitado])) // Costo Evitado.
                    RegistrarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.CostoEvitado, txtMotivoCostoEvitado[numeroHecho - 1], Convert.ToDouble(txtMultaCostoEvitado[numeroHecho - 1].Replace(".", ","))); // Se ingresa/actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                if (!string.IsNullOrEmpty(formCollection[chbCostoRetrasado])) // Costo Retrasado.
                    RegistrarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.CostoRetrasado, txtMotivoCostoRetrasado[numeroHecho - 1], Convert.ToDouble(txtMultaCostoRetrasado[numeroHecho - 1].Replace(".", ","))); // Se ingresa/actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                if (!string.IsNullOrEmpty(formCollection[chbGananciaIlicitaAnticipada])) // Ganancia Ilicita Anticipada.
                    RegistrarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.GananciaIlicitaAnticipada, txtMotivoGananciaAnticipada[numeroHecho - 1], Convert.ToDouble(txtMultaGananciaAnticipada[numeroHecho - 1].Replace(".", ","))); // Se ingresa/actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                if (!string.IsNullOrEmpty(formCollection[chbGananciaIlicitaAdicional])) // Ganancia Ilicita Adicional.
                    RegistrarModeloSancionBeneficioEconomicoDetalle(modeloSancionBeneficioEconomicoId, (byte)EnumBeneficioEconomicoTipo.GananciaIlicitaAdicional, txtMotivoGananciaAdicional[numeroHecho - 1], Convert.ToDouble(txtMultaGananciaAdicional[numeroHecho - 1].Replace(".", ","))); // Se ingresa/actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar el detalle beneficio económico de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionBeneficioEconomicoId">Identificador de la tabla ModeloSancionBeneficioEconomico.</param>
        /// <param name="beneficioEconomicoTipoId">Identificador de la tabla BeneficioEconomicoTipo.</param>
        /// <param name="motivo">Motivo del beneficio económico.</param>
        /// <param name="montoUta">Monto en UTA del asociada al beneficio económico.</param>
        private void RegistrarModeloSancionBeneficioEconomicoDetalle(int modeloSancionBeneficioEconomicoId, byte beneficioEconomicoTipoId, string motivo, double montoUta)
        {
            try
            {
                IModeloSancionBeneficioEconomicoDetalle modeloSancionBeneficioEconomicoDetalleRepository = new RModeloSancionBeneficioEconomicoDetalle(); // Se crea una instancia al repositorio de la tabla ModeloSancionBeneficioEconomicoDetalle.
                var modeloSancionBeneficioEconomicoDetalle = new ModeloSancionBeneficioEconomicoDetalleDto(); // Se genera una instancia del objeto ModeloSancionBeneficioEconomicoDetalleDto.
                if (modeloSancionBeneficioEconomicoDetalleRepository.Exists(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId)) // Se verifica que exista un registro.
                    modeloSancionBeneficioEconomicoDetalle = modeloSancionBeneficioEconomicoDetalleRepository.Get(modeloSancionBeneficioEconomicoId, beneficioEconomicoTipoId); // Se obtiene un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                else // Caso contrario.
                    modeloSancionBeneficioEconomicoDetalle = new ModeloSancionBeneficioEconomicoDetalleDto // Se crea una instancia del objeto ModeloSancionBeneficioEconomicoDetalleDto.
                    {
                        ModeloSancionBeneficioEconomicoId = modeloSancionBeneficioEconomicoId // Se asocia el identificador del hecho del beneficio económico.
                    };
                modeloSancionBeneficioEconomicoDetalle.BeneficioEconomicoTipoId = beneficioEconomicoTipoId; // Se asocia el identificador del tipo de beneficio económico.
                modeloSancionBeneficioEconomicoDetalle.Motivo = motivo.Trim(); // Se asocia el motivo del beneficio económico.
                modeloSancionBeneficioEconomicoDetalle.MontoUta = montoUta; // Se asocia el monto de UTA asociado al beneficio económico.
                modeloSancionBeneficioEconomicoDetalle.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionBeneficioEconomicoDetalle.EstadoRegistroId = true; // Se asocia el flag de registro activo.
                modeloSancionBeneficioEconomicoDetalle.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario que realizó la acción.
                if (modeloSancionBeneficioEconomicoDetalle.ModeloSancionBeneficioEconomicoDetalleId > 0) // Existe el registro.
                    modeloSancionBeneficioEconomicoDetalleRepository.Update(modeloSancionBeneficioEconomicoDetalle); // Se actualiza un registro de la tabla ModeloSancionBeneficioEconomicoDetalle.
                else
                    modeloSancionBeneficioEconomicoDetalleRepository.Add(modeloSancionBeneficioEconomicoDetalle); // Se ingresa un nuevo registro en la tabla ModeloSancionBeneficioEconomicoDetalle.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar/actualizar el incumplimiento de programa de cumplimiento de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        private void ActualizarIncumplimientoProgramaCumplimiento(int modeloSancionId, FormCollection formCollection)
        {
            try
            {
                var existeAccionMeta = (!string.IsNullOrEmpty(formCollection["hdnAccionMetaId"])) ? (int[])formCollection.GetValue("hdnAccionMetaId").ConvertTo(typeof(int[])) : null;
                if (existeAccionMeta != null)
                {
                    var posListadoIncumplimiento = 0;
                    IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho();
                    var listadoHecho = modeloSancionHechoRepository.FetchAll(modeloSancionId);
                    var hdnAccionMetaCantidad = (int[])formCollection.GetValue("hdnAccionMetaCantidad").ConvertTo(typeof(int[]));
                    var ddlIncumplimientoPdc = (byte[])formCollection.GetValue("ddlIncumplimientoPdc").ConvertTo(typeof(byte[]));
                    var hdnAccionMetaId = (int[])formCollection.GetValue("hdnAccionMetaId").ConvertTo(typeof(int[]));
                    var txtPctCumplimientoAccion = (decimal[])formCollection.GetValue("txtPctCumplimientoAccion").ConvertTo(typeof(decimal[]));
                    var txtPesoRelativo = (decimal[])formCollection.GetValue("txtPesoRelativo").ConvertTo(typeof(decimal[]));
                    var txtPctCumplimientoPdc = (decimal[])formCollection.GetValue("txtPctCumplimientoPdc").ConvertTo(typeof(decimal[]));
                    for (var i = 0; i < listadoHecho.Count; i++)
                    {
                        if (listadoHecho[i].SancionId != (byte)EnumSancion.MultaEnUta)
                        {
                            DesactivarIncumplimientoPdc(listadoHecho[i].ModeloSancionHechoId);
                            continue;
                        }
                        posListadoIncumplimiento = RegistrarIncumplimientoProgramaCumplimiento(listadoHecho[i].ModeloSancionHechoId, ddlIncumplimientoPdc[i], txtPctCumplimientoPdc[i], hdnAccionMetaCantidad[i], hdnAccionMetaId.ToList(), txtPctCumplimientoAccion.ToList(), txtPesoRelativo.ToList(), posListadoIncumplimiento);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que desactiva el incumplimiento de programa de cumplimiento asociado a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        private void DesactivarIncumplimientoPdc(int modeloSancionHechoId)
        {
            try
            {
                IModeloSancionProgramaCumplimiento modeloSancionProgramaCumplimientoRepository = new RModeloSancionProgramaCumplimiento();
                modeloSancionProgramaCumplimientoRepository.Delete(modeloSancionHechoId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de registrar el incumplimiento de un programa de cumplimiento asociado a una infracción determinada.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="modeloSancionTipoCumplimientoPdcId">Identificador del tipo de incumplimiento de programa de cumplimiento.</param>
        /// <param name="porcentajeNivelCumplimiento">Porcentaje de cumplimiento del programa de cumplimiento.</param>
        /// <param name="cantidadAccionMeta">Cantidad de acciones y metas asociados al hecho.</param>
        /// <param name="listadoAccionMetaId">Listado de identificadores de las acciones de un programa de cumplimiento.</param>
        /// <param name="listadoPctCumplimientoAccion">Listado que contiene el porcentaje de cumplimiento de la acción.</param>
        /// <param name="listadoPesoRelativo">Listado que contiene el peso relativo.</param>
        /// <param name="posListadoIncumplimiento">Posición del arreglo de los listados de incumplimiento.</param>
        private Int32 RegistrarIncumplimientoProgramaCumplimiento(int modeloSancionHechoId, byte modeloSancionTipoCumplimientoPdcId, decimal porcentajeNivelCumplimiento, int cantidadAccionMeta, List<int> listadoAccionMetaId, List<decimal> listadoPctCumplimientoAccion, List<decimal> listadoPesoRelativo, int posListadoIncumplimiento)
        {
            try
            {
                var modeloSancionProgramaCumplimientoId = RegistrarModeloSancionProgramaCumplimiento(modeloSancionHechoId, modeloSancionTipoCumplimientoPdcId, porcentajeNivelCumplimiento);
                return RegistrarModeloSancionProgramaCumplimientoAccionMeta(modeloSancionProgramaCumplimientoId, cantidadAccionMeta, listadoAccionMetaId, listadoPctCumplimientoAccion, listadoPesoRelativo, posListadoIncumplimiento);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar o modificar un registro de la tabla ModeloSancionProgramaCumplimiento.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="modeloSancionTipoCumplimientoPdcId">Identificador del tipo de incumplimiento de programa de cumplimiento.</param>
        /// <param name="porcentajeNivelCumplimiento">Porcentaje de cumplimiento del programa de cumplimiento.</param>
        /// <returns>El identificador de la tabla ModeloSancionProgramaCumplimiento.</returns>
        private Int32 RegistrarModeloSancionProgramaCumplimiento(int modeloSancionHechoId, byte modeloSancionTipoCumplimientoPdcId, decimal porcentajeNivelCumplimiento)
        {
            try
            {
                IModeloSancionProgramaCumplimiento modeloSancionProgramaCumplimientoRepository = new RModeloSancionProgramaCumplimiento();
                var modeloSancionProgramaCumplimiento = new ModeloSancionProgramaCumplimientoDto();
                if (modeloSancionProgramaCumplimientoRepository.ExistsByModeloSancionHechoId(modeloSancionHechoId))
                    modeloSancionProgramaCumplimiento = modeloSancionProgramaCumplimientoRepository.GetByModeloSancionHechoId(modeloSancionHechoId);
                else
                    modeloSancionProgramaCumplimiento = new ModeloSancionProgramaCumplimientoDto
                    {
                        ModeloSancionHechoId = modeloSancionHechoId
                    };
                modeloSancionProgramaCumplimiento.ModeloSancionTipoIncumplimientoPdcId = modeloSancionTipoCumplimientoPdcId;
                modeloSancionProgramaCumplimiento.PctNivelCumplimiento = (porcentajeNivelCumplimiento / 100);
                modeloSancionProgramaCumplimiento.FechaRegistro = DateTime.Now;
                modeloSancionProgramaCumplimiento.EstadoRegistro = true;
                modeloSancionProgramaCumplimiento.UsuarioId = SmaSeguridad.UserId;
                if (modeloSancionProgramaCumplimiento.ModeloSancionProgramaCumplimientoId > 0)
                    modeloSancionProgramaCumplimientoRepository.Update(modeloSancionProgramaCumplimiento);
                else
                    modeloSancionProgramaCumplimiento = modeloSancionProgramaCumplimientoRepository.Add(modeloSancionProgramaCumplimiento);
                return modeloSancionProgramaCumplimiento.ModeloSancionProgramaCumplimientoId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar o modificar un registro en la tabla ModeloSancionProgramaCumplimientoAccionMeta.
        /// </summary>
        /// <param name="modeloSancionProgramaCumplimientoId">Identificador de la tabla ModeloSancionProgramaCumplimiento.</param>
        /// <param name="cantidadAccionMeta">Cantidad de acciones y metas asociados al hecho.</param>
        /// <param name="listadoAccionMetaId">Listado de identificadores de las acciones de un programa de cumplimiento.</param>
        /// <param name="listadoPctCumplimientoAccion">Listado que contiene el porcentaje de cumplimiento de la acción.</param>
        /// <param name="listadoPesoRelativo">Listado que contiene el peso relativo.</param>
        /// <param name="posListadoIncumplimiento">Posición del arreglo de los listados de incumplimiento.</param>
        private Int32 RegistrarModeloSancionProgramaCumplimientoAccionMeta(int modeloSancionProgramaCumplimientoId, int cantidadAccionMeta, List<int> listadoAccionMetaId, List<decimal> listadoPctCumplimientoAccion, List<decimal> listadoPesoRelativo, int posListadoIncumplimiento)
        {
            try
            {
                IModeloSancionProgramaCumplimientoAccionMeta modeloSancionProgramaCumplimientoAccionMetaRepository = new RModeloSancionProgramaCumplimientoAccionMeta();
                for (var i = 0; i < cantidadAccionMeta; i++)
                {
                    var modeloSancionProgramaCumplimientoAccionMeta = new ModeloSancionProgramaCumplimientoAccionMetaDto();
                    if (modeloSancionProgramaCumplimientoAccionMetaRepository.Exists(modeloSancionProgramaCumplimientoId, listadoAccionMetaId[posListadoIncumplimiento]))
                        modeloSancionProgramaCumplimientoAccionMeta = modeloSancionProgramaCumplimientoAccionMetaRepository.Get(modeloSancionProgramaCumplimientoId, listadoAccionMetaId[posListadoIncumplimiento]);
                    else
                        modeloSancionProgramaCumplimientoAccionMeta = new ModeloSancionProgramaCumplimientoAccionMetaDto
                        {
                            ModeloSancionProgramaCumplimientoId = modeloSancionProgramaCumplimientoId,
                            AccionMetaId = listadoAccionMetaId[posListadoIncumplimiento]
                        };
                    modeloSancionProgramaCumplimientoAccionMeta.PctCumplimientoAccion = (listadoPctCumplimientoAccion[posListadoIncumplimiento] / 100);
                    modeloSancionProgramaCumplimientoAccionMeta.PesoRelativo = listadoPesoRelativo[posListadoIncumplimiento];
                    modeloSancionProgramaCumplimientoAccionMeta.FechaRegistro = DateTime.Now;
                    modeloSancionProgramaCumplimientoAccionMeta.EstadoRegistro = true;
                    modeloSancionProgramaCumplimientoAccionMeta.UsuarioId = SmaSeguridad.UserId;
                    if (modeloSancionProgramaCumplimientoAccionMeta.ModeloSancionProgramaCumplimientoAccionMetaId > 0)
                        modeloSancionProgramaCumplimientoAccionMetaRepository.Update(modeloSancionProgramaCumplimientoAccionMeta);
                    else
                        modeloSancionProgramaCumplimientoAccionMetaRepository.Add(modeloSancionProgramaCumplimientoAccionMeta);
                    posListadoIncumplimiento++;
                }
                return posListadoIncumplimiento;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular el incumplimiento de programa de cumplimiento en el modelo sancionatorio.
        /// </summary>
        /// <param name="modeloSancionTipoIncumplimientoPdc">Identificador del tipo de incumplimiento de PDC.</param>
        /// <param name="multaOriginal">Multa original de la infracción.</param>
        /// <param name="porcentajeCumplimientoPdc">Porcentaje de cumplimiento del PDC.</param>
        /// <returns></returns>
        private Double CalcularMultaFinalIncumplimientoPdc(byte modeloSancionTipoIncumplimientoPdc, double multaOriginal, decimal porcentajeCumplimientoPdc)
        {
            try
            {
                double multaFinal = 0;
                switch (modeloSancionTipoIncumplimientoPdc)
                {
                    case (byte)EnumModeloSancionTipoIncumplimientoPdc.SinAutodenuncia:
                        multaFinal = multaOriginal + (multaOriginal * (1 - Convert.ToDouble(porcentajeCumplimientoPdc / 100)));
                        break;
                    case (byte)EnumModeloSancionTipoIncumplimientoPdc.ConAutodenunciaPrimera:
                        multaFinal = multaOriginal * (1 - Convert.ToDouble(porcentajeCumplimientoPdc / 100));
                        break;
                    case (byte)EnumModeloSancionTipoIncumplimientoPdc.ConAutodenunciaSegunda:
                        multaFinal = (multaOriginal * 0.25) + (multaOriginal * 0.75 * (1 - Convert.ToDouble(porcentajeCumplimientoPdc / 100)));
                        break;
                    case (byte)EnumModeloSancionTipoIncumplimientoPdc.ConAutodenunciaTercera:
                        multaFinal = (multaOriginal * 0.5) + (multaOriginal * 0.5 * (1 - Convert.ToDouble(porcentajeCumplimientoPdc / 100)));
                        break;
                }
                return multaFinal;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de actualizar el estado de un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionDto">Objeto ModeloSancionDto.</param>
        /// <param name="finalizarFormulario">Flag que indica si se finaliza el modelo sancionatorio.</param>
        /// <param name="existeModeloSancion">Flag que indica si existia previamente el modelo sancionatorio.</param>
        private void ActualizarEstadoModeloSancionatorio(ModeloSancionDto modeloSancionDto, bool finalizarFormulario, bool existeModeloSancion)
        {
            try
            {
                modeloSancionDto.MontoUta = ObtenerTotalMultaModeloSancion(modeloSancionDto.ModeloSancionId); // Se asocia el monto total en UTA asociada al proceso sancionatorio.
                modeloSancionDto.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                modeloSancionDto.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                if (finalizarFormulario) // Se finaliza el modelo sancionatorio.
                {
                    modeloSancionDto.ModeloSancionEstadoId = (byte)EnumModeloSancionEstado.Terminado; // Se asocia el estado del modelo sancionatorio.
                    modeloSancionDto.FechaTermino = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                    IngresarBitacoraProcesoSancion(modeloSancionDto.ProcesoSancionId, (DateTime)modeloSancionDto.FechaTermino, "Modelo Sancionatorio", "Se ha determinado la sanción ambiental asociada al procedimiento sancionatorio.", true); // Se genera una bitácora en el proceso sancionatorio.
                    GenerarNotificacionModeloSancionFinalizado(modeloSancionDto.ProcesoSancionId, procesoSancionRepository.GetById(modeloSancionDto.ProcesoSancionId).Expediente); // Se genera una notificación a jefatura.
                }
                else // Se guarda el modelo sancionatorio.
                {
                    if (existeModeloSancion) // Se valida si existía previamente el modelo sancionatorio.
                        modeloSancionDto.ModeloSancionEstadoId = (byte)EnumModeloSancionEstado.Edición; // Se asocia el estado del modelo sancionatorio.
                }
                modeloSancionRepository.Update(modeloSancionDto); // Se actualiza un registro de la tabla ModeloSancion.
                if (finalizarFormulario) // Se finaliza el modelo sancionatorio.
                    RegistrarSancionProcesoSancion(modeloSancionDto); // Se actualizan las infracciones con sus respectivas sanciones de un proceso sancionatorio determinado.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de generar una notificación al finalizar el modelo sancionatorio asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="expedienteSancionatorio">Expediente del procedimiento sancionatorio.</param>
        private void GenerarNotificacionModeloSancionFinalizado(int procesoSancionId, string expedienteSancionatorio)
        {
            try
            {
                var descripcion = String.Format("Se ha determinado la sanción ambiental asociada al proceso sancionatorio {0}'. Para ver el detalle, <a href='" + Url.Action("Ficha", "ProcesoSancion", new { id = procesoSancionId }) + "'>clic aquí</a>.", expedienteSancionatorio);
                var notificacion = SmaHelper.GenerarNotificacion((byte)EnumNotificacionTipo.ModeloSancionatorio, descripcion, procesoSancionId); // Se genera la notificación de la asignación de encargados.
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
        /// Función que se encarga de obtener el total de la multa asociada a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancion.</param>
        /// <returns></returns>
        private Double? ObtenerTotalMultaModeloSancion(int modeloSancionId)
        {
            try
            {
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho(); // Se crea una instancia al repositorio de la tabla ModeloSancionHecho.
                var listadoHechoModeloSancion = modeloSancionHechoRepository.FetchAll(modeloSancionId); // Se obtienen los hechos asociados al modelo sancionatorio.
                if (listadoHechoModeloSancion.Any(l => l.SancionId == (byte) EnumSancion.MultaEnUta)) // Existe algún hecho de tipo multa.
                    return listadoHechoModeloSancion.Where(l => l.SancionId == (byte) EnumSancion.MultaEnUta && l.MontoUta != null).Sum(r => r.MontoUta);
                else
                    return (double?) null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de ingresar las infracciones con su respectivas sanciones a un procedimiento sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionDto"></param>
        private void RegistrarSancionProcesoSancion(ModeloSancionDto modeloSancionDto)
        {
            try
            {
                ActualizarMultaSancionatorio(modeloSancionDto.ProcesoSancionId, modeloSancionDto.ModeloSancionId); // Se actualiza un registro de la tabla ProcesoSancion.
                ActualizarTitularSancionatorio(modeloSancionDto.ProcesoSancionId, modeloSancionDto.ModeloSancionId); // Se actualiza un registro de la tabla ProcesoSancionPersona.
                ActualizarHechoSancionatorio(modeloSancionDto.ProcesoSancionId, modeloSancionDto.ModeloSancionId);  // Se actualiza un registro de la tabla ProcesoSancionHecho.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza la multa asociada a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        private void ActualizarMultaSancionatorio(int procesoSancionId, int modeloSancionId)
        {
            try
            {
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionId); // Se obtiene un registro de la tabla ProcesoSancion.
                procesoSancion.MultaTotalUta = CalcularMultaProcesoSancion(modeloSancionId); // Se asocia la multa en UTA del proceso sancionatorio.
                procesoSancion.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                procesoSancion.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                procesoSancionRepository.Update(procesoSancion); // Se actualiza un registro de la tabla ProcesoSancionPersona.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de calcular la multa total de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <returns></returns>
        private Double? CalcularMultaProcesoSancion(int modeloSancionId)
        {
            try
            {
                double multaTotal = 0;
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho();
                var listadoHechoModeloSancion = modeloSancionHechoRepository.FetchAll(modeloSancionId);
                if (listadoHechoModeloSancion.Any(m => m.SancionId == (byte) EnumSancion.MultaEnUta))
                {
                    foreach (var modeloSancionHecho in listadoHechoModeloSancion)
                    {
                        if (modeloSancionHecho.SancionId == (byte)EnumSancion.MultaEnUta)
                            multaTotal += AproximarValorMultaUta(Convert.ToByte(modeloSancionHecho.ClasificacionInfraccionId), Convert.ToDecimal(modeloSancionHecho.MontoUta), false);
                    }
                }
                return (multaTotal > 0) ? multaTotal : (double?)null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de aproximar el valor de la multa.
        /// </summary>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="multaUta">Valor de la multa.</param>
        /// <param name="redondearMultaHaciaAbajo">Indica si la multa se tiene que redondear hacia abajo para multas menoras a 10 UTA.</param>
        /// <returns></returns>
        private Double AproximarValorMultaUta(byte clasificacionInfraccionId, decimal multaUta, bool redondearMultaHaciaAbajo = true)
        {
            try
            {
                return Convert.ToDouble((multaUta >= 10) ? ValidarClasificacionRangoMulta(clasificacionInfraccionId, Math.Round(multaUta)) : (redondearMultaHaciaAbajo ? RedondearMultaHaciaAbajo(multaUta) : multaUta));
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que valida el valor de la multa asociada a la clasificación de la infracción.
        /// </summary>
        /// <param name="clasificacionInfraccionId">Identificador de la clasificación de la infracción.</param>
        /// <param name="totalMulta">Valor de la multa.</param>
        /// <returns></returns>
        private Decimal ValidarClasificacionRangoMulta(byte clasificacionInfraccionId, decimal totalMulta)
        {
            try
            {
                IClasificacionInfraccion clasificacionInfraccionRepository = new RClasificacionInfraccion(); // Se crea una instancia al repositorio de la tabla ClasificacionInfraccion.
                switch (clasificacionInfraccionRepository.GetById(clasificacionInfraccionId).CategoriaClasificacionInfraccionId) // Se valida la categoría de la clasificación de la infracción.
                {
                    case (byte)EnumCategoriaClasificacionInfraccion.Gravísimas:
                        totalMulta = (10000 < totalMulta) ? 10000 : totalMulta;
                        break;
                    case (byte)EnumCategoriaClasificacionInfraccion.Graves:
                        totalMulta = (5000 < totalMulta) ? 5000 : totalMulta;
                        break;
                    case (byte)EnumCategoriaClasificacionInfraccion.Leves:
                        totalMulta = (1000 < totalMulta) ? 1000 : totalMulta;
                        break;
                }
                return totalMulta; // Retorna la multa final.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de redondear la multa hacia abajo al número más cercano divisible por 0,5.
        /// Ejemplo N°1: Multa de 2,8 UTA se redondea a 2,5.
        /// Ejemplo N°2: Multa de 3.3 UTA se redondea a 3.0.
        /// </summary>
        /// <param name="montoUta">Valor de la multa.</param>
        /// <returns></returns>
        private static Decimal RedondearMultaHaciaAbajo(decimal montoUta)
        {
            try
            {
                decimal montoFinal = 0; // Se declara la variable montoFinal.
                if (montoUta > 1) // Mayor a una 1 UTA.
                {
                    double b = Convert.ToDouble(montoUta % 1); // Se obtiene el mod del monto UTA.
                    if (b < 0.5) // Menor a 0.5
                        montoFinal = Math.Round(montoUta); // Se redondea a entero.
                    else if (b >= 0.5) // Mayor o igual a 0.5
                        montoFinal = Convert.ToDecimal((long)montoUta + 0.5); // Se aproxima al número más cercano y divisible por 0.5.
                }
                else // Caso contrario.
                    montoFinal = 1; // Valor mínimo 1 UTA.
                return montoFinal; // Retorna el valor final de la multa.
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
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        private void ActualizarTitularSancionatorio(int procesoSancionId, int modeloSancionId)
        {
            try
            {
                IModeloSancionPersona modeloSancionPersonaRepository = new RModeloSancionPersona(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersona.
                IProcesoSancionPersona procesoSancionPersonaRepository = new RProcesoSancionPersona(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersona.
                var listadoPersona = modeloSancionPersonaRepository.FetchAll(modeloSancionId); // Se obtiene un listado de las personas asociadas a un modelo sancionatorio determinado.
                foreach (var modeloSancionPersona in listadoPersona) // Se recorre el listado.
                {
                    var procesoSancionPersona = procesoSancionPersonaRepository.Get(procesoSancionId, modeloSancionPersona.PersonaId); // Se obtiene un registro de la tabla ProcesoSancionPersona.
                    if ((procesoSancionPersona.SectorPersonaId != modeloSancionPersona.SectorPersonaId) || (procesoSancionPersona.TipoPersonaTamanoId != modeloSancionPersona.TipoPersonaTamanoId)) // Se ha modificado algún registro de la persona.
                    {
                        procesoSancionPersona.SectorPersonaId = modeloSancionPersona.SectorPersonaId; // Se asocia el identificador del sector de la persona.
                        procesoSancionPersona.TipoPersonaTamanoId = modeloSancionPersona.TipoPersonaTamanoId; // Se asocia el tamaño de la persona.
                        procesoSancionPersona.FechaRegistro = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                        procesoSancionPersona.UsuarioId = SmaSeguridad.UserId; // Se asocia el id del usuario que realizó la acción.
                        procesoSancionPersonaRepository.Update(procesoSancionPersona); // Se actualiza un registro de la tabla ProcesoSancionPersona.
                        ActualizarProcesoSancionPersonaActividadEconomica(procesoSancionPersona.ProcesoSancionPersonaId, modeloSancionPersona.ModeloSancionPersonaId); // Se actualiza un registro de la tabla ProcesoSancionPersonaActividadEconomica.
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
        /// <param name="modeloSancionPersonaId">Identificador de la tabla ModeloSancionPersona.</param>
        private void ActualizarProcesoSancionPersonaActividadEconomica(int procesoSancionPersonaId, int modeloSancionPersonaId)
        {
            try
            {
                IModeloSancionPersonaActividadEconomica modeloSancionPersonaActividadEconomicaRepository = new RModeloSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersonaActividadEconomica.
                IProcesoSancionPersonaActividadEconomica procesoSancionPersonaActividadEconomicaRepository = new RProcesoSancionPersonaActividadEconomica(); // Se crea una instancia al repositorio de la tabla ProcesoSancionPersonaActividadEconomica.
                var listadoActividadEconomicaAsociado = procesoSancionPersonaActividadEconomicaRepository.FetchAll(procesoSancionPersonaId); // Se obtienen todas las actividades económicas asociadas a la persona.
                var listadoActividadEconomicaModeloSancion = modeloSancionPersonaActividadEconomicaRepository.FetchAll(modeloSancionPersonaId).Select(l => l.ActividadEconomicaSubCategoriaId).ToArray(); // Se obtienen todas las actividades económicas asociadas a la persona.
                AgregarRelacionPersonaActividadEconomica(procesoSancionPersonaId, listadoActividadEconomicaAsociado, listadoActividadEconomicaModeloSancion); // Se agrega la relación de la persona con las actividades económicas.
                EliminarRelacionPersonaActividadEconomica(procesoSancionPersonaId, listadoActividadEconomicaAsociado, listadoActividadEconomicaModeloSancion); // Se elimina la relación de la persona con la actividades económicas.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que actualiza la información de los hechos asociados a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del procedimiento sancionatorio.</param>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        private void ActualizarHechoSancionatorio(int procesoSancionId, int modeloSancionId)
        {
            try
            {
                IModeloSancionHecho modeloSancionHechoRepository = new RModeloSancionHecho();
                procesoSancionHechoRepository.Delete(procesoSancionId, SmaSeguridad.UserId);
                var listadoHechoModeloSancion = modeloSancionHechoRepository.FetchAll(modeloSancionId);
                foreach (var modeloSancionHecho in listadoHechoModeloSancion)
                {
                    var procesoSancionHecho = RegistrarProcesoSancionHecho(procesoSancionId, modeloSancionHecho);
                    if (procesoSancionHecho.SancionId == (byte)EnumSancion.MultaEnUta)
                        RegistrarProcesoSancionHechoMulta(procesoSancionHecho.ProcesoSancionHechoId, Convert.ToDouble(modeloSancionHecho.MontoUta));
                    RegistrarProcesoSancionHechoInstrumento(modeloSancionHecho.ModeloSancionHechoId, procesoSancionHecho.ProcesoSancionHechoId);
                    RegistrarProcesoSancionHechoMateriaReceptor(modeloSancionHecho.ModeloSancionHechoId, procesoSancionHecho.ProcesoSancionHechoId);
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
        /// <param name="modeloSancionHechoDto">Objeto ModeloSancionHechoDto.</param>
        private ProcesoSancionHechoDto RegistrarProcesoSancionHecho(int procesoSancionId, ModeloSancionHechoDto modeloSancionHechoDto)
        {
            try
            {
                var procesoSancionHecho = new ProcesoSancionHechoDto // Se crea una instancia del objeto ProcesoSancionHechoDto.
                {
                    ProcesoSancionId = procesoSancionId, // Se asocia el identificador del proceso sancionatorio.
                    TipoHechoId = modeloSancionHechoDto.TipoHechoId, // Se asocia el identificador del tipo de hecho.
                    OrigenHechoId = (byte)EnumOrigenHecho.Dictamen, // Se asocia el identificador del origen del hecho.
                    InfraccionId = modeloSancionHechoDto.InfraccionId, // Se asocia el identificador de la infracción.
                    ClasificacionInfraccionId = modeloSancionHechoDto.ClasificacionInfraccionId, // Se asocia el identificador de la clasificación de la infracción.
                    SancionId = modeloSancionHechoDto.SancionId, // Se asocia el identifiador de la sanción.
                    Numero = modeloSancionHechoDto.Numero, // Se asocia el número del hecho.
                    Detalle = modeloSancionHechoDto.Detalle, // Se asocia el detalle del hecho.
                    FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                };
                if (procesoSancionHecho.SancionId != (byte)EnumSancion.MultaEnUta) // Se valida que la sanción no sea una multa.
                    procesoSancionHecho.DetalleSancion = modeloSancionHechoDto.DetalleSancion; // Se asocia el detalle de la sanción.
                procesoSancionHecho = procesoSancionHechoRepository.Add(procesoSancionHecho); // Se ingresa un nuevo registro en la tabla ProcesoSancionHecho.
                return procesoSancionHecho; // Se retorna el objeto.
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar una multa a un hecho determinado.
        /// </summary>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <param name="multaUta">Multa asociada al hecho.</param>
        private void RegistrarProcesoSancionHechoMulta(int procesoSancionHechoId, double multaUta)
        {
            try
            {
                IProcesoSancionHechoMulta procesoSancionHechoMultaRepository = new RProcesoSancionHechoMulta();
                var procesoSancionHechoMulta = new ProcesoSancionHechoMultaDto
                {
                    ProcesoSancionHechoId = procesoSancionHechoId,
                    MultaUta = multaUta,
                    FechaRegistro = DateTime.Now,
                    EstadoRegistroId = true,
                    UsuarioId = SmaSeguridad.UserId
                };
                procesoSancionHechoMultaRepository.Add(procesoSancionHechoMulta);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar un instrumento a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        private void RegistrarProcesoSancionHechoInstrumento(int modeloSancionHechoId, int procesoSancionHechoId)
        {
            try
            {
                IProcesoSancionHechoInstrumento procesoSancionHechoInstrumentoRepository = new RProcesoSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoInstrumento.
                IModeloSancionHechoInstrumento modeloSancionHechoInstrumentoRepository = new RModeloSancionHechoInstrumento(); // Se crea una instancia al repositorio de la tabla ModeloSancionHechoInstrumento.
                var listadoInstrumentoHecho = modeloSancionHechoInstrumentoRepository.FetchAll(modeloSancionHechoId); // Se obtienen los instrumentos asociados al hecho.
                foreach (var modeloSancionHechoInstrumento in listadoInstrumentoHecho) // Se recorre el listado.
                {
                    var procesoSancionHechoInstrumento = new ProcesoSancionHechoInstrumentoDto // Se crea una instancia del objeto ProcesoSancionHechoMultaDto.
                    {
                        ProcesoSancionHechoId = procesoSancionHechoId, // Se asocia el identificador del hecho asociado al proceso sancionatorio.
                        InstrumentoSmaId = modeloSancionHechoInstrumento.InstrumentoSmaId, // Se asocia el indentificador del instrumento.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    procesoSancionHechoInstrumentoRepository.Add(procesoSancionHechoInstrumento); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoInstrumento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que se encarga de ingresar una materia receptor a un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionHechoId">Identificador de la tabla ModeloSancionHecho.</param>
        /// <param name="procesoSancionHechoId">Identificador de la tabla ProcesoSancionHecho.</param>
        private void RegistrarProcesoSancionHechoMateriaReceptor(int modeloSancionHechoId, int procesoSancionHechoId)
        {
            try
            {
                IProcesoSancionHechoMateriaReceptor procesoSancionHechoMateriaReceptorRepository = new RProcesoSancionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla ProcesoSancionHechoMateriaReceptor.
                IModeloSancionHechoMateriaReceptor modeloSancionHechoMateriaReceptorRepository = new RModeloSancionHechoMateriaReceptor(); // Se crea una instancia al repositorio de la tabla ModeloSancionHechoMateriaReceptor.
                var listadoMateriaReceptor = modeloSancionHechoMateriaReceptorRepository.FetchAll(modeloSancionHechoId); // Se obtienen los instrumentos asociados al hecho.
                foreach (var modeloSancionHechoMateriaReceptor in listadoMateriaReceptor) // Se recorre el listado.
                {
                    var procesoSancionHechoMateriaReceptor = new ProcesoSancionHechoMateriaReceptorDto // Se crea una instancia del objeto ProcesoSancionHechoMateriaReceptorDto.
                    {
                        ProcesoSancionHechoId = procesoSancionHechoId, // Se asocia el identificador del hecho asociado al proceso sancionatorio.
                        MateriaAmbientalReceptorId = modeloSancionHechoMateriaReceptor.MateriaAmbientalReceptorId, // Se asocia el indentificador de la materia receptora.
                        FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                        EstadoRegistroId = true, // Se asocia el flag de registro activo.
                        UsuarioId = SmaSeguridad.UserId // Se asocia el identificador del usuario que realizó la acción.
                    };
                    procesoSancionHechoMateriaReceptorRepository.Add(procesoSancionHechoMateriaReceptor); // Se ingresa un nuevo registro en la tabla ProcesoSancionHechoMateriaReceptor.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que cálcula la multa total de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="posicionHecho">Posición del arreglo del hecho en cuestión.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="calcularMultaOriginal">Booleano que indica si se calcula solo la multa original.</param>
        /// <returns></returns>
        private Double CalcularMultaUtaHecho(int modeloSancionId, int posicionHecho, FormCollection formCollection, bool calcularMultaOriginal = false)
        {
            try
            {
                var ddlClasificacion = (byte[])formCollection.GetValue("ddlClasificacion").ConvertTo(typeof(byte[]));
                var hdnAccionMetaId = (!string.IsNullOrEmpty(formCollection["hdnAccionMetaId"])) ? (int[])formCollection.GetValue("hdnAccionMetaId").ConvertTo(typeof(int[])) : null;
                var totalMulta = (CalcularComponenteAfectacionHecho(modeloSancionId, posicionHecho, formCollection) + CalcularBeneficioEconomicoHecho(posicionHecho, formCollection));
                totalMulta = AproximarValorMultaUta(ddlClasificacion[posicionHecho], Convert.ToDecimal(totalMulta));
                if (!calcularMultaOriginal)
                {
                    if (hdnAccionMetaId != null)
                    {
                        var ddlIncumplimientoPdc = (byte[])formCollection.GetValue("ddlIncumplimientoPdc").ConvertTo(typeof(byte[]));
                        var txtPctCumplimientoPdc = (decimal[])formCollection.GetValue("txtPctCumplimientoPdc").ConvertTo(typeof(decimal[]));
                        totalMulta = CalcularMultaFinalIncumplimientoPdc(ddlIncumplimientoPdc[posicionHecho], totalMulta, txtPctCumplimientoPdc[posicionHecho]);
                        totalMulta = AproximarValorMultaUta(ddlClasificacion[posicionHecho], Convert.ToDecimal(totalMulta), false);
                    }
                }
                return totalMulta;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que cálcula el componente de afectación de un hecho determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador del modelo sancionatorio.</param>
        /// <param name="posicionHecho">Posición del arreglo del hecho en cuestión.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Double CalcularComponenteAfectacionHecho(int modeloSancionId, int posicionHecho, FormCollection formCollection)
        {
            try
            {
                IModeloSancionPersona modeloSancionPersonaRepository = new RModeloSancionPersona(); // Se crea una instancia al repositorio de la tabla ModeloSancionPersona.
                var listadoPersona = modeloSancionPersonaRepository.FetchAll(modeloSancionId); // Se obtiene un listado de las personas asociadas al modelo sancionatorio.
                var ddlHechoPersonaId = (int[])formCollection.GetValue("ddlHechoPersonaId").ConvertTo(typeof(int[])); // Se genera un arreglo de entero del identificador de la persona asociada a cada hecho.
                var ddlCategoriaAfectacion = (byte[])formCollection.GetValue("ddlCategoriaAfectacion").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la categoría de afectación.
                var txtPuntajeSeriedad = (string[])formCollection.GetValue("txtPuntajeSeriedad").ConvertTo(typeof(string[])); // Se genera un arreglo de string del puntaje de seriedad.
                var txtCooperacionEficaz = (string[])formCollection.GetValue("txtCooperacionEficaz").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a cooperación eficaz.
                var txtMedidaCorrectiva = (string[])formCollection.GetValue("txtMedidaCorrectiva").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a medida correctiva.
                var txtAutodenuncia = (string[])formCollection.GetValue("txtAutodenuncia").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a autodenuncia.
                var txtIrrepConductaAnterior = (string[])formCollection.GetValue("txtIrrepConductaAnterior").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a irreprochable conducta anterior.
                var txtGradoParticipacion = (string[])formCollection.GetValue("txtGradoParticipacion").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a grado de participación.
                var txtOtroDisminucion = (string[])formCollection.GetValue("txtOtroDisminucion").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a irreprochable conducta anterior.
                var txtConductaAnteriorNegativa = (string[])formCollection.GetValue("txtConductaAnteriorNegativa").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a conducta anterior negativa.
                var txtObstaculizacionProcedimiento = (string[])formCollection.GetValue("txtObstaculizacionProcedimiento").ConvertTo(typeof(string[])); // Se genera un arreglo de string del valor asignado a obstaculización del procedimiento.
                var txtIntencionalidad = (string[])formCollection.GetValue("txtIntencionalidad").ConvertTo(typeof(string[])); // Se genera un arreglo de decimal del valor asignado a intencionalidad.
                var txtOtroIncremento = (string[])formCollection.GetValue("txtOtroIncremento").ConvertTo(typeof(string[])); // Se genera un arreglo de decimal del valor asignado a otro incremento.
                var valorSeriedad = DeterminarValorSeriedad(ddlCategoriaAfectacion[posicionHecho], Convert.ToDouble(txtPuntajeSeriedad[posicionHecho].Replace(".", ","))); // Se calcula el valor de seriedad.
                var totalFactorDisminucion = CalcularTotalFactorDisminucion(txtCooperacionEficaz[posicionHecho], txtMedidaCorrectiva[posicionHecho], txtAutodenuncia[posicionHecho], txtIrrepConductaAnterior[posicionHecho], txtGradoParticipacion[posicionHecho], txtOtroDisminucion[posicionHecho]); // Se calcula el total de factor de disminución.
                var totalFactorIncremento = CalcularTotalFactorIncremento(txtConductaAnteriorNegativa[posicionHecho], txtObstaculizacionProcedimiento[posicionHecho], txtIntencionalidad[posicionHecho], txtOtroIncremento[posicionHecho]); // Se calcula el total de factor de incremento.
                var factorTamañoEconomico = Convert.ToDecimal(listadoPersona.Where(p => p.PersonaId == ddlHechoPersonaId[posicionHecho]).Select(p => p.PctFactorTamañoEconomico).FirstOrDefault()); // Obtiene el porcentaje de factor de tamaño económico de la persona.
                return CalcularComponenteAfectacion(valorSeriedad, totalFactorIncremento, totalFactorDisminucion, factorTamañoEconomico);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que cálcula el beneficio económico de un hecho determinado.
        /// </summary>
        /// <param name="posicionHecho">Posición del arreglo del hecho en cuestión.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <returns></returns>
        private Double CalcularBeneficioEconomicoHecho(int posicionHecho, FormCollection formCollection)
        {
            try
            {
                double beneficioEconomico = 0; // Se declara la variable que tendrá el total del beneficio económico asociado al hecho.
                var ddlBeneficioEconomico = (byte[])formCollection.GetValue("ddlBeneficioEconomico").ConvertTo(typeof(byte[])); // Se genera un arreglo de byte del identificador de la categoría del beneficio económico.
                var txtMultaBeneficioEconomico = (string[])formCollection.GetValue("txtMultaBeneficioEconomico").ConvertTo(typeof(string[])); // Se genera un arreglo de string del total del beneficio económico en UTA.
                if (ddlBeneficioEconomico[posicionHecho] == (byte)EnumBeneficioEconomicoCategoria.SiConfigura) // No se registra el beneficio económico.
                    beneficioEconomico = Convert.ToDouble(txtMultaBeneficioEconomico[posicionHecho].Replace(".", ",")); // Se obtiene el total del beneficio económico del hecho.
                return beneficioEconomico;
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
        /// <param name="hdnFechaNotificacionFdC">Fecha actual de notificación de formulación de cargos.</param>
        /// <param name="txtEditarFechaNotificacionFdC">Nueva fecha de notificación de formulación de cargos.</param>
        /// <returns></returns>
        private Proceso ValidarActualizarFechaNotificacionFdC(int procesoSancionId, DateTime hdnFechaNotificacionFdC, DateTime txtEditarFechaNotificacionFdC)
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoNotificacionFdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoAmpliacionPlazoPdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumentoEntregaPdC.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
                    proceso.Mensaje = "El tipo de documento (" + Path.GetExtension(flDocumento.FileName).ToLower() + ") no es compatible para subirlo al sistema. Contacte a DGI para solucionar el problema.";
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
        #endregion
    }
}