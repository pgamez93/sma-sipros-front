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
    /// Clase que implementa los métodos de la interface IClasificacionInfraccion.
    /// </summary>
    public class RClasificacionInfraccion : IClasificacionInfraccion
    {
        #region Propiedades
        private ClasificacionInfraccionDal clasificacionInfraccionDal = new ClasificacionInfraccionDal();
        #endregion

        #region Métodos
        public IList<ClasificacionInfraccionDto> FetchAll()
        {
            try
            {
                return clasificacionInfraccionDal.FetchAll();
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