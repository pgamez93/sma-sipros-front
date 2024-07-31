using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using Sipros.Models.Enum;
using LibreriaBaseSma.Base;
using System.Globalization;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;

namespace Sipros.Controllers.General
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de las descarga de documentos.
    /// </summary>
    [AnonimoSma]
    public class DocumentoController : Controller
    {
        #region Propiedades
        private IProcesoSancionDocumento procesoSancionDocumentoRepository = new RProcesoSancionDocumento();
        private readonly IPreInstruccionDocumento _preInstruccionDocumento;

        public DocumentoController(IPreInstruccionDocumento preInstruccionDocumento)
        {
            _preInstruccionDocumento = preInstruccionDocumento;
        }
        #endregion

        #region PARTIAL
        public PartialViewResult _Modal(int idRelacion = 0, bool seguridadArchivo = true)
        {
            try
            {
                ViewBag.IdRelacion = idRelacion;
                ViewBag.SeguridadArchivo = seguridadArchivo;
                ViewBag.ListadoTipos = new MultiSelectList(SolicitudActividad.ObtenerListaDocumentoTipo(), "DocumentoTipoId", "GlosaDocumentoTipo");

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }
        #endregion

        #region ActionResult
        /// <summary>
        /// Acción que redirecciona al index del sistema.
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Función que permite descargar un documento determinado.
        /// </summary>
        /// <param name="id">Identificador del documento.</param>
        /// <param name="t">Tipo de documento.</param>
        /// <returns></returns>
        public ActionResult Descargar(int id = 0, byte t = 0)
        {
            try
            {
                switch (t) // Se valida el tipo de documento a descargar.
                {
                    case 1: // Pre-Instrucción.
                        RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.PreInstrucción, (byte)EnumDestino.Sipros); // Se registra la descarga del documento.
                        return RedirectToAction("DescargarDocumentoPreInstruccion", new { id = id }); // Se procede a descargar el documento.
                    case 2: // Proceso Sancionatorio
                        return RedirectToAction("DescargarDocumentoProcesoSancion", new { id = id });
                    case 4: // Medida Provisional
                        RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.MedidaProvisional, (byte)EnumDestino.Sif); // Se registra la descarga del documento.
                        return RedirectToAction("DescargarDocumentoMedidaProvisional", new { id = id }); // Se procede a descargar el documento.
                    default:
                        return View("Error");
                }
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        /// <summary>
        /// Función que permite descargar un documento de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador del documento de pre-instrucción.</param>
        /// <returns></returns>
        public ActionResult DescargarDocumentoPreInstruccion(int id)
        {
            try
            {
                if (SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Consultor })))
                    return RedirectToAction("AccesoDenegado", "Account");

                PreInstruccionDocumentoDto preInstruccionDocumento;
                if (!_preInstruccionDocumento.Exists(id)) // No existe el documento.
                {
                    TempData["Error"] = "No existe el registro del documento de pre-instrucción."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                if (SmaSeguridad.IsAuthenticated)
                {
                    preInstruccionDocumento = _preInstruccionDocumento.GetById(id);
                    if (preInstruccionDocumento.Reservado && !SmaHelper.ValidarAccesoPreInstruccion(preInstruccionDocumento.PreInstruccionId))
                    {
                        TempData["Error"] = "El usuario no está asignado como encargado de la pre-instrucción, por lo que no es posible visualizar el documento.";
                        return View("Error");
                    }
                }
                else
                    preInstruccionDocumento = _preInstruccionDocumento.ObtenerDocumentoPublico(id);
                if (preInstruccionDocumento == null)
                    return View("Error");
                var downloadFileName = ObtenerNombreDocumento(preInstruccionDocumento); // Se obtiene el nombre completo del archivo.
                var preInstruccionDirectory = SmaHelper.ObtenerDirectorioDocumentoPreInstruccion(preInstruccionDocumento.PreInstruccionId); // Se genera el path donde se aloja el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se descomprimirá el archivo temporalmente.
                var documentoFilePath = Path.Combine(preInstruccionDirectory, preInstruccionDocumento.InternalFileName); // Se genera el nombre del archivo.
                var pathNewFileName = Path.Combine(pathDocumentoTemp, Functions.GetTimestamp()); // Se genera el path del nombre que tendrá el archivo.
                if (preInstruccionDocumento.Comprimido) // Archivo zip.
                {
                    if (!IonicZip.DescomprimirArchivo(String.Format("{0}.zip", documentoFilePath), pathDocumentoTemp)) // Se descomprime el archivo.
                        throw new Exception(); // En caso de error genera una expeción.
                    var pathOriginal = Path.Combine(pathDocumentoTemp, preInstruccionDocumento.InternalFileName); // Se genera el path del archivo comprimido.
                    System.IO.File.Move(pathOriginal, pathNewFileName); // Se cambia de nombre el archivo.
                    if (preInstruccionDocumento.ContentType == "application/zip" || preInstruccionDocumento.ContentType == "application/x-zip-compressed" || preInstruccionDocumento.ContentType == "application/octet-stream" || preInstruccionDocumento.ContentType == "application/rar")
                        return File(System.IO.File.OpenRead(pathNewFileName), "application/x-zip-compressed", downloadFileName + ".zip");
                    else
                        return File(System.IO.File.OpenRead(pathNewFileName), preInstruccionDocumento.ContentType, downloadFileName);
                }
                else // Archivo normal.
                {
                    System.IO.File.Copy(documentoFilePath, pathNewFileName); // Se cambia de nombre el archivo.
                    if (preInstruccionDocumento.ContentType == "application/zip" || preInstruccionDocumento.ContentType == "application/x-zip-compressed")
                        return File(System.IO.File.OpenRead(pathNewFileName), preInstruccionDocumento.ContentType, downloadFileName + ".zip");
                    else if (preInstruccionDocumento.ContentType == "application/octet-stream" || preInstruccionDocumento.ContentType == "application/rar")
                        return File(System.IO.File.OpenRead(pathNewFileName), preInstruccionDocumento.ContentType, downloadFileName + ".rar");
                    else
                        return File(System.IO.File.OpenRead(pathNewFileName), preInstruccionDocumento.ContentType, downloadFileName);
                }
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        /// <summary>
        /// Función que permite descargar un documento de un procedimiento sancionatorio.
        /// </summary>
        /// <param name="id">Identificador del documento de un procedimiento sancionatorio.</param>
        /// <returns></returns>
        public async Task<ActionResult> DescargarDocumentoProcesoSancion(int id)
        {
            try
            {
                IProcesoSancion procesoSancionRepository = new RProcesoSancion();
                ProcesoSancionDocumentoDto procesoSancionDocumento;
                var existeDocumento = await procesoSancionDocumentoRepository.Exists(id);
                if (!existeDocumento)
                {
                    TempData["Error"] = "No existe el registro del documento del procedimiento sancionatorio.";
                    return View("Error");
                }
                if (SmaSeguridad.IsAuthenticated)
                {
                    procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(id);
                    var esEncargado = SmaHelper.ValidarAccesoProcesoSancion(procesoSancionDocumento.ProcesoSancionId);
                    if ((procesoSancionDocumento.Reservado && !esEncargado) ||
                        (!procesoSancionDocumento.ProcesoPublico && !esEncargado && SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Consultor })))                        )
                    {
                        TempData["Error"] = "El usuario no está asignado como encargado del Procedimiento Sancionatorio, por lo que no es posible visualizar el documento.";
                        return View("Error");
                    }
                }
                else
                    procesoSancionDocumento = await procesoSancionDocumentoRepository.ObtenerDocumentoPublico(id);
                if (procesoSancionDocumento == null)
                    return View("Error");
                var procesoSancion = procesoSancionRepository.GetById(procesoSancionDocumento.ProcesoSancionId);
                if (procesoSancion == null)
                    return View("Error");
                var downloadFileName = ObtenerNombreDocumento(procesoSancionDocumento);
                var directorioProcesoSancion = SmaHelper.ObtenerDirectorioDocumentoProcesoSancion(procesoSancion.Expediente);
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento();
                var documentoFilePath = Path.Combine(directorioProcesoSancion, procesoSancionDocumento.InternalFileName);
                var pathNewFileName = Path.Combine(pathDocumentoTemp, Functions.GetTimestamp());
                if (procesoSancionDocumento.Comprimido)
                {
                    IonicZip ionicZip = new IonicZip();
                    var resultExtractFile = await ionicZip.ExtractFileAsync($"{documentoFilePath}.zip", pathDocumentoTemp);
                    if (!resultExtractFile)
                    {
                        TempData["Error"] = $"Ha ocurrido un error al descomprimir el documento {procesoSancionDocumento.Nombre}.";
                        return View("Error");
                    }
                    var pathOriginal = Path.Combine(pathDocumentoTemp, procesoSancionDocumento.InternalFileName);
                    await Task.Run(() => { System.IO.File.Move(pathOriginal, pathNewFileName); });
                    var dataBytes = System.IO.File.ReadAllBytes(pathNewFileName);
                    switch (procesoSancionDocumento.ContentType)
                    {
                        case "application/zip":
                        case "application/x-zip-compressed":
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, $"{downloadFileName}.zip");
                        case "application/rar":
                        case "application/octet-stream":
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, $"{downloadFileName}.rar");
                        default:
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, downloadFileName);
                    }
                }
                else
                {
                    await Task.Run(() => { System.IO.File.Copy(documentoFilePath, pathNewFileName, true); });
                    var dataBytes = System.IO.File.ReadAllBytes(pathNewFileName);
                    switch (procesoSancionDocumento.ContentType)
                    {
                        case "application/zip":
                        case "application/x-zip-compressed":
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, $"{downloadFileName}.zip");
                        case "application/rar":
                        case "application/octet-stream":
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, $"{downloadFileName}.rar"); ;
                        default:
                            RegistrarDescargaDocumento(id, (byte)EnumModuloTipoDocumento.ProcesoSancionatorio, (byte)EnumDestino.Sipros);
                            return File(dataBytes, procesoSancionDocumento.ContentType, downloadFileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        /// <summary>
        /// Función que permite descargar un documento de una medida provisional determinada.
        /// </summary>
        /// <param name="id">Identificador del documento de una medida provisional.</param>
        /// <returns></returns>
        public ActionResult DescargarDocumentoMedidaProvisional(int id)
        {
            try
            {
                if (SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Consultor })))
                    return RedirectToAction("AccesoDenegado", "Account");

                IMedidaProvisionalDocumento medidaProvisionalDocumentoRepository = new RMedidaProvisionalDocumento(); // Se crea una instancia al repositorio de la tabla MP.
                IMedidaProvisional medidaProvisionalRepository = new RMedidaProvisional(); // Se crea una instancia al repositorio de la tabla MP.
                if (!medidaProvisionalDocumentoRepository.Exists(id)) // No existe el documento.
                {
                    TempData["Error"] = "No existe el registro del documento de Medida Provisional."; // Se parametriza el mensaje de error.
                    return View("Error"); // Redirecciona a la página de error.
                }
                var medidaProvisionalDocumento = medidaProvisionalDocumentoRepository.GetById(id); // Se obtiene un registro de la tabla MP.
                var mp = medidaProvisionalRepository.GetById(medidaProvisionalDocumento.MedidaProvisionalId);
                var downloadFileName = ObtenerNombreDocumento(medidaProvisionalDocumento); // Se obtiene el nombre completo del archivo.
                var mpDirectory = SmaHelper.ObtenerDirectorioDocumentoMedidaProvisional(mp.Expediente); // Se genera el path donde se aloja el documento.
                var pathDocumentoTemp = SmaHelper.ObtenerDirectorioTemporalDocumento(); // Se obtiene la ruta donde se descomprimirá el archivo temporalmente.
                var documentoFilePath = Path.Combine(mpDirectory, medidaProvisionalDocumento.InternalFileName); // Se genera el nombre del archivo.
                var pathNewFileName = Path.Combine(pathDocumentoTemp, Functions.GetTimestamp()); // Se genera el path del nombre que tendrá el archivo.
                if (medidaProvisionalDocumento.Comprimido) // Archivo zip.
                {
                    if (!IonicZip.DescomprimirArchivo(String.Format("{0}.zip", documentoFilePath), pathDocumentoTemp)) // Se descomprime el archivo.
                        throw new Exception(); // En caso de error genera una expeción.
                    var pathOriginal = Path.Combine(pathDocumentoTemp, medidaProvisionalDocumento.InternalFileName); // Se genera el path del archivo comprimido.
                    System.IO.File.Move(pathOriginal, pathNewFileName); // Se cambia de nombre el archivo.
                    if (medidaProvisionalDocumento.ContentType == "application/zip" || medidaProvisionalDocumento.ContentType == "application/x-zip-compressed" || medidaProvisionalDocumento.ContentType == "application/octet-stream" || medidaProvisionalDocumento.ContentType == "application/rar")
                        return File(System.IO.File.OpenRead(pathNewFileName), "application/x-zip-compressed", downloadFileName + ".zip");
                    else
                        return File(System.IO.File.OpenRead(pathNewFileName), medidaProvisionalDocumento.ContentType, downloadFileName);
                }
                else // Archivo normal.
                {
                    System.IO.File.Copy(documentoFilePath, pathNewFileName, true); // Se cambia de nombre el archivo.
                    if (medidaProvisionalDocumento.ContentType == "application/zip" || medidaProvisionalDocumento.ContentType == "application/x-zip-compressed")
                        return File(System.IO.File.OpenRead(pathNewFileName), medidaProvisionalDocumento.ContentType, downloadFileName + ".zip");
                    else if (medidaProvisionalDocumento.ContentType == "application/octet-stream" || medidaProvisionalDocumento.ContentType == "application/rar")
                        return File(System.IO.File.OpenRead(pathNewFileName), medidaProvisionalDocumento.ContentType, downloadFileName + ".rar");
                    else
                        return File(System.IO.File.OpenRead(pathNewFileName), medidaProvisionalDocumento.ContentType, downloadFileName);
                }
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        public ActionResult DescargarDocumento(int documentoId)
        {
            try
            {
                if (SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Consultor })))
                    return RedirectToAction("AccesoDenegado", "Account");

                var documento = SolicitudActividad.ObtenerDocumentoPorId(documentoId);

                if (documento == null)
                {
                    return HttpNotFound();
                }
                else
                {
                    string rutaDocumento = documento.Ruta;
                    string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");

                    string ruta = DocumentoSharp.DescargarDocumento(rutaDocumento, rutaDocumentoTemp, documento.Guid, (bool)documento.Comprimido);

                    if (ruta != string.Empty)
                    {
                        return File(ruta, documento.Extension, documento.NombreArchivo);
                    }
                    return HttpNotFound();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult DescargarPlantilla(string t = "ruido")
        {
            string filePath = string.Empty;
            switch(t)
            {
                default:
                    filePath = Functions.ObtenerValorAppSettings("RutaPlantillaDocumentoRuido");
                    break;
            }

            if (string.IsNullOrEmpty(filePath))
                return new HttpStatusCodeResult(404);

            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            Response.AddHeader("Content-Disposition", $"attachment; filename= {filePath.Substring(filePath.LastIndexOf("\\", StringComparison.Ordinal) + 1).ToString(CultureInfo.InvariantCulture)}");
            Response.ContentType = "application/zip";
            Response.TransmitFile(filePath);
            Response.End();

            return new HttpStatusCodeResult(200);
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de eliminar un documento asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public async Task<JsonResult> Eliminar(int procesoSancionDocumentoId)
        {
            try
            {
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(procesoSancionDocumentoId); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                if (procesoSancionDocumento == null) // No existe el registro.
                    return Json(new { Success = "False", Mensaje = "El documento no existe en el sistema." }, JsonRequestBehavior.AllowGet); // Se envía el mensaje del error.
                procesoSancionDocumento.EstadoRegistroId = false; // Se desactiva el flag de registro activo.
                procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                ReordenarDocumentoProcesoSancion(procesoSancionDocumento.ProcesoSancionId); // Se reordenan los documentos del proceso sancionatorio.
                return Json(new { Success = "True" }, JsonRequestBehavior.AllowGet); // Se envía el acuso recibo de la acción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de publicar un documento asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public async Task<JsonResult> Publicar(int procesoSancionDocumentoId)
        {
            try
            {
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(procesoSancionDocumentoId); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                if (procesoSancionDocumento == null) // No existe el registro.
                    return Json(new { Success = "False", Mensaje = "El documento no existe en el sistema." }, JsonRequestBehavior.AllowGet); // Se envía el mensaje del error.
                procesoSancionDocumento.ProcesoPublico = true; // Se activa el flag de documento público.
                procesoSancionDocumento.Reservado = false; // Se desactiva el flag de documento reservado.
                procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                IngresarHistorialPublicacionDocumento(procesoSancionDocumento.ProcesoSancionDocumentoId); // Se ingresa un registro en la tabla HistorialPublicacionDocumento.
                return Json(new { Success = "True" }, JsonRequestBehavior.AllowGet); // Se envía el acuso recibo de la acción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de despublicar un documento asociado a un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionDocumentoId">Identificador del documento.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public async Task<JsonResult> Despublicar(int procesoSancionDocumentoId)
        {
            try
            {
                var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(procesoSancionDocumentoId);
                if (procesoSancionDocumento == null)
                    return Json(new { Success = "False", Mensaje = "El documento no existe en el sistema." }, JsonRequestBehavior.AllowGet);
                procesoSancionDocumento.ProcesoPublico = false;
                procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId;
                procesoSancionDocumentoRepository.Update(procesoSancionDocumento);
                if (procesoSancionDocumentoRepository.FetchAll(procesoSancionDocumento.ProcesoSancionId).Any(d => d.ProcesoPublico) == false)
                {
                    IProcesoSancion procesosancionRepository = new RProcesoSancion();
                    var procesoSancion = procesosancionRepository.GetById(procesoSancionDocumento.ProcesoSancionId);
                    procesoSancion.ProcesoPublico = false;
                    procesoSancion.UsuarioId = SmaSeguridad.UserId;
                    procesosancionRepository.Update(procesoSancion);
                    return Json(new { Success = "True", Despublicar = "True" }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { Success = "True", Despublicar = "False" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de reordenar los documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="documentoId">Listado de identificadores del documento.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public async Task<JsonResult> ReordenarDocumento(IList<int> documentoId)
        {
            try
            {
                var numeroDocumento = 1; // Se declara variable del número del documento.
                if (documentoId != null && documentoId.Count > 0) // Existen propuestas que se aprobaron.
                {
                    foreach (int item in documentoId) // Se recorre el listado.
                    {
                        var procesoSancionDocumento = await procesoSancionDocumentoRepository.GetById(item); // Se obtiene un registro de la tabla ProcesoSancionDocumento.
                        if (procesoSancionDocumento == null) // No existe el registro.
                            return Json(new { Success = "False", Mensaje = "Uno de los documentos a reordenar no existe en el sitema." }, JsonRequestBehavior.AllowGet); // Se envía el mensaje del error.
                        if (procesoSancionDocumento.Orden != numeroDocumento) // El número es diferente.
                        {
                            procesoSancionDocumento.Orden = numeroDocumento; // Se asocia el número del documento.
                            procesoSancionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                            procesoSancionDocumentoRepository.Update(procesoSancionDocumento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                        }
                        numeroDocumento++; // Se incrementa el número del documento.
                    }
                }
                return Json(new { Success = "True" }, JsonRequestBehavior.AllowGet); // Se envía el acuso recibo de la acción.
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                var result = new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Función que se encarga de eliminar un documento asociado a una pre-instrucción determinada.
        /// </summary>
        /// <param name="preInstruccionDocumentoId">Identificador del documento.</param>
        /// <returns></returns>
        [HttpPost, AccesoSma]
        public JsonResult EliminarDocumentoPreInstruccion(int preInstruccionDocumentoId)
        {
            try
            {
                var preInstruccionDocumento = _preInstruccionDocumento.GetById(preInstruccionDocumentoId); // Se obtiene un registro de la tabla PreInstruccionDocumento.
                if (preInstruccionDocumento == null) // No existe el registro.
                    return Json(new { Success = "False", Mensaje = "El documento no existe en el sistema." }, JsonRequestBehavior.AllowGet); // Se envía el mensaje del error.
                preInstruccionDocumento.EstadoRegistroId = false; // Se desactiva el flag de registro activo.
                preInstruccionDocumento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                _preInstruccionDocumento.Update(preInstruccionDocumento); // Se actualiza un registro de la tabla PreInstruccionDocumento.
                ReordenarDocumentoPreInstruccion(preInstruccionDocumento.PreInstruccionId); // Se reordenan los documentos de la pre-instrucción.
                return Json(new { Success = "True" }, JsonRequestBehavior.AllowGet); // Se envía el acuso recibo de la acción.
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
        /// Método que se encarga de registrar la descarga del documento.
        /// </summary>
        /// <param name="id">Identificador del documento.</param>
        /// <param name="moduloTipoDocumentoId">Identificador del tipo de documento.</param>
        /// <param name="destinoId">Identificador de la tabla de destino.</param>
        private void RegistrarDescargaDocumento(int id, byte moduloTipoDocumentoId, byte destinoId)
        {
            IHistorialDescargaDocumento historialDescargaDocumentoRepository = new RHistorialDescargaDocumento(); // Se crea una instancia al repositorio de la tabla HistorialDescargaDocumento.
            var userAgent = Functions.ObtenerCapacidadesNavegador(); // Se obtiene información de las capacidades del navegador.
            historialDescargaDocumentoRepository.Add(new HistorialDescargaDocumentoDto
            {
                ModuloTipoDocumentoId = moduloTipoDocumentoId, // Se asocia el tipo de documento.
                FechaRegistro = DateTime.Now, // Se asocia la fecha y hora actual del sistema.
                DocumentoId = id, // Se asocia el identificador del documento.
                UsuarioId = SmaSeguridad.IsAuthenticated ? SmaSeguridad.UserId : 0, // Se asocia el identificador del usuario.
                DireccionIp = Functions.ObtenerIpLocal(), // Se asocia la ip del usuario.
                Url = HttpContext.Request.Url.AbsoluteUri, // Se asocia la url del navegador.
                Navegador = userAgent.Browser, // Se asocia el nombre del navegador.
                NavegadorVersion = userAgent.Version, // Se asocia la versión del navegador.
                SistemaOperativo = userAgent.Platform // Se asocia el sistema operativo utilizado por el cliente
            }, destinoId);
        }

        /// <summary>
        /// Función que retorna el nombre del documento junto con su extensión.
        /// </summary>
        /// <param name="preInstruccionDocumentoDto">Objeto PreInstruccionDocumentoDto.</param>
        /// <returns></returns>
        private String ObtenerNombreDocumento(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                if (!string.IsNullOrEmpty(preInstruccionDocumentoDto.ExtensionName)) // Existe extensión del documento.
                    return String.Format("{0}{1}", preInstruccionDocumentoDto.Nombre, preInstruccionDocumentoDto.ExtensionName); // Se construye y retorna el nombre completo del archivo.
                else // Caso contrario.
                {
                    if (!string.IsNullOrEmpty(preInstruccionDocumentoDto.ContentType)) // Existe ContentType.
                    {
                        switch (preInstruccionDocumentoDto.ContentType.ToLower()) // Se valida ContentType.
                        {
                            case "application/pdf": // Pdf.
                                return preInstruccionDocumentoDto.Nombre + ".pdf";
                            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document": // Word.
                                return preInstruccionDocumentoDto.Nombre + ".docx";
                        }
                    }
                    return preInstruccionDocumentoDto.Nombre; // Se retorna el nombre del documento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el nombre del documento junto con su extensión.
        /// </summary>
        /// <param name="procesoSancionDocumentoDto">Objeto ProcesoSancionDocumentoDto.</param>
        /// <returns></returns>
        private String ObtenerNombreDocumento(ProcesoSancionDocumentoDto procesoSancionDocumentoDto)
        {
            try
            {
                if (!string.IsNullOrEmpty(procesoSancionDocumentoDto.ExtensionName)) // Existe extensión del documento.
                    return String.Format("{0}{1}", procesoSancionDocumentoDto.Nombre, procesoSancionDocumentoDto.ExtensionName); // Se construye y retorna el nombre completo del archivo.
                else // Caso contrario.
                {
                    if (!string.IsNullOrEmpty(procesoSancionDocumentoDto.ContentType)) // Existe ContentType.
                    {
                        switch (procesoSancionDocumentoDto.ContentType.ToLower()) // Se valida ContentType.
                        {
                            case "application/pdf": // Pdf.
                                return procesoSancionDocumentoDto.Nombre + ".pdf";
                            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document": // Word.
                                return procesoSancionDocumentoDto.Nombre + ".docx";
                        }
                    }
                    return procesoSancionDocumentoDto.Nombre; // Se retorna el nombre del documento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna el nombre del documento junto con su extensión.
        /// </summary>
        /// <param name="medidaProvisionalDocumentoDto">Objeto MedidaProvisionalDocumentoDto.</param>
        /// <returns></returns>
        private String ObtenerNombreDocumento(MedidaProvisionalDocumentoDto medidaProvisionalDocumentoDto)
        {
            try
            {
                if (!string.IsNullOrEmpty(medidaProvisionalDocumentoDto.ExtensionName)) // Existe extensión del documento.
                    return String.Format("{0}{1}", medidaProvisionalDocumentoDto.NombreDocumento, medidaProvisionalDocumentoDto.ExtensionName); // Se construye y retorna el nombre completo del archivo.
                else // Caso contrario.
                {
                    if (!string.IsNullOrEmpty(medidaProvisionalDocumentoDto.ContentType)) // Existe ContentType.
                    {
                        switch (medidaProvisionalDocumentoDto.ContentType.ToLower()) // Se valida ContentType.
                        {
                            case "application/pdf": // Pdf.
                                return medidaProvisionalDocumentoDto.NombreDocumento + ".pdf";
                            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document": // Word.
                                return medidaProvisionalDocumentoDto.NombreDocumento + ".docx";
                        }
                    }
                    return medidaProvisionalDocumentoDto.NombreDocumento; // Se retorna el nombre del documento.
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
        /// Método que se encarga de reordenar los documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador del proceso sancionatorio.</param>
        private void ReordenarDocumentoProcesoSancion(int procesoSancionId)
        {
            try
            {
                var numeroDocumento = 1; // Se declara variable del número del documento.
                var listadoDocumentoSancionatorio = procesoSancionDocumentoRepository.FetchAll(procesoSancionId); // Se obtiene un listado de los documentos de un proceso sancionatorio determinado.
                foreach (var documento in listadoDocumentoSancionatorio) // Se recorre el listado.
                {
                    if (documento.Orden != numeroDocumento) // El número es diferente.
                    {
                        documento.Orden = numeroDocumento; // Se asocia el número del documento.
                        documento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                        procesoSancionDocumentoRepository.Update(documento); // Se actualiza un registro de la tabla ProcesoSancionDocumento.
                    }
                    numeroDocumento++; // Se incrementa el número del documento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método que se encarga de reordenar los documentos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="preInstruccionId">Identificador del proceso sancionatorio.</param>
        private void ReordenarDocumentoPreInstruccion(int preInstruccionId)
        {
            try
            {
                var numeroDocumento = 1; // Se declara variable del número del documento.
                var listadoDocumentoPreInstruccion = _preInstruccionDocumento.FetchAll(preInstruccionId); // Se obtiene un listado de los documentos de una pre-instrucción determinada.
                foreach (var documento in listadoDocumentoPreInstruccion) // Se recorre el listado.
                {
                    if (documento.Orden != numeroDocumento) // El número es diferente.
                    {
                        documento.Orden = Convert.ToByte(numeroDocumento); // Se asocia el número del documento.
                        documento.UsuarioId = SmaSeguridad.UserId; // Se actualiza el identificador del usuario que realiza la acción.
                        _preInstruccionDocumento.Update(documento); // Se actualiza un registro de la tabla PreInstruccionDocumento.
                    }
                    numeroDocumento++; // Se incrementa el número del documento.
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}