using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla NotificacionPersona.
    /// </summary>
    interface INotificacionPersona
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla NotificacionPersona.
        /// </summary>
        /// <param name="notificacionPersonaDto">Objeto NotificacionPersonaDto.</param>
        /// <returns></returns>
        NotificacionPersonaDto Add(NotificacionPersonaDto notificacionPersonaDto);
    }
}