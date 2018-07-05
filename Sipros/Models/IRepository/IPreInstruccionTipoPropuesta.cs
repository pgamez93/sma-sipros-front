using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionTipoPropuesta.
    /// </summary>
    interface IPreInstruccionTipoPropuesta
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoPropuesta.</param>
        /// <returns></returns>
        PreInstruccionTipoPropuestaDto GetById(byte id);

        /// <summary>
        /// Función que retorna una lista de los tipos de propuestas de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        IList<PreInstruccionTipoPropuestaDto> FetchAll();
    }
}