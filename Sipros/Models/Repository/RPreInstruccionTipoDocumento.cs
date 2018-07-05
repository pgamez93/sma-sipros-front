using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionTipoDocumento.
    /// </summary>
    public class RPreInstruccionTipoDocumento : IPreInstruccionTipoDocumento
    {
        #region Propiedades
        private PreInstruccionTipoDocumentoDal preInstruccionTipoDocumentoDal = new PreInstruccionTipoDocumentoDal();
        #endregion

        #region Métodos
        public PreInstruccionTipoDocumentoDto GetById(int id)
        {
            try
            {
                return preInstruccionTipoDocumentoDal.GetById(id);
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionTipoDocumentoDto> FetchAll()
        {
            try
            {
                return preInstruccionTipoDocumentoDal.FetchAll();
            }
            catch (Exception ex)
            {
                ControlExcepcion.Save(ex, System.Reflection.Assembly.GetExecutingAssembly().GetName().Name, (new StackTrace().GetFrame(0).GetMethod().ReflectedType).FullName, new StackTrace().GetFrame(0).GetMethod().Name);
                return null;
            }
        }

        public IList<PreInstruccionTipoDocumentoDto> FetchAll(IEnumerable<byte> tipoDocumentoId)
        {
            try
            {
                return preInstruccionTipoDocumentoDal.FetchAll(tipoDocumentoId);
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