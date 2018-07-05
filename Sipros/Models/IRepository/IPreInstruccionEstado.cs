using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionEstado.
    /// </summary>
    interface IPreInstruccionEstado
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionEstado.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionEstado.</param>
        /// <returns></returns>
        PreInstruccionEstadoDto GetById(int id);

        /// <summary>
        /// Función que retorna una lista de los estados de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        IList<PreInstruccionEstadoDto> FetchAll();
    }
}