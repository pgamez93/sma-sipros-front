using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{

    public class RProcesoSancionNotificacion : IProcesoSancionNotificacion
    {
        #region Propiedades
        private ProcesoSancionNotificacionDal objDal = new ProcesoSancionNotificacionDal();
        #endregion

        #region Métodos

        public ProcesoSancionNotificacionDto GetById(int id)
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
        #endregion
    }
}