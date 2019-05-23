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
    public class MedidaProvisionalController : Controller
    {
        #region Propiedades
        private IMedidaProvisional medidaProvisionalRepository = new RMedidaProvisional();
        private IMedidaProvisionalDocumento medidaProvisionalDocumentoRepository = new RMedidaProvisionalDocumento();
        private IAntecedenteMedidaProvisional antecedenteMedidaProvisionalRepository = new RAntecedenteMedidaProvisional();
        #endregion

        #region ActionResult
        /// <summary>
        /// Función que retorna el buscador de medidas provisionales.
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
        /// Acción que retorna un listado de medidas provisionales que coincidan con los filtros de búsqueda enviados en el formulario.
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
                var buscadorMedidaProvisional = !string.IsNullOrEmpty(formCollection["txtMedidaProvisional"]) ? formCollection["txtMedidaProvisional"].Trim() : null; // Se obtiene el expediente de la medida provisional descrita en el buscador.
                var buscadorProcesoSancion = !string.IsNullOrEmpty(formCollection["txtProcesoSancion"]) ? formCollection["txtProcesoSancion"].Trim() : null; // Se obtiene el expediente del Procedimiento Sancionatorio descrita en el buscador.
                var listadoRegion = Diccionario.FetchAllRegion(); // Se obtiene un listado de todas las regiones de Chile.
                ViewBag.ListadoRegion = listadoRegion; // Se asocia el listado de regiones.
                ViewBag.ListadoComuna = Diccionario.FetchAllComuna(); // Se obtiene un listado de todas las comunas de Chile.
                ViewBag.ddlRegion = new MultiSelectList(listadoRegion, "RegionId", "Nombre", buscadorRegion); // Se genera un dropdownlist con las regiones de Chile.
                ViewBag.TxtNombre = buscadorUnidadFiscalizable; // Se asocia el nombre de la unidad fiscalizable.
                ViewBag.RegionSeleccionada = buscadorRegion; // Se asocia el listado de las regiones filtradas en el buscador.
                ViewBag.ComunaSeleccionada = buscadorComuna; // Se asocia el listado de comunas filtradas en el buscador.
                ViewBag.txtMedidaProvisional = buscadorMedidaProvisional; // Se asocia el expediente de la medida provisional.
                ViewBag.txtProcesoSancion = buscadorProcesoSancion; // Se asocia el expediente de la proceso sancion.
                return View(medidaProvisionalRepository.BuscarMedidaProvisional(buscadorUnidadFiscalizable, buscadorRegion, buscadorComuna, buscadorMedidaProvisional, buscadorProcesoSancion));
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna la ficha de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public ActionResult Ficha(int id = 0)
        {
            try
            {
                if (!medidaProvisionalRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Medida Provisional en el sistema.";
                    return View("Error");
                }
                return View(medidaProvisionalRepository.ResumenCompleto(id)); // Se obtiene un resumen completo de la medida provisional.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para añadir un documento a una medida provisional.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public ActionResult AgregarDocumento(int id = 0)
        {
            try
            {
                if (!medidaProvisionalRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la medida provisional en el sistema.";
                    return View("Error");
                }
                var medidaProvisional = medidaProvisionalRepository.ResumenCompleto(id); // Se obtiene un resumen de la pre-instrucción.
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisional.EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del procedimiento sancionatorio asociado a la medida provisional, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                ViewBag.ddlTipoDocumento = new SelectList(ObtenerListadoDocumentoMedidaProvisional(), "MedidaProvisionalDocumentoTipoId", "GlosaDocumentoTipo"); // Se genera un dropdownlist de los tipos de documento.
                ViewBag.OrdenDocumento = medidaProvisionalDocumentoRepository.ObtenerProximoNumeroOrden(id); // Se obtiene el orden del nuevo documento.
                return View(medidaProvisional); // Se énvía la información de la pre-instrucción al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar un documento a una medida provisional determinada.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult AgregarDocumento(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var medidaProvisionalId = Convert.ToInt32(formCollection["hdnMedidaProvisional"].Trim()); // Se obtiene el identificador de la medida provisional.
                if (!medidaProvisionalRepository.Exists(medidaProvisionalId)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Medida Provisional en el sistema.";
                    return View("Error");
                }
                var medidaProvisional = medidaProvisionalRepository.ResumenCompleto(medidaProvisionalId); // Se obtiene un resumen de la medida provisional.
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisional.EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del procedimiento sancionatorio asociado a la medida provisional, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var proceso = ValidarFormularioAgregarDocumento(flDocumento); // Se validan las condiciones mínimas para realizar la acción(nombre archivo y tamaño archivo).
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                IngresarMedidaProvisionalDocumento(medidaProvisional, formCollection, flDocumento);// Se ingresa un nuevo registro en la tabla MedidaProvisionalDocumento.
                return RedirectToAction("Ficha", new {id = medidaProvisionalId});// Redirecciona a la ficha de la medida provisional.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que retorna un formulario para editar un documento de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador de la medida provisional.</param>
        /// <returns></returns>
        public ActionResult EditarDocumento(int id = 0)
        {
            try
            {
                if (!medidaProvisionalDocumentoRepository.Exists(id)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de este documento de la medida provisional en el sistema.";
                    return View("Error");
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla MedidaProvisionalDocumento.
                var medidaProvisional = medidaProvisionalRepository.ResumenCompleto(medidaProvisionalDocumento.MedidaProvisionalId); // Se obtiene un resumen de la medida provisional.
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisional.EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del procedimiento sancionatorio asociado a la medida provisional, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                ViewBag.ddlTipoDocumento = new SelectList(ObtenerListadoDocumentoMedidaProvisional(), "MedidaProvisionalDocumentoTipoId", "GlosaDocumentoTipo", medidaProvisionalDocumento.MedidaProvisionalDocumentoTipoId); // Se genera un dropdownlist de los tipos de documento.
                ViewBag.Documento = medidaProvisionalDocumento; // Se asocia el objeto ProcesoSancionDocumento.
                return View(medidaProvisional); // Se énvía la información de la medida provisional al formulario.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que procesa las variables enviadas por 'post' desde el formulario.
        /// Función que se encarga de agregar un documento a una  MP. determinada.
        /// </summary>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult EditarDocumento(FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var medidaProvisionalId = Convert.ToInt32(formCollection["hdnMedidaProvisional"].Trim()); // Se obtiene el identificador de la solicitud MP.
                var medidaProvisionalDocumentoId = Convert.ToInt32(formCollection["hdnDocumentoId"].Trim()); // Se obtiene el identificador de la docmento.
                if (!medidaProvisionalRepository.Exists(medidaProvisionalId)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de la Medida Provisional en el sistema.";
                    return View("Error");
                }
                var medidaProvisional = medidaProvisionalRepository.ResumenCompleto(medidaProvisionalId); // Se obtiene un resumen de la medida provisional.
                if (!medidaProvisionalDocumentoRepository.Exists(medidaProvisionalDocumentoId)) // No existe el registro.
                {
                    TempData["Error"] = "No existen registros de este documento de la medida provisional en el sistema.";
                    return View("Error");
                }
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisional.EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado de la Medida Provisional, por lo que no es posible visualizar la página.";
                    return View("Error");
                }
                var proceso = ValidarFormularioAgregarDocumento(flDocumento); // Se validan las condiciones mínimas para realizar la acción(nombre archivo y tamaño archivo).
                if (!proceso.Respuesta) // Existe algún error de validación.
                {
                    TempData["Error"] = proceso.Mensaje; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(medidaProvisionalDocumentoId); // Se obtiene un registro de la tabla MedidaProvisionalDocumento.
                medidaProvisionalDocumento.ProcesoPublico = false; // Se despublica el documento.
                medidaProvisionalDocumento.Reservado = true; // Se reserva nuevamente el documento.
                medidaProvisionalDocumento.EstadoRegistroId = false; // Se cambia el flag a registro inactivo.
                medidaProvisionalDocumento.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                medidaProvisionalDocumentoRepository.Update(medidaProvisionalDocumento); // Se actualiza un registro de la tabla MedidaProvisionalDocumento.
                IngresarMedidaProvisionalDocumento(medidaProvisional, formCollection, flDocumento); // Se ingresa un nuevo registro en la tabla MedidaProvisionalDocumento.
                return RedirectToAction("Ficha", new { id = medidaProvisionalId }); // Redirecciona a la ficha de la medida provisional.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que se encarga de eliminar un documento asociado a una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador del documento.</param>
        /// <returns></returns>
        public ActionResult EliminarDocumento(int id = 0)
        {
            try
            {
                if (!medidaProvisionalDocumentoRepository.Exists(id)) // No existe el documento.
                {
                    TempData["Error"] = "No existe el registro del documento asociado a la medida provisional."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla MedidaProvisionalDocumento.
                if (medidaProvisionalDocumento.MedidaProvisionalDocumentoTipoId != (byte)EnumMedidaProvisionalTipoDocumento.Otro) // No existe el documento.
                {
                    TempData["Error"] = "No se puede eliminar el documento, ya que no se encuentra dentro del listado de documentos disponibles a eliminar desde SIPROS."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisionalRepository.ResumenCompleto(medidaProvisionalDocumento.MedidaProvisionalId).EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del procedimiento sancionatorio asociado a la medida provisional, por lo que no es posible eliminar el documento.";
                    return View("Error");
                }
                medidaProvisionalDocumento.EstadoRegistroId = false; // Se cambia el flag a registro inactivo.
                medidaProvisionalDocumento.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                medidaProvisionalDocumentoRepository.Update(medidaProvisionalDocumento); // Se actualiza un registro de la tabla MedidaProvisionalDocumento.
                return RedirectToAction("Ficha", "MedidaProvisional", new { id = medidaProvisionalDocumento.MedidaProvisionalId }); // Redirecciona a la ficha de la medida provisional.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que se encarga de publicar un documento asociado a una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador del documento.</param>
        /// <returns></returns>
        public ActionResult PublicarDocumento(int id = 0)
        {
            try
            {
                IMedidaProvisionalDocumentoProcesoPublico medidaProvisionalDocumentoProcesoPublicoRepository = new RMedidaProvisionalDocumentoProcesoPublico(); // Se crea una instancia al repositorio de la tabla MP.
                if (!medidaProvisionalDocumentoRepository.Exists(id)) // No existe el documento.
                {
                    TempData["Error"] = "No existe el registro del documento asociado a la medida provisional."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla MedidaProvisionalDocumento.
                medidaProvisionalDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                medidaProvisionalDocumento.Reservado = false; // Se desactiva el flag de documento reservado.
                medidaProvisionalDocumento.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                medidaProvisionalDocumentoRepository.Update(medidaProvisionalDocumento); // Se actualiza un registro de la tabla MedidaProvisionalDocumento.
                var medidaProvisionalDocumentoProcesoPublico = new MedidaProvisionalDocumentoProcesoPublicoDto // Se crea una instancia del objeto MedidaProvisionalDocumentoProcesoPublico.
                {
                    MedidaProvisionalDocumentoId = id, // Se asocia el identificador del documento de la medida provisional.
                    FechaPublicacion = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                medidaProvisionalDocumentoProcesoPublicoRepository.Add(medidaProvisionalDocumentoProcesoPublico); // Se ingresa un registro en la tabla MedidaProvisionalDocumentoProcesoPublico.
                return RedirectToAction("Ficha", "MedidaProvisional", new { id = medidaProvisionalDocumento.MedidaProvisionalId }); // Redirecciona a la ficha de la medida provisional.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Función que permite despublicar un documento de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador del documento.</param>
        /// <returns></returns>
        public ActionResult DespublicarDocumento(int id = 0)
        {
            try
            {
                if (!medidaProvisionalDocumentoRepository.Exists(id)) // No existe el documento.
                {
                    TempData["Error"] = "No existe el registro del documento asociado a la medida provisional."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla MedidaProvisionalDocumento.
                if (medidaProvisionalDocumento.MedidaProvisionalDocumentoTipoId != (byte)EnumMedidaProvisionalTipoDocumento.Otro) // No existe el documento.
                {
                    TempData["Error"] = "No se puede despublicar el documento, ya que no se encuentra dentro del listado de documentos disponibles a eliminar desde SIPROS."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (!SmaHelper.ValidarAccesoMedidaProvisional(medidaProvisionalRepository.ResumenCompleto(medidaProvisionalDocumento.MedidaProvisionalId).EncargadoSancion)) // Se valida que el usuario este asociado al caso.
                {
                    TempData["Error"] = "El usuario no está asignado como encargado del procedimiento sancionatorio asociado a la medida provisional, por lo que no es posible eliminar el documento.";
                    return View("Error");
                }
                medidaProvisionalDocumento.ProcesoPublico = false; // Se despublica el documento.
                medidaProvisionalDocumento.Reservado = true; // Se reserva nuevamente el documento.
                medidaProvisionalDocumento.UsuarioId = SmaSeguridad.UserId; // Se asocia el identificador del usuario.
                medidaProvisionalDocumentoRepository.Update(medidaProvisionalDocumento); // Se actualiza un registro de la tabla MedidaProvisionalDocumento.
                return RedirectToAction("Ficha", "MedidaProvisional", new { id = medidaProvisionalDocumento.MedidaProvisionalId }); // Redirecciona a la ficha de la medida provisional.

            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns> 
        public ActionResult Solicitud()
        {
            try
            {
                TempData["Error"] = "Funcionalidad en Construcción."; // Se parametriza el mensaje de error.
                return View("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }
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
        /// Función que se encarga de retorna una o más medidas provisionales coincidentes a los parámetros de búsqueda del formulario.
        /// </summary>
        /// <param name="txtBuscador">Texto del buscador.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarMedidaProvisional(string txtBuscador)
        {
            try
            {
                var result = new { Success = "True", listadoMedidaProvisional = antecedenteMedidaProvisionalRepository.ListarMedidaProvisionalDisponible(txtBuscador.Trim()) };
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
        /// <param name="id">Identificador del proceso sancionatorio.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerFechaCalendario(int id)
        {
            try
            {
                IMedidaProvisionalFecha medidaProvisionalFechaRepository = new RMedidaProvisionalFecha(); // Se crea una instancia al repositorio de la tabla MedidaProvisionalFecha.
                var result = new { Success = "True", medidaProvisionalFechas = medidaProvisionalFechaRepository.FetchAllByMedidaProvisionalFechaCalendarioId(id) };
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
        /// Función que se encarga de retorna una o más medidas provisionales asociadas a una unidad fiscalizable determinada.
        /// </summary>
        /// <param name="unidadFiscalizableId">Identificador de una unidad fiscalizable.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult GetMedidaProvisionalByUnidadFiscalizableId(int unidadFiscalizableId)
        {
            try
            {
                var result = new { Success = "True", listadoMedidaProvisional = antecedenteMedidaProvisionalRepository.ListarMedidaProvisionalByUnidadFiscalizableId(unidadFiscalizableId) };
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
        /// Función que retorna un listado de documentos posibles a subir a una MP determinada.
        /// </summary>
        /// <returns></returns>
        private IList<MedidaProvisionalDocumentoTipoDto> ObtenerListadoDocumentoMedidaProvisional()
        {
            try
            {
                IMedidaProvisionalDocumentoTipo medidaProvisionalDocumentoTipoRepository = new RMedidaProvisionalDocumentoTipo();
                return medidaProvisionalDocumentoTipoRepository.FetchAll(new List<Byte>(){ (byte) EnumMedidaProvisionalTipoDocumento.Otro });
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que ingresa un nuevo registro en la tabla MedidaProvisionalDocumento.
        /// </summary>
        /// <param name="medidaProvisional">Objeto DatoMedidaProvisional.</param>
        /// <param name="formCollection">Colección que contiene todos los valores enviados por el formulario.</param>
        /// <param name="flDocumento">Objeto que contiene el documento enviado por el formulario.</param>
        private void IngresarMedidaProvisionalDocumento(DatoMedidaProvisional medidaProvisional, FormCollection formCollection, HttpPostedFileBase flDocumento)
        {
            try
            {
                var medidaProvisionalDocumento = new MedidaProvisionalDocumentoDto // Se crea una instancia del objeto MedidaProvisionalDocumentoDto.
                {
                    MedidaProvisionalId = medidaProvisional.MedidaProvisional.MedidaProvisionalId, // Se asocia el identificador de la medida provisional.
                    MedidaProvisionalDocumentoTipoId = Convert.ToByte(formCollection["ddlTipoDocumento"].Trim()), // Se asocia el identificador del tipo de documento.
                    Orden = Convert.ToByte(formCollection["txtOrden"].Trim()), // Se asocia el orden del documento.
                    FechaDocumento = Convert.ToDateTime(formCollection["txtFechaDocumento"].Trim()), // Se asocia la fecha del documento.
                    NombreDocumento = formCollection["txtNombre"].Trim(), // Se asocia el nombre del documento.                    
                    InternalFileName = Guid.NewGuid().ToString(), // Se asocia el nombre interno que tendrá el archivo.
                    ContentType = flDocumento.ContentType, // Se asocia el tipo de archivo del documento.
                    ContentLength = flDocumento.ContentLength, // Se asocia el tamaño del documento.
                    ExtensionName = Path.GetExtension(flDocumento.FileName).ToLower(), // Se obtiene la extensión del documento.
                    Comprimido = true, // Se asocia el flag de archivo comprimido.
                    Reservado = true, // Se asocia el flag de documento reservado.
                    ProcesoPublico = false, // Se asocia el flag de documento público.
                    EstadoRegistroId = true, // Se asocia el flag de registro activo.
                    UsuarioId = SmaSeguridad.UserId // Se asocia el id del usuario que realizó la acción.
                };
                var medidaProvisionalDirectory = SmaHelper.ObtenerDirectorioDocumentoMedidaProvisional(medidaProvisional.Expediente); // Se genera el path donde se guardará el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se guardará el archivo temporalmente.
                if (!Directory.Exists(medidaProvisionalDirectory)) // Se verifica si existe el directorio.
                    Directory.CreateDirectory(medidaProvisionalDirectory); // Se crea el directorio.
                var pathZip = Path.Combine(pathDocumentoTemp, medidaProvisionalDocumento.InternalFileName); // Se genera el path temporal del archivo.
                flDocumento.SaveAs(pathZip); // Se sube el archivo a la ruta declarada con anterioridad.
                if (!IonicZip.ComprimirArchivo(pathZip, medidaProvisionalDocumento.InternalFileName, medidaProvisionalDirectory + @"\")) // Se comprime el archivo y se copia a la carpeta final.
                {
                    TempData["Error"] = "Ha ocurrido un error al subir el documento al sistema."; // Se asigna un mensaje de error personalizado.
                    throw new Exception(String.Format("Ha ocurrido un error al comprimir el archivo {0}.", flDocumento.FileName)); // Se genera una excepción con un mensaje personalizado del error.
                }
                medidaProvisionalDocumentoRepository.Add(medidaProvisionalDocumento); // Se ingresa un registro en la tabla MedidaProvisionalDocumento.
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Proceso ValidarFormularioAgregarDocumento( HttpPostedFileBase flDocumento)
        {
            try
            {
                var listadoArchivoPermitido = new string[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip", ".rar" };
                var proceso = new Proceso { Respuesta = true }; // Se crea una instancia del objeto Proceso.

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
        #endregion
    }
}