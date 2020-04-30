using System;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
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
        #region Methods
        private async Task<Token> GetToken()
        {
            return await SmaHelper.ConsumeGetRestService<Token>(Functions.ObtenerValorAppSettings("GetTokenServicioSpdc"));
        }

        public async Task<List<AccionMeta>> GetAccionMetaByProcesoSancionId(int id)
        {
            try
            {
                var token = await GetToken();
                var uri = Functions.ObtenerValorAppSettings("GetAccionMetaByProcesoSancionId") + id.ToString();
                //var accionMetaList = await SmaHelper.ConsumeGetRestService<List<AccionMeta>>(uri, token.token);
                var accionMetaList = ConsumirServicioSpdc(uri, token.token);
                return accionMetaList ?? new List<AccionMeta>();
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private List<AccionMeta> ConsumirServicioSpdc(string url, string token)
        {
            try
            {
                var myUri = new Uri(url);
                var myWebRequest = System.Net.WebRequest.Create(myUri);
                var myHttpWebRequest = (System.Net.HttpWebRequest)myWebRequest;
                myHttpWebRequest.PreAuthenticate = true;
                if (!string.IsNullOrEmpty(token))
                    myHttpWebRequest.Headers.Add("Authorization", "Bearer " + token);
                myHttpWebRequest.Accept = "application/json";
                var myWebResponse = myWebRequest.GetResponse();
                var responseStream = myWebResponse.GetResponseStream();
                var myStreamReader = new System.IO.StreamReader(responseStream, System.Text.Encoding.UTF8);
                var json = myStreamReader.ReadToEnd();
                var ams = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AccionMeta>>(json);
                responseStream.Close();
                myWebResponse.Close();
                return ams;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion
    }
}