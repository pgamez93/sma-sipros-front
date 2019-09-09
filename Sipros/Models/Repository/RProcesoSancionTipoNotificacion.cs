using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{

    public class RProcesoSancionTipoNotificacion : IProcesoSancionTipoNotificacion
    {
        #region Propiedades
        private ProcesoSancionTipoNotificacionDal objDal = new ProcesoSancionTipoNotificacionDal();
        #endregion

        #region Métodos

        public ProcesoSancionTipoNotificacionDto GetById(int id)
        {
            try
            {
                return objDal.GetById(id);
            }
            catch (Exception ex)
            {
                throw;
               
            }
           
        }

        public IList<ProcesoSancionTipoNotificacionDto> GetAllActive()
        {
            try
            {
                return objDal.GetAllActive();
            }
            catch (Exception ex)
            {
                throw;

            }

        }
        #endregion
    }
}