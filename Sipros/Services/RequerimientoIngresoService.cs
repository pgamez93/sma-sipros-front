using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using Sipros.Models.ApiRest.Sif;

namespace Sipros.Services
{
    public class RequerimientoIngresoService : IRequerimientoIngresoService
    {
        #region Methods
        public async Task<RequerimientoIngreso> GetRequerimientoIngresoByIdAsync(int id)
        {
            try
            {
                string uri = Functions.ObtenerValorAppSettings("GetRequerimientoIngresoByIdAsync") + id;
                return await Functions.ConsumeGetRestService<RequerimientoIngreso>(uri);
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