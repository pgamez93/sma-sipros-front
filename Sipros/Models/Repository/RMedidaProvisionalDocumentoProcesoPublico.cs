using System;
using DataAccessLayer;
using System.Diagnostics;
using LibreriaBaseSma.Base;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;

namespace Sipros.Models.Repository
{
    public class RMedidaProvisionalDocumentoProcesoPublico : IMedidaProvisionalDocumentoProcesoPublico
    {
        #region Propiedades
        private MedidaProvisionalDocumentoProcesoPublicoDal medidaProvisionalDocumentoProcesoPublicoDal = new MedidaProvisionalDocumentoProcesoPublicoDal();
        #endregion

        #region Métodos
        public MedidaProvisionalDocumentoProcesoPublicoDto Add(MedidaProvisionalDocumentoProcesoPublicoDto medidaProvisionalDocumentoProcesoPublicoDto)
        {
            try
            {
                return medidaProvisionalDocumentoProcesoPublicoDal.Add(medidaProvisionalDocumentoProcesoPublicoDto);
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