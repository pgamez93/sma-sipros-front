using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface IExcepcionLog.
    /// </summary>
    public class RExcepcionLog : IExcepcionLog
    {
        #region Propiedades
        private ExcepcionLogDal excepcionLogDal = new ExcepcionLogDal();
        #endregion

        #region Métodos
        public void Add(ExcepcionLogDto excepcionLogDto)
        {
            try
            {
                excepcionLogDal.Add(excepcionLogDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}