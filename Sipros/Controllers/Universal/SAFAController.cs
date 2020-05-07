using System;
using System.IO;
using System.Net;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using ServicioSAFA = LibreriaBaseSma.SafaService;
using ServicioSISFA = LibreriaBaseSma.SisfaService;
using UF = LibreriaBaseSma.Servicios.UnidadFiscalizable;
using ServicioUF = LibreriaBaseSma.UnidadFiscalizableService;
using ServicioDiccionario = LibreriaBaseSma.DiccionarioService;
using ServicioInstrumento = LibreriaBaseSma.InstrumentoService;

namespace Sipros.Controllers.Universal
{
    [AccesoSma]
    public class SAFAController : Controller
    {
        #region VARIABLES
        public int sistemaSmaId = Functions.ObtenerSistemaId();
        private static readonly int _organismoId = Functions.ObtenerValorAppSettingsInt("OrganismoId");
        #endregion

        #region VISTAS
        public ActionResult Index()
        {
            try
            {
                ViewBag.Title = "Solicitud de Actividad de Fiscalización Ambiental";

                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult Listado()
        {
            try
            {
                ViewBag.Title = "Solicitud de Actividad de Fiscalización Ambiental";

                #region ListadoPersonas
                var esAdministrador = SmaHelper.ValidarListadoPerfiles(RolesSAFA.Administrador);
                var esAdminSAFA = SmaHelper.ValidarListadoPerfiles(RolesSAFA.GestorSAFA);
                var esAprobador = SmaHelper.ValidarListadoPerfiles(RolesSAFA.AprobadorSAFA);
                var esSolicitante = SmaHelper.ValidarListadoPerfiles(RolesSAFA.SolicitanteSAFA);

                var personasLista = new List<int> { SmaSeguridad.PersonaId };

                if (esAdministrador || esAdminSAFA || esAprobador)
                {
                    var result = Organigrama.ObtenerFuncionarioSubalternosPorPersona(_organismoId, SmaSeguridad.PersonaId);

                    if (result != null)
                    {
                        personasLista.AddRange(result.Select(f => f.PersonaId).ToList());
                    }
                }

                personasLista = personasLista.Distinct().ToList();
                #endregion

                ViewBag.PersonasLista = personasLista;
                ViewBag.ListadoSafaOrigen = SolicitudActividad.ObtenerListaSafaOrigen(sistemaSmaId);
                var contarListaSafa = SolicitudActividad.ContarListaSafa(personasLista, SmaSeguridad.PersonaId);

                int totalFRM = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "FRM")?.CantidadSafa ?? 0;
                int totalDVL = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "DVL")?.CantidadSafa ?? 0;
                int totalVAL = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "VAL")?.CantidadSafa ?? 0;
                int totalASG = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "ASG")?.CantidadSafa ?? 0;
                int totalFIN = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "FIN")?.CantidadSafa ?? 0;
                int totalRZD = contarListaSafa.FirstOrDefault(s => s.CodigoSafaEtapa == "RZD")?.CantidadSafa ?? 0;

