using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Net.Http;
using Sipros.Services;
using AutenticacionSma;
using System.Threading;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using LibreriaBaseSma.Servicios;
using LibreriaBaseSma.BusquedaService;
using Instrumento = LibreriaBaseSma.Servicios.Instrumento;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Configuration;
using DataTransferObject.General;
using DataTransferObject.Dto;
using Sipros.Models.Enum;

namespace Sipros.Controllers.Universal
{
    [AccesoSma]
    public class FichaController : Controller
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly IDenunciaService _denunciaService;

        public FichaController(IDenunciaService denunciaService)
        {
            _denunciaService = denunciaService;
        }

        #region ActionResult
        public ActionResult Denuncia(int id = 0)
        {
            if (id == 0)
            {
                TempData["Error"] = "No existe la información requerida";
                return View("Error");
            }
            ViewBag.Id = id;
            return View();
        }
        public async System.Threading.Tasks.Task<ActionResult> IncidenteAmbiental(int id = 0)
        {
            if (id > 0)
            {
                TempData["title"] = "Incidente Ambiental";
                ViewBag.Id = id;
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
        }
        public static async Task<bool> ExisteIncidenteAmbiental(int id)
        {
            // Resultado buscado
            bool resultado = false;

            try
            {
                HttpClient Client = new HttpClient();
                var token = ConfigurationManager.AppSettings["TokenSSA"];
                // Llamada al rest.
                Client.DefaultRequestHeaders.Accept.Clear();
                Client.DefaultRequestHeaders.Add("X-SSA-API-KEY", token);
                string url = ConfigurationManager.AppSettings["ExisteIncidenteAmbiental"] + id;
                var strTask = Client.GetAsync(url);
                var msg = await strTask;

                // Se obtiene el resultado
                if (msg.IsSuccessStatusCode)
                {
                    var data = JsonConvert.DeserializeObject<Response>((await msg.Content.ReadAsStringAsync())).Data;
                    if (data != null)
                    {
                        resultado = true;
                    }
                }

                // Se retornan los datos.
                return resultado;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return resultado;
            }
        }

        public ActionResult MedidaProvisional(int id = 0)
        {
            if (id == 0)
            {
                TempData["Error"] = "No existe la información requerida";
                return View("Error");
            }
            ViewBag.Id = id;
            return View();
        }

        public ActionResult ProcesoFiscalizacion(int id = 0)
        {
            if (id > 0)
            {
                TempData["title"] = "Proceso Fiscalización";
                ViewBag.Id = id;
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
        }

        public ActionResult ProcesoSancion(int id = 0)
        {
            if (id == 0)
            {
                TempData["Error"] = "No existe la información requerida";
                return View("Error");
            }
            ViewBag.Id = id;
            return View();
        }

        public ActionResult RCA(int id = 0)
        {
            if (id > 0 && Instrumento.ExisteRca(id))
            {
                TempData["title"] = "Resolución de Calificación Ambiental";
                ViewBag.Id = id;// instrumentoSmaId
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
        }

        public ActionResult Safa(int id = 0)
        {
            TempData["Error"] = "Esta página se encuentra en construcción.";
            return View("Error");
        }

        public ActionResult SeguimientoAmbiental(int id = 0)
        {
            if (id > 0)
            {
                TempData["title"] = "Seguimiento Ambiental";
                ViewBag.Id = id;
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
        }

        public ActionResult UnidadFiscalizable(int id = 0)
        {
            if (id > 0)
            {
                TempData["title"] = "Unidad Fiscalizable";
                ViewBag.Id = id;
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
        }
        #endregion

        #region PARTIAL
        public PartialViewResult _Denuncia(int id = 0)
        {
            try
            {
                var denuncia = Busqueda.ObtenerFichaDenuncia(id); // Se obtiene la ficha de una denuncia determinada.
                if (denuncia != null) // Existe el registro.
                {
                    ViewBag.ListadoRegion = Diccionario.FetchAllRegion();
                    ViewBag.SistemaId = Functions.ObtenerValorAppSettingsInt("SistemaId");
                    return PartialView(denuncia);
                }

                TempData["Error"] = "No existen registros de la denuncia en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public async Task<PartialViewResult> _IncidenteAmbiental(int id = 0)
        {
            try
            {
                var _id = id.ToString().PadLeft(12, '0');
                byte[] idCast = System.Text.Encoding.UTF8.GetBytes(_id);
                string idR = Convert.ToBase64String(idCast);

                // IncidenteAmbiental incidente = Busqueda.ObtenerIncidentePorId(id);
                EnviromentIncident incidente = new EnviromentIncident();
                incidente = await GetIncidenteAmbientalById(idR);

                if (incidente != null)
                {
                    ViewBag.IncidenteId = id;
                    return PartialView(incidente);
                }
                TempData["Error"] = "No existen registros del Incidente Ambiental en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public static async Task<EnviromentIncident> GetIncidenteAmbientalById(string id)
        {
            try
            {
                // Resultado buscado.
                EnviromentIncident resultado = new EnviromentIncident();

                // Llamada al rest
                client.DefaultRequestHeaders.Accept.Clear();
                string url = ConfigurationManager.AppSettings["GetIncidenteAmbiental"].Replace("{id}", id);
                var strTask = await client.GetAsync(url);
                var msg = strTask;

                // Se obtiene el resultado
                if (msg.IsSuccessStatusCode)
                {
                    var strdata = await msg.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Response>((strdata)).Data.data;
                    if (data != null)
                    {
                        var doc = JsonConvert.DeserializeObject<Response>((strdata)).Data.documents;
                        IncidenteAmbientalDto r = JsonConvert.DeserializeObject<IncidenteAmbientalDto>(Convert.ToString(data));
                        List<IncidenteDocumento> d = JsonConvert.DeserializeObject<List<IncidenteDocumento>>(Convert.ToString(doc));
                        resultado.incidenteAmbientalDto = r;
                        resultado.documento = d;
                    }
                }

                // Se retorna el resultado.
                return resultado;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public PartialViewResult _MedidaProvisional(int id = 0)
        {
            try
            {
                var medidaProvisional = Busqueda.ObtenerFichaMedidaProvisional(id); // Se obtiene la ficha de una medida provisional determinada.
                ViewBag.SistemaId = Functions.ObtenerValorAppSettingsInt("SistemaId");
                if (medidaProvisional != null) // Existe el registro.
                    return PartialView(medidaProvisional);
                TempData["Error"] = "No existen registros de la medida provisional en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public PartialViewResult _ProcesoFiscalizacion(int id = 0)
        {
            try
            {
                ViewBag.Id = id;
                FichaProcesoFiscalizacion proceso = Busqueda.ObtenerFichaProcesoFiscalizacion(id, SmaSeguridad.UserId);
                ViewBag.SistemaId = Functions.ObtenerValorAppSettingsInt("SistemaId");
                if (proceso != null)
                    return PartialView(proceso);
                TempData["Error"] = "No existen registros del proceso de fiscalización en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public PartialViewResult _ProcesoSancion(int id = 0)
        {
            try
            {
                var procesoSancion = Busqueda.ObtenerFichaProcesoSancion(id); // Se obtiene la ficha de un proceso sancionatorio determinado.
                if (procesoSancion != null) // Existe el registro.
                    return PartialView(procesoSancion);
                TempData["Error"] = "No existen registros del procedimiento sancionatorio en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public PartialViewResult _RCA(int id = 0)
        {
            try
            {
                FichaRca rca = Busqueda.ObtenerFichaRca(id);
                if (rca != null)
                    return PartialView(rca);
                TempData["Error"] = "No existen registros de la RCA en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public PartialViewResult _SeguimientoAmbiental(int id = 0)
        {
            try
            {
                LibreriaBaseSma.BusquedaService.SeguimientoAmbiental informe = Busqueda.FichaSeguimientoAmbiental(id);
                if (informe != null)
                {
                    ViewBag.InformeId = id;
                    ViewBag.MatrizAmbiental =
                    informe.SubcomponentesAmbientales?.Where(f => f.TipoSubcomponenteAmbientalId == null).ToList();
                    ViewBag.SubcomponentesReceptor = informe.SubcomponentesAmbientales?.Where(f => f.TipoSubcomponenteAmbientalId == TipoSubcomponenteAmbiental.Receptor).ToList();
                    ViewBag.SubcomponentesEmisor = informe.SubcomponentesAmbientales?.Where(f => f.TipoSubcomponenteAmbientalId == TipoSubcomponenteAmbiental.Emision).ToList();
                    ViewBag.LotesActividad = LibreriaBaseSma.Servicios.ProcesoFiscalizacion.ObtenerLotesPorAntecedenteId(id, TipoReporte.ReporteSeguimientoAmbiental);
                    return PartialView(informe);
                }

                TempData["Error"] = "No existen registros del seguimiento ambiental en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }

        public PartialViewResult _UnidadFiscalizable(int id = 0)
        {
            try
            {
                FichaUnidadFiscalizable unidad = Busqueda.ObtenerFichaUnidadFiscalizable(id);
                ViewBag.UnidadFiscalizableId = id;
                ViewBag.SistemaId = Functions.ObtenerValorAppSettingsInt("SistemaId");
                if (unidad != null)
                    return PartialView(unidad);
                TempData["Error"] = "No existen registros de la Unidad Fiscalizable en el sistema.";
                return PartialView("Error");
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView("Error");
            }
        }
        #endregion

        #region DOCUMENTOS
        public async Task<ActionResult> DescargarDocumento(int id)
        {
            try
            {
                var documento = Busqueda.ObtenerDocumentoProceso(id);
                if (documento == null)
                    return HttpNotFound();
                else
                {
                    if (documento.Publicado == false && SmaHelper.ValidarPerfilUsuario(new List<int>(new int[] { (int)EnumPerfil.Consultor })))
                        return RedirectToAction("AccesoDenegado", "Account");

                    string docGuid = Functions.GetNombreArchivo(documento.Path);
                    string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");
                    string ruta = DocumentoSharp.DescargarDocumento(documento.Path, rutaDocumentoTemp, docGuid, documento.Comprimido ?? false);
                    if (!string.IsNullOrEmpty(ruta))
                        return File(ruta, documento.ContentType, documento.FileName);
                    else
                    {
                        var link = await _denunciaService.GetDocumentoByDocumentoId(id);
                        if (link?.LinkDocumento != null)
                        {
                            string extensionArchivo = "";
                            try
                            {
                                extensionArchivo = documento.Extension.Split('/')[1];
                            }
                            catch
                            {
                                extensionArchivo = Functions.ObtenerExtensionPorContentType(link.Extension);
                            }
                            string nameFileServer = GetFileServer(link.LinkDocumento);
                            string extensionFileServer = GetExtension(link.LinkDocumento);
                            string guidTemp, tempFileName, downloadFile;

                            // All 1 Variables para descargar el archivo
                            guidTemp = Guid.NewGuid().ToString();
                            tempFileName = Path.Combine(rutaDocumentoTemp, guidTemp);
                            downloadFile = tempFileName;

                            // All 2 Se descarga el archivo en la ruta temporal
                            var httpClient = new HttpClient();
                            var httpResponse = await httpClient.GetAsync(link.LinkDocumento);
                            if (!string.IsNullOrEmpty(extensionFileServer))
                                tempFileName += "." + extensionFileServer;
                            else
                                tempFileName += "." + extensionArchivo;

                            using (var fs = System.IO.File.Create(tempFileName))
                                await httpResponse.Content.CopyToAsync(fs);

                            if (extensionFileServer.Equals("zip"))
                            {
                                // Zip 1 Crea carpeta para descomprimir el archivo
                                var guidSub = Guid.NewGuid().ToString();
                                string tempSubDirectory = Path.Combine(rutaDocumentoTemp, guidSub);
                                string tempSubFile = Path.Combine(tempSubDirectory, nameFileServer);
                                Directory.CreateDirectory(tempSubDirectory);

                                // Zip 2 Descomprime el archivo como subArchivo en el subDirectorio
                                IonicZip.DescomprimirArchivo(tempFileName, tempSubDirectory);

                                // Zip 3 Se borra el archivo descargado
                                System.IO.File.Delete(downloadFile + "." + extensionFileServer);

                                // Zip 4 Copia el subArchivo descomprimido en la ruta temporal
                                downloadFile = Path.Combine(rutaDocumentoTemp, guidSub + "." + extensionArchivo);
                                System.IO.File.Copy(tempSubFile, downloadFile, true);

                                // Zip 5 Se borra el SubArchivo y el subDirectorio
                                System.IO.File.Delete(tempSubFile);
                                Directory.Delete(tempSubDirectory);
                                tempFileName = downloadFile;
                            }

                            return File(tempFileName, link.Extension, link.NombreArchivo);
                        }
                    }

                    return HttpNotFound();
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        #region Metodos Auxiliares
        private string GetFileServer(string urlDescarga)
        {
            string getFileServer = string.Empty;

            string inicio = urlDescarga.Split('?')[0];
            string reverso = "";
            string final = "";
            for (int i = (inicio.Length - 1); i > 0; i--)
            {
                reverso += inicio[i];
            }

            reverso = reverso.Split('/')[0];

            if (reverso[3] == '.')
            {
                // Saca la extension si la tiene
                final = reverso.Split('.')[1];
            }
            else
            {
                final = reverso;
            }

            for (int i = (final.Length - 1); i >= 0; i--)
            {
                getFileServer += final[i];
            }

            return getFileServer;
        }

        private string GetExtension(string urlDescarga)
        {
            string getExtension = string.Empty;

            string inicio = urlDescarga.Split('?')[0];
            string reverso = "";
            for (int i = (inicio.Length - 1); i > 0; i--)
            {
                reverso += inicio[i];
            }

            string final = "";
            reverso = reverso.Split('/')[0];

            if (reverso[3] == '.')
            {
                // Tiene extension
                final = reverso.Split('.')[0];

                for (int i = (final.Length - 1); i >= 0; i--)
                {
                    getExtension += final[i];
                }
            }

            return getExtension;
        }
        #endregion

        #region ROBOCOPY
        public ActionResult DescargarDocumentoSsa(int id)
        {
            try
            {
                var docGuid = string.Empty;
                var verificaArchivo = false;

                var rutaArchivoCompartido = LibreriaBaseSma.Servicios.SeguimientoAmbiental.CopiaArchivo(id, 1);
                Thread.Sleep(1000);
                var rutaTemporal = Functions.ObtenerValorAppSettings("ruta-temp");
                // Modificación dado que viscachaz cambió los documentos de lugar
                var documento = LibreriaBaseSma.Servicios.SeguimientoAmbiental.ObtenerDocumentoSeguimientoAmbientalPorId(id);
               // var _id = id.ToString().PadLeft(12, '0');
               // byte[] idCast = System.Text.Encoding.UTF8.GetBytes(_id);
               // string idR = Convert.ToBase64String(idCast);

                //var documentoT = GetIncidenteAmbientalNormaEmisionById(_id);
               // retorna IncidenteDocument
               // var documento = documentoT.Result;


                if (rutaArchivoCompartido.Contains("DFSRoots") && documento != null)
                {
                    docGuid = Functions.GetNombreArchivo(rutaArchivoCompartido); // obtengo GUID del archivo en DFSRoots
                    rutaTemporal = Path.Combine(rutaTemporal, docGuid);

                    while (System.IO.File.Exists(rutaTemporal))
                    {
                        docGuid = Functions.ObtenerGuid(); // obtiene nuevo Guid
                        rutaTemporal = Path.Combine(Functions.ObtenerValorAppSettings("ruta-temp"), docGuid);// crea la ruta donde se copiará el archivoTemporal con un nuevo GUID
                    }

                    for (int i = 0; i < 10; i++) // validacion para que no envie error en el caso de no encontrar la ruta de DFSRoots
                    {
                        if (System.IO.File.Exists(rutaArchivoCompartido))
                        {
                            System.IO.File.Copy(rutaArchivoCompartido, rutaTemporal);// copia el archivo en DFSRoots en carpeta Temporal

                            if (System.IO.File.Exists(rutaArchivoCompartido))
                            {
                                System.IO.File.Delete(rutaArchivoCompartido); // elimino el archivo de DFSRoots
                            }

                            verificaArchivo = true;

                            break;
                        }
                    }

                    if (!verificaArchivo)
                    {
                        TempData["Error"] = "Existe un problema en la descarga del archivo. Por favor, contacte al administrador.";
                        return View("Error");
                    }

                    if (System.IO.File.Exists(rutaTemporal)) // Se descarga desde la carpeta temporal
                    {
                        Response.Clear();
                        Response.ClearContent();
                        Response.ClearHeaders();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + Functions.LimpiarNombreArchivo(documento.FileName)); // fileName
                        Response.ContentType = ".pdf";
                        Response.TransmitFile(rutaTemporal);
                        Response.End();

                        return new HttpStatusCodeResult(200);
                    }
                }
                return HttpNotFound();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }


        public static async Task<IncidenteDocumento> GetIncidenteAmbientalNormaEmisionById(string id)
        {
            try
            {
                // Resultado buscado.
                IncidenteDocumento resultado = new IncidenteDocumento();

                // Llamada al rest
                client.DefaultRequestHeaders.Accept.Clear();
                string url = ConfigurationManager.AppSettings["GetIncidenteAmbNormaEmision"].Replace("{id}", id);
                var strTask = await client.GetAsync(url);
                var msg = strTask;

                // Se obtiene el resultado
                if (msg.IsSuccessStatusCode)
                {
                    var strdata = await msg.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<Response>((strdata)).Data.data;
                    if (data != null)
                    {
                        var doc = JsonConvert.DeserializeObject<Response>((strdata)).Data.documents;
                        IncidenteDocumento d = JsonConvert.DeserializeObject<List<IncidenteDocumento>>(Convert.ToString(doc));
                        resultado = d;
                    }
                }
                // Se retorna el resultado.
                return resultado;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }


        public ActionResult DescargarDocumentoIncidente(int id)
        {
            try
            {
                var docGuid = string.Empty;
                var verificaArchivo = false;

                var rutaArchivoCompartido = LibreriaBaseSma.Servicios.SeguimientoAmbiental.CopiaArchivo(id, 2);
                Thread.Sleep(1000);
                var rutaTemporal = Functions.ObtenerValorAppSettings("ruta-temp");
                var documento = LibreriaBaseSma.Servicios.SeguimientoAmbiental.ObtenerDocumentoIncidenteAmbientalPorId(id);


                if (rutaArchivoCompartido.Contains("DFSRoots") && documento != null)
                {
                    docGuid = Functions.GetNombreArchivo(rutaArchivoCompartido); // obtengo GUID del archivo en DFSRoots
                    rutaTemporal = Path.Combine(rutaTemporal, docGuid);

                    while (System.IO.File.Exists(rutaTemporal))
                    {
                        docGuid = Functions.ObtenerGuid(); // obtiene nuevo Guid
                        rutaTemporal = Path.Combine(Functions.ObtenerValorAppSettings("ruta-temp"), docGuid);// crea la ruta donde se copiará el archivoTemporal con un nuevo GUID
                    }

                    for (int i = 0; i < 10; i++) // validacion para que no envie error en el caso de no encontrar la ruta de DFSRoots
                    {
                        if (System.IO.File.Exists(rutaArchivoCompartido))
                        {
                            System.IO.File.Copy(rutaArchivoCompartido, rutaTemporal);// copia el archivo en DFSRoots en carpeta Temporal

                            if (System.IO.File.Exists(rutaArchivoCompartido))
                            {
                                System.IO.File.Delete(rutaArchivoCompartido); // elimino el archivo de DFSRoots
                            }

                            verificaArchivo = true;

                            break;
                        }
                    }

                    if (!verificaArchivo)
                    {
                        TempData["Error"] = "Existe un problema en la descarga del archivo. Por favor, contacte al administrador.";
                        return View("Error");
                    }

                    if (System.IO.File.Exists(rutaTemporal)) // Se descarga desde la carpeta temporal
                    {
                        Response.Clear();
                        Response.ClearContent();
                        Response.ClearHeaders();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + Functions.LimpiarNombreArchivo(documento.FileName)); // fileName
                        Response.ContentType = documento.ContentType;
                        Response.TransmitFile(rutaTemporal);
                        Response.End();

                        return new HttpStatusCodeResult(200);
                    }
                }
                return HttpNotFound();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }

        }
        #endregion

        #endregion
    }
}