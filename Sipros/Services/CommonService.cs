using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Services
{
    public class CommonService : ICommonService
    {
        #region Methods
        public async Task<List<CategoriaClasificacionInfraccionDto>> CategoriaClasificacionInfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<CategoriaClasificacionInfraccionDto>>(Functions.ObtenerValorAppSettings("CategoriaClasificacionInfraccionFetchAll"));
        }

        public async Task<List<ClasificacionInfraccionDto>> ClasificacionInfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<ClasificacionInfraccionDto>>(Functions.ObtenerValorAppSettings("ClasificacionInfraccionFetchAll"));
        }

        public async Task<Boolean> CopiarArchivoMinio(dynamic objBucket)
        {
            try
            {
                var response = await Functions.ConsumePostRestService<DataTransferObject.General.Response>(Functions.ObtenerValorAppSettings("MinioCopyObjectAsync"), objBucket);
                return (response != null && response.Data != null);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<List<InfraccionDto>> InfraccionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<InfraccionDto>>(Functions.ObtenerValorAppSettings("InfraccionFetchAll"));
        }

        public async Task<List<SancionDto>> SancionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<SancionDto>>(Functions.ObtenerValorAppSettings("SancionFetchAll"));
        }
        #endregion
    }
}