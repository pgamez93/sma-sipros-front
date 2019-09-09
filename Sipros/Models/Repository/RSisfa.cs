using System;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using LibreriaBaseSma.SisfaService;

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

        public RespuestaProceso PublicarProcesoFiscalizacion(int procesoFiscalizacionId, int usuarioId)
        {
            try
            {
                using (var ws = new SisfaClient("EndPointTcpSisfa"))
                    return ws.PublicarProcesoFiscalizacion(procesoFiscalizacionId, usuarioId);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                throw;
            }
        }
        #endregion
    }
}