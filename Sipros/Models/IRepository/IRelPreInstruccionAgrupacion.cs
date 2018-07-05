using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Clase que contiene las funciones de acceso a la tabla RelPreInstruccionAgrupacion.
    /// </summary>
    interface IRelPreInstruccionAgrupacion
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="preInstruccionId">Identificador de la tabla PreInstruccion.</param>
        /// <returns></returns>
        Boolean Exists(int preInstruccionId);

        /// <summary>
        /// Función que permite agregar un registro en la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="relPreInstruccionAgrupacionDto">Objeto RelPreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        RelPreInstruccionAgrupacionDto Add(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="relPreInstruccionAgrupacionDto">Objeto RelPreInstruccionAgrupacionDto.</param>
        /// <returns></returns>
        RelPreInstruccionAgrupacionDto Update(RelPreInstruccionAgrupacionDto relPreInstruccionAgrupacionDto);
        
        /// <summary>
        /// Función que retorna un listado de objetos activos de la tabla RelPreInstruccionAgrupacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla PreInstruccionAgrupacion.</param>
        /// <returns></returns>
        IList<RelPreInstruccionAgrupacionDto> FetchAllByPreInstruccionAgrupacionId(int id);
    }
}