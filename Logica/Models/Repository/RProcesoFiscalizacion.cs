using System.Threading.Tasks;
using DataAccessLayer;
using DataTransferObject.Dto.ExternalDto;
using DataTransferObject.Model;
using LibreriaBaseSma.Base;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoFiscalizacion.
    /// </summary>
    public class RProcesoFiscalizacion : IProcesoFiscalizacion
    {
        #region Propiedades
        AntecedenteDal antecedenteDal = new AntecedenteDal();
        #endregion

        #region Métodos
        public Antecedente GetById(int id)
        {
            return antecedenteDal.GetProcesoFiscalizacionById(id);
        }

        public async Task<ProcesoFiscalizacionDto> GetProcesoFiscalizacionAsync(int id)
        {
            var endpoint = Functions.ObtenerValorAppSettings("GetProcesoFiscalizacionFiltradoAsync") + "?id=" + id;
            return await SmaHelper.ConsumeGetRestService<ProcesoFiscalizacionDto>(endpoint);
        }
        #endregion
    }
}