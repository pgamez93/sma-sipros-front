using System;
using Logica.Models.Enum;
using LibreriaBaseSma.Base;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AutenticacionSma;
using System.Linq;

namespace Logica
{
    /// <summary>
    /// Clase que contiene funciones básicas del sistema.
    /// </summary>
    public class SmaHelper
    {
        private static readonly HttpClient client = new HttpClient();

        #region Métodos
        /// <summary>
        /// Función que retorna un listado de enteros de los encargados de un proceso sancionatorio.
        /// </summary>
        /// <param name="instructorId">Identificador del instructor.</param>
        /// <param name="suplenteId">Identidicador del instructor suplente.</param>
        /// <param name="tecnicoId">Identificador del técnico.</param>
        /// <returns></returns>
        public static IEnumerable<Int32> ObtenerListaEncargado(int? instructorId, int? suplenteId, int? tecnicoId)
        {
            var lista = new List<Int32>();
            try
            {
                if (instructorId != null)
                    lista.Add((int)instructorId);
                if (suplenteId != null)
                    lista.Add((int)suplenteId);
                if (tecnicoId != null)
                    lista.Add((int)tecnicoId);
                return lista;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Función que retorna los email de los usuarios que poseen perfil de jefatura.
        /// </summary>
        /// <returns></returns>
        public static String ObtenerCorreoJefatura()
        {
            return Functions.ObtenerCorreoUsuarioPorPerfil(new List<int>(new int[] { (byte)EnumPerfilSistema.Jefatura }));
        }

        /// <summary>
        /// Función que retorna un listado de usuarios que poseen el perfil de Jefatura.
        /// </summary>
        /// <returns></returns>
        public static IList<AutenticacionSma.Models.ViewModel.SmaUsuario> ObtenerJefatura()
        {
            return Functions.ObtenerUsuarioPorPerfil(new List<int>(new int[] { (byte)EnumPerfilSistema.Jefatura }));
        }

        /// <summary>
        /// Función que se encarga de consumir un servicio rest genérico de tipo GET.
        /// </summary>
        /// <typeparam name="T">Objeto a deserializar.</typeparam>
        /// <param name="uri">Identificador de recursos uniforme.</param>
        /// <param name="accessToken">Token del servicio (opcional).</param>
        /// <param name="headers">Cabecera específica (opcional).</param>
        /// <returns></returns>
        public static async Task<dynamic> ConsumeGetRestService<T>(string uri, string accessToken = "", Dictionary<string, string> headers = null)
        {
            try
            {
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Clear();
                if (!string.IsNullOrEmpty(accessToken))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", string.Empty));
                if (headers != null)
                    foreach (var header in headers)
                        client.DefaultRequestHeaders.Add(header.Key, header.Value);
                var strGet = client.GetStringAsync(uri);
                var msgGet = await strGet;
                if (string.IsNullOrEmpty(msgGet))
                    return null;
                dynamic data = JObject.Parse(msgGet);
                if (data.data != null)
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data.data));
                else
                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(data));
            }
            catch (HttpRequestException ex)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Función que envía un correo notificando sobre el registro de un antecedente asociado a una unidad fiscalizable.
        /// </summary>
        /// <param name="expedienteAntecedente">Expediente del antecedente</param>
        /// <param name="antecedenteTipoId">Tipo del antecedente</param>
        /// <param name="destinatariosId">Colección de identificadores de usuarios destinatarios</param>
        public static void EnviarEmailRegistroAntecedente(string expedienteAntecedente, byte antecedenteTipoId, string nombreUnidadFiscalizable, IEnumerable<int> destinatariosId)
        {
            var glosaTipoAntecedente = "";
            if (antecedenteTipoId == (byte)EnumPreInstruccionAntecedenteTipo.ProcesoFiscalización || antecedenteTipoId == (byte)EnumProcesoSancionTipoAntecedente.ProcesoFiscalización)
                glosaTipoAntecedente = "el proceso de fiscalización";
            //else if (antecedenteTipoId == (byte)EnumPreInstruccionAntecedenteTipo.MedidaProvisional || antecedenteTipoId == (byte)EnumProcesoSancionTipoAntecedente.MedidaProvisional)
            //    glosaTipoAntecedente = "la medida provisional";

            const string subject = "Derivación de nuevos antecedentes a DSC - SIPROS";
            var sb = new StringBuilder();
            sb.Append("<table>");
            sb.Append("<tr><td style='color: #153643; font-family: Arial, sans-serif; font-size: 24px;'><strong>Estimado(a),</strong></td></tr>");
            sb.Append("<tr><td style='padding: 20px 0 15px 0; color: #153643; font-family: Arial, sans-serif; font-size: 12px; line-height: 18px;'>");
            sb.Append($"<p>Para su conocimiento, se ha derivado a DSC { glosaTipoAntecedente } <b>{ expedienteAntecedente }</b> asociada a la unidad fiscalizable <b>{ nombreUnidadFiscalizable.Trim() }</b>. ");
            sb.Append("Este correo se ha enviado a usted al tener una pre-instrucción y/o procedimiento sancionatorio en curso asociada a la misma unidad fiscalizable.</p>");
            sb.Append($"<p>Saludos cordiales.</p>");
            sb.Append("</table>");
            var encargados = SmaSeguridad.ObtenerUsuario(destinatariosId);
            var destinatariosCorreo = string.Join(",", encargados.Where(u => u.Email != null).Select(u => u.Email).Distinct());
            Functions.EnviarCorreoElectronico(subject, sb.ToString(), destinatariosCorreo);
        }
        #endregion
    }
}