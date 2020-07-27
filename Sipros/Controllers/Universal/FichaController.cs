using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Threading;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Servicios;
using LibreriaBaseSma.BusquedaService;
using Instrumento = LibreriaBaseSma.Servicios.Instrumento;
using SSA = LibreriaBaseSma.Servicios.SeguimientoAmbiental;

namespace Sipros.Controllers.Universal
{
    [AccesoSma]
    public class FichaController : Controller
    {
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

        public ActionResult IncidenteAmbiental(int id = 0)
        {
            if (id > 0 && SSA.ExisteIncidenteAmbiental(id))
            {
                TempData["title"] = "Incidente Ambiental";
                ViewBag.Id = id;
                return View();
            }

            TempData["Error"] = "No existe la información requerida";
            return View("Error");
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
            if (id > 0 && SSA.ExisteSeguimientoAmbiental(id))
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

        public PartialViewResult _IncidenteAmbiental(int id = 0)
        {
            try
            {
                IncidenteAmbiental incidente = Busqueda.ObtenerIncidentePorId(id);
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

        public PartialViewResult _MedidaProvisional(int id = 0)
        {
            try
            {
                var medidaProvisional = Busqueda.ObtenerFichaMedidaProvisional(id); // Se obtiene la ficha de una medida provisional determinada.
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
        public ActionResult DescargarDocumento(int id)
        {
            try
            {
                var documento = Busqueda.ObtenerDocumentoProceso(id);

                if (documento == null)
                {
                    return HttpNotFound();
                }
                else
                {

                    string rutaCompleta = documento.Path;
                    string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");
                    string docGuid = Functions.GetNombreArchivo(documento.Path); // obtengo GUID del archivo 

                    string ruta = DocumentoSharp.DescargarDocumento(rutaCompleta, rutaDocumentoTemp, docGuid, documento.Comprimido ?? false);

                    if (ruta != string.Empty)
                    {
                        return File(ruta, documento.ContentType, documento.FileName);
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
                var documento = LibreriaBaseSma.Servicios.SeguimientoAmbiental.ObtenerDocumentoSeguimientoAmbientalPorId(id);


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