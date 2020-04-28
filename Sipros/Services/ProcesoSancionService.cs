using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Dto;

namespace Sipros.Services
{
    public class ProcesoSancionService : IProcesoSancionService
    {
        #region Methods
        public async Task<ProcesoSancionVersionDto> GetProcesoSancionVersionByProcesoSancionId(int id)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("GetProcesoSancionVersionByProcesoSancionId").Replace("{id}", id.ToString());
                return await SmaHelper.ConsumeGetRestService<ProcesoSancionVersionDto>(uri);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }
        #endregion
    }
}