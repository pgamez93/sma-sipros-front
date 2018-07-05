using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionTipoDocumento.
    /// </summary>
    interface IPreInstruccionTipoDocumento
    {
        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionTipoDocumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionTipoDocumento.</param>
        /// <returns></returns>
        PreInstruccionTipoDocumentoDto GetById(int id);

        /// <summary>
        /// Función que retorna una lista de los documentos de una pre-instrucción.
        /// </summary>
        /// <returns></returns>
        IList<PreInstruccionTipoDocumentoDto> FetchAll();

        /// <summary>
        /// Función que retorna una lista de los documentos de una pre-instrucción.
        /// </summary>
        /// <param name="tipoDocumentoId">Lista que contiene identificadores de tipo de documentos.</param>
        /// <returns></returns>
        IList<PreInstruccionTipoDocumentoDto> FetchAll(IEnumerable<byte> tipoDocumentoId);
    }
}
