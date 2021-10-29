using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Services
{
    public class GestionService : IGestionService
    {
        #region Methods
        public async Task<List<PreInstruccionRuidoAsignado>> ObtenerProcesosRuidoAsignados()
        {
            return await SmaHelper.ConsumeGetRestService<List<PreInstruccionRuidoAsignado>>(Functions.ObtenerValorAppSettings("GetProcesosAsignadosRuidos"));
        }
        #endregion
    }
}