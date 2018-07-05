using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionTipo.
    /// </summary>
    interface IProcesoSancionTipo
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionTipo.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionTipo.</param>
        /// <returns></returns>
        ProcesoSancionTipoDto GetById(int id);

        /// <summary>
        /// Función que retorna una lista de la tipología de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        IList<ProcesoSancionTipoDto> FetchAll();
    }
}