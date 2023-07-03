using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using System.Threading.Tasks;
using Sipros.Models.ApiRest.Siden;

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
                var response = await Functions.ConsumePostRestService<dynamic>(uri, sendObj);
                return (response != null && response.Status != 200);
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
                var uri = Functions.ObtenerValorAppSettings("DenunciaDocumentosSiden").Replace("{id}", denunciaId.ToString());
                var response = await Functions.ConsumePostRestService<dynamic>(uri, denunciaDocumento);
                return (response != null);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return false;
            }
        }

        public async Task<DocumentoDescarga> GetDocumentoByDocumentoId(int documentoId)
        {
            try
            {
                string uri = Functions.ObtenerValorAppSettings("GetDocumentoDenunciaSidenByIdAsync") + documentoId;
                return await Functions.ConsumeGetRestService<DocumentoDescarga>(uri);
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