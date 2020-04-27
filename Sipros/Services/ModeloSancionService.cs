using System;
using System.Linq;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using DataTransferObject.Model;
using System.Collections.Generic;

namespace Sipros.Services
{
    public class ModeloSancionService : IModeloSancionService
    {
        #region Methods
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