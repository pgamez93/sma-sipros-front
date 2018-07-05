using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla PreInstruccionAgrupacion.
    /// </summary>
    interface IPreInstruccionAgrupacion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que valida si existe un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean ExistsByPreInstruccionId(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        PreInstruccionAgrupacionDto GetByPreInstruccionId(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionAgrupacionDto">Objeto PreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        PreInstruccionAgrupacionDto Add(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla PreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionAgrupacionDto">Objeto PreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        PreInstruccionAgrupacionDto Update(PreInstruccionAgrupacionDto preInstruccionAgrupacionDto);

        /// <summary>
        /// Función que retorna una lista de pre-instrucciones asociadas a una agrupación determinada.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        IList<PreInstruccionDto> FetchAllById(int id);
    }
}