using System;
using DataTransferObject.Dto;
using System.Collections.Generic;

namespace Sipros.Models.IRepository
{
    /// <summary>
    /// Interfaz que contiene las funciones de acceso a datos de la tabla ModeloSancionHecho.
    /// </summary>
    interface IModeloSancionHecho
    {
        /// <summary>
        /// Función que valida si existe un registro en la tabla ModeloSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        Boolean Exists(int id);

        /// <summary>
        /// Función que retorna un registro de la tabla ModeloSancionHecho.
        /// </summary>
        /// <param name="id">Identificador de la tabla ModeloSancionHecho.</param>
        /// <returns></returns>
        ModeloSancionHechoDto GetById(int id);

        /// <summary>
        /// Función que permite agregar un registro en la tabla ModeloSancionHecho.
        /// </summary>
        /// <param name="modeloSancionHechoDto">Objeto ModeloSancionHechoDto.</param>
        /// <returns></returns>
        ModeloSancionHechoDto Add(ModeloSancionHechoDto modeloSancionHechoDto);

        /// <summary>
        /// Función que permite modificar un registro de la tabla ModeloSancionHecho.
        /// </summary>
        /// <param name="modeloSancionHechoDto">Objeto ModeloSancionHechoDto.</param>
        /// <returns></returns>
        ModeloSancionHechoDto Update(ModeloSancionHechoDto modeloSancionHechoDto);

        /// <summary>
        /// Método que se encarga de desactivar los registros de la tabla ModeloSancionHecho.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancion.</param>
        /// <param name="modeloSancionHechoId">Listado de hechos que no se eliminarán.</param>
        /// <param name="usuarioId">Identificador del usuario.</param>
        void Delete(int modeloSancionId, IEnumerable<int> modeloSancionHechoId, int usuarioId);

        /// <summary>
        /// Función que retorna un listado de registros activos asociados a un modelo sancionatorio determinado.
        /// </summary>
        /// <param name="modeloSancionId">Identificador de la tabla ModeloSancion.</param>
        /// <returns></returns>
        IList<ModeloSancionHechoDto> FetchAll(int modeloSancionId);
    }
}