using System;
using System.Linq;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using Sipros.Models.IRepository;
using System.Collections.Generic;
using DataTransferObject.Dto;

namespace Sipros.Services
{
    public class PreInstruccionService : IPreInstruccionService
    {
        private readonly IPreInstruccion _preInstruccion;
        private readonly IPreInstruccionDocumento _preInstruccionDocumento;

        public PreInstruccionService(IPreInstruccion preInstruccion, IPreInstruccionDocumento preInstruccionDocumento)
        {
            _preInstruccion = preInstruccion;
            _preInstruccionDocumento = preInstruccionDocumento;
        }

        #region Methods
        public Boolean ActualizarPreInstruccion(int preInstruccionId, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false)
        {
            bool resp = true;
            try
            {
                var preInstruccion = _preInstruccion.GetById(preInstruccionId);
                preInstruccion.PreInstruccionEstadoId = preInstruccionEstadoId;
                preInstruccion.FechaRegistro = fechaUltimoEstado;
                preInstruccion.ProcesoPublico = procesoPublico;
                preInstruccion.UsuarioId = usuarioId;
                _preInstruccion.Update(preInstruccion);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }

        public Boolean ActualizarPreInstruccion(PreInstruccionDto preInstruccionDto, byte preInstruccionEstadoId, DateTime fechaUltimoEstado, int usuarioId, bool procesoPublico = false)
        {
            bool resp = true;
            try
            {
                preInstruccionDto.PreInstruccionEstadoId = preInstruccionEstadoId;
                preInstruccionDto.FechaRegistro = fechaUltimoEstado;
                preInstruccionDto.ProcesoPublico = procesoPublico;
                preInstruccionDto.UsuarioId = usuarioId;
                _preInstruccion.Update(preInstruccionDto);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }

        public Boolean PublicarDocumentosPreInstruccion(List<int> preInstruccionDocumentoId, int usuarioId)
        {
            bool resp = true;
            try
            {
                foreach (var item in preInstruccionDocumentoId)
                {
                    var preInstruccionDocumento = _preInstruccionDocumento.GetById(item);
                    preInstruccionDocumento.ProcesoPublico = true;
                    preInstruccionDocumento.UsuarioId = usuarioId;
                    _preInstruccionDocumento.Update(preInstruccionDocumento);
                }
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                resp = false;
            }
            return resp;
        }
        #endregion
    }
}