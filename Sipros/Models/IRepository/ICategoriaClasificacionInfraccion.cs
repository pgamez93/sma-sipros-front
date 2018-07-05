using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla CategoriaClasificacionInfraccion.
    /// </summary>
    interface ICategoriaClasificacionInfraccion
    {
        /// <summary>
        /// Función que retorna una lista de las categorías de las clasificaciones de las infracciones.
        /// </summary>
        /// <returns></returns>
        IList<CategoriaClasificacionInfraccionDto> FetchAll();
    }
}