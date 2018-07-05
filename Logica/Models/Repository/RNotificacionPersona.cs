using System;
using DataAccessLayer;
using DataTransferObject.Dto;
using Logica.Models.IRepository;

namespace Logica.Models.Repository
{
    /// <summary>
    /// Clase que implementa los métodos de la interface INotificacionPersona.
    /// </summary>
    public class RNotificacionPersona : INotificacionPersona
    {
        #region Propiedades
        private NotificacionPersonaDal notificacionPersonaDal = new NotificacionPersonaDal();
        #endregion

        #region Métodos
        public NotificacionPersonaDto Add(NotificacionPersonaDto notificacionPersonaDto)
        {
            try
            {
                return notificacionPersonaDal.Add(notificacionPersonaDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}