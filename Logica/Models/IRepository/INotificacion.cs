using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Notificacion.
    /// </summary>
    interface INotificacion
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla Notificacion.
        /// </summary>
        /// <param name="notificacionDto">Objeto NotificacionDto.</param>
        /// <returns></returns>
        NotificacionDto Add(NotificacionDto notificacionDto);
    }
}