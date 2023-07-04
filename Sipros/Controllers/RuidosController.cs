using System;
using System.Linq;
using Sipros.Models;
using System.Web.Mvc;
using Sipros.Services;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using Sipros.Models.ApiRest.Sipros;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de Ruidos
    /// </summary>
    [AccesoSma]
    public class RuidosController : Controller
    {
        private readonly IRuidos _ruidos;
        private readonly IGestionService _gestionService;

        public RuidosController(IRuidos ruidos, IGestionService gestionService)
        {
            _ruidos = ruidos;
            _gestionService = gestionService;
        }

        #region ActionResult
        public ActionResult Index()
        {
            try
            {
                var listadoInstructor = SmaHelper.ObtenerInstructores();
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto");
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto");
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        public ActionResult DerivadoNoAsignado()
        {
            return View();
        }

        public async Task<ActionResult> Procesos()
        {
            try
            {
                List<PreInstruccionRuidoAsignado> listadoProcesosRuidoAsignados = new List<PreInstruccionRuidoAsignado>();
                List<PreInstruccionRuidoAsignado> procesosRuidoAsignados = await _gestionService.ObtenerProcesosRuidoAsignados();

                if (procesosRuidoAsignados != null)
                {
                    foreach (var item in procesosRuidoAsignados)// listado de preinstrucciones
                    {
                        if (item.Antecedente == null)
                            continue;

                        List<int> procesoFiscalizacionList = item.Antecedente.Split(';').Select(Int32.Parse).ToList();
                        var informeResultadoRuidoList = await _ruidos.GetInformeResultadoRuidoPorProcesoFiscalizacion(procesoFiscalizacionList);

                        PreInstruccionRuidoAsignado procesoAsignado = new PreInstruccionRuidoAsignado();
                        procesoAsignado.PreInstruccionId = item.PreInstruccionId;
                        procesoAsignado.ProcesoSancionId = item.ProcesoSancionId;
                        procesoAsignado.Expediente = item.Expediente;
                        procesoAsignado.UnidadFiscalizable = item.UnidadFiscalizable;
                        procesoAsignado.RegionId = item.RegionId;
                        procesoAsignado.RegionNombre = item.RegionNombre;
                        procesoAsignado.Instructor = item.Instructor;
                        procesoAsignado.Suplente = item.Suplente;
                        procesoAsignado.Tecnico = item.Tecnico;
                        procesoAsignado.FechaFDC = item.FechaFDC;
                        procesoAsignado.FechaPreInstruccion = item.FechaPreInstruccion;
                        procesoAsignado.Estado = item.Estado;

                        if (informeResultadoRuidoList.Count > 1)
                        {
                            procesoAsignado.MaximaSuperacion = informeResultadoRuidoList.OrderByDescending(d => d.MaximaSuperacion).Select(d => d.MaximaSuperacion).FirstOrDefault();
                        }
                        else
                        {
                            procesoAsignado.MaximaSuperacion = informeResultadoRuidoList.OrderByDescending(d => d.MaximaSuperacion).Select(d => d.MaximaSuperacion).FirstOrDefault();
                        }

                        listadoProcesosRuidoAsignados.Add(procesoAsignado);
                    }
                }

                return View(listadoProcesosRuidoAsignados);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }
        #endregion

        #region JsonResult
        [HttpPost]
        public async Task<JsonResult> CustomServerSideSearchAction(DataTableAjaxPostModel model)
        {
            var page = (model.start / model.length) + 1;
            var url = Functions.ObtenerValorAppSettings("ProcesoFiscalizacionNoAsignadosRuido");
            url = url.Replace("{page}", page.ToString()).Replace("{pageSize}", model.length.ToString()).Replace("{search}", model.search.value ?? string.Empty);

            var resultRest = await SmaHelper.ConsumeGetRestService<PagedResult<ProcesoFiscalizacionRuidoNoAsignado>>(url);

            return Json(new
            {
                draw = model.draw,
                recordsTotal = resultRest?.RowCount ?? 0,
                recordsFiltered = resultRest?.RowCount ?? 0,
                data = resultRest?.Results ?? new List<ProcesoFiscalizacionRuidoNoAsignado>()
            });
        }
        #endregion
    }
}