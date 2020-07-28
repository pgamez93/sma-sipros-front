using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using DataTransferObject.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IMotivoDevolucion.
    /// </summary>
    public class RMotivoDevolucion : IMotivoDevolucion
    {
        #region Métodos
        public async Task<List<MotivoDevolucion>> GetMotivoDevolucionBySistemaId(int sistemaId, int destinoSistemaId, int tipoPublicacionId)
        {
            var url = Functions.ObtenerValorAppSettings("MotivosDevolucion");

            dynamic filtroMotivosDevolucion = new
            {
                sistemaOrigenId = sistemaId,
                sistemaDestinoId = destinoSistemaId,
                tipoPublicacion = tipoPublicacionId
            };

            return await SmaHelper.ConsumePostRestService<List<MotivoDevolucion>>(url, filtroMotivosDevolucion);
        }
        #endregion
    }
}