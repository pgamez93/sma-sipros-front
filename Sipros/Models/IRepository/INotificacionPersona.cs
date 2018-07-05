using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla NotificacionPersona.
    /// </summary>
    interface INotificacionPersona
    {
        /// <summary>
        /// Función que retorna un registro de la tabla NotificacionPersona.
        /// </summary>
        /// <param name="id">Identificador de la tabla NotificacionPersona.</param>
        /// <returns></returns>
        NotificacionPersonaDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla NotificacionPersona.
        /// </summary>
        /// <param name="notificacionPersonaDto">Objeto NotificacionPersonaDto.</param>
        /// <returns></returns>
        NotificacionPersonaDto Add(NotificacionPersonaDto notificacionPersonaDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla NotificacionPersona.
        /// </summary>
        /// <param name="notificacionPersonaDto">Objeto NotificacionPersonaDto.</param>
        /// <returns></returns>
        NotificacionPersonaDto Update(NotificacionPersonaDto notificacionPersonaDto);

        /// <summary>
        /// Función que retorna un listado de las notificaciones pendientes del usuario.
        /// </summary>
        /// <param name="usuarioId">Identificador del usuario.</param>
        /// <returns></returns>
        IList<SPS_NotificacionUsuario_ResultDto> ListarNotificacionPendiente(int usuarioId);
    }
}