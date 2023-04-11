using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Dto;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Services
{
    public class ModeloSancionService : IModeloSancionService
    {
        #region Methods
        public async Task<List<BeneficioEconomicoCategoriaDto>> BeneficioEconomicoCategoriaFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<BeneficioEconomicoCategoriaDto>>(Functions.ObtenerValorAppSettings("BeneficioEconomicoCategoriaFetchAll"));
        }

        public async Task<List<CategoriaAfectacionDto>> CategoriaAfectacionFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<CategoriaAfectacionDto>>(Functions.ObtenerValorAppSettings("CategoriaAfectacionFetchAll"));
        }

        public async Task<List<CircunstanciaValorSeriedadDto>> CircunstanciaValorSeriedadFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<CircunstanciaValorSeriedadDto>>(Functions.ObtenerValorAppSettings("CircunstanciaValorSeriedadFetchAll"));
        }

        public async Task<ModeloSancion> GetResumenModeloSancion(int procesoSancionId, int procesoSancionVersionId)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("GetResumenModeloSancion").Replace("{procesoSancion}", procesoSancionId.ToString()).Replace("{procesoSancionVersion}", procesoSancionVersionId.ToString());
                return await SmaHelper.ConsumeGetRestService<ModeloSancion>(uri);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public async Task<ModeloSancion> GetResumenModeloSancionByIdAsync(int procesoSancionId, int id)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("GetResumenModeloSancionById").Replace("{procesoSancion}", procesoSancionId.ToString()).Replace("{id}", id.ToString());
                return await SmaHelper.ConsumeGetRestService<ModeloSancion>(uri);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public async Task<List<ModeloSancionTipoIncumplimientoPdcDto>> ModeloSancionTipoIncumplimientoPdcFetchAll()
        {
            return await SmaHelper.ConsumeGetRestService<List<ModeloSancionTipoIncumplimientoPdcDto>>(Functions.ObtenerValorAppSettings("ModeloSancionTipoIncumplimientoPdcFetchAll"));
        }

        public async Task<ModelosSancionatorios> ModelosSancionatoriosTerminados(int procesoSancionId)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("ModeloSancionTerminado").Replace("{id}", procesoSancionId.ToString());
                return await SmaHelper.ConsumeGetRestService<ModelosSancionatorios>(uri);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return new ModelosSancionatorios();
            }
        }
        #endregion
    }
}