using System;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de Ruidos
    /// </summary>
    [AccesoSma]
    public class RuidosController : Controller
    {

        #region ActionResult
     
        public ActionResult ProcesosFiscalizacion()
        {
            try
            {
               // var procesosFiscalizacionRuidos =  // se llama al ws que retorna los procesos de fiscalizacion derivados asociados la norma ds38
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
        #endregion

      
        
    }
}