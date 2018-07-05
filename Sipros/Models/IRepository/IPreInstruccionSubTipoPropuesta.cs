using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionSubTipoPropuesta.
    /// </summary>
    interface IPreInstruccionSubTipoPropuesta
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionSubTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoPropuesta.</param>
        /// <returns></returns>
        Boolean ExistByPreInstruccionTipoPropuestaId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionSubTipoPropuesta.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionSubTipoPropuesta.</param>
        /// <returns></returns>
        PreInstruccionSubTipoPropuestaDto GetById(byte id);

        /// <summary>
        /// Función que retorna una lista de los subtipos de propuestas de una propuesta determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionSubTipoPropuesta.</param>
        /// <returns></returns>
        IList<PreInstruccionSubTipoPropuestaDto> FetchAll(int id);
    }
}