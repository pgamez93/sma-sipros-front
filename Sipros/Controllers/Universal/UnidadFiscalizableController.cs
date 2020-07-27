using System;
using System.Net;
using System.Web.Mvc;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.Servicios;
using System.Collections.Generic;

namespace Sipros.Controllers.Universal
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones de las Unidades Fiscalizables.
    /// </summary>
    public class UnidadFiscalizableController : Controller
    {
        #region PartialViewResult
        /// <summary>
        /// Vista parcial para buscador de unidad Fiscalizable
        /// </summary>
        /// <param name="simple">1:Simple 0:Multiple</param>
        /// <returns></returns>
        public PartialViewResult _Buscar(bool simple = true)
        {
            ViewBag.Categorias = new MultiSelectList(UnidadFiscalizable.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre");

            ViewBag.regiones = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre");
            ViewBag.comunas = new MultiSelectList(Diccionario.FetchAllComuna(), "ComunaId", "Nombre", "Region.Nombre");
            List<int> lista = new List<int>() { 2, 3, 4, 6, 8, 9, 11, 14, 15, 16 };

            ViewBag.listaInstrumento = new MultiSelectList(Instrumento.ObtenerListaInstrumentos(lista), "InstrumentoSmaId", "DescripcionCorta", "TipoInstrumento");

            ViewBag.Tipo = simple;

            return PartialView();
        }

        /// <summary>
        /// Vista parcial para crear una unidad Fiscalizable
        /// </summary>
        /// <param name="simple"></param>
        /// <returns></returns>
        public PartialViewResult _CrearUf(bool simple = true)
        {
            ViewBag.Categorias = new MultiSelectList(UnidadFiscalizable.ObtenerListadoCategoriasUnidadFiscalizable(), "CategoriaEconomicaId", "Nombre");

            ViewBag.regiones = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre");
            ViewBag.comunas = new MultiSelectList(Diccionario.FetchAllComuna(), "ComunaId", "Nombre", "Region.Nombre");
            
            List<int> lista = new List<int>() { 2, 3, 4, 6, 8, 9, 11, 14, 15, 16 };

            ViewBag.listaInstrumento = new MultiSelectList(Instrumento.ObtenerListaInstrumentos(lista), "InstrumentoSmaId", "DescripcionCorta", "TipoInstrumento");

            ViewBag.Tipo = simple;
            ViewBag.restCrearUf = Functions.ObtenerValorAppSettings("CrearSolicitudUf");
            ViewBag.restPrefijos = Functions.ObtenerValorAppSettings("getPrefijos");
            ViewBag.sistemaId = Functions.ObtenerValorAppSettingsInt("SistemaId");
            ViewBag.ambientePrueba = Functions.ObtenerValorAppSettingsBoolean("AmbientePrueba");

            return PartialView();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public PartialViewResult _Modal(bool simple = true)
        {
            ViewBag.Simple = simple;
            ViewBag.region = new MultiSelectList(Diccionario.FetchAllRegion(), "RegionId", "Nombre");
            ViewBag.autoridad = new MultiSelectList(Instrumento.GetAutoridadRca(), "AutoridadId", "NombreAutoridad");
            return PartialView();
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que retorna un registro de una unidad fiscalizable.
        /// </summary>
        /// <param name="id">Identificador de la unidad fiscalizable.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult GetUnidadFiscalizableById(int id)
        {
            try
            {
                var result = new { Success = "True", UnidadFiscalizable = UnidadFiscalizable.GetUnidadFiscalizableById(id) };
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
        /// 
        /// </summary>
        /// <param name="ufId"></param>
        /// <param name="ufNom"></param>
        /// <param name="idSea"></param>
        /// <param name="rut"></param>
        /// <param name="rgl"></param>
        /// <param name="reg"></param>
        /// <param name="com"></param>
        /// <param name="cat"></param>
        /// <param name="ins"></param>
        /// <param name="sub"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult BuscarUnidadesFiscalizables(string ufId, string ufNom, string idSea, string rut, string rgl, string reg, string com, string cat, string ins, string sub)
        {
            try
            {
                reg = reg == string.Empty ? null : reg;
                com = com == string.Empty ? null : com;
                cat = cat == string.Empty ? null : cat;
                ins = ins == string.Empty ? null : ins;

                var resultado = Busqueda.ListadoUnidadFiscalizable(ufId, ufNom, rgl, rut, reg, com, cat, sub, null, ins, idSea);
                var json = Json(resultado, JsonRequestBehavior.AllowGet);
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
		
		/// <summary>
        /// Método para crear unidad fiscalizble
        /// </summary>
        /// <param name="ufId"></param>
        /// <param name="ufNom"></param>
        /// <param name="idSea"></param>
        /// <param name="rut"></param>
        /// <param name="rgl"></param>
        /// <param name="reg"></param>
        /// <param name="com"></param>
        /// <param name="cat"></param>
        /// <param name="ins"></param>
        /// <param name="sub"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult CrearUnidadFiscalizable(string ufId, string ufNom, string idSea, string rut, string rgl, string reg, string com, string cat, string ins, string sub)
        {
            try
            {
                reg = reg == string.Empty ? null : reg;
                com = com == string.Empty ? null : com;
                cat = cat == string.Empty ? null : cat;
                ins = ins == string.Empty ? null : ins;

                var resultado = Busqueda.ListadoUnidadFiscalizable(ufId, ufNom, rgl, rut, reg, com, cat, sub, null, ins, idSea);

                return Json(resultado);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);

                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return Json("Ha ocurrido un error. Favor de intentarlo nuevamente. " + ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idSeaModal"></param>
        /// <param name="numero"></param>
        /// <param name="nombreProyecto"></param>
        /// <param name="agno"></param>
        /// <param name="region"></param>
        /// <param name="autoridad"></param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarRCA(string idSeaModal = null, string numero = null, string nombreProyecto = null, string agno = null, string region = null, string autoridad = null)
        {
            try
            {
                var resultado = Instrumento.GetRca(idSeaModal, numero, agno, region, autoridad, nombreProyecto);
                var json = Json(resultado, JsonRequestBehavior.AllowGet);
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
        #endregion
    }
}