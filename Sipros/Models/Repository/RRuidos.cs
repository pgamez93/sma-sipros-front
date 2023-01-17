using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using System.Collections.Generic;
using DataTransferObject.Model;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRuidos.
    /// </summary>
    public class RRuidos : IRepository.IRuidos
    {
        #region Métodos
        public async Task<List<InformeResultadoRuido>> GetInformeResultadoRuidoPorProcesoFiscalizacion(List<int> listProcesosFiscalizacionId)
        {
            var headers = new Dictionary<string, string>();
            headers.Add("X-API-Key", Functions.ObtenerValorAppSettings("ApiKeyBackendRuido"));
            var url = Functions.ObtenerValorAppSettings("InformeResultadoRuidoPorProcesoFiscalizacion");
            var result = await SmaHelper.ConsumePostRestService<List<InformeResultadoRuido>>(url, listProcesosFiscalizacionId, headers: headers);
            return result;
        }
        public async Task<InformeRuido> GetInformeRuidoByIdAsync(int id)
        {
            var headers = new Dictionary<string, string>();
            headers.Add("X-API-Key", Functions.ObtenerValorAppSettings("ApiKeyBackendRuido"));
            string uri = Functions.ObtenerValorAppSettings("GetInformesRuido").Replace("{id}", id.ToString());
            var res = await SmaHelper.ConsumeGetRestService<InformeRuido>(uri, headers: headers);
            return res;
        }

        public async Task<List<InformeRuido>> GetInformeRuidoByIdAsync(IEnumerable<int> ids)
        {
            var reportes = new List<InformeRuido>();
            foreach (var id in ids)
                reportes.Add(await GetInformeRuidoByIdAsync(id));
            return reportes;
        }
        #endregion
    }
}