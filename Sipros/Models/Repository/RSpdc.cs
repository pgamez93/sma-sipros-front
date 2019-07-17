using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Model;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using DataTransferObject.General;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface ISpdc.
    /// </summary>
    public class RSpdc : ISpdc
    {
        private readonly string _urlServicio = Functions.ObtenerValorAppSettings("UrlServicioSpdc");

        #region Métodos
        private Token GetToken()
        {
            var myUri = new Uri($"{_urlServicio}/api/v1/Token");
            var myWebRequest = WebRequest.Create(myUri);
            var myHttpWebRequest = (HttpWebRequest)myWebRequest;
            myHttpWebRequest.PreAuthenticate = true;
            myHttpWebRequest.Accept = "application/json";
            var myWebResponse = myWebRequest.GetResponse();
            var responseStream = myWebResponse.GetResponseStream();
            var myStreamReader = new StreamReader(responseStream, Encoding.UTF8);
            var str = myStreamReader.ReadToEnd();
            Token token = JsonConvert.DeserializeObject<Token>(str);
            responseStream.Close();
            myWebResponse.Close();
            return token;
        }

        private List<ActionMeta> ConsumirServicioSpdc(string url, Dictionary<string, string> keyValue = null)
        {
            try
            {
                var token = GetToken();
                var myUri = new Uri(url);
                var myWebRequest = WebRequest.Create(myUri);
                var myHttpWebRequest = (HttpWebRequest)myWebRequest;
                myHttpWebRequest.PreAuthenticate = true;
                if (!string.IsNullOrEmpty(token.token))
                    myHttpWebRequest.Headers.Add("Authorization", "Bearer " + token.token);
                if (keyValue != null)
                    foreach (var item in keyValue)
                        myHttpWebRequest.Headers.Add(item.Key, System.Web.HttpUtility.UrlEncode(item.Value));
                myHttpWebRequest.Accept = "application/json";
                var myWebResponse = myWebRequest.GetResponse();
                var responseStream = myWebResponse.GetResponseStream();
                var myStreamReader = new StreamReader(responseStream, Encoding.UTF8);
                var json = myStreamReader.ReadToEnd();
                var ams = JsonConvert.DeserializeObject<List<ActionMeta>>(json);
                responseStream.Close();
                myWebResponse.Close();
                return ams;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public List<ActionMeta> GetAccionMetaByProcesoSancionId(int id)
        {
            try
            {
                return ConsumirServicioSpdc($"{_urlServicio}/api/v1/AccionMetas/", new Dictionary<string, string>() { { "ProcesoSancionIdV1", Convert.ToString(id) } });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<ActionMeta> GetAccionMetas()
        {
            try
            {
                return ConsumirServicioSpdc($"{_urlServicio}/api/v1/AccionMetas/");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}