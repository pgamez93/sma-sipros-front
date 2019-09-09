using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IModeloSancionTipoIncumplimientoPdc.
    /// </summary>
    public class RModeloSancionTipoIncumplimientoPdc : IModeloSancionTipoIncumplimientoPdc
    {
        #region Propiedades
        private ModeloSancionTipoIncumplimientoPdcDal modeloSancionTipoIncumplimientoPdcDal = new ModeloSancionTipoIncumplimientoPdcDal();
        #endregion

        #region Métodos
        public ModeloSancionTipoIncumplimientoPdcDto GetById(byte id)
        {
            try
            {
                return modeloSancionTipoIncumplimientoPdcDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ModeloSancionTipoIncumplimientoPdcDto> FetchAll()
        {
            try
            {
                return modeloSancionTipoIncumplimientoPdcDal.FetchAll();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}