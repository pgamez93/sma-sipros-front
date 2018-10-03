using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Sipros.Models.IRepository;
using System.Collections.Generic;

namespace Sipros.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IClasificacionInfraccion.
    /// </summary>
    public class RClasificacionInfraccion : IClasificacionInfraccion
    {
        #region Propiedades
        private ClasificacionInfraccionDal clasificacionInfraccionDal = new ClasificacionInfraccionDal();
        #endregion

        #region Métodos
        public ClasificacionInfraccionDto GetById(byte id)
        {
            try
            {
                return clasificacionInfraccionDal.GetById(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<ClasificacionInfraccionDto> FetchAll()
        {
            try
            {
                return clasificacionInfraccionDal.FetchAll();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}