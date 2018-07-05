using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ProcesoSancionHecho.
    /// </summary>
    interface IProcesoSancionHecho
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ProcesoSancionHecho.</param>
        /// <returns></returns>
        ProcesoSancionHechoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionHechoDto">Objeto ProcesoSancionHechoDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoDto Add(ProcesoSancionHechoDto procesoSancionHechoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionHechoDto">Objeto ProcesoSancionHechoDto.</param>
        /// <returns></returns>
        ProcesoSancionHechoDto Update(ProcesoSancionHechoDto procesoSancionHechoDto);

        /// <summary>
        /// Función que retorna los hechos de un proceso sancionatorio determinado.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <returns></returns>
        IList<ProcesoSancionHechoDto> FetchAll(int procesoSancionId);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, int usuarioId);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ProcesoSancionHecho.
        /// </summary>
        /// <param name="procesoSancionId">Identificador de la tabla ProcesoSancion.</param>
        /// <param name="procesoSancionHechoId">Listado de hechos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int procesoSancionId, IEnumerable<int> procesoSancionHechoId, int usuarioId);
    }
}