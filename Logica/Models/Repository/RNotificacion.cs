using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface INotificacion.
    /// </summary>
    public class RNotificacion : INotificacion
    {
        #region Propiedades
        private NotificacionDal notificacionDal = new NotificacionDal();
        #endregion

        #region Métodos
        public NotificacionDto Add(NotificacionDto notificacionDto)
        {
            try
            {
                return notificacionDal.Add(notificacionDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}