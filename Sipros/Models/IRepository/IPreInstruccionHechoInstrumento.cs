using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionHechoInstrumento.
    /// </summary>
    interface IPreInstruccionHechoInstrumento
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoInstrumento.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de la tabla PreInstruccionHecho.</param>
        /// <param name="instrumentoSmaId">Identificador del instrumento.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionHechoId, int instrumentoSmaId);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHechoInstrumento.</param>
        /// <returns></returns>
        PreInstruccionHechoInstrumentoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoInstrumentoDto">Objeto PreInstruccionHechoInstrumentoDto.</param>
        /// <returns></returns>
        PreInstruccionHechoInstrumentoDto Add(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoInstrumentoDto">Objeto PreInstruccionHechoInstrumentoDto.</param>
        /// <returns></returns>
        PreInstruccionHechoInstrumentoDto Update(PreInstruccionHechoInstrumentoDto preInstruccionHechoInstrumentoDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla PreInstruccionHechoInstrumento.
        /// </summary>
        /// <param name="preInstruccionHechoId">Identificador de hecho.</param>
        /// <param name="instrumentoSmaId">Listado de instrumentos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int preInstruccionHechoId, IEnumerable<int> instrumentoSmaId, int usuarioId);
    }
}