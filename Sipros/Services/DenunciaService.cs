using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;

namespace Sipros.Services
{
    public class DenunciaService : IDenunciaService
    {
        #region Methods
        public async Task<Boolean> ArchivarDenuncia(int denunciaId, int tipoArchivoId, int usuarioId)
        {
            try
            {
                var uri = Functions.ObtenerValorAppSettings("ArchivarDenuncia").Replace("{id}", denunciaId.ToString());
                var sendObj = new
                {
                    tipoArchivoId = tipoArchivoId,
                    usuarioId = usuarioId
                };
                var response = await Functions.ConsumePostRestService<DataTransferObject.General.Response>(uri, sendObj);
                return (response != null && response.Data != null);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<bool> AgregarDocumento(int denunciaId, dynamic denunciaDocumento)
        {
            try
            {
                var response = await Functions.ConsumePostRestService<DataTransferObject.General.Response>(Functions.ObtenerValorAppSettings("DenunciaDocumentosSiden"), denunciaDocumento);
                return (response != null && response.Data != null);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }
        #endregion
    }
}