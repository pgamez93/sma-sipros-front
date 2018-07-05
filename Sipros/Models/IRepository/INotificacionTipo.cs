using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla NotificacionTipo.
    /// </summary>
    interface INotificacionTipo
    {
        /// <summary>
        /// Función que retorna un registro de la tabla NotificacionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla NotificacionTipo.</param>
        /// <returns></returns>
        NotificacionTipoDto GetById(byte id);
    }
}