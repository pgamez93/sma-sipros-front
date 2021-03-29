using System;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using System.Threading.Tasks;
using Sipros.Models.Constante;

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
                int instrumentoSmaId = InstrumentoSmaId.NormaEmisionRuidos;

                var listadoInstructor = SmaHelper.ObtenerInstructores(); // Se obtiene un listado de los instructores.
                ViewBag.ddlInstructor = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores.
                ViewBag.ddlSuplente = new SelectList(listadoInstructor, "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores suplentes.
                ViewBag.ddlTecnico = new SelectList(SmaHelper.ObtenerTecnicos(), "UsuarioId", "NombreCompleto"); // Se genera un dropdownlist del instructores que son técnicos.

                var ProcesoFiscalizacionDerivadoList = await rSisfa.GetProcesosFiscalizacionDerivadosPorIntrumento(instrumentoSmaId);

                return View(ProcesoFiscalizacionDerivadoList);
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