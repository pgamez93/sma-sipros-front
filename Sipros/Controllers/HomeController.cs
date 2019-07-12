using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Web.Mvc;
using DataAccessLayer;
using AutenticacionSma;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.Repository;
using Sipros.Models.IRepository;
using LibreriaBaseSma.Servicios;
using System.Threading.Tasks;
using Sipros.Controllers.Utils;
using System.Collections.Generic;
using Sipros.Controllers.Utils.Model;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace Sipros.Controllers
{
    /// <summary>
    /// Controlador que contiene todos los métodos y funciones básicas del sistema.
    /// </summary>
    [AccesoSma]
    public class HomeController : Controller
    {
        #region Propiedades
        private IPreInstruccion preInstruccionRepository = new RPreInstruccion();
        private IProcesoSancion procesoSancionRepository = new RProcesoSancion();
        private INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona();
        #endregion


        #region ActionResult
        /// <summary>
        /// Acción que retorna el panel de control del usuario con todos los casos en que se encuentra asignado.
        /// </summary>
        /// <returns></returns>
        [AnonimoSma]
        public ActionResult Index()
        {
            try
            {
                GetToken();
                ViewBag.ListadoSancionatorio = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 1); // Se obtiene un listado de sancionatorios asociados al usuario.
                ViewBag.ListadoSancionatorioTerminado = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 2); // Se obtiene un listado de sancionatorios terminados asociados al usuario.
                ViewBag.ListadoSancionatorioPdcAprobado = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 3); // Se obtiene un listado de sancionatorios en PdC en ejecución asociados al usuario.
                ViewBag.ListadoControlPlazos = procesoSancionRepository.FetchAllByUsuarioId(SmaSeguridad.UserId, 4); // Se obtiene un listado de control de plazos para los pdC en ejecucion.
                ViewBag.ListadoPreInstruccion = preInstruccionRepository.ListadoPreInstruccionAsignado(SmaSeguridad.UserId); // Se obtiene un listado de las pre-instrucciones asociadas al usuario.
                ViewBag.Notificacion = notificacionPersonaRepository.ListarNotificacionPendiente(SmaSeguridad.UserId); // Se obtiene un listado de las notificaciones pendientes del usuario.
                return View();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return View("Error");
            }
        }

        /// <summary>
        /// Acción que retorna el glosario del sistema.
        /// </summary>
        /// <returns></returns>
        public ActionResult Glosario()
        {
            return View();
        }

        [AnonimoSma]
        public ActionResult DescargarArchivoInterno()
        {
            ViewBag.txtUrl = string.Empty;
            return View();
        }

        [AnonimoSma]
        [HttpPost]
        public ActionResult DescargarArchivoInterno(string txtUrl)//FileStreamResult
        {
            try
            {
                var contentType = string.Empty;
                var fileName = string.Empty;
                var stream = new MemoryStream(); // processing the stream.

                WebClient webClient = new WebClient();
                try
                {
                    var result = webClient.DownloadData(txtUrl);
                    contentType = webClient.ResponseHeaders["Content-Type"];
                    if (!String.IsNullOrEmpty(webClient.ResponseHeaders["Content-Disposition"]))
                    {
                        fileName = webClient.ResponseHeaders["Content-Disposition"].Replace("filename*=UTF-8''{0}", "filename=");
                    }
                    stream = new MemoryStream(result); // processing the stream.
                }
                finally
                {
                    webClient.Dispose();
                }

                byte[] bytesInStream = stream.ToArray(); // simpler way of converting to array

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = contentType;
                Response.AddHeader("Content-Disposition", fileName);
                Response.Charset = "UTF-8";
                Response.BinaryWrite(bytesInStream);
                Response.End();
                //return new HttpStatusCodeResult(200);

                ViewBag.txtUrl = txtUrl;
                return View();
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }
        #endregion

        #region JsonResult
        /// <summary>
        /// Función que se encarga de marcar la lectura o cierre de una notificación determinada.
        /// </summary>
        /// <param name="id">Identificador de la notificación asociada a la persona.</param>
        /// <param name="accion">Tipo de acción a realizar.</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult MarcarLecturaNotificacion(int id, byte accion)
        {
            try
            {
                INotificacionPersona notificacionPersonaRepository = new RNotificacionPersona(); // Se crea una instancia al repositorio de la tabla NotificacionPersona.
                var notificacionPersona = notificacionPersonaRepository.GetById(id); // Se obtiene un registro de la tabla NotificacionPersona.
                if (notificacionPersona != null) // Existe el registro.
                {
                    switch (accion) // Acción a realizar.
                    {
                        case 1: // Lectura.
                            notificacionPersona.FechaLectura = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                            break;
                        case 2: // Cierre.
                            notificacionPersona.FechaCierre = DateTime.Now; // Se asocia la fecha y hora actual del sistema.
                            if (notificacionPersona.FechaLectura == null) // No existe fecha de lectura.
                                notificacionPersona.FechaLectura = notificacionPersona.FechaCierre; // Se añade la fecha de cierre.
                            break;
                    }
                    notificacionPersonaRepository.Update(notificacionPersona); // Se actualiza un registro de la tabla NotificacionPersona.
                    return Json(new { Success = "True" });
                }
                else
                    return Json(new { Success = "False", Mensaje = "No existe la notificación en el sistema." });
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return Json(new { Success = "False", Mensaje = "Ha ocurrido un error. Favor de intentarlo nuevamente." });
            }
        }

        /// <summary>
        /// Función que se encarga de retornar una lista de comunas de una región determinada.
        /// </summary>
        /// <param name="regionId">Identificador de la región.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerComunasPorRegion(int regionId)
        {
            try
            {
                var result = new { Success = "True", listadoComuna = Diccionario.FetchAllComuna(regionId).OrderBy(f => f.Nombre).ToList() };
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
        /// Función que se encarga de retornar una lista de comunas.
        /// </summary>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult ObtenerComunas()
        {
            try
            {
                var result = new { Success = "True", listadoComuna = Diccionario.FetchAllComuna().OrderBy(f => f.Region.RegionId).ThenBy(f => f.Nombre).ToList() };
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
        /// Función que retorna las unidades fiscalizables cercanas a un punto y radio determinado.
        /// </summary>
        /// <param name="lat">Latitud de la unidad fiscalizable.</param>
        /// <param name="lng">Longitud de la unidad fiscalizable.</param>
        /// <param name="radio">Radio de búsqueda.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult BuscarUnidadesFiscalizablesCercanas(double lat, double lng, int radio)
        {
            UnidadFiscalizableDal unidadFiscalizableRepository = new UnidadFiscalizableDal();
            var ufs = unidadFiscalizableRepository.BuscarUnidadesFiscalizablesCercanas(lat, lng, radio);
            return Json(ufs);
        }

        /// <summary>
        /// Función que retorna un listado de registros de la tabla MateriaAmbientalReceptor de un tipo de receptor afectado determinado.
        /// </summary>
        /// <param name="id">Identificador de la tabla TipoReceptorAfectado.</param>
        /// <returns></returns>
        [AnonimoSma, HttpPost]
        public JsonResult GetMateriaAmbientalReceptorByTipoReceptorId(byte id)
        {
            try
            {
                var result = new { Success = "True", listadoMateriaReceptor = Diccionario.GetMateriaAmbientalReceptorByTipoReceptorId(id).ToList() };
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


        /**       public async Task GetToken()
                {
                    var requestUri = "http://tacora.sma.gob.cl:8090/api/v1/Token";
                    HttpRequestFactory request = new HttpRequestFactory();
                    var response = await request.Get(requestUri,null);
                    //Console.WriteLine($"Status: {response.StatusCode}");
                    var jsonString = response.Content.ReadAsStringAsync();
                    //Console.WriteLine(jsonString);
                    var token = response.ContentAsType<Token>();
                    //Console.WriteLine("{0} - {1}", token.ToString());
                    await GetActionMetas(token);
                }
            **/
        public void  GetToken()
        {
            var myUri = new Uri("http://tacora.sma.gob.cl:8090/api/v1/Token");
            var myWebRequest = WebRequest.Create(myUri);
            var myHttpWebRequest = (HttpWebRequest)myWebRequest;
            myHttpWebRequest.PreAuthenticate = true;
            myHttpWebRequest.Accept = "application/json";
            var myWebResponse = myWebRequest.GetResponse();
            var responseStream = myWebResponse.GetResponseStream();
            var myStreamReader = new StreamReader(responseStream, Encoding.Default);
            var str = myStreamReader.ReadToEnd();
            Token token = JsonConvert.DeserializeObject<Token>(str);
            responseStream.Close();
            myWebResponse.Close();
            GetActionMetas(token);
        }


        public void GetActionMetas(Token token)
        {
            var myUri = new Uri("http://tacora.sma.gob.cl:8090/api/v1/AccionMetas/");
            var myWebRequest = WebRequest.Create(myUri);
            var myHttpWebRequest = (HttpWebRequest)myWebRequest;
            myHttpWebRequest.PreAuthenticate = true;
            if (!string.IsNullOrEmpty(token.token))
            {
                myHttpWebRequest.Headers.Add("Authorization", "Bearer " + token.token);
            }
            myHttpWebRequest.Accept = "application/json";
            var myWebResponse = myWebRequest.GetResponse();
            var responseStream = myWebResponse.GetResponseStream();
            var myStreamReader = new StreamReader(responseStream, Encoding.Default);
            var json = myStreamReader.ReadToEnd();
            List <ActionMeta> ams = JsonConvert.DeserializeObject<List<ActionMeta>>(json);
            responseStream.Close();
            myWebResponse.Close();

        }




    }
}