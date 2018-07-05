using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla CategoriaAfectacion.
    /// </summary>
    interface ICategoriaAfectacion
    {
        /// <summary>
        /// Función que retorna un registro de la tabla CategoriaAfectacion.
        /// </summary>
        /// <param name="id">Identificador de la tabla CategoriaAfectacion.</param>
        /// <returns></returns>
        CategoriaAfectacionDto GetById(byte id);

        /// <summary>
        /// Función que retorna un listado de las categorías de afectación.
        /// </summary>
        /// <returns></returns>
        IList<CategoriaAfectacionDto> FetchAll();
    }
}