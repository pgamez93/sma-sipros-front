using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ClasificacionInfraccion.
    /// </summary>
    interface IClasificacionInfraccion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ClasificacionInfraccion.
        /// </summary>
        /// <param name="id">Identificador de la tabla ClasificacionInfraccion.</param>
        /// <returns></returns>
        ClasificacionInfraccionDto GetById(byte id);

        /// <summary>
        /// Función que retorna un listado de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        IList<ClasificacionInfraccionDto> FetchAll();
    }
}