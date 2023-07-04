using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.SisfaService;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface ISisfa.
    /// </summary>
    public class RSisfa : IRepository.ISisfa
    {
        #region Métodos
        public RespuestaProceso ActualizarEstadoDerivacion(int procesoFiscalizacionId, int antecedenteProcesoFiscalizacionId, int estadogeneralId, int usuarioId)
        {
            try
            {
                using (var ws = new SisfaClient("EndPointTcpSisfa"))
                    return ws.ActualizarEstadoDerivacion(procesoFiscalizacionId, antecedenteProcesoFiscalizacionId, estadogeneralId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public RespuestaProceso DevolucionSancion(int procesoFiscalizacionId, int antecedenteProcesoFiscalizacionId, int preInstruccionDevolucionId, int tipoDevolucionId, int devolucionMotivoId, string descripcion, int usuarioId, Documento documento, byte[] fileBytes)
        {
            try
            {
                using (var ws = new SisfaClient("EndPointTcpSisfa"))
                    return ws.DevolucionSancion(procesoFiscalizacionId, antecedenteProcesoFiscalizacionId, preInstruccionDevolucionId, tipoDevolucionId, devolucionMotivoId, descripcion, usuarioId, documento, fileBytes);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }

        public async Task<List<DataTransferObject.Model.ProcesoFiscalizacionDerivado>> GetProcesoFiscalizacionDerivadoPorIntrumento(int instrumentoSmaId)
        {
            var url = Functions.ObtenerValorAppSettings("ProcesoFiscalizacionDerivadoPorIntrumento").Replace("{instrumentoSmaId}", instrumentoSmaId.ToString());
            return await SmaHelper.ConsumeGetRestService<List<DataTransferObject.Model.ProcesoFiscalizacionDerivado>>(url);
        }

        public async Task<DataTransferObject.Model.Participante> GetProcesoFiscalizacionParticipantes(int id)
        {
            var url = Functions.ObtenerValorAppSettings("GetProcesoFiscalizacionParticipantes").Replace("{id}", id.ToString());
            return await SmaHelper.ConsumeGetRestService<DataTransferObject.Model.Participante>(url);
        }
        #endregion
    }
}