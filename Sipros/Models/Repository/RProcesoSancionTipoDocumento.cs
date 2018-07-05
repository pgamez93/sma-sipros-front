using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IProcesoSancionTipoDocumento.
    /// </summary>
    public class RProcesoSancionTipoDocumento : IProcesoSancionTipoDocumento
    {
        #region Propiedades
        private ProcesoSancionTipoDocumentoDal procesoSancionTipoDocumentoDal = new ProcesoSancionTipoDocumentoDal();
        #endregion

        #region Métodos
        public ProcesoSancionTipoDocumentoDto GetById(int id)
        {
            try
            {
                return procesoSancionTipoDocumentoDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ProcesoSancionTipoDocumentoDto> FetchAll()
        {
            try
            {
                return procesoSancionTipoDocumentoDal.FetchAll();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ProcesoSancionTipoDocumentoDto> FetchAll(IEnumerable<Byte> tipoDocumentoId)
        {
            try
            {
                return procesoSancionTipoDocumentoDal.FetchAll(tipoDocumentoId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}