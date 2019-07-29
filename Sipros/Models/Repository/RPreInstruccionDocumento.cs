using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IPreInstruccionDocumento.
    /// </summary>
    public class RPreInstruccionDocumento : IPreInstruccionDocumento
    {
        #region Propiedades
        private PreInstruccionDocumentoDal preInstruccionDocumentoDal = new PreInstruccionDocumentoDal();
        #endregion

        #region Métodos
        public Boolean Exists(int id)
        {
            try
            {
                return preInstruccionDocumentoDal.Exists(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDocumentoDto GetById(int id)
        {
            try
            {
                return preInstruccionDocumentoDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDocumentoDto Get(int preInstruccionId, byte preInstruccionTipoDocumentoId)
        {
            try
            {
                return preInstruccionDocumentoDal.Get(preInstruccionId, preInstruccionTipoDocumentoId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDocumentoDto Add(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                return preInstruccionDocumentoDal.Add(preInstruccionDocumentoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PreInstruccionDocumentoDto Update(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            try
            {
                return preInstruccionDocumentoDal.Update(preInstruccionDocumentoDto);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<PreInstruccionDocumentoDto> FetchAll(int id)
        {
            try
            {
                return preInstruccionDocumentoDal.FetchAll(id);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public Int32 ObtenerProximoOrden(int id)
        {
            try
            {
                return preInstruccionDocumentoDal.ObtenerProximoOrden(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Int32 ObtenerProximoNumeroDocumento(int añoActual, byte tipoDocumentoId)
        {
            try
            {
                return preInstruccionDocumentoDal.ObtenerProximoNumeroDocumento(añoActual, tipoDocumentoId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}