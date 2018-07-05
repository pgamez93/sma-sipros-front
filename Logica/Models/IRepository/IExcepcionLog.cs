using DataTransferObject.Dto;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ExcepcionLog.
    /// </summary>
    interface IExcepcionLog
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla ExcepcionLog.
        /// </summary>
        /// <param name="excepcionLogDto">Objeto ExcepcionLogDto.</param>
        /// <returns></returns>
        void Add(ExcepcionLogDto excepcionLogDto);
    }
}