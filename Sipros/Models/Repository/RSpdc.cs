using System;
using AutenticacionSma;
using System.Diagnostics;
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

        public async Task<long?> GetProgramaCumplimiento(int procesoSancionId)
        {
            try
            {
                var token = await GetToken();
                var uri = Functions.ObtenerValorAppSettings("GetPdcByProcesoSancionId").Replace("{id}", procesoSancionId.ToString());
                var pdc = await SmaHelper.ConsumeGetRestService<dynamic>(uri, token.token);
                return pdc;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return 0;
            }
        }


        public async Task<bool> CambiarEstadoProgramaCumplimiento(int procesoSancionId, byte estadoId)
        {
            try
            {
                var pdc = await GetProgramaCumplimiento(procesoSancionId);
                if (pdc != null && pdc > 0)
                {
                    var token = await GetToken();
                    var headers = new Dictionary<string, string>();
                    headers.Add("X-UsuarioId", SmaSeguridad.UserId.ToString());
                    var uriCambiarEstadoPdc = Functions.ObtenerValorAppSettings("PutEstadoPdc").Replace("{id}", pdc.ToString());
                    var requestBody = new { estadoId };

                    await SmaHelper.ConsumePatchRestService<dynamic>(uriCambiarEstadoPdc, requestBody, token.token, headers: headers);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<dynamic> ObtenerReporteFinalProgramaCumplimiento(long programaCumplimientoId)
        {
            try
            {
                var token = await GetToken();
                var uri = Functions.ObtenerValorAppSettings("GetReporteFinalPdc").Replace("{id}", programaCumplimientoId.ToString());
                var reporte = await SmaHelper.ConsumeGetRestService<dynamic>(uri, token.token);
                return reporte;
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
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