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
            var url = Functions.ObtenerValorAppSettings("InformeResultadoRuidoPorProcesoFiscalizacion");

            var result = await SmaHelper.ConsumePostRestService<List<InformeResultadoRuido>>(url, listProcesosFiscalizacionId);
            return result;
        }
        public async Task<InformeRuido> GetInformeRuidoByIdAsync(int id)
        {
            string uri = Functions.ObtenerValorAppSettings("GetInformesRuido");
            uri = uri.Replace("{id}", id.ToString());
            var res = await SmaHelper.ConsumeGetRestService<InformeRuido>(uri);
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