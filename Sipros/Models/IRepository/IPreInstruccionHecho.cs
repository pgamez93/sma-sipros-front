using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionHecho.
    /// </summary>
    interface IPreInstruccionHecho
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHecho.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionHecho.</param>
        /// <returns></returns>
        PreInstruccionHechoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionHecho.
        /// </summary>
        /// <param name="preInstruccionHechoDto">Objeto PreInstruccionHechoDto.</param>
        /// <returns></returns>
        PreInstruccionHechoDto Add(PreInstruccionHechoDto preInstruccionHechoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionHecho.
        /// </summary>
        /// <param name="preInstruccionHechoDto">Objeto PreInstruccionHechoDto.</param>
        /// <returns></returns>
        PreInstruccionHechoDto Update(PreInstruccionHechoDto preInstruccionHechoDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla PreInstruccionHecho.
        /// </summary>
        /// <param name="preInstruccionid">Identificador de la pre-instrucción.</param>
        /// <param name="preInstruccionHechoId">Listado de hechos que no se eliminaran.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int preInstruccionid, IEnumerable<int> preInstruccionHechoId, int usuarioId);
    }
}