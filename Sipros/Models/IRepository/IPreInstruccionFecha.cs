using DataTransferObject.Dto;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionFecha.
    /// </summary>
    public interface IPreInstruccionFecha
    {
        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionFecha.
        /// </summary>
        /// <param name="preInstruccionFechaDto">Objeto PreInstruccionFechaDto.</param>
        /// <returns></returns>
        PreInstruccionFechaDto Add(PreInstruccionFechaDto preInstruccionFechaDto);
    }
}