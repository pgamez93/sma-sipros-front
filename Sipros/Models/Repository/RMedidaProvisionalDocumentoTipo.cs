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
    /// Clase que implementa los métodos de la interface IMedidaProvisionalDocumentoTipo.
    /// </summary>
    public class RMedidaProvisionalDocumentoTipo : IMedidaProvisionalDocumentoTipo
    {
        #region Propiedades
        private MedidaProvisionalDocumentoTipoDal medidaProvisionalDocumentoTipoDal = new MedidaProvisionalDocumentoTipoDal();
        #endregion

        #region Métodos
        public IList<MedidaProvisionalDocumentoTipoDto> FetchAll(IEnumerable<byte> tipoDocumentoId)
        {
            try
            {
                return medidaProvisionalDocumentoTipoDal.FetchAll(tipoDocumentoId);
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