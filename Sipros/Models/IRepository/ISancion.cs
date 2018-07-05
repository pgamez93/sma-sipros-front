using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Sancion.
    /// </summary>
    interface ISancion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Sancion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Sancion.</param>
        /// <returns></returns>
        SancionDto GetById(byte id);

        /// <summary>
        /// Función que retorna un listado de las sanciones de la SMA.
        /// </summary>
        /// <returns></returns>
        IList<SancionDto> FetchAll();
    }
}