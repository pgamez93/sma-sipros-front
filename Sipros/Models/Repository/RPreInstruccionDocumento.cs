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
            return preInstruccionDocumentoDal.Exists(id);
        }

        public PreInstruccionDocumentoDto GetById(int id)
        {
            return preInstruccionDocumentoDal.GetById(id);
        }

        public PreInstruccionDocumentoDto Get(int preInstruccionId, byte preInstruccionTipoDocumentoId)
        {
            return preInstruccionDocumentoDal.Get(preInstruccionId, preInstruccionTipoDocumentoId);
        }

        public PreInstruccionDocumentoDto Add(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            return preInstruccionDocumentoDal.Add(preInstruccionDocumentoDto);
        }

        public PreInstruccionDocumentoDto Update(PreInstruccionDocumentoDto preInstruccionDocumentoDto)
        {
            return preInstruccionDocumentoDal.Update(preInstruccionDocumentoDto);
        }

        public IList<PreInstruccionDocumentoDto> FetchAll(int id)
        {
            return preInstruccionDocumentoDal.FetchAll(id);
        }
        
        public Int32 ObtenerProximoOrden(int id)
        {
            return preInstruccionDocumentoDal.ObtenerProximoOrden(id);
        }

        public Int32 ObtenerProximoNumeroDocumento(int añoActual, byte tipoDocumentoId)
        {
            return preInstruccionDocumentoDal.ObtenerProximoNumeroDocumento(añoActual, tipoDocumentoId);
        }

        public PreInstruccionDocumentoDto ObtenerDocumentoPublico(int id)
        {
            return preInstruccionDocumentoDal.ObtenerDocumentoPublico(id);
        }

        public PreInstruccionDocumentoDto ObtenerUltimoDocumento(int id)
        {
            return preInstruccionDocumentoDal.ObtenerUltimoDocumento(id);
        }
        #endregion
    }
}