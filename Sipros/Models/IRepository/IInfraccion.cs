using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla Infraccion.
    /// </summary>
    interface IInfraccion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla Infraccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla Infraccion.</param>
        /// <returns></returns>
        InfraccionDto GetById(byte id);

        /// <summary>
        /// Función que retorna una lista de las infracciones de competencias de la SMA.
        /// </summary>
        /// <returns></returns>
        IList<InfraccionDto> FetchAll();
    }
}