using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionEstado.
    /// </summary>
    interface IProcesoSancionEstado
    {
        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionEstado.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionEstado.</param>
        /// <returns></returns>
        ProcesoSancionEstadoDto GetById(byte id);

        /// <summary>
        /// Función que retorna una lista de los estados de un proceso sancionatorio.
        /// </summary>
        /// <returns></returns>
        IList<ProcesoSancionEstadoDto> FetchAll();
    }
}