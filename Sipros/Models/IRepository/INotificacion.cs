using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Notificacion.
    /// </summary>
    interface INotificacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Notificacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Notificacion.</param>
        /// <returns></returns>
        NotificacionDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla Notificacion.
        /// </summary>
        /// <param name="notificacionDto">Objeto NotificacionDto.</param>
        /// <returns></returns>
        NotificacionDto Add(NotificacionDto notificacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla Notificacion.
        /// </summary>
        /// <param name="notificacionDto">Objeto NotificacionDto.</param>
        /// <returns></returns>
        NotificacionDto Update(NotificacionDto notificacionDto);
    }
}