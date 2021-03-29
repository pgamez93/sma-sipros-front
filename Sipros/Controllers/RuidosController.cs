using System;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using System.Threading.Tasks;
using Sipros.Models.Constante;
using System.Collections.Generic;
using DataTransferObject.Model;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de Ruidos
    /// </summary>
    [AccesoSma]
    public class RuidosController : Controller
    {
        #region ActionResult

        public async Task<ActionResult> Index()
        {
            try
            {
                ISisfa rSisfa = new RSisfa();
                IRuidos rRuidos = new RRuidos();

                int instrumentoSmaId = InstrumentoSmaId.NormaEmisionRuidos;

                var listadoInstructor = SmaHelper.ObtenerInstructores();
                var listadoTecnicos = SmaHelper.ObtenerTecnicos();

                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(listadoTecnicos, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores que son técnicos.

                var procesoFiscalizacionDerivadoList = await rSisfa.GetProcesoFiscalizacionDerivadoPorIntrumento(instrumentoSmaId);
                //var informeResultadoRuidoList = await rRuidos.GetInformeResultadoRuidoPorProcesoFiscalizacion(procesoFiscalizacionDerivadoList.Select(pd=>pd.ProcesoFiscalizacionId).ToList());

                var procesoFiscalizacionRuidoList = new List<ProcesoFiscalizacionRuido>();
                foreach (var item in procesoFiscalizacionDerivadoList)
                {
                    var informeResultadoRuidosList = await rRuidos.GetInformeResultadoRuidoPorProcesoFiscalizacion(new List<int>() { item.ProcesoFiscalizacionId });
                    var informeResultado = informeResultadoRuidosList.FirstOrDefault();

                    ProcesoFiscalizacionRuido procesoFiscalizacionRuido = new ProcesoFiscalizacionRuido();
                    procesoFiscalizacionRuido.ProcesoFiscalizacionId = item.ProcesoFiscalizacionId;
                    procesoFiscalizacionRuido.Expediente = item.Expediente;
                    procesoFiscalizacionRuido.UnidadFiscalizableId = item.UnidadFiscalizableId;
                    procesoFiscalizacionRuido.UnidadFiscalizableNombre = item.UnidadFiscalizableNombre;
                    procesoFiscalizacionRuido.RegionId = item.RegionId;
                    procesoFiscalizacionRuido.RegionNombre = item.RegionNombre;
                    procesoFiscalizacionRuido.Titulares = item.Titulares;
                    procesoFiscalizacionRuido.FechaDerivacion = item.FechaDerivacion;
                    procesoFiscalizacionRuido.ComunaId = item.ComunaId;
                    procesoFiscalizacionRuido.ComunaNombre = item.ComunaNombre;

                    //procesoFiscalizacionRuido.InformeResultado = informeResultadoRuidosList.FirstOrDefault(ir => ir.ProcesoFiscalizacionId == item.ProcesoFiscalizacionId)
                    procesoFiscalizacionRuido.InformeResultado = informeResultado;

                    procesoFiscalizacionRuido.PreInstruccionEnCurso = false;
                    procesoFiscalizacionRuido.SancionatorioEnCurso = false;

                    procesoFiscalizacionRuidoList.Add(procesoFiscalizacionRuido);
                }

                return View(procesoFiscalizacionRuidoList);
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