                ViewBag.TotalFRM = totalFRM;
                ViewBag.TotalDVL = totalDVL;
                ViewBag.TotalVAL = totalVAL;
                ViewBag.TotalASG = totalASG;
                ViewBag.TotalFIN = totalFIN;
                ViewBag.TotalRZD = totalRZD;

                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult Mantenedor(int id = 0, int pasoId = 1)
        {
            try
            {
                #region Validación
                ServicioSAFA.SafaRepositorioDto safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(id);

                if (id != 0 && safaRepositorioDto.SafaRepositorioId == 0)
                {
                    return RedirectToAction("Listado");
                }
                #endregion

                #region Inicial
                ViewBag.Title = "Solicitud de Actividad de Fiscalización Ambiental";

                ViewBag.safaId = id;
                ViewBag.pasoId = pasoId;

                ViewBag.etapaCod = safaRepositorioDto.SafaRepositorioEtapa != null ? safaRepositorioDto.SafaRepositorioEtapa.OrderByDescending(s => s.FechaRegistro).FirstOrDefault().SafaEtapa.CodigoSafaEtapa : string.Empty;
                #endregion

                #region Información Básica
                var SelSafaOrigen = safaRepositorioDto.SafaOrigen?.SafaOrigenId.ToString().Split(',').Select(int.Parse).ToList();
                var SelRegion = safaRepositorioDto.SafaRepositorioRegion?.Select(s => s.RegionId).ToList();
                var SelActividadTipo = safaRepositorioDto.SafaActividadFiscalizacionTipo?.Select(a => a.ActividadFiscalizacionTipoId).ToList();
                var SelMesInicio = safaRepositorioDto.MesInicio?.ToString().Split(',').Select(int.Parse).ToList();

                ViewBag.safaOrigenCod = safaRepositorioDto.SafaOrigen == null ? string.Empty : safaRepositorioDto.SafaOrigen.CodigoSafaOrigen;
                ViewBag.listaSafaOrigen = new MultiSelectList(SolicitudActividad.ObtenerListaSafaOrigen(sistemaSmaId), "SafaOrigenId", "NombreSafaOrigen", SelSafaOrigen);
                ViewBag.listaRegion = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre", SelRegion);
                ViewBag.listaActividadFiscalizacionTipo = new MultiSelectList(SolicitudActividad.ObtenerListaActividadFiscalizacionTipo(), "ActividadFiscalizacionTipoId", "GlosaActividadTipo", SelActividadTipo);
                ViewBag.listaMesInicio = new MultiSelectList(Mes.Lista(), "MesId", "Nombre", SelMesInicio);
                ViewBag.causaSolicitud = safaRepositorioDto.CausaSolicitud ?? string.Empty;
                ViewBag.descripcion = safaRepositorioDto.Descripcion ?? string.Empty;

                //FechaLimite
                DateTime fechaLimite = safaRepositorioDto.FechaLimite ?? DateTime.MinValue;
                int diasLimite = fechaLimite == DateTime.MinValue ? 0 : Diccionario.GetDiaHabil(DateTime.Now, fechaLimite, 1);

                ViewBag.fechaLimite = fechaLimite == DateTime.MinValue || diasLimite <= 0 ? string.Empty : fechaLimite.ToShortDateString();
                ViewBag.diasLimite = diasLimite > 0 ? diasLimite.ToString() : string.Empty;

                ViewBag.UF = string.Empty;
                ViewBag.listaUF = string.Empty;
                ViewBag.listaUFRegionId = string.Empty;

                List<int> ufList = new List<int>();
                if (safaRepositorioDto.SafaRepositorioUnidadFiscalizable != null)
                {
                    ufList = safaRepositorioDto.SafaRepositorioUnidadFiscalizable.Select(s => s.UnidadFiscalizableId).ToList();
                    List<ServicioUF.UnidadFiscalizable> listaUF = UF.GetListadoUnidadFiscalizable(ufList).ToList();

                    ViewBag.UF = string.Join(",", listaUF.Where(uf => uf != null).Select(uf => uf.UnidadFiscalizableId));
                    ViewBag.listaUF = string.Join(",", listaUF.Where(uf => uf != null).Select(uf => uf.UnidadFiscalizableId + "|" + uf.Nombre));
                    ViewBag.listaUFRegionId = string.Join(",", listaUF.Where(uf => uf != null).Select(uf => uf.RegionId));
                }
                #endregion

                #region Antecedentes
                IEnumerable<int> instrumentos = UF.GetInstrumentoByUnidadFiscalizable(ufList).Select(i => i.InstrumentoSmaId);

                var selAntecedentes = safaRepositorioDto.SafaAntecedente?.Select(s => s.AntecedenteId);
                //var SelInstrumentoSma = safaRepositorioDto.SafaRepositorioInstrumentoSma == null ? null : safaRepositorioDto.SafaRepositorioInstrumentoSma.Select(s => s.InstrumentoSmaId).ToList();
                var selMaterias = safaRepositorioDto.SafaMateriaFiscalizacion?.Select(s => s.MateriaFiscalizacionId);
                var selOrganismo = safaRepositorioDto.SafaRepositorioOrganismo?.Select(s => s.OrganismoId);

                ViewBag.instrumentos = safaRepositorioDto.SafaRepositorioInstrumentoSma == null ? string.Empty : string.Join(",", safaRepositorioDto.SafaRepositorioInstrumentoSma.Select(s => s.InstrumentoSmaId));
                ViewBag.antecedentes = safaRepositorioDto.SafaAntecedente == null ? string.Empty : string.Join(",", safaRepositorioDto.SafaAntecedente.Select(s => s.AntecedenteId));
                ViewBag.motivos = safaRepositorioDto.SafaRepositorioMotivo == null ? string.Empty : string.Join(",", safaRepositorioDto.SafaRepositorioMotivo.Select(s => s.SafaMotivoId));

                ViewBag.listaMedidaProvisional = new MultiSelectList(SolicitudActividad.ObtenerListaInstrumentosSAFA(Instrumento.TipoInstrumento.MedidasProvisionales).Where(i => instrumentos.Contains(i.InstrumentoSmaId)).ToList(), "InstrumentoSmaId", "DescripcionCorta", selAntecedentes);
                ViewBag.listaMedidaUrgenteTransitoria = new MultiSelectList(SolicitudActividad.ObtenerListaInstrumentosSAFA(Instrumento.TipoInstrumento.MedidasProvisionales).Where(i => instrumentos.Contains(i.InstrumentoSmaId)).ToList(), "InstrumentoSmaId", "DescripcionCorta", selAntecedentes);
                ViewBag.listaProgramaCumplimiento = new MultiSelectList(SolicitudActividad.ObtenerListaInstrumentosSAFA(Instrumento.TipoInstrumento.ProgramaCumplimiento).Where(i => instrumentos.Contains(i.InstrumentoSmaId)).ToList(), "InstrumentoSmaId", "DescripcionCorta", selAntecedentes);
                ViewBag.listaOrganismo = new MultiSelectList(Organismo.OrganismoPublicoLista(true), "OrganismoPublicoId", "Nombre", selOrganismo);

                ViewBag.listaMateriaFiscalizacion = new MultiSelectList(UF.BuscarMateriaAmbiental(ufList), "MateriaFiscalizacionId", "Descripcion", selMaterias);

                ViewBag.esElusion = safaRepositorioDto.esElusion;
                #endregion

                #region Observaciones
                ViewBag.listadoObservaciones = SolicitudActividad.ObtenerListaObservacionesPorSafaEtapa(id, SAFAEtapa.Formulado);
                ViewBag.listadoObservacionesDVL = SolicitudActividad.ObtenerListaObservacionesPorSafaEtapa(id, SAFAEtapa.Devuelto);
                #endregion

                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }

        public ActionResult FichaSafa(int id)
        {
            try
            {
                ViewBag.Title = "Ficha Solicitud de Actividad de Fiscalización Ambiental";

                ObtenerInformacionPorSAFAId(id);

                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("ErrorModal");
            }
        }

        public ActionResult AccionSafa(int id)
        {
            try
            {
                ViewBag.Title = "Acciones Solicitud de Actividad de Fiscalización Ambiental";

                ServicioSAFA.SafaRepositorioDto safaRepositorioDto = ObtenerInformacionPorSAFAId(id);
                var SelMesInicio = safaRepositorioDto.MesInicio?.ToString().Split(',').Select(int.Parse).ToList();

                ViewBag.listaMesInicio = new MultiSelectList(Mes.Lista(), "MesId", "Nombre", SelMesInicio);
                ViewBag.listaOrganismoSectorial = new MultiSelectList(Organismo.OrganismoPublicoLista(true), "OrganismoPublicoId", "Sigla");
                ViewBag.listaResponsable = new MultiSelectList(SolicitudActividad.ObtenerListaOpcion(), "OpcionBoolean", "OpcionTexto");
                ViewBag.listaFiscalizadores = new MultiSelectList(Organigrama.ObtenerFuncionarioSubalternosPorPersona(_organismoId, SmaSeguridad.PersonaId), "PersonaId", "NombreCompletoCargo", "ElementoNombre");

                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("ErrorModal");
            }
        }
        #endregion

        #region PARCIALES
        public PartialViewResult _ListadoSafa(string etapaCod, List<int> personasLista, List<LibreriaBaseSma.SafaService.SafaOrigenDto> listadoSafaOrigen)
        {
            try
            {
                var listadoSafa = SolicitudActividad.ObtenerListaSafa(etapaCod, personasLista, SmaSeguridad.PersonaId);

                ViewBag.listadoSafa = listadoSafa ?? new List<ServicioSAFA.Safa>();
                ViewBag.listadoSafaOrigen = listadoSafaOrigen;

                ViewBag.etapaCod = etapaCod;
                //ViewBag.creacionSAFA = SAFABitacora.CreacionSAFA;
                ViewBag.sistemaSmaId = sistemaSmaId;

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }

        public PartialViewResult _Observacion(int safaId = 0, int pasoId = 1, string etapaCod = "", List<ServicioSAFA.SafaRepositorioObservacionDto> listaObservaciones = null)
        {
            try
            {
                ViewBag.safaId = safaId;
                ViewBag.pasoId = pasoId;
                ViewBag.etapaCod = etapaCod;
                ViewBag.ListadoObservaciones = listaObservaciones;

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }

        public PartialViewResult _Motivo(int safaId = 0, int pasoId = 1, string etapaCod = "")
        {
            try
            {
                ViewBag.safaId = safaId;
                ViewBag.pasoId = pasoId;
                ViewBag.etapaCod = etapaCod;

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }

        public PartialViewResult _PanelLateral()
        {
            try
            {
                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }

        public PartialViewResult _PanelSuperior(string Titulo)
        {
            try
            {
                ViewBag.Title = Titulo;

                return PartialView();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return PartialView(null);
            }
        }
        #endregion

        #region POST
        [HttpPost]
        public JsonResult EliminarDocumento(int safaId, int documentoId)
        {
            try
            {
                int usuarioId = SmaSeguridad.UserId;
                string resultado = SolicitudActividad.EliminarDocumento(safaId, documentoId, usuarioId);

                #region Bitacora
                if (!string.IsNullOrEmpty(resultado))
                {
                    GuardarBitacora(safaId, SAFABitacora.EliminacionDocumento, $"Se elimina el documento: {resultado}");
                }
                #endregion

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult EliminarDocAntecedentes(int safaId, int documentoId)
        {
            try
            {
                int usuarioId = SmaSeguridad.UserId;
                string resultado = SolicitudActividad.EliminarDocAntecedentes(safaId, documentoId, usuarioId);

                #region Bitacora
                if (!string.IsNullOrEmpty(resultado))
                {
                    GuardarBitacora(safaId, SAFABitacora.EliminacionDocumento, $"Se elimina el documento antecedente: {resultado}");
                }
                #endregion

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult EliminarObservacion(int safaId, int observacionId)
        {
            try
            {
                int usuarioId = SmaSeguridad.UserId;
                var resultado = SolicitudActividad.EliminarObservacion(observacionId, usuarioId);

                GuardarBitacora(safaId, SAFABitacora.EliminacionObservacion, $"Se elimina la observación: {observacionId.ToString()}");

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult EliminarSafa(int safaId)
        {
            try
            {
                int usuarioId = SmaSeguridad.UserId;
                var resultado = SolicitudActividad.EliminarSafa(safaId, usuarioId);

                GuardarBitacora(safaId, SAFABitacora.EliminacionSAFA, $"Se realiza la eliminación del SAFA por el usuario: {SmaSeguridad.UserName}");

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerInstrumentos(string safaOrigenCod, int unidadFiscalizableId)
        {
            try
            {
                List<ServicioInstrumento.Instrumento> listadoInstrumentos = new List<ServicioInstrumento.Instrumento>();

                IEnumerable<int> instrumentos = UF.GetInstrumentoByUnidadFiscalizable(unidadFiscalizableId).Select(i => i.InstrumentoSmaId);

                if (instrumentos.Any())
                {
                    listadoInstrumentos = SolicitudActividad.ObtenerListaInstrumentosSAFA().Where(i => instrumentos.Contains(i.InstrumentoSmaId)).ToList();
                }
                //else
                //{
                //    listadoInstrumentos = SolicitudActividad.ObtenerListaInstrumentosSAFA().ToList();
                //}

                if (safaOrigenCod == SAFAOrigen.MedidaProvisional)
                {
                    listadoInstrumentos = listadoInstrumentos.Where(i => i.SiglaInstrumento != "MP").ToList();
                }
                else if (safaOrigenCod == SAFAOrigen.MedidaUrgenteTransitoria)
                {
                    listadoInstrumentos = listadoInstrumentos.Where(i => i.SiglaInstrumento != "MP").ToList();
                }
                else if (safaOrigenCod == SAFAOrigen.ProgramaDeCumplimiento)
                {
                    listadoInstrumentos = listadoInstrumentos.Where(i => i.SiglaInstrumento != "PC").ToList();
                }

                var json = Json(listadoInstrumentos, JsonRequestBehavior.AllowGet);
                json.MaxJsonLength = int.MaxValue;

                return json;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerMotivos(string nombreMotivo = "")
        {
            try
            {
                List<ServicioSAFA.SafaMotivoDto> listadoMotivos = new List<ServicioSAFA.SafaMotivoDto>
                {
                    new ServicioSAFA.SafaMotivoDto
                    {
                        SafaMotivoId = 0,
                        CodigoSafaMotivo = "",
                        NombreSafaMotivo = "Seleccione"
                    }
                };

                var result = SolicitudActividad.ObtenerListaMotivos();

                if (result != null)
                {
                    listadoMotivos.AddRange(result);
                }

                return Json(listadoMotivos);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerMotivosTexto(string nombreMotivo = "")
        {
            try
            {
                List<ServicioSAFA.SafaMotivoDto> listadoMotivos = new List<ServicioSAFA.SafaMotivoDto>();

                if (nombreMotivo != string.Empty)
                {
                    listadoMotivos = SolicitudActividad.ObtenerListaMotivos().Where(m => m.NombreSafaMotivo.ToUpper().Contains(nombreMotivo.ToUpper())).ToList();
                }

                return Json(listadoMotivos);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerDocAntecedentes(int safaId)
        {
            try
            {
                List<ServicioSAFA.DocumentoDto> listadoDocumento = new List<ServicioSAFA.DocumentoDto>();

                if (safaId > 0)
                {
                    ServicioSAFA.SafaRepositorioDto safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(safaId);

                    if (safaRepositorioDto.SafaAntecedente != null)
                    {
                        listadoDocumento.AddRange(safaRepositorioDto.SafaAntecedente.Select(safaAntecedente => SolicitudActividad.ObtenerDocumentoPorId(safaAntecedente.AntecedenteId)));
                    }
                }

                return Json(listadoDocumento);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerDocumentos(int safaId)
        {
            try
            {
                List<ServicioSAFA.DocumentoDto> listadoDocumento = new List<ServicioSAFA.DocumentoDto>();

                if (safaId > 0)
                {
                    ServicioSAFA.SafaRepositorioDto safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(safaId);

                    if (safaRepositorioDto.SafaRepositorioDocumento != null)
                    {
                        listadoDocumento = safaRepositorioDto.SafaRepositorioDocumento.Select(s => s.Documento).ToList();
                    }
                }

                return Json(listadoDocumento);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult GuardarMotivo(int safaId, string nombreMotivo)
        {
            try
            {
                #region Asignacion
                ServicioSAFA.SafaMotivoDto safaMotivoDto = new ServicioSAFA.SafaMotivoDto();

                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                bool estadoRegistroId = true;
                #endregion

                #region SafaMotivoDto
                safaMotivoDto.SafaMotivoId = 0;
                safaMotivoDto.CodigoSafaMotivo = string.Empty;
                safaMotivoDto.NombreSafaMotivo = nombreMotivo;
                safaMotivoDto.UsuarioId = usuarioId;
                safaMotivoDto.FechaRegistro = fechaRegistro;
                safaMotivoDto.EstadoRegistroId = estadoRegistroId;

                int motId = SolicitudActividad.GuardarMotivo(safaMotivoDto);
                #endregion

                #region Bitacora
                int bitacoraTipo = SAFABitacora.ActualizacionSAFA;

                GuardarBitacora(safaId, bitacoraTipo, $"Se crea el motivo: {nombreMotivo}");
                #endregion

                return Json(motId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult ObtenerFecha(string valor, string tipo)
        {
            try
            {
                int d = 0;
                DateTime f = DateTime.Now;
                string resultado = string.Empty;

                if (tipo.ToUpper() == "D")
                {
                    if (int.TryParse(valor, out d))
                    {
                        int dias = int.Parse(valor);
                        if (dias > 0)
                        {
                            resultado = Diccionario.SumarDiaHabil(DateTime.Now, dias).ToShortDateString();
                        }
                    }
                }
                if (tipo.ToUpper() == "F")
                {
                    if (DateTime.TryParse(valor, out f))
                    {
                        DateTime fecha = DateTime.Parse(valor);

                        int dias = Diccionario.GetDiaHabil(DateTime.Now, fecha, 0);

                        resultado = dias <= 0 ? string.Empty : dias.ToString();
                    }
                }

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult GuardarObservacion(int safaId, string observacion, int observacionId)
        {
            try
            {
                #region Asignacion
                ServicioSAFA.SafaEtapaDto safaEtapaDto = SolicitudActividad.ObtenerSafaEtapaPorCodigo(SAFAEtapa.Formulado);
                ServicioSAFA.SafaRepositorioEtapaDto safaRepositorioEtapaDto = new ServicioSAFA.SafaRepositorioEtapaDto();
                ServicioSAFA.SafaRepositorioObservacionDto safaRepositorioObservacionDto = new ServicioSAFA.SafaRepositorioObservacionDto();

                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                bool estadoRegistroId = true;
                #endregion

                #region SafaRepositorioEtapa
                //safaRepositorioEtapaDto.SafaRepositorioEtapaId = 0;
                safaRepositorioEtapaDto.SafaRepositorioId = safaId;
                safaRepositorioEtapaDto.SafaEtapaId = safaEtapaDto.SafaEtapaId;
                safaRepositorioEtapaDto.UsuarioId = usuarioId;
                safaRepositorioEtapaDto.FechaRegistro = fechaRegistro;
                safaRepositorioEtapaDto.EstadoRegistroId = estadoRegistroId;

                int etapaId = SolicitudActividad.GuardarEtapa(safaRepositorioEtapaDto);
                #endregion

                #region SafaRepositorioObservacion
                safaRepositorioObservacionDto.SafaRepositorioObservacionId = observacionId;
                safaRepositorioObservacionDto.SafaRepositorioEtapaId = etapaId;
                safaRepositorioObservacionDto.Observacion = observacion;
                safaRepositorioObservacionDto.UsuarioId = usuarioId;
                safaRepositorioObservacionDto.FechaRegistro = fechaRegistro;
                safaRepositorioObservacionDto.EstadoRegistroId = estadoRegistroId;

                int obsId = SolicitudActividad.GuardarObservacion(safaRepositorioObservacionDto);
                #endregion

                #region Bitacora
                int bitacoraTipo = SAFABitacora.AsignacionObservacionesSAFA;

                string obsBitacora = "Se " + (obsId != observacionId ? "crea" : "modifica") + " la observación: " + observacion + " perteneciente a la etapa: " + safaEtapaDto.NombreSafaEtapa;
                GuardarBitacora(safaId, bitacoraTipo, obsBitacora);
                #endregion

                return Json(obsId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult GuardarAccionSafa(FormCollection formulario)
        {
            try
            {
                #region Formulario
                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                int procesoFiscalizacionId = 0;
                int procesoFiscalizacionSafaId = 0;

                int safaId = formulario["safaId"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["safaId"]);
                string etapaCodNext = formulario["etapaCodNext"].ToString();
                string observacion = formulario["Observacion"].ToString();
                string radioPF = string.Empty;

                ServicioSAFA.SafaEtapaDto safaEtapaDto = SolicitudActividad.ObtenerSafaEtapaPorCodigo(etapaCodNext == string.Empty ? SAFAEtapa.Formulado : etapaCodNext);
                ServicioSAFA.SafaRepositorioEtapaDto safaRepositorioEtapaDto = new ServicioSAFA.SafaRepositorioEtapaDto();
                ServicioSAFA.SafaRepositorioObservacionDto safaRepositorioObservacionDto = new ServicioSAFA.SafaRepositorioObservacionDto();
                #endregion

                #region Bitacora
                int bitacoraTipo = SAFABitacora.AsignacionObservacionesSAFA;

                if (etapaCodNext == SAFAEtapa.Devuelto)
                {
                    bitacoraTipo = SAFABitacora.DevolucionSAFA;
                }
                else if (etapaCodNext == SAFAEtapa.Rechazado)
                {
                    bitacoraTipo = SAFABitacora.RechazoSAFA;
                }
                else if (etapaCodNext == SAFAEtapa.Validado)
                {
                    bitacoraTipo = SAFABitacora.AprobacionSAFA;
                }
                else if (etapaCodNext == SAFAEtapa.Asignado)
                {
                    bitacoraTipo = SAFABitacora.AsignacionFiscalizadorSAFA;
                }
                //else if (etapaCod == SAFAEtapa.EnProceso)
                //{
                //    bitacoraTipo = SAFABitacora.AsignacionProcesoFiscalizacionSAFA;
                //}
                else if (etapaCodNext == SAFAEtapa.Finalizado)
                {
                    bitacoraTipo = SAFABitacora.FinalizacionSAFA;
                }
                #endregion

                #region EtapaAsignado
                if (etapaCodNext == SAFAEtapa.Asignado)
                {
                    radioPF = formulario["radioPF"].ToString();

                    #region AccionProcesoFiscalizacion
                    if (radioPF == "selPF")
                    {
                        ServicioSAFA.ProcesoFiscalizacionSafaDto procesoFiscalizacionSafa = new ServicioSAFA.ProcesoFiscalizacionSafaDto();

                        var procesoId = formulario["procesoFiscalizacionID"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["procesoFiscalizacionID"]);

                        //procesoFiscalizacionSafa.ProcesoFiscalizacionSafaId = 0;
                        procesoFiscalizacionSafa.ProcesoFiscalizacionId = procesoId;
                        procesoFiscalizacionSafa.SafaRepositorioId = safaId;
                        procesoFiscalizacionSafa.UsuarioId = usuarioId;
                        procesoFiscalizacionSafa.FechaRegistro = fechaRegistro;
                        procesoFiscalizacionSafa.EstadoRegistroId = true;

                        procesoFiscalizacionSafaId = SolicitudActividad.GuardarProcesoFiscalizacionSafa(procesoFiscalizacionSafa);
                    }
                    else if (radioPF == "nvoPF")
                    {
                        ServicioSAFA.ProcesoFiscalizacionSafaDto procesoFiscalizacionSafa = new ServicioSAFA.ProcesoFiscalizacionSafaDto();
                        ServicioSISFA.ProcesoFiscalizacionDto procesoFiscalizacion = new ServicioSISFA.ProcesoFiscalizacionDto();

                        //procesoFiscalizacion.ProcesoFiscalizacionId = 0;
                        procesoFiscalizacion.ProcesoFiscalizacionEtapaId = 1;
                        procesoFiscalizacion.ProcesoFiscalizacionEstadoId = 1;
                        procesoFiscalizacion.Codigo = string.Empty;
                        procesoFiscalizacion.MesCalendario = Convert.ToInt32(formulario["MesCalendario"]);
                        procesoFiscalizacion.AnoCalendario = formulario["AgnoCalendario"].ToString() == string.Empty ? DateTime.Now.Year : Convert.ToInt32(formulario["AgnoCalendario"]);
                        procesoFiscalizacion.PrioridadId = Convert.ToInt32(formulario["PrioridadId"]);
                        procesoFiscalizacion.PrioridadTipoId = 1; //Convert.ToInt32(formulario["PrioridadTipoId"]);
                        procesoFiscalizacion.Programado = false;
                        procesoFiscalizacion.CargaMasiva = false;
                        procesoFiscalizacion.Publicado = false;
                        procesoFiscalizacion.VisibleCalendario = Convert.ToBoolean(Convert.ToInt32(formulario["VisibleCalendario"]));
                        procesoFiscalizacion.UsuarioId = SmaSeguridad.UserId;
                        procesoFiscalizacion.FechaRegistro = DateTime.Now;
                        procesoFiscalizacion.EstadoRegistroId = true;

                        procesoFiscalizacion = ProcesoFiscalizacion.NuevoProcesoFiscalizacion(procesoFiscalizacion);

                        procesoFiscalizacionId = procesoFiscalizacion.ProcesoFiscalizacionId;

                        //Asignar al proceso el origen
                        ProcesoFiscalizacion.AsociarOrigenTipo(procesoFiscalizacion.ProcesoFiscalizacionId, true, Convert.ToInt32(formulario["Origen"]));

                        //Asignar al proceso las unidades fiscalizables seleccionadas
                        List<int> unidadesFiscalizables = (formulario["unidadFiscalizableId"]).Split(',').Select(int.Parse).ToList();
                        foreach (int ufId in unidadesFiscalizables)
                        {
                            var puf = ProcesoFiscalizacion.AsociarUnidadFiscalizable(procesoFiscalizacion.ProcesoFiscalizacionId, ufId);
                        }

                        //Asignar al proceso los organismos sectorial
                        List<int> organismos = formulario["OrganismoSectorialId"].ToString() != string.Empty ? (formulario["OrganismoSectorialId"]).Split(',').Select(int.Parse).ToList() : new List<int>();
                        int organismoResponsable = Convert.ToInt32(formulario["OrganismoSectorialRes"]);

                        ProcesoFiscalizacion.AsociarOrganismoSectorial(procesoFiscalizacion.ProcesoFiscalizacionId, organismos, organismoResponsable);

                        //Asignar los funcionarios que participan en el proceso de fiscalizacion
                        List<int> funcionarios = formulario["FuncionarioId"].ToString() != string.Empty ? (formulario["FuncionarioId"]).Split(',').Select(int.Parse).ToList() : new List<int>();
                        List<int> funcionarioParticipacion = formulario["FuncionarioParticipacion"].ToString() != string.Empty ? (formulario["FuncionarioParticipacion"]).Split(',').Select(int.Parse).ToList() : new List<int>();
                        List<int> funcionarioRevision = formulario["FuncionarioRevision"].ToString() != string.Empty ? (formulario["FuncionarioRevision"]).Split(',').Select(int.Parse).ToList() : new List<int>();

                        for (int i = 0; i < funcionarios.Count; i++)
                        {
                            ProcesoFiscalizacion.AsociarPersona(procesoFiscalizacion.ProcesoFiscalizacionId, funcionarios[i], funcionarioParticipacion[i], funcionarioRevision[i]);
                        }

                        List<int> instrumentos = formulario["antecedentes"].ToString() != string.Empty ? (formulario["antecedentes"]).Split(',').Select(int.Parse).ToList() : new List<int>();

                        foreach (int instrumentoId in instrumentos)
                        {
                            var instrumento = ProcesoFiscalizacion.AsociarInstrumentoSma(new ServicioSISFA.ProcesoFiscalizacionInstrumentoSmaDto
                            {
                                ProcesoFiscalizacionId = procesoFiscalizacion.ProcesoFiscalizacionId,
                                InstrumentoSmaId = instrumentoId,
                                Planificado = true,
                                Ejecutado = false,
                                UsuarioId = SmaSeguridad.UserId,
                                EstadoRegistroId = true,
                                FechaRegistro = DateTime.Now
                            });
                        }

                        ServicioSISFA.ProcesoFiscalizacionFechaDto fecha = new ServicioSISFA.ProcesoFiscalizacionFechaDto();
                        fecha.ProcesoFiscalizacionFechaTipoId = 1;
                        fecha.ProcesoFiscalizacionId = procesoFiscalizacion.ProcesoFiscalizacionId;
                        fecha.FechaRegistro = DateTime.Now;
                        fecha.UsuarioId = SmaSeguridad.UserId;
                        fecha.EstadoRegistroId = true;
                        ProcesoFiscalizacion.AvanzarEtapaLineaTiempo(fecha);

                        //procesoFiscalizacionSafa.ProcesoFiscalizacionSafaId = 0;
                        procesoFiscalizacionSafa.ProcesoFiscalizacionId = procesoFiscalizacion.ProcesoFiscalizacionId;
                        procesoFiscalizacionSafa.SafaRepositorioId = safaId;
                        procesoFiscalizacionSafa.UsuarioId = usuarioId;
                        procesoFiscalizacionSafa.FechaRegistro = fechaRegistro;
                        procesoFiscalizacionSafa.EstadoRegistroId = true;

                        procesoFiscalizacionSafaId = SolicitudActividad.GuardarProcesoFiscalizacionSafa(procesoFiscalizacionSafa);
                    }
                    #endregion

                    if (procesoFiscalizacionSafaId != 0)
                    {
                        GuardarBitacora(safaId, bitacoraTipo, $"Se relaciona al Proceso de Fiscalización ID: {procesoFiscalizacionId.ToString()}");
                    }
                }
                #endregion

                #region Etapa
                //safaRepositorioEtapaDto.SafaRepositorioEtapaId = 0;
                safaRepositorioEtapaDto.SafaRepositorioId = safaId;
                safaRepositorioEtapaDto.SafaEtapaId = safaEtapaDto.SafaEtapaId;
                safaRepositorioEtapaDto.UsuarioId = usuarioId;
                safaRepositorioEtapaDto.FechaRegistro = fechaRegistro;
                safaRepositorioEtapaDto.EstadoRegistroId = true;

                int etapaId = SolicitudActividad.GuardarEtapa(safaRepositorioEtapaDto);
                #endregion

                #region Observacion
                //safaRepositorioObservacionDto.SafaRepositorioObservacionId = 0;
                safaRepositorioObservacionDto.SafaRepositorioEtapaId = etapaId;
                safaRepositorioObservacionDto.Observacion = observacion;
                safaRepositorioObservacionDto.UsuarioId = usuarioId;
                safaRepositorioObservacionDto.FechaRegistro = fechaRegistro;
                safaRepositorioObservacionDto.EstadoRegistroId = true;

                SolicitudActividad.GuardarObservacion(safaRepositorioObservacionDto);
                #endregion

                #region Bitacora
                string obsBitacora = "Se pasa a la etapa " + safaEtapaDto.NombreSafaEtapa + " con la observación \"" + observacion + "\"";
                GuardarBitacora(safaId, bitacoraTipo, obsBitacora);
                #endregion

                #region Comprobante
                if (etapaCodNext == SAFAEtapa.Validado)
                {
                    GenerarComprobante(safaId);
                }
                #endregion

                #region EnvioCorreo
                if (procesoFiscalizacionId != 0)
                {
                    LibreriaBaseSma.Servicios.ProcesoFiscalizacion.EnviarCorreoAParticipantes(procesoFiscalizacionId, SmaHelper.ObtenerInformacionUsuario(SmaSeguridad.UserId).Email);
                }
                #endregion

                return Json(procesoFiscalizacionId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult GuardarDocumento(FormCollection formulario)
        {
            try
            {
                int SafaDocumentoId = 0;
                HttpPostedFileBase archivo = Request.Files["ArchivoDocumento"];

                #region Formulario
                int safaId = formulario["docIdRelacion"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["docIdRelacion"]);

                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                #endregion

                #region Documento
                string rutaDocumento = Path.Combine(Functions.ObtenerValorAppSettings("ruta-safa"), safaId.ToString());
                string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");
                string nombreDocumento = Functions.ObtenerGuid(new List<string>(new[] { rutaDocumento, rutaDocumentoTemp }));

                ServicioSAFA.DocumentoDto documentoDto = new ServicioSAFA.DocumentoDto();

                documentoDto.TituloDocumento = !string.IsNullOrEmpty(formulario["TituloDocumento"]) ? formulario["TituloDocumento"] : null;
                documentoDto.NombreArchivo = Functions.LimpiarNombreArchivo(archivo.FileName);
                documentoDto.FechaRegistro = fechaRegistro;
                documentoDto.UsuarioId = usuarioId;
                documentoDto.EstadoRegistroId = true;
                documentoDto.Publicado = false;
                documentoDto.Extension = archivo.ContentType;
                documentoDto.NumeroDocumento = !string.IsNullOrEmpty(formulario["NumeroDocumento"]) ? formulario["NumeroDocumento"] : null;
                documentoDto.AnoDocumento = !string.IsNullOrEmpty(formulario["AnioDocumento"]) ? Convert.ToInt32(formulario["AnioDocumento"]) : (int?)null;
                documentoDto.DocumentoTipoId = !string.IsNullOrEmpty(formulario["ListadoDocumentoTipos"]) ? Convert.ToInt32(formulario["ListadoDocumentoTipos"]) : (int?)null;
                documentoDto.FechaDocumento = !string.IsNullOrEmpty(formulario["FechaDocumento"]) ? Convert.ToDateTime(formulario["FechaDocumento"]) : (DateTime?)null;
                documentoDto.FechaOficinaParte = !string.IsNullOrEmpty(formulario["FechaOficinaParte"]) ? Convert.ToDateTime(formulario["FechaOficinaParte"]) : (DateTime?)null;
                documentoDto.Ruta = Path.Combine(rutaDocumento, nombreDocumento);
                documentoDto.Guid = nombreDocumento;
                documentoDto.Censurado = (!string.IsNullOrEmpty(formulario["Censurado"]));
                documentoDto.Reservado = (!string.IsNullOrEmpty(formulario["Reservado"]));
                documentoDto.Comprimido = true;
                documentoDto.Tamano = archivo.ContentLength;
                #endregion

                #region SafaRepositorioDocumento
                ServicioSAFA.SafaRepositorioDocumentoDto safaRepositorioDocumentoDto = new ServicioSAFA.SafaRepositorioDocumentoDto();

                //safaRepositorioDocumentoDto.SafaRepositorioDocumentoId = 0;
                safaRepositorioDocumentoDto.SafaRepositorioId = safaId;
                safaRepositorioDocumentoDto.DocumentoId = 0;
                safaRepositorioDocumentoDto.UsuarioId = usuarioId;
                safaRepositorioDocumentoDto.FechaRegistro = fechaRegistro;
                safaRepositorioDocumentoDto.EstadoRegistroId = true;
                //safaRepositorioDocumentoDto.SafaRepositorio = safaRepositorioDto;

                if (DocumentoSharp.SubirDocumentoRuta(archivo, documentoDto.Ruta, rutaDocumentoTemp, nombreDocumento))
                {
                    SafaDocumentoId = SolicitudActividad.GuardarDocumento(documentoDto, safaRepositorioDocumentoDto);

                    GuardarBitacora(safaId, SAFABitacora.AsignacionDocumentosSAFA, $"Se añade el documento: {documentoDto.TituloDocumento}");
                }
                #endregion

                return Json(SafaDocumentoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult GuardarDocumentoAntecedente(FormCollection formulario)
        {
            try
            {
                int SafaDocumentoId = 0;
                HttpPostedFileBase archivo = Request.Files["ArchivoDocumento"];

                #region Formulario
                int safaId = formulario["docIdRelacion"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["docIdRelacion"]);

                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                bool estadoRegistroId = true;
                #endregion

                #region Documento
                string rutaDocumento = Path.Combine(Functions.ObtenerValorAppSettings("ruta-safa"), safaId.ToString());
                string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");
                string nombreDocumento = Functions.ObtenerGuid(new List<string>(new[] { rutaDocumento, rutaDocumentoTemp }));

                ServicioSAFA.DocumentoDto documentoDto = new ServicioSAFA.DocumentoDto();

                documentoDto.TituloDocumento = !string.IsNullOrEmpty(formulario["TituloDocumento"]) ? formulario["TituloDocumento"] : null;
                documentoDto.NombreArchivo = Functions.LimpiarNombreArchivo(archivo.FileName);
                documentoDto.FechaRegistro = fechaRegistro;
                documentoDto.UsuarioId = usuarioId;
                documentoDto.EstadoRegistroId = estadoRegistroId;
                documentoDto.Publicado = false;
                documentoDto.Extension = archivo.ContentType;
                documentoDto.NumeroDocumento = !string.IsNullOrEmpty(formulario["NumeroDocumento"]) ? formulario["NumeroDocumento"] : null;
                documentoDto.AnoDocumento = !string.IsNullOrEmpty(formulario["AnioDocumento"]) ? Convert.ToInt32(formulario["AnioDocumento"]) : (int?)null;
                documentoDto.DocumentoTipoId = !string.IsNullOrEmpty(formulario["ListadoDocumentoTipos"]) ? Convert.ToInt32(formulario["ListadoDocumentoTipos"]) : (int?)null;
                documentoDto.FechaDocumento = !string.IsNullOrEmpty(formulario["FechaDocumento"]) ? Convert.ToDateTime(formulario["FechaDocumento"]) : (DateTime?)null;
                documentoDto.FechaOficinaParte = !string.IsNullOrEmpty(formulario["FechaOficinaParte"]) ? Convert.ToDateTime(formulario["FechaOficinaParte"]) : (DateTime?)null;
                documentoDto.Ruta = Path.Combine(rutaDocumento, nombreDocumento);
                documentoDto.Guid = nombreDocumento;
                documentoDto.Censurado = (!string.IsNullOrEmpty(formulario["Censurado"]));
                documentoDto.Reservado = (!string.IsNullOrEmpty(formulario["Reservado"]));
                documentoDto.Comprimido = true;
                documentoDto.Tamano = archivo.ContentLength;
                #endregion

                #region SafaAntecedenteDto
                ServicioSAFA.SafaAntecedenteDto safaAntecedenteDto = new ServicioSAFA.SafaAntecedenteDto();

                safaAntecedenteDto = new ServicioSAFA.SafaAntecedenteDto();

                //safaAntecedenteDto.SafaAntecedenteId = 0;
                safaAntecedenteDto.SafaRepositorioId = safaId;
                safaAntecedenteDto.AntecedenteTipoId = 6; //TODO: SAFA - Falta tipo antecedente
                safaAntecedenteDto.AntecedenteId = 0;
                safaAntecedenteDto.UsuarioId = usuarioId;
                safaAntecedenteDto.FechaRegistro = fechaRegistro;
                safaAntecedenteDto.EstadoRegistroId = estadoRegistroId;

                if (DocumentoSharp.SubirDocumentoRuta(archivo, documentoDto.Ruta, rutaDocumentoTemp, nombreDocumento))
                {
                    SafaDocumentoId = SolicitudActividad.GuardarDocumentoAntecedente(documentoDto, safaAntecedenteDto);

                    #region Bitacora
                    GuardarBitacora(safaId, SAFABitacora.AsignacionAntecedenteSAFA, $"Se añade el documento antecedente: {documentoDto.TituloDocumento}");
                    #endregion
                }
                #endregion

                return Json(SafaDocumentoId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult GuardarSafa(FormCollection formulario)
        {
            try
            {
                #region Formulario
                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;

                int safaId = formulario["safaId"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["safaId"]);
                int pasoId = formulario["pasoId"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["pasoId"]);
                string etapaCod = formulario["etapaCod"].ToString();

                //PASO I
                int safaOrigen = formulario["listaSafaOrigen"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["listaSafaOrigen"]);
                List<int> listaUnidadesfiscalizables = formulario["unidadFiscalizableId"].ToString().Split(',').Select(int.Parse).ToList();
                List<int> listaRegiones = formulario[(formulario.GetValue("listaRegion") != null) ? "listaRegion" : "UFRegionId"].ToString().Split(',').Select(int.Parse).ToList();
                string causaSolicitud = formulario["causaSolicitud"].ToString().Trim();
                string descripcion = formulario["descripcion"].ToString().Trim();
                List<int> listaActividades = formulario["listaActividadFiscalizacionTipo"].ToString().Split(',').Select(int.Parse).ToList();
                int mesInicio = formulario["listaMesInicio"].ToString() == string.Empty ? 0 : Convert.ToInt32(formulario["listaMesInicio"]);

                //FechaLimite
                DateTime dateParse = new DateTime();
                DateTime? fechaLimite = DateTime.MinValue;
                if (DateTime.TryParse(formulario["fechaLimite"].ToString().Trim(), out dateParse))
                {
                    fechaLimite = DateTime.Parse(formulario["fechaLimite"].ToString().Trim());
                }

                //Clases asociadas
                ServicioSAFA.SafaOrigenDto safaOrigenDto = SolicitudActividad.ObtenerSafaOrigenPorId(safaOrigen);
                ServicioSAFA.SafaEtapaDto safaEtapaDto = SolicitudActividad.ObtenerSafaEtapaPorCodigo(etapaCod == string.Empty ? SAFAEtapa.Formulado : (pasoId == 3 ? SAFAEtapa.Formulado : etapaCod));
                ServicioSAFA.SafaEstadoDto safaEstadoDto = SolicitudActividad.ObtenerSafaEstadoPorCodigo(pasoId == 3 ? SAFAEstado.Enviado : (safaId == 0 ? SAFAEstado.Guardado : SAFAEstado.Editado));

                //PASO II

                //Antecedentes
                List<int> listaAntecedentes = new List<int>();
                if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.Denuncia && formulario.GetValue("antecedentes") != null)
                {
                    listaAntecedentes = formulario["antecedentes"].ToString() == string.Empty ? listaAntecedentes : formulario["antecedentes"].ToString().Split(',').Select(int.Parse).ToList();
                }
                else if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.MedidaProvisional && formulario.GetValue("listaMedidaProvisional") != null)
                {
                    listaAntecedentes = formulario["listaMedidaProvisional"].ToString() == string.Empty ? listaAntecedentes : formulario["listaMedidaProvisional"].ToString().Split(',').Select(int.Parse).ToList();
                }
                else if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.MedidaUrgenteTransitoria && formulario.GetValue("listaMedidaUrgenteTransitoria") != null)
                {
                    listaAntecedentes = formulario["listaMedidaUrgenteTransitoria"].ToString() == string.Empty ? listaAntecedentes : formulario["listaMedidaUrgenteTransitoria"].ToString().Split(',').Select(int.Parse).ToList();
                }
                else if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.ProgramaDeCumplimiento && formulario.GetValue("listaProgramaCumplimiento") != null)
                {
                    listaAntecedentes = formulario["listaProgramaCumplimiento"].ToString() == string.Empty ? listaAntecedentes : formulario["listaProgramaCumplimiento"].ToString().Split(',').Select(int.Parse).ToList();
                }
                else if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.RequerimientoOtraInstitucion && formulario.GetValue("hDocAntecedentes") != null)
                {
                    listaAntecedentes.AddRange(formulario["hDocAntecedentes"].ToString() == string.Empty ? listaAntecedentes : formulario["hDocAntecedentes"].ToString().Split(',').Select(int.Parse).ToList());
                }
                else if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.Oficio && formulario.GetValue("sanciones") != null)
                {
                    listaAntecedentes.AddRange(formulario["sanciones"].ToString() == string.Empty ? listaAntecedentes : formulario["sanciones"].ToString().Split(',').Select(int.Parse).ToList());
                }

                //Instrumentos
                List<int> listaInstrumentos = new List<int>();
                if (formulario.GetValue("listaInstrumento") != null)
                {
                    listaInstrumentos = formulario["listaInstrumento"].ToString() == string.Empty ? listaInstrumentos : formulario["listaInstrumento"].ToString().Split(',').Select(int.Parse).ToList();
                }

                //Elusion
                bool esElusion = false;
                if (formulario.GetValue("chkElusion") != null)
                {
                    esElusion = (formulario["chkElusion"].ToString().ToUpper() == "ON");
                }

                //Se comenta debido a solicitud de DFZ, esto queda para una etapa posterior de SISFA
                //Materias
                //List<int> listaMaterias = new List<int>();
                //if (formulario.GetValue("listaMateriaFiscalizacion") != null)
                //{
                //    listaMaterias = formulario["listaMateriaFiscalizacion"].ToString() == string.Empty ? listaMaterias : formulario["listaMateriaFiscalizacion"].ToString().Split(',').Select(int.Parse).ToList();
                //}

                //Motivos
                List<int> listaMotivos = new List<int>();
                if (formulario.GetValue("listaMotivos") != null)
                {
                    listaMotivos = formulario["listaMotivos"].ToString() == string.Empty ? listaMotivos : formulario["listaMotivos"].ToString().Split(',').Select(int.Parse).ToList();

                    if (!listaMotivos.SingleOrDefault().Equals(1))
                    {
                        listaAntecedentes = listaMotivos;
                    }
                }

                //Organismo
                List<int> listaOrganismo = new List<int>();
                if (formulario.GetValue("listaOrganismo") != null)
                {
                    listaOrganismo = formulario["listaOrganismo"].ToString() == string.Empty ? listaOrganismo : formulario["listaOrganismo"].ToString().Split(',').Select(int.Parse).ToList();
                }
                #endregion

                #region SafaRepositorio
                ServicioSAFA.SafaRepositorioDto safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(safaId);

                //safaRepositorioDto.SafaRepositorioId = 0;
                safaRepositorioDto.SistemaSmaId = sistemaSmaId;
                safaRepositorioDto.SafaOrigenId = safaOrigenDto.SafaOrigenId;
                safaRepositorioDto.SafaEstadoId = safaEstadoDto.SafaEstadoId;
                //safaRepositorioDto.SafaNumero = safaRepositorioDto.SafaNumero == null ? string.Empty : safaRepositorioDto.SafaNumero;
                safaRepositorioDto.CausaSolicitud = causaSolicitud;
                safaRepositorioDto.Descripcion = descripcion;
                safaRepositorioDto.ActividadPropuesta = safaRepositorioDto.ActividadPropuesta ?? string.Empty;
                safaRepositorioDto.FechaLimite = fechaLimite == DateTime.MinValue ? null : fechaLimite;
                safaRepositorioDto.MesInicio = mesInicio;
                safaRepositorioDto.esElusion = esElusion;
                safaRepositorioDto.PersonaId = SmaSeguridad.PersonaId;
                safaRepositorioDto.FechaCreacion = safaId == 0 ? DateTime.Now : safaRepositorioDto.FechaCreacion;
                safaRepositorioDto.UsuarioId = usuarioId;
                safaRepositorioDto.FechaRegistro = fechaRegistro;
                safaRepositorioDto.EstadoRegistroId = true;
                #endregion

                #region SafaRepositorioEtapa
                ServicioSAFA.SafaRepositorioEtapaDto safaRepositorioEtapaDto = new ServicioSAFA.SafaRepositorioEtapaDto();

                //safaRepositorioEtapaDto.SafaRepositorioEtapaId = 0;
                safaRepositorioEtapaDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                safaRepositorioEtapaDto.SafaEtapaId = safaEtapaDto.SafaEtapaId;
                safaRepositorioEtapaDto.UsuarioId = usuarioId;
                safaRepositorioEtapaDto.FechaRegistro = fechaRegistro;
                safaRepositorioEtapaDto.EstadoRegistroId = true;
                #endregion

                #region SafaRepositorioUnidadFiscalizable
                List<ServicioSAFA.SafaRepositorioUnidadFiscalizableDto> safaRepositorioUnidadFiscalizableList = new List<ServicioSAFA.SafaRepositorioUnidadFiscalizableDto>();
                ServicioSAFA.SafaRepositorioUnidadFiscalizableDto safaRepositorioUnidadFiscalizableDto = new ServicioSAFA.SafaRepositorioUnidadFiscalizableDto();

                for (int i = 0; i < listaUnidadesfiscalizables.Count; i++)
                {
                    if (listaUnidadesfiscalizables[i] > 0)
                    {
                        safaRepositorioUnidadFiscalizableDto = new ServicioSAFA.SafaRepositorioUnidadFiscalizableDto();

                        //safaRepositorioUnidadFiscalizableDto.SafaRepositorioUnidadFiscalizableId = 0;
                        safaRepositorioUnidadFiscalizableDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaRepositorioUnidadFiscalizableDto.UnidadFiscalizableId = listaUnidadesfiscalizables[i];
                        safaRepositorioUnidadFiscalizableDto.UsuarioId = usuarioId;
                        safaRepositorioUnidadFiscalizableDto.FechaRegistro = fechaRegistro;
                        safaRepositorioUnidadFiscalizableDto.EstadoRegistroId = true;
                        //safaRepositorioUnidadFiscalizableDto.SafaRepositorio = safaRepositorioDto;

                        safaRepositorioUnidadFiscalizableList.Add(safaRepositorioUnidadFiscalizableDto);
                    }
                }
                #endregion

                #region SafaRepositorioRegion
                List<ServicioSAFA.SafaRepositorioRegionDto> safaRepositorioRegionList = new List<ServicioSAFA.SafaRepositorioRegionDto>();
                ServicioSAFA.SafaRepositorioRegionDto safaRepositorioRegionDto = new ServicioSAFA.SafaRepositorioRegionDto();

                for (int i = 0; i < listaRegiones.Count; i++)
                {
                    if (listaRegiones[i] > 0)
                    {
                        safaRepositorioRegionDto = new ServicioSAFA.SafaRepositorioRegionDto();

                        //safaRepositorioRegionDto.SafaRepositorioRegionId = 0;
                        safaRepositorioRegionDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaRepositorioRegionDto.RegionId = listaRegiones[i];
                        safaRepositorioRegionDto.UsuarioId = usuarioId;
                        safaRepositorioRegionDto.FechaRegistro = fechaRegistro;
                        safaRepositorioRegionDto.EstadoRegistroId = true;
                        //safaRepositorioRegionDto.SafaRepositorio = safaRepositorioDto;

                        safaRepositorioRegionList.Add(safaRepositorioRegionDto);
                    }
                }
                #endregion

                #region SafaActividadFiscalizacionTipoDto
                List<ServicioSAFA.SafaActividadFiscalizacionTipoDto> safaActividadFiscalizacionTipoList = new List<ServicioSAFA.SafaActividadFiscalizacionTipoDto>();
                ServicioSAFA.SafaActividadFiscalizacionTipoDto safaActividadFiscalizacionTipoDto = new ServicioSAFA.SafaActividadFiscalizacionTipoDto();

                for (int i = 0; i < listaActividades.Count; i++)
                {
                    if (listaActividades[i] > 0)
                    {
                        safaActividadFiscalizacionTipoDto = new ServicioSAFA.SafaActividadFiscalizacionTipoDto();

                        //safaActividadFiscalizacionTipoDto.SafaActividadFiscalizacionTipoId = 0;
                        safaActividadFiscalizacionTipoDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaActividadFiscalizacionTipoDto.ActividadFiscalizacionTipoId = listaActividades[i];
                        safaActividadFiscalizacionTipoDto.UsuarioId = usuarioId;
                        safaActividadFiscalizacionTipoDto.FechaRegistro = fechaRegistro;
                        safaActividadFiscalizacionTipoDto.EstadoRegistroId = true;

                        safaActividadFiscalizacionTipoList.Add(safaActividadFiscalizacionTipoDto);
                    }
                }
                #endregion

                #region SafaAntecedenteDto
                if (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.Denuncia)
                {
                    listaAntecedentes = ValidarAntecedentesDenuncias(safaRepositorioDto, listaAntecedentes, listaRegiones, listaUnidadesfiscalizables);
                }

                List<ServicioSAFA.SafaAntecedenteDto> safaAntecedenteList = new List<ServicioSAFA.SafaAntecedenteDto>();
                ServicioSAFA.SafaAntecedenteDto safaAntecedenteDto = new ServicioSAFA.SafaAntecedenteDto();

                for (int i = 0; i < listaAntecedentes.Count; i++)
                {
                    if (listaAntecedentes[i] > 0)
                    {
                        safaAntecedenteDto = new ServicioSAFA.SafaAntecedenteDto();

                        //safaAntecedenteDto.SafaAntecedenteId = 0;
                        safaAntecedenteDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaAntecedenteDto.AntecedenteTipoId = (safaOrigenDto.CodigoSafaOrigen == SAFAOrigen.Denuncia ? 1 : 2); //TODO: SAFA - Falta tipo antecedente
                        safaAntecedenteDto.AntecedenteId = listaAntecedentes[i];
                        safaAntecedenteDto.UsuarioId = usuarioId;
                        safaAntecedenteDto.FechaRegistro = fechaRegistro;
                        safaAntecedenteDto.EstadoRegistroId = true;

                        safaAntecedenteList.Add(safaAntecedenteDto);
                    }
                }
                #endregion

                #region SafaRepositorioInstrumentoSma
                List<ServicioSAFA.SafaRepositorioInstrumentoSmaDto> safaRepositorioInstrumentoSmaList = new List<ServicioSAFA.SafaRepositorioInstrumentoSmaDto>();
                ServicioSAFA.SafaRepositorioInstrumentoSmaDto safaRepositorioInstrumentoSmaDto = new ServicioSAFA.SafaRepositorioInstrumentoSmaDto();

                for (int i = 0; i < listaInstrumentos.Count; i++)
                {
                    if (listaInstrumentos[i] > 0)
                    {
                        safaRepositorioInstrumentoSmaDto = new ServicioSAFA.SafaRepositorioInstrumentoSmaDto();

                        //safaRepositorioInstrumentoSmaDto.SafaRepositorioInstrumentoSmaId = 0;
                        safaRepositorioInstrumentoSmaDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaRepositorioInstrumentoSmaDto.InstrumentoSmaId = listaInstrumentos[i];
                        safaRepositorioInstrumentoSmaDto.UsuarioId = usuarioId;
                        safaRepositorioInstrumentoSmaDto.FechaRegistro = fechaRegistro;
                        safaRepositorioInstrumentoSmaDto.EstadoRegistroId = true;
                        //safaRepositorioInstrumentoSmaDto.SafaRepositorio = safaRepositorioDto;

                        safaRepositorioInstrumentoSmaList.Add(safaRepositorioInstrumentoSmaDto);
                    }
                }
                #endregion

                //Se comenta debido a solicitud de DFZ, esto queda para una etapa posterior de SISFA
                #region SafaMateriaFiscalizacion
                List<ServicioSAFA.SafaMateriaFiscalizacionDto> safaMateriaFiscalizacionList = new List<ServicioSAFA.SafaMateriaFiscalizacionDto>();
                //ServicioSAFA.SafaMateriaFiscalizacionDto safaMateriaFiscalizacionDto = new ServicioSAFA.SafaMateriaFiscalizacionDto();

                //for (int i = 0; i < listaMaterias.Count; i++)
                //{
                //    if (listaMaterias[i] > 0)
                //    {
                //        safaMateriaFiscalizacionDto = new ServicioSAFA.SafaMateriaFiscalizacionDto();

                //        //safaMateriaFiscalizacionDto.SafaMateriaFiscalizacionId = 0;
                //        safaMateriaFiscalizacionDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                //        safaMateriaFiscalizacionDto.MateriaFiscalizacionId = listaMaterias[i];
                //        safaMateriaFiscalizacionDto.UsuarioId = usuarioId;
                //        safaMateriaFiscalizacionDto.FechaRegistro = fechaRegistro;
                //        safaMateriaFiscalizacionDto.EstadoRegistroId = true;
                //        //safaMateriaFiscalizacionDto.SafaRepositorio = safaRepositorioDto;

                //        safaMateriaFiscalizacionList.Add(safaMateriaFiscalizacionDto);
                //    }
                //}
                #endregion

                #region SafaRepositorioMotivo
                List<ServicioSAFA.SafaRepositorioMotivoDto> safaRepositorioMotivoList = new List<ServicioSAFA.SafaRepositorioMotivoDto>();
                ServicioSAFA.SafaRepositorioMotivoDto safaRepositorioMotivoDto = new ServicioSAFA.SafaRepositorioMotivoDto();

                for (int i = 0; i < listaMotivos.Count; i++)
                {
                    if (listaMotivos[i] > 0)
                    {
                        safaRepositorioMotivoDto = new ServicioSAFA.SafaRepositorioMotivoDto();

                        //safaRepositorioMotivoDto.SafaRepositorioMotivoId = 0;
                        safaRepositorioMotivoDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaRepositorioMotivoDto.SafaMotivoId = listaMotivos[i];
                        safaRepositorioMotivoDto.UsuarioId = usuarioId;
                        safaRepositorioMotivoDto.FechaRegistro = fechaRegistro;
                        safaRepositorioMotivoDto.EstadoRegistroId = true;
                        //safaRepositorioMotivoDto.SafaMotivo = safaMotivoDto;
                        //safaRepositorioMotivoDto.SafaRepositorio = safaRepositorioDto;

                        safaRepositorioMotivoList.Add(safaRepositorioMotivoDto);
                    }
                }
                #endregion

                #region SafaRepositorioOrganismoDto
                List<ServicioSAFA.SafaRepositorioOrganismoDto> safaRepositorioOrganismoList = new List<ServicioSAFA.SafaRepositorioOrganismoDto>();
                ServicioSAFA.SafaRepositorioOrganismoDto safaRepositorioOrganismoDto = new ServicioSAFA.SafaRepositorioOrganismoDto();

                for (int i = 0; i < listaOrganismo.Count; i++)
                {
                    if (listaOrganismo[i] > 0)
                    {
                        safaRepositorioOrganismoDto = new ServicioSAFA.SafaRepositorioOrganismoDto();

                        //safaRepositorioOrganismoDto.SafaRepositorioOrganismoId = 0;
                        safaRepositorioOrganismoDto.SafaRepositorioId = safaRepositorioDto.SafaRepositorioId;
                        safaRepositorioOrganismoDto.OrganismoId = listaOrganismo[i];
                        safaRepositorioOrganismoDto.UsuarioId = usuarioId;
                        safaRepositorioOrganismoDto.FechaRegistro = fechaRegistro;
                        safaRepositorioOrganismoDto.EstadoRegistroId = true;
                        //safaRepositorioOrganismoDto.SafaRepositorio = safaRepositorioDto;

                        safaRepositorioOrganismoList.Add(safaRepositorioOrganismoDto);
                    }
                }
                #endregion

                #region GuardarSafa
                safaRepositorioDto.SafaRepositorioUnidadFiscalizable = safaRepositorioUnidadFiscalizableList;
                safaRepositorioDto.SafaRepositorioRegion = safaRepositorioRegionList;
                safaRepositorioDto.SafaActividadFiscalizacionTipo = safaActividadFiscalizacionTipoList;
                safaRepositorioDto.SafaAntecedente = safaAntecedenteList;
                safaRepositorioDto.SafaRepositorioInstrumentoSma = safaRepositorioInstrumentoSmaList;
                safaRepositorioDto.SafaMateriaFiscalizacion = safaMateriaFiscalizacionList;
                safaRepositorioDto.SafaRepositorioMotivo = safaRepositorioMotivoList;
                safaRepositorioDto.SafaRepositorioOrganismo = safaRepositorioOrganismoList;

                int id = SolicitudActividad.GuardarSafa(safaRepositorioDto, safaRepositorioEtapaDto);
                #endregion

                #region BitacoraRedirigir
                if (id > 0)
                {
                    int bitacoraTipo = 0;
                    string obsBitacora = string.Empty;

                    if (safaId == 0)
                    {
                        bitacoraTipo = SAFABitacora.CreacionSAFA;
                        obsBitacora = "Se crea el SAFA con el ID: " + id.ToString();
                    }
                    else if (pasoId == 1 || pasoId == 2)
                    {
                        bitacoraTipo = SAFABitacora.ActualizacionSAFA;
                        obsBitacora = "Se actualiza el SAFA con el ID: " + id.ToString();
                    }
                    else if (pasoId == 3)
                    {
                        bitacoraTipo = SAFABitacora.EnvioSAFA;
                        obsBitacora = "Se envia el SAFA con el ID: " + id.ToString();
                    }

                    GuardarBitacora(id, bitacoraTipo, obsBitacora);

                    if (safaId == 0)
                    {
                        DocumentoSharp.ValidarRutaCreacion(Path.Combine(Functions.ObtenerValorAppSettings("ruta-safa"), id.ToString()));
                    }

                    #region Redirigir
                    if (pasoId == 3)
                    {
                        return RedirectToAction("Listado");
                    }
                    else
                    {
                        pasoId = (safaId != id) ? 2 : (pasoId == 2 ? 3 : pasoId);

                        return RedirectToAction("Mantenedor", new { id = id, pasoId = pasoId });
                    }
                    #endregion
                }
                else
                {
                    TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                    return View("Error");
                }
                #endregion
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                TempData["Error"] = "El sistema no puede continuar con la función requerida. Por favor, contacte al administrador.";
                return View("Error");
            }
        }
        #endregion

        #region PRIVADOS
        private ServicioSAFA.SafaRepositorioDto ObtenerInformacionPorSAFAId(int id)
        {
            ServicioSAFA.SafaRepositorioDto safaRepositorioDto = new ServicioSAFA.SafaRepositorioDto();

            #region Declaración
            ServicioSAFA.SafaBitacoraDto safaBitacoraDto = new ServicioSAFA.SafaBitacoraDto();
            string etapaCod = string.Empty;

            List<int> listadoUFId = new List<int>();
            List<ServicioUF.UnidadFiscalizable> listadoUnidadFiscalizable = new List<ServicioUF.UnidadFiscalizable>();
            List<ServicioDiccionario.Region> listadoRegion = new List<ServicioDiccionario.Region>();
            List<ServicioSAFA.ActividadFiscalizacionTipoDto> listadoActividadFiscalizacionTipo = new List<ServicioSAFA.ActividadFiscalizacionTipoDto>();

            List<ServicioInstrumento.Instrumento> listadoInstrumentos = new List<ServicioInstrumento.Instrumento>();
            List<ServicioSAFA.SafaRepositorioObservacionDto> listadoObservaciones = new List<ServicioSAFA.SafaRepositorioObservacionDto>();
            Dictionary<int, ServicioSAFA.DocumentoDto> listadoDocumentos = new Dictionary<int, ServicioSAFA.DocumentoDto>();
            List<ServicioDiccionario.MateriaFiscalizacion> listadoMateriaFiscalizacion = new List<ServicioDiccionario.MateriaFiscalizacion>();
            List<LibreriaBaseSma.Servicios.DenunciaClass> listadoDenuncias = new List<LibreriaBaseSma.Servicios.DenunciaClass>();
            List<ServicioSAFA.SafaMotivoDto> listadoMotivos = new List<ServicioSAFA.SafaMotivoDto>();
            List<ServicioInstrumento.Instrumento> listadoProgramaCumplimiento = new List<ServicioInstrumento.Instrumento>();
            List<ServicioInstrumento.Instrumento> listadoMedida = new List<ServicioInstrumento.Instrumento>();
            List<ServicioSAFA.DocumentoDto> listadoDocumentosAntecedentes = new List<ServicioSAFA.DocumentoDto>();
            List<ServicioDiccionario.OrganismoPublico> listadoOrganismos = new List<ServicioDiccionario.OrganismoPublico>();
            List<LibreriaBaseSma.SiprosService.ProcesoSancion> listadoResoluciones = new List<LibreriaBaseSma.SiprosService.ProcesoSancion>();
            List<ServicioSAFA.ProcesoFiscalizacionSafaDto> listadoProcesosFiscalizacion = new List<ServicioSAFA.ProcesoFiscalizacionSafaDto>();
            #endregion

            #region Obtención
            safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(id);
            safaBitacoraDto = safaRepositorioDto.SafaBitacora != null ? safaRepositorioDto.SafaBitacora.Where(b => b.BitacoraTipoId == SAFABitacora.CreacionSAFA).FirstOrDefault() : null;
            etapaCod = safaRepositorioDto.SafaRepositorioEtapa != null ? safaRepositorioDto.SafaRepositorioEtapa.OrderByDescending(s => s.FechaRegistro).FirstOrDefault().SafaEtapa.CodigoSafaEtapa : string.Empty;

            listadoUFId.AddRange(safaRepositorioDto.SafaRepositorioUnidadFiscalizable.Select(uf => uf.UnidadFiscalizableId).ToList());
            listadoUFId = listadoUFId.Distinct().ToList();
            listadoUnidadFiscalizable = UF.GetListadoUnidadFiscalizable(listadoUFId).ToList();
            listadoRegion = Diccionario.FetchAllRegion().ToList();
            listadoActividadFiscalizacionTipo = SolicitudActividad.ObtenerListaActividadFiscalizacionTipo();

            listadoObservaciones = SolicitudActividad.ObtenerListaObservacionesPorSafa(id);

            if (safaRepositorioDto.SafaRepositorioInstrumentoSma != null)
            {
                foreach (var safaInstrumento in safaRepositorioDto.SafaRepositorioInstrumentoSma)
                {
                    var listaInstrumentos = SolicitudActividad.ObtenerListaInstrumentosSAFA();
                    listadoInstrumentos = listaInstrumentos.Where(m => safaRepositorioDto.SafaRepositorioInstrumentoSma.Select(l => l.InstrumentoSmaId).Contains(m.InstrumentoSmaId)).ToList();
                }
            }

            if (safaRepositorioDto.SafaRepositorioDocumento != null)
            {
                foreach (var safaDocumento in safaRepositorioDto.SafaRepositorioDocumento)
                {
                    var documento = SolicitudActividad.ObtenerDocumentoPorId(safaDocumento.DocumentoId);
                    listadoDocumentos.Add(safaDocumento.SafaRepositorioDocumentoId, documento);
                }
            }

            if (safaRepositorioDto.SafaMateriaFiscalizacion != null)
            {
                var listaMaterias = Diccionario.FetchAllMateriaFiscalizacion();
                listadoMateriaFiscalizacion = listaMaterias.Where(m => safaRepositorioDto.SafaMateriaFiscalizacion.Select(l => l.MateriaFiscalizacionId).Contains(m.MateriaFiscalizacionId)).ToList();
            }

            if (safaRepositorioDto.SafaOrigen != null)
            {
                if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.Denuncia)
                {
                    if (safaRepositorioDto.SafaAntecedente != null)
                    {
                        var listaDenuncias = LibreriaBaseSma.Servicios.Denuncia.ObtenerListaDenuncia(safaRepositorioDto.SafaAntecedente.Select(a => a.AntecedenteId).ToList());
                        listadoDenuncias = LibreriaBaseSma.Servicios.Denuncia.ObtenerFormateoDenuncias(listaDenuncias, "|");
                    }
                }
                else if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.Oficio)
                {
                    if (safaRepositorioDto.SafaRepositorioMotivo != null)
                    {
                        var listaMotivos = SolicitudActividad.ObtenerListaMotivos() ?? new List<ServicioSAFA.SafaMotivoDto>();
                        listadoMotivos = listaMotivos.Where(m => safaRepositorioDto.SafaRepositorioMotivo.Select(l => l.SafaMotivoId).Contains(m.SafaMotivoId)).ToList();
                    }

                    if (safaRepositorioDto.SafaAntecedente != null && listadoMotivos.Count() == 1)
                    {
                        var motivo = listadoMotivos.FirstOrDefault();

                        if (motivo != null && motivo.CodigoSafaMotivo == "RS")
                        {
                            listadoResoluciones = LibreriaBaseSma.Servicios.Sancion.ObtenerListaSancion(safaRepositorioDto.SafaAntecedente.Select(a => a.AntecedenteId).ToList());
                        }
                    }
                }
                else if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.ProgramaDeCumplimiento)
                {
                    if (safaRepositorioDto.SafaAntecedente != null)
                    {
                        var listaProgramaCumplimiento = SolicitudActividad.ObtenerListaInstrumentosSAFA(Instrumento.TipoInstrumento.ProgramaCumplimiento);
                        listadoProgramaCumplimiento = listaProgramaCumplimiento.Where(m => safaRepositorioDto.SafaAntecedente.Select(a => a.AntecedenteId).Contains(m.InstrumentoSmaId)).ToList();
                    }
                }
                else if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.MedidaProvisional ||
                    safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.MedidaUrgenteTransitoria)
                {
                    if (safaRepositorioDto.SafaAntecedente != null)
                    {
                        var listaMedidas = SolicitudActividad.ObtenerListaInstrumentosSAFA(Instrumento.TipoInstrumento.MedidasProvisionales);
                        listadoMedida = listaMedidas.Where(m => safaRepositorioDto.SafaAntecedente.Select(a => a.AntecedenteId).Contains(m.InstrumentoSmaId)).ToList();
                    }
                }
                else if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.RequerimientoOtraInstitucion)
                {
                    if (safaRepositorioDto.SafaRepositorioOrganismo != null)
                    {
                        var listaOrganismo = Organismo.OrganismoPublicoLista(false, true);
                        listadoOrganismos = listaOrganismo.Where(m => safaRepositorioDto.SafaRepositorioOrganismo.Select(l => l.OrganismoId).Contains(m.OrganismoPublicoId)).ToList();
                    }

                    if (safaRepositorioDto.SafaAntecedente != null)
                    {
                        listadoDocumentosAntecedentes.AddRange(safaRepositorioDto.SafaAntecedente.Select(safaAntecedente => SolicitudActividad.ObtenerDocumentoPorId(safaAntecedente.AntecedenteId)));
                    }
                }
            }
            #endregion

            #region Asignación
            ViewBag.safaRepositorio = safaRepositorioDto;
            ViewBag.safaBitacora = safaBitacoraDto;
            ViewBag.etapaCod = string.IsNullOrEmpty(etapaCod) ? string.Empty : etapaCod;

            ViewBag.listadoUF = listadoUnidadFiscalizable;
            ViewBag.listadoRegion = listadoRegion;
            ViewBag.listadoActividad = listadoActividadFiscalizacionTipo;

            ViewBag.listadoInstrumentos = listadoInstrumentos;
            ViewBag.listadoObservaciones = listadoObservaciones;
            ViewBag.listadoDocumentos = listadoDocumentos;
            ViewBag.listadoMateriaFiscalizacion = listadoMateriaFiscalizacion;

            ViewBag.listadoDenuncias = listadoDenuncias;
            ViewBag.listadoMotivos = listadoMotivos;
            ViewBag.listadoProgramaCumplimiento = listadoProgramaCumplimiento;
            ViewBag.listadoMedida = listadoMedida;
            ViewBag.listadoOrganismos = listadoOrganismos;
            ViewBag.listadoDocumentosAntecedentes = listadoDocumentosAntecedentes;
            ViewBag.listadoResoluciones = listadoResoluciones;

            ViewBag.UF = listadoUnidadFiscalizable != null ? string.Join(",", listadoUnidadFiscalizable.Where(uf => uf != null).Select(uf => uf.UnidadFiscalizableId)) : string.Empty;
            ViewBag.listaUF = listadoUnidadFiscalizable != null ? string.Join(",", listadoUnidadFiscalizable.Where(uf => uf != null).Select(uf => uf.UnidadFiscalizableId + "|" + uf.Nombre)) : string.Empty;
            ViewBag.listaUFRegionId = listadoUnidadFiscalizable != null ? string.Join(",", listadoUnidadFiscalizable.Where(uf => uf != null).Select(uf => uf.RegionId)) : string.Empty;

            ViewBag.sistemaSmaId = sistemaSmaId;
            #endregion

            return safaRepositorioDto;
        }

        private void GenerarComprobante(int safaId)
        {
            try
            {
                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;
                bool estadoRegistroId = true;

                #region ObtencionValoresSAFA
                ServicioSAFA.SafaRepositorioDto safaRepositorioDto = SolicitudActividad.ObtenerSafaPorId(safaId);
                ServicioSAFA.SafaBitacoraDto safaBitacoraDto = safaRepositorioDto.SafaBitacora?.FirstOrDefault(b => b.BitacoraTipoId == SAFABitacora.CreacionSAFA);
                string etapaCod = safaRepositorioDto.SafaRepositorioEtapa != null ? safaRepositorioDto.SafaRepositorioEtapa.OrderByDescending(s => s.FechaRegistro).FirstOrDefault().SafaEtapa.CodigoSafaEtapa : string.Empty;

                List<int> listadoUFId = new List<int>();
                listadoUFId.AddRange(safaRepositorioDto.SafaRepositorioUnidadFiscalizable.Select(uf => uf.UnidadFiscalizableId).ToList());
                listadoUFId = listadoUFId.Distinct().ToList();

                List<ServicioUF.UnidadFiscalizable> listadoUnidadFiscalizable = UF.GetListadoUnidadFiscalizable(listadoUFId).ToList();
                List<ServicioDiccionario.Region> listadoRegion = Diccionario.FetchAllRegion().ToList();
                List<ServicioSAFA.ActividadFiscalizacionTipoDto> listadoActividadFiscalizacionTipo = SolicitudActividad.ObtenerListaActividadFiscalizacionTipo();
                #endregion

                #region GeneracionComprobante
                string rutaDocumento = Path.Combine(Functions.ObtenerValorAppSettings("ruta-safa"), safaId.ToString());
                string guid = Functions.ObtenerGuid(rutaDocumento);

                //InicializacionConfiguracion
                DocumentoConfiguracion documentoConfiguracion = new DocumentoConfiguracion("ComprobanteGeneracionSAFA", rutaDocumento, DocumentoTipo.PDF);

                //TituloSubTitulo
                string subtitulo = "La Superintendencia del Medio Ambiente informa que se ha generado la Solicitud de Actividad Fiscalización Ambiental con los siguientes datos:";
                ComprobanteEncabezado comprobanteEncabezado = new ComprobanteEncabezado("COMPROBANTE GENERACIÓN SAFA", subtitulo);

                //PieDePagina
                string piePagina = "El presente certificado únicamente da cuenta de la generación de la información reportada en el Sistema de Fiscalización Ambiental.";
                ComprobantePieUltimaPagina comprobantePieUltimaPagina = new ComprobantePieUltimaPagina(piePagina);

                #region Parrafos
                List<KeyValuePair<DocumentoTipoParrafo, object>> texto = new List<KeyValuePair<DocumentoTipoParrafo, object>>();

                texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(11, TextoAlineacion.Left, true), "SAFA creado con el número: " + safaRepositorioDto.SafaNumero));
                texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Origen de la solicitud: " + safaRepositorioDto.SafaOrigen.NombreSafaOrigen));

                foreach (var region in safaRepositorioDto.SafaRepositorioRegion)
                {
                    var regionString = listadoRegion.FirstOrDefault(r => r.RegionId == region.RegionId)?.Nombre.ToString() ?? string.Empty;

                    texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Región: " + regionString));
                }

                foreach (var safaUF in safaRepositorioDto.SafaRepositorioUnidadFiscalizable)
                {
                    var unidadFiscalizable = listadoUnidadFiscalizable.FirstOrDefault(r => r.UnidadFiscalizableId == safaUF.UnidadFiscalizableId);
                    var ufString = $"{unidadFiscalizable.UnidadFiscalizableId.ToString()}|{unidadFiscalizable.Nombre.ToString()}";

                    texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Unidad Fiscalizable: " + ufString));
                }

                if (safaRepositorioDto.CausaSolicitud != string.Empty)
                {
                    texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Causa Solicitud: " + safaRepositorioDto.CausaSolicitud));
                }

                texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Descripción: " + safaRepositorioDto.Descripcion));

                if (safaRepositorioDto.SafaActividadFiscalizacionTipo != null)
                {
                    foreach (var actividad in safaRepositorioDto.SafaActividadFiscalizacionTipo)
                    {
                        var apString = listadoActividadFiscalizacionTipo.FirstOrDefault(a => a.ActividadFiscalizacionTipoId == actividad.ActividadFiscalizacionTipoId)?.GlosaActividadTipo.ToString() ?? string.Empty;
                        texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Actividad Propuesta: " + apString));
                    }
                }

                var mesString = string.Empty;

                if (safaRepositorioDto.MesInicio != null)
                {
                    mesString = Mes.ObtenerNombre(safaRepositorioDto.MesInicio.GetValueOrDefault());
                }

                texto.Add(new KeyValuePair<DocumentoTipoParrafo, object>(new DocumentoTipoParrafo(10), "Propuesta Mes Inicio: " + mesString));
                #endregion

                //InicializacionDocumento
                ComprobanteDocumento comprobanteDocumento = new ComprobanteDocumento(comprobanteEncabezado, comprobantePieUltimaPagina, texto);

                //GeneracionArchivo
                var docConfiguracion = DocumentoSharp.GenerarComprobante(documentoConfiguracion, comprobanteDocumento, guid);
                #endregion

                #region DocumentoDto
                ServicioSAFA.DocumentoDto documentoDto = new ServicioSAFA.DocumentoDto();

                documentoDto.TituloDocumento = docConfiguracion.NombreArchivo;
                documentoDto.NombreArchivo = docConfiguracion.NombreArchivo;
                documentoDto.UsuarioId = usuarioId;
                documentoDto.FechaRegistro = fechaRegistro;
                documentoDto.EstadoRegistroId = estadoRegistroId;
                documentoDto.Publicado = false;

                if (docConfiguracion.TipoDocumento == DocumentoTipo.PDF)
                {
                    documentoDto.Extension = "application/pdf";
                    documentoDto.NombreArchivo += ".pdf";
                }
                else if (docConfiguracion.TipoDocumento == DocumentoTipo.Word)
                {
                    documentoDto.Extension = "application/msword";
                    documentoDto.NombreArchivo += ".doc";
                }

                documentoDto.NumeroDocumento = null;
                documentoDto.AnoDocumento = docConfiguracion.FechaGenerado.Year;
                documentoDto.DocumentoTipoId = null;
                documentoDto.FechaDocumento = docConfiguracion.FechaGenerado;
                documentoDto.FechaOficinaParte = null;
                documentoDto.Ruta = Path.Combine(docConfiguracion.RutaArchivo, guid);
                documentoDto.Guid = guid;
                documentoDto.Censurado = false;
                documentoDto.Reservado = false;
                documentoDto.Comprimido = true;

                if (System.IO.File.Exists(Path.Combine(docConfiguracion.RutaArchivoTemp, guid)))
                {
                    FileInfo file = new FileInfo(Path.Combine(docConfiguracion.RutaArchivoTemp, guid));
                    documentoDto.Tamano = (int)file.Length;
                }
                else
                {
                    documentoDto.Tamano = 0;
                }
                #endregion

                #region SafaRepositorioDocumentoDto
                ServicioSAFA.SafaRepositorioDocumentoDto safaRepositorioDocumentoDto = new ServicioSAFA.SafaRepositorioDocumentoDto();

                //safaRepositorioDocumentoDto.SafaRepositorioDocumentoId = 0;
                safaRepositorioDocumentoDto.SafaRepositorioId = safaId;
                safaRepositorioDocumentoDto.DocumentoId = 0;
                safaRepositorioDocumentoDto.UsuarioId = usuarioId;
                safaRepositorioDocumentoDto.FechaRegistro = fechaRegistro;
                safaRepositorioDocumentoDto.EstadoRegistroId = estadoRegistroId;
                #endregion

                #region GuardarArchivo
                ServicioSAFA.RespuestaProceso respuestaProceso = new ServicioSAFA.RespuestaProceso();

                int safaRepositorioDocumentoId = SolicitudActividad.GuardarDocumento(documentoDto, safaRepositorioDocumentoDto);

                if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.Denuncia)
                {
                    var listadoAntecedentes = SolicitudActividad.ObtenerListaAntecedentesPorSafa(safaId);
                    var safaDocumento = SolicitudActividad.ObtenerSafaDocumentoPorId(safaRepositorioDocumentoId);

                    if (safaDocumento != null)
                    {
                        var documento = SolicitudActividad.ObtenerDocumentoPorId(safaDocumento.DocumentoId);

                        if (documento != null)
                        {
                            string rutaArchivo = Path.Combine(rutaDocumento, guid + ((bool)documentoDto.Comprimido ? ".zip" : ""));
                            respuestaProceso = Denuncia.EnviarComprobanteSafa(listadoAntecedentes, rutaArchivo, documento, usuarioId);
                        }
                    }
                }

                GuardarBitacora(safaId, SAFABitacora.AsignacionDocumentosSAFA, $"Se añade archivo: {documentoDto.NombreArchivo}");

                if (safaRepositorioDto.SafaOrigen.CodigoSafaOrigen == SAFAOrigen.Denuncia)
                {
                    if (respuestaProceso.Respuesta)
                    {
                        GuardarBitacora(safaId, SAFABitacora.AsignacionDocumentosSAFA, $"Se envia el archivo: {documentoDto.NombreArchivo} al sistema de Denuncias - Mensaje: {respuestaProceso.Mensaje}");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(respuestaProceso.Mensaje))
                        {
                            respuestaProceso.Mensaje = "Sin Información";
                        }

                        //TODO: Eric - Enviar correo de error
                        GuardarBitacora(safaId, SAFABitacora.AsignacionDocumentosSAFA, $"No se pudo enviar el archivo: {documentoDto.NombreArchivo} al sistema de Denuncias - Mensaje: {respuestaProceso.Mensaje}");
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<int> ValidarAntecedentesDenuncias(ServicioSAFA.SafaRepositorioDto safaRepositorio, List<int> listaAntecedentes, List<int> listaRegiones, List<int> listaUnidadesfiscalizables)
        {
            if (safaRepositorio.SafaAntecedente != null)
            {
                List<int> antecedentes = safaRepositorio.SafaAntecedente.Select(a => a.AntecedenteId).ToList();
                List<int> denuncias = new List<int>();

                antecedentes = antecedentes.Where(a => listaAntecedentes.Contains(a)).ToList();

                if (antecedentes.Count > 0)
                {
                    antecedentes.AddRange(listaAntecedentes);

                    foreach (int region in listaRegiones)
                    {
                        var result = LibreriaBaseSma.Servicios.Denuncia.ObtenerListaDenuncia(0, region).Select(d => d.DenunciaId).ToList();
                        if (result != null)
                        {
                            denuncias.AddRange(result);
                        }
                    }

                    foreach (int uf in listaUnidadesfiscalizables)
                    {
                        var result = LibreriaBaseSma.Servicios.Denuncia.ObtenerListaDenuncia(uf, 0).Select(d => d.DenunciaId).ToList();
                        if (result != null)
                        {
                            denuncias.AddRange(result);
                        }
                    }

                    denuncias = denuncias.Distinct().ToList();
                    antecedentes = antecedentes.Distinct().ToList();

                    listaAntecedentes = antecedentes.Where(a => denuncias.Contains(a)).ToList();
                }
            }

            return listaAntecedentes;
        }

        private void GuardarBitacora(int safaId, int bitacoraTipo, string descripcion)
        {
            if (safaId != 0 && bitacoraTipo != 0 && descripcion != string.Empty)
            {
                int usuarioId = SmaSeguridad.UserId;
                DateTime fechaRegistro = DateTime.Now;

                ServicioSAFA.SafaBitacoraDto safaBitacora = new ServicioSAFA.SafaBitacoraDto();

                //safaBitacora.SafaBitacoraId = 0;
                safaBitacora.SafaRepositorioId = safaId;
                safaBitacora.BitacoraTipoId = bitacoraTipo;
                safaBitacora.BitacoraDescripcion = descripcion;
                safaBitacora.UsuarioId = usuarioId;
                safaBitacora.FechaRegistro = fechaRegistro;
                safaBitacora.EstadoRegistroId = true;

                SolicitudActividad.GuardarBitacora(safaBitacora);
            }
        }
        #endregion

        [AnonimoSma]
        public ActionResult Descargar(int id)
        {
            try
            {
                var documento = SolicitudActividad.ObtenerDocumentoPorId(id);

                if (documento == null)
                {
                    return HttpNotFound();
                }

                string rutaDocumentoTemp = Functions.ObtenerValorAppSettings("ruta-temp");
                string docGuid = Functions.GetNombreArchivo(documento.Ruta); // obtengo GUID del archivo 

                string ruta = DocumentoSharp.DescargarDocumento(documento.Ruta, rutaDocumentoTemp, docGuid, documento.Comprimido ?? false);

                if (ruta != string.Empty)
                {
                    return File(ruta, documento.Extension, documento.NombreArchivo);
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
    }
}