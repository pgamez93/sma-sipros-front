using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IRuidos.
    /// </summary>
    public class RRuidos : IRepository.IRuidos
    {
        #region Métodos
        public async Task<List<DataTransferObject.Model.InformeResultadoRuido>> GetInformeResultadoRuidoPorProcesoFiscalizacion(List<int> listProcesosFiscalizacionId)
        {
            var url = Functions.ObtenerValorAppSettings("InformeResultadoRuidoPorProcesoFiscalizacion");

            var result = await SmaHelper.ConsumePostRestService<List<DataTransferObject.Model.InformeResultadoRuido>>(url, listProcesosFiscalizacionId);
            return result;
        }
        #endregion
    }
}