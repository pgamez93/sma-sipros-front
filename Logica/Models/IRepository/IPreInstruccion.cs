using DataTransferObject.Dto;
using DataTransferObject.Model;

namespace Logica.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccion.
    /// </summary>
    interface IPreInstruccion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionDto GetById(int id);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccion.
        /// </summary>
        /// <param name="preInstruccionDto">Objeto PreInstruccionDto.</param>
        /// <returns></returns>
        PreInstruccionDto Update(PreInstruccionDto preInstruccionDto);

        /// <summary>
        /// Función que retorna un resumen de una pre-instrucción determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        DatoPreInstruccion Resumen(int id);
    }
